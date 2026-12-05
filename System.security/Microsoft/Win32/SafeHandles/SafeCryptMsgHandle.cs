namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeCryptMsgHandle : SafeCrypt32Handle<SafeCryptMsgHandle>
{
	protected sealed override bool ReleaseHandle()
	{
		return Interop.Crypt32.CryptMsgClose(handle);
	}
}
