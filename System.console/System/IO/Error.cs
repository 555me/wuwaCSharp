namespace System.IO;

internal static class Error
{
	internal static Exception GetReadNotSupported()
	{
		return new NotSupportedException(SR.NotSupported_UnreadableStream);
	}

	internal static Exception GetSeekNotSupported()
	{
		return new NotSupportedException(SR.NotSupported_UnseekableStream);
	}

	internal static Exception GetWriteNotSupported()
	{
		return new NotSupportedException(SR.NotSupported_UnwritableStream);
	}
}
