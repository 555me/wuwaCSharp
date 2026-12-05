using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeThreadPoolIOHandle : SafeHandle
{
	public override bool IsInvalid => handle == IntPtr.Zero;

	public SafeThreadPoolIOHandle()
		: base(IntPtr.Zero, ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		Interop.Kernel32.CloseThreadpoolIo(handle);
		return true;
	}
}
