using Serilog.Core;
using Serilog.Events;

namespace Serilog.Sinks.LogicMonitor;

/// <summary>
/// Optional batching, level and formatting settings for the LogicMonitor sink.
/// </summary>
public class LogicMonitorSinkSettings
{
	/// <summary>
	/// The minimum log event level required in order to write an event to the sink.
	/// </summary>
	public LogEventLevel RestrictedToMinimumLevel { get; set; } = LevelAlias.Minimum;

	/// <summary>
	/// The time to wait between checking for event batches, or null for the default.
	/// </summary>
	public TimeSpan? Period { get; set; }

	/// <summary>
	/// Supplies culture-specific formatting information, or null.
	/// </summary>
	public IFormatProvider? FormatProvider { get; set; }

	/// <summary>
	/// The maximum number of events to include in a single batch.
	/// </summary>
	public int BatchSizeLimit { get; set; } = LogicMonitorSink.DefaultBatchSizeLimit;

	/// <summary>
	/// The maximum number of events retained in the queue before backpressure is applied.
	/// </summary>
	public int QueueLimit { get; set; } = LogicMonitorSink.DefaultQueueLimit;

	/// <summary>
	/// A switch allowing the pass-through minimum level to be changed at runtime.
	/// </summary>
	public LoggingLevelSwitch? LevelSwitch { get; set; }
}
