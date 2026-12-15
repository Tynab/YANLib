namespace YANLib.Snowflake;

/// <summary>
/// Provides a distributed unique ID generator implementation based on the Snowflake algorithm.
/// </summary>
/// <remarks>
/// This partial class contains the fields, constructors, and properties for the IdGenerator.
/// The Snowflake algorithm generates 64-bit IDs composed of a timestamp, datacenter ID, worker ID, and sequence number.
/// </remarks>
public partial class IdGenerator
{
    #region Fields

    private long _lastTimestamp = -1;
    private bool _hasGeneratedId;
    private long _timestampEpoch;
    private readonly object _lock = new();

    private readonly int _workerIdShift;
    private readonly int _datacenterIdShift;
    private readonly int _timestampLeftShift;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="IdGenerator"/> class with the specified worker ID and datacenter ID.
    /// </summary>
    /// <param name="workerId">The worker ID. Must be unique within the datacenter and within the valid range.</param>
    /// <param name="datacenterId">The datacenter ID. Must be unique across datacenters and within the valid range.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="workerId"/> or <paramref name="datacenterId"/> is outside the valid range.
    /// </exception>
    /// <remarks>
    /// This constructor uses the default bit allocation (5 bits for worker ID, 5 bits for datacenter ID, 13 bits for sequence).
    /// </remarks>
    public IdGenerator(long workerId, long datacenterId) : this(workerId, datacenterId, 0, DEFAULT_WORKER_ID_BITS, DEFAULT_DATACENTER_ID_BITS, DEFAULT_SEQUENCE_BITS) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="IdGenerator"/> class with the specified worker ID, datacenter ID, and sequence.
    /// </summary>
    /// <param name="workerId">The worker ID. Must be unique within the datacenter and within the valid range.</param>
    /// <param name="datacenterId">The datacenter ID. Must be unique across datacenters and within the valid range.</param>
    /// <param name="sequence">
    /// The sequence number of the first ID generated, within the millisecond in which it is generated. Must be between 0 and <see cref="MaxSequence"/>.
    /// Later IDs in the same millisecond continue from it; each later millisecond starts again at 0.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="workerId"/> or <paramref name="datacenterId"/> is outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="sequence"/> is negative or greater than <see cref="MaxSequence"/> (8,191 with the default bit allocation).
    /// </exception>
    /// <remarks>
    /// This constructor uses the default bit allocation (5 bits for worker ID, 5 bits for datacenter ID, 13 bits for sequence).
    /// </remarks>
    public IdGenerator(long workerId, long datacenterId, long sequence) : this(workerId, datacenterId, sequence, DEFAULT_WORKER_ID_BITS, DEFAULT_DATACENTER_ID_BITS, DEFAULT_SEQUENCE_BITS) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="IdGenerator"/> class with the specified worker ID, datacenter ID, sequence,
    /// and custom bit allocation.
    /// </summary>
    /// <param name="workerId">The worker ID. Must be unique within the datacenter and within the valid range.</param>
    /// <param name="datacenterId">The datacenter ID. Must be unique across datacenters and within the valid range.</param>
    /// <param name="sequence">
    /// The sequence number of the first ID generated, within the millisecond in which it is generated. Must be between 0 and <see cref="MaxSequence"/>.
    /// Later IDs in the same millisecond continue from it; each later millisecond starts again at 0.
    /// </param>
    /// <param name="workerIdBits">The number of bits to allocate for the worker ID.</param>
    /// <param name="datacenterIdBits">The number of bits to allocate for the datacenter ID.</param>
    /// <param name="sequenceBits">The number of bits to allocate for the sequence.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="workerId"/> or <paramref name="datacenterId"/> is outside the valid range,
    /// or when the total bits allocated exceeds 23.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="sequence"/> is negative or greater than <see cref="MaxSequence"/> (2^<paramref name="sequenceBits"/> - 1).
    /// </exception>
    /// <remarks>
    /// The worker ID and datacenter ID must be within their respective valid ranges to ensure uniqueness of generated IDs.
    /// The total number of bits allocated for worker ID, datacenter ID, and sequence must equal 23.
    /// </remarks>
    public IdGenerator(long workerId, long datacenterId, long sequence, int workerIdBits, int datacenterIdBits, int sequenceBits)
    {
        // Validate bit allocations
        if (workerIdBits < 0)
        {
            throw new ArgumentException("Worker ID bits must be non-negative.", nameof(workerIdBits));
        }

        if (datacenterIdBits < 0)
        {
            throw new ArgumentException("Datacenter ID bits must be non-negative.", nameof(datacenterIdBits));
        }

        if (sequenceBits < 0)
        {
            throw new ArgumentException("Sequence bits must be non-negative.", nameof(sequenceBits));
        }

        if (workerIdBits + datacenterIdBits + sequenceBits != TOTAL_BITS)
        {
            throw new ArgumentException($"The total bits allocated for worker ID, datacenter ID, and sequence must equal {TOTAL_BITS}.");
        }

        // Set bit allocations
        WorkerIdBits = workerIdBits;
        DatacenterIdBits = datacenterIdBits;
        SequenceBits = sequenceBits;

        // Calculate maximum values
        MaxWorkerId = -1L ^ (-1L << WorkerIdBits);
        MaxDatacenterId = -1L ^ (-1L << DatacenterIdBits);
        MaxSequence = -1L ^ (-1L << SequenceBits);

        // Calculate shifts
        _workerIdShift = SequenceBits;
        _datacenterIdShift = SequenceBits + WorkerIdBits;
        _timestampLeftShift = SequenceBits + WorkerIdBits + DatacenterIdBits;

        // Validate IDs
        if (workerId < 0 || workerId > MaxWorkerId)
        {
            throw new ArgumentException($"Worker ID must be between 0 and {MaxWorkerId}, but got {workerId}.", nameof(workerId));
        }

        if (datacenterId < 0 || datacenterId > MaxDatacenterId)
        {
            throw new ArgumentException($"Datacenter ID must be between 0 and {MaxDatacenterId}, but got {datacenterId}.", nameof(datacenterId));
        }

        if (sequence < 0 || sequence > MaxSequence)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), sequence, $"Sequence must be between 0 and {MaxSequence}, but got {sequence}.");
        }

        WorkerId = workerId;
        DatacenterId = datacenterId;
        Sequence = sequence;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IdGenerator"/> class with the specified worker ID, datacenter ID,
    /// and a predefined bit allocation strategy.
    /// </summary>
    /// <param name="workerId">The worker ID. Must be unique within the datacenter and within the valid range for the selected strategy.</param>
    /// <param name="datacenterId">The datacenter ID. Must be unique across datacenters and within the valid range for the selected strategy.</param>
    /// <param name="strategy">The bit allocation strategy to use.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="workerId"/> or <paramref name="datacenterId"/> is outside the valid range for the selected strategy.
    /// </exception>
    /// <remarks>
    /// This constructor simplifies the creation of an IdGenerator by using predefined bit allocation strategies.
    /// Each strategy optimizes for different scenarios:
    /// - Default: Balanced approach suitable for most applications
    /// - MoreDistributed: Optimized for systems with many workers and datacenters
    /// - HighVolume: Optimized for generating many IDs per millisecond on few nodes
    /// - Balanced: Middle ground between distribution and sequence capacity
    /// </remarks>
    public IdGenerator(long workerId, long datacenterId, BitAllocationStrategy strategy) : this(workerId, datacenterId, 0, strategy) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="IdGenerator"/> class with the specified worker ID, datacenter ID, sequence,
    /// and a predefined bit allocation strategy.
    /// </summary>
    /// <param name="workerId">The worker ID. Must be unique within the datacenter and within the valid range for the selected strategy.</param>
    /// <param name="datacenterId">The datacenter ID. Must be unique across datacenters and within the valid range for the selected strategy.</param>
    /// <param name="sequence">
    /// The sequence number of the first ID generated, within the millisecond in which it is generated. Must be between 0 and <see cref="MaxSequence"/>.
    /// Later IDs in the same millisecond continue from it; each later millisecond starts again at 0.
    /// </param>
    /// <param name="strategy">The bit allocation strategy to use.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="workerId"/> or <paramref name="datacenterId"/> is outside the valid range for the selected strategy.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="sequence"/> is negative or greater than <see cref="MaxSequence"/> for the selected strategy.
    /// </exception>
    /// <remarks>
    /// This constructor simplifies the creation of an IdGenerator by using predefined bit allocation strategies.
    /// Each strategy optimizes for different scenarios:
    /// - Default: Balanced approach suitable for most applications
    /// - MoreDistributed: Optimized for systems with many workers and datacenters
    /// - HighVolume: Optimized for generating many IDs per millisecond on few nodes
    /// - Balanced: Middle ground between distribution and sequence capacity
    /// </remarks>
    public IdGenerator(long workerId, long datacenterId, long sequence, BitAllocationStrategy strategy)
    {
        switch (strategy)
        {
            case BitAllocationStrategy.MoreDistributed:
            {
                WorkerIdBits = MORE_DISTRIBUTED_WORKER_ID_BITS;
                DatacenterIdBits = MORE_DISTRIBUTED_DATACENTER_ID_BITS;
                SequenceBits = MORE_DISTRIBUTED_SEQUENCE_BITS;

                break;
            }
            case BitAllocationStrategy.HighVolume:
            {
                WorkerIdBits = HIGH_VOLUME_WORKER_ID_BITS;
                DatacenterIdBits = HIGH_VOLUME_DATACENTER_ID_BITS;
                SequenceBits = HIGH_VOLUME_SEQUENCE_BITS;

                break;
            }
            case BitAllocationStrategy.Balanced:
            {
                WorkerIdBits = BALANCED_WORKER_ID_BITS;
                DatacenterIdBits = BALANCED_DATACENTER_ID_BITS;
                SequenceBits = BALANCED_SEQUENCE_BITS;

                break;
            }
            case BitAllocationStrategy.Default:
            default:
            {
                WorkerIdBits = DEFAULT_WORKER_ID_BITS;
                DatacenterIdBits = DEFAULT_DATACENTER_ID_BITS;
                SequenceBits = DEFAULT_SEQUENCE_BITS;

                break;
            }
        }

        // Calculate maximum values
        MaxWorkerId = -1L ^ (-1L << WorkerIdBits);
        MaxDatacenterId = -1L ^ (-1L << DatacenterIdBits);
        MaxSequence = -1L ^ (-1L << SequenceBits);

        // Calculate shifts
        _workerIdShift = SequenceBits;
        _datacenterIdShift = SequenceBits + WorkerIdBits;
        _timestampLeftShift = SequenceBits + WorkerIdBits + DatacenterIdBits;

        // Validate IDs
        if (workerId < 0 || workerId > MaxWorkerId)
        {
            throw new ArgumentException($"Worker ID must be between 0 and {MaxWorkerId}, but got {workerId}.", nameof(workerId));
        }

        if (datacenterId < 0 || datacenterId > MaxDatacenterId)
        {
            throw new ArgumentException($"Datacenter ID must be between 0 and {MaxDatacenterId}, but got {datacenterId}.", nameof(datacenterId));
        }

        if (sequence < 0 || sequence > MaxSequence)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), sequence, $"Sequence must be between 0 and {MaxSequence}, but got {sequence}.");
        }

        WorkerId = workerId;
        DatacenterId = datacenterId;
        Sequence = sequence;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the worker ID component of this ID generator.
    /// </summary>
    /// <remarks>
    /// The worker ID identifies the worker or process within a datacenter.
    /// </remarks>
    public long WorkerId { get; }

    /// <summary>
    /// Gets the datacenter ID component of this ID generator.
    /// </summary>
    /// <remarks>
    /// The datacenter ID identifies the datacenter where this ID generator is running.
    /// </remarks>
    public long DatacenterId { get; }

    /// <summary>
    /// Gets the sequence component of the last ID generated (before the first ID: the sequence passed to the constructor).
    /// </summary>
    /// <remarks>
    /// The first ID uses the sequence passed to the constructor. The sequence is incremented for every further ID generated within the same millisecond
    /// and is reset to 0 when the clock moves forward.
    /// </remarks>
    public long Sequence { get; private set; }

    /// <summary>
    /// Gets the number of bits allocated for the worker ID component.
    /// </summary>
    public int WorkerIdBits { get; }

    /// <summary>
    /// Gets the number of bits allocated for the datacenter ID component.
    /// </summary>
    public int DatacenterIdBits { get; }

    /// <summary>
    /// Gets the number of bits allocated for the sequence component.
    /// </summary>
    public int SequenceBits { get; }

    /// <summary>
    /// Gets the maximum value for the worker ID component.
    /// </summary>
    public long MaxWorkerId { get; }

    /// <summary>
    /// Gets the maximum value for the datacenter ID component.
    /// </summary>
    public long MaxDatacenterId { get; }

    /// <summary>
    /// Gets the maximum value for the sequence component.
    /// </summary>
    public long MaxSequence { get; }

    #endregion
}
