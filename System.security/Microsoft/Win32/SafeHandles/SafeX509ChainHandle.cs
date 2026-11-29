using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeX509ChainHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal static SafeX509ChainHandle InvalidHandle => SafeHandleCache<SafeX509ChainHandle>.GetInvalidHandle(() => new SafeX509ChainHandle());

	public SafeX509ChainHandle()
		: base(ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return ChainPal.ReleaseSafeX509ChainHandle(handle);
	}

	protected override void Dispose(bool disposing)
	{
		if (!SafeHandleCache<SafeX509ChainHandle>.IsCachedInvalidHandle(this))
		{
			base.Dispose(disposing);
		}
	}
}
