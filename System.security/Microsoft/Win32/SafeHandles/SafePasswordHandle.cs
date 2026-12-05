using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafePasswordHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal int Length { get; private set; }

	internal bool PasswordProvided { get; }

	public static SafePasswordHandle InvalidHandle => SafeHandleCache<SafePasswordHandle>.GetInvalidHandle(() => new SafePasswordHandle((string)null, false)
	{
		handle = -1
	});

	public SafePasswordHandle(string password, bool passwordProvided)
		: base(ownsHandle: true)
	{
		if (password != null)
		{
			handle = Marshal.StringToHGlobalUni(password);
			Length = password.Length;
		}
		PasswordProvided = passwordProvided;
	}

	public unsafe SafePasswordHandle(ReadOnlySpan<char> password, bool passwordProvided)
		: base(ownsHandle: true)
	{
		if (!Unsafe.IsNullRef(in MemoryMarshal.GetReference(password)))
		{
			int num;
			checked
			{
				num = password.Length + 1;
				handle = Marshal.AllocHGlobal(num * 2);
			}
			Span<char> destination = new Span<char>((void*)handle, num);
			password.CopyTo(destination);
			destination[password.Length] = '\0';
			Length = password.Length;
		}
		PasswordProvided = passwordProvided;
	}

	public SafePasswordHandle(SecureString password, bool passwordProvided)
		: base(ownsHandle: true)
	{
		if (password != null)
		{
			handle = Marshal.SecureStringToGlobalAllocUnicode(password);
			Length = password.Length;
		}
		PasswordProvided = passwordProvided;
	}

	protected override bool ReleaseHandle()
	{
		Marshal.ZeroFreeGlobalAllocUnicode(handle);
		SetHandle(-1);
		Length = 0;
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing || !SafeHandleCache<SafePasswordHandle>.IsCachedInvalidHandle(this))
		{
			base.Dispose(disposing);
		}
	}

	internal unsafe ReadOnlySpan<char> DangerousGetSpan()
	{
		if (IsInvalid)
		{
			return default;
		}
		return new ReadOnlySpan<char>((void*)handle, Length);
	}
}
