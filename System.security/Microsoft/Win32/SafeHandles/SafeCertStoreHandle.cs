namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeCertStoreHandle : SafeCrypt32Handle<SafeCertStoreHandle>
{
	protected sealed override bool ReleaseHandle()
	{
		return Interop.Crypt32.CertCloseStore(handle, 0u);
	}
}
