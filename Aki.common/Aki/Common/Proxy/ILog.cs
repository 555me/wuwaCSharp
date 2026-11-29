using System;

namespace Aki.Common.Proxy;

public interface ILog
{
	void Error(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs);

	void Error(ELogModule module, ELogAuthor author, string message, LogList<(string, object?)> pairs)
	{
		ErrorWithLogList(module, author, message, pairs);
	}

	void ErrorWithLogList(ELogModule module, ELogAuthor author, string message, LogList<(string, object?)> pairs);

	void ErrorWithStack(ELogModule module, ELogAuthor author, string message, Exception error, params ReadOnlySpan<(string, object?)> pairs);

	void Warn(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs);

	void Info(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs);
}
