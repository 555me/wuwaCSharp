public interface ILogCaptureParam
{
	ELogLevel LogLevel { get; }

	TLogCaptureCallback Callback { get; }
}
