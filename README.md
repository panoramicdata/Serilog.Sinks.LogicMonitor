[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

[![Codacy Badge](https://app.codacy.com/project/badge/Grade/779a51f84bd34eb0afbc5de3ede77426)](https://app.codacy.com/gh/panoramicdata/serilog.sinks.logicmonitor/dashboard)

# Serilog.Sinks.LogicMonitor

> **Need help with APIs or .NET?** Panoramic Data are experts in APIs and .NET, and we can help with your development. [Contact us](https://www.panoramicdata.com/contact-us) or see our [software services](https://www.panoramicdata.com/services/software).

A [Serilog](https://github.com/serilog/serilog) sink that writes to LogicMonitor.

Supports .NET 11.0.

NOTE: **FieldWriters are not yet used and can be omitted.**

**Package** - [Serilog.Sinks.LogicMonitor](https://www.nuget.org/packages/Serilog.Sinks.LogicMonitor.PanoramicData/)
| **Platforms** - .NET 11.0

## Code

```csharp
var logicMonitorClientOptions = new LogicMonitorClientOptions
	{
		Account = "acme",
		AccessId = "The access token's id",
		AccessKey = "The access token's key",
	};

// Used fields (Key is a field name) 
// Field type is writer's constructor parameter
var fieldWriters = new Dictionary<string, FieldWriterBase>
	{
		 {"message", new RenderedMessageFieldWriter() },
		 {"message_template", new MessageTemplateFieldWriter() },
		 {"level", new LevelFieldWriter(true) },
		 {"raise_date", new TimestampFieldWriter() },
		 {"exception", new ExceptionFieldWriter() },
		 {"properties", new LogEventSerializedFieldWriter() },
		 {"props_test", new PropertiesFieldWriter() },
		 {"machine_name", new SinglePropertyFieldWriter("MachineName", PropertyWriteMethod.ToString, "l") }
	};

// This is the LogicMonitor device id.
// You can find this value in the device's "Info" tab.
var deviceId=1234;

var logger = new LoggerConfiguration()
	.WriteTo.LogicMonitor(
		logicMonitorClientOptions,
		deviceId,
		fieldWriters
	)
	.CreateLogger();
```


## Breaking changes

- The `WriteTo.LogicMonitor(...)` overloads no longer take the separate `restrictedToMinimumLevel`, `period`, `formatProvider`, `batchSizeLimit`, `queueLimit` and `levelSwitch` parameters. Pass a `LogicMonitorSinkSettings` instance (with `RestrictedToMinimumLevel`, `Period`, `FormatProvider`, `BatchSizeLimit`, `QueueLimit` and `LevelSwitch` properties) as the final `settings` parameter instead. Calls that only pass the client options, the device identifier and the field writers are unaffected.
