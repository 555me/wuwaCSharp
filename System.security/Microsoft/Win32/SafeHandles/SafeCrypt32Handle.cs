using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

internal abstract class SafeCrypt32Handle<T> : SafeHandle where T : SafeHandle, new()
{
	public sealed override bool IsInvalid => handle == IntPtr.Zero;

	public static T InvalidHandle => SafeHandleCache<T>.GetInvalidHandle(() => new T());

	protected SafeCrypt32Handle()
		: base(IntPtr.Zero, ownsHandle: true)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (!SafeHandleCache<T>.IsCachedInvalidHandle(this))
		{
			base.Dispose(disposing);
		}
	}
}
