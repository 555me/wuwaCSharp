namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeBCryptAlgorithmHandle : SafeBCryptHandle
{
	protected sealed override bool ReleaseHandle()
	{
		return Interop.BCrypt.BCryptCloseAlgorithmProvider(handle, 0) == Interop.BCrypt.NTSTATUS.STATUS_SUCCESS;
	}
}
