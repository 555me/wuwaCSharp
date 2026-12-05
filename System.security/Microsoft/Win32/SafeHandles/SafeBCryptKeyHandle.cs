namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeBCryptKeyHandle : SafeBCryptHandle
{
	protected sealed override bool ReleaseHandle()
	{
		return Interop.BCrypt.BCryptDestroyKey(handle) == Interop.BCrypt.NTSTATUS.STATUS_SUCCESS;
	}
}
