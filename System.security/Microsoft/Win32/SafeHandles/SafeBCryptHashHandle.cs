namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeBCryptHashHandle : SafeBCryptHandle
{
	protected sealed override bool ReleaseHandle()
	{
		return Interop.BCrypt.BCryptDestroyHash(handle) == Interop.BCrypt.NTSTATUS.STATUS_SUCCESS;
	}
}
