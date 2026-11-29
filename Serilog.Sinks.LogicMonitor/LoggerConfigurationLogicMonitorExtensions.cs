using LogicMonitor.Api;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.PeriodicBatching;
using System.Runtime.InteropServices;

namespace Serilog.Sinks.LogicMonitor;

/// <summary>
/// Extension methods for wiring LogicMonitor sinks into Serilog configuration.
/// </summary>
public static class LoggerConfigurationLogicMonitorExtensions
{
	/// <summary>
	/// Default time to wait between checking for event batches.
	/// </summary>
	public static readonly TimeSpan DefaultPeriod = TimeSpan.FromSeconds(5);

	/// <summary>
	/// Adds a sink which writes to LogicMonitor using the resource id as the device identifier.
	/// </summary>
	/// <param name="sinkConfiguration">The logger configuration.</param>
	/// <param name="logicmonitorClientOptions">The LogicMonitor client options.</param>
	/// <param name="resourceId">The resource id.</param>
	/// <param name="fieldOptions">Field writers</param>
	/// <param name="settings">Optional batching, level and formatting settings; defaults apply when null.</param>
	/// <returns>Logger configuration, allowing configuration to continue.</returns>
	public static LoggerConfiguration LogicMonitor(this LoggerSinkConfiguration sinkConfiguration,
		 LogicMonitorClientOptions logicmonitorClientOptions,
		 int resourceId,
		 [Optional] [DefaultParameterValue(null)] IDictionary<string, FieldWriterBase>? fieldOptions,
		 [Optional] [DefaultParameterValue(null)] LogicMonitorSinkSettings? settings
		)
	{
		ArgumentNullException.ThrowIfNull(sinkConfiguration);
		ArgumentNullException.ThrowIfNull(logicmonitorClientOptions);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(resourceId);

		var lmSink = new LogicMonitorSink(logicmonitorClientOptions, resourceId, settings?.FormatProvider, fieldOptions);
		return AddBatchingSink(sinkConfiguration, lmSink, settings);
	}

	/// <summary>
	/// Adds a sink which writes to LogicMonitor using the resource display name as the device identifier.
	/// </summary>
	/// <param name="sinkConfiguration">The logger configuration.</param>
	/// <param name="logicmonitorClientOptions">The LogicMonitor client options.</param>
	/// <param name="resourceDisplayName">The resource display name.</param>
	/// <param name="fieldOptions">Field writers</param>
	/// <param name="settings">Optional batching, level and formatting settings; defaults apply when null.</param>
	/// <returns>Logger configuration, allowing configuration to continue.</returns>
	public static LoggerConfiguration LogicMonitor(this LoggerSinkConfiguration sinkConfiguration,
		 LogicMonitorClientOptions logicmonitorClientOptions,
		 string resourceDisplayName,
		 [Optional] [DefaultParameterValue(null)] IDictionary<string, FieldWriterBase>? fieldOptions,
		 [Optional] [DefaultParameterValue(null)] LogicMonitorSinkSettings? settings
		)
	{
		ArgumentNullException.ThrowIfNull(sinkConfiguration);
		ArgumentNullException.ThrowIfNull(logicmonitorClientOptions);
		ArgumentNullException.ThrowIfNull(resourceDisplayName);

		resourceDisplayName = resourceDisplayName.Replace("{EnvironmentVariable:HOSTNAME}", Environment.GetEnvironmentVariable("HOSTNAME"));

		var lmSink = new LogicMonitorSink(logicmonitorClientOptions, resourceDisplayName, settings?.FormatProvider, fieldOptions);
		return AddBatchingSink(sinkConfiguration, lmSink, settings);
	}

	/// <summary>
	/// Adds a sink which writes to LogicMonitor using a custom property name and value as the device identifier.
	/// </summary>
	/// <param name="sinkConfiguration">The logger configuration.</param>
	/// <param name="logicmonitorClientOptions">The LogicMonitor client options.</param>
	/// <param name="customPropertyName">The custom property name.</param>
	/// <param name="customPropertyValue">
	///		This must be unique across the specified custom property for the entire LM portal.
	///	</param>
	/// <param name="fieldOptions">Field writers</param>
	/// <param name="settings">Optional batching, level and formatting settings; defaults apply when null.</param>
	/// <returns>Logger configuration, allowing configuration to continue.</returns>
	public static LoggerConfiguration LogicMonitor(this LoggerSinkConfiguration sinkConfiguration,
		 LogicMonitorClientOptions logicmonitorClientOptions,
		 string customPropertyName,
		 string customPropertyValue,
		 [Optional] [DefaultParameterValue(null)] Dictionary<string, FieldWriterBase>? fieldOptions,
		 [Optional] [DefaultParameterValue(null)] LogicMonitorSinkSettings? settings
		)
	{
		ArgumentNullException.ThrowIfNull(sinkConfiguration);
		ArgumentNullException.ThrowIfNull(logicmonitorClientOptions);
		ArgumentNullException.ThrowIfNull(customPropertyName);
		ArgumentNullException.ThrowIfNull(customPropertyValue);

		var lmSink = new LogicMonitorSink(logicmonitorClientOptions, customPropertyName, customPropertyValue, settings?.FormatProvider, fieldOptions);
		return AddBatchingSink(sinkConfiguration, lmSink, settings);
	}

	/// <summary>
	/// Adds a sink which writes to LogicMonitor using a custom property dictionary as the device identifier.
	/// </summary>
	/// <param name="sinkConfiguration">The logger configuration.</param>
	/// <param name="logicmonitorClientOptions">The LogicMonitor client options.</param>
	/// <param name="propertyDictionary">The custom property dictionary.</param>
	/// <param name="fieldOptions">Field writers</param>
	/// <param name="settings">Optional batching, level and formatting settings; defaults apply when null.</param>
	/// <returns>Logger configuration, allowing configuration to continue.</returns>
	public static LoggerConfiguration LogicMonitor(this LoggerSinkConfiguration sinkConfiguration,
		 LogicMonitorClientOptions logicmonitorClientOptions,
		 Dictionary<string, string> propertyDictionary,
		 [Optional] [DefaultParameterValue(null)] IDictionary<string, FieldWriterBase>? fieldOptions,
		 [Optional] [DefaultParameterValue(null)] LogicMonitorSinkSettings? settings
		)
	{
		ArgumentNullException.ThrowIfNull(sinkConfiguration);
		ArgumentNullException.ThrowIfNull(logicmonitorClientOptions);
		ArgumentNullException.ThrowIfNull(propertyDictionary);

		var lmSink = new LogicMonitorSink(logicmonitorClientOptions, propertyDictionary, settings?.FormatProvider, fieldOptions);
		return AddBatchingSink(sinkConfiguration, lmSink, settings);
	}

	private static LoggerConfiguration AddBatchingSink(
		LoggerSinkConfiguration sinkConfiguration,
		LogicMonitorSink lmSink,
		LogicMonitorSinkSettings? settings)
	{
		var batchingOptions = new PeriodicBatchingSinkOptions
		{
			BatchSizeLimit = settings?.BatchSizeLimit ?? LogicMonitorSink.DefaultBatchSizeLimit,
			Period = settings?.Period ?? DefaultPeriod,
			EagerlyEmitFirstEvent = true,
			QueueLimit = settings?.QueueLimit ?? LogicMonitorSink.DefaultQueueLimit
		};
		var batchingSink = new PeriodicBatchingSink(lmSink, batchingOptions);
		return sinkConfiguration.Sink(
			batchingSink,
			settings?.RestrictedToMinimumLevel ?? LevelAlias.Minimum,
			settings?.LevelSwitch);
	}
}
