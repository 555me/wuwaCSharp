using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices;

[Serializable]
[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class ExternalException : SystemException
{
	public virtual int ErrorCode => HResult;

	public ExternalException()
		: base(SR.Arg_ExternalException)
	{
		HResult = -2147467259;
	}

	public ExternalException(string? message)
		: base(message ?? SR.Arg_ExternalException)
	{
		HResult = -2147467259;
	}

	public ExternalException(string? message, Exception? inner)
		: base(message ?? SR.Arg_ExternalException, inner)
	{
		HResult = -2147467259;
	}

	public ExternalException(string? message, int errorCode)
		: base(message ?? SR.Arg_ExternalException)
	{
		HResult = errorCode;
	}

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	protected ExternalException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override string ToString()
	{
		string message = Message;
		string text = $"{GetType()} (0x{HResult:X8})";
		if (!string.IsNullOrEmpty(message))
		{
			text = text + ": " + message;
		}
		Exception innerException = InnerException;
		if (innerException != null)
		{
			text = text + "\r\n ---> " + innerException.ToString();
		}
		if (StackTrace != null)
		{
			text = text + "\r\n" + StackTrace;
		}
		return text;
	}
}
