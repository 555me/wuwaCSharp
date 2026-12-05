using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.CSharp.RuntimeBinder;

[Serializable]
public class RuntimeBinderException : Exception
{
	public RuntimeBinderException()
	{
	}

	public RuntimeBinderException(string? message)
		: base(message)
	{
	}

	public RuntimeBinderException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	protected RuntimeBinderException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
