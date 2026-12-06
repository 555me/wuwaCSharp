using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using Internal.Win32.SafeHandles;

namespace Internal.Win32;

internal sealed class RegistryKey : IDisposable
{
	private readonly SafeRegistryHandle _hkey;

	private RegistryKey(SafeRegistryHandle hkey)
	{
		_hkey = hkey;
	}

	void IDisposable.Dispose()
	{
		_hkey?.Dispose();
	}

	public void DeleteValue(string name, bool throwOnMissingValue)
	{
		int num = Interop.Advapi32.RegDeleteValue(_hkey, name);
		if (num == 2 || num == 206)
		{
			if (throwOnMissingValue)
			{
				throw new ArgumentException(SR.Arg_RegSubKeyValueAbsent);
			}
			num = 0;
		}
	}

	internal static RegistryKey OpenBaseKey(nint hKey)
	{
		return new RegistryKey(new SafeRegistryHandle(hKey, ownsHandle: false));
	}

	public RegistryKey OpenSubKey(string name)
	{
		return OpenSubKey(name, writable: false);
	}

	public RegistryKey OpenSubKey(string name, bool writable)
	{
		int num = Interop.Advapi32.RegOpenKeyEx(_hkey, name, 0, writable ? 131103 : 131097, out var hkResult);
		if (num == 0 && !hkResult.IsInvalid)
		{
			return new RegistryKey(hkResult);
		}
		hkResult.Dispose();
		if (num == 5 || num == 1346)
		{
			throw new SecurityException(SR.Security_RegistryPermission);
		}
		return null;
	}

	public string[] GetSubKeyNames()
	{
		List<string> list = new List<string>();
		Span<char> span = stackalloc char[256];
		int lpcbName = span.Length;
		int num;
		while ((num = Interop.Advapi32.RegEnumKeyEx(_hkey, list.Count, ref MemoryMarshal.GetReference(span), ref lpcbName, null, null, null, null)) != 259)
		{
			if (num == 0)
			{
				list.Add(new string(span.Slice(0, lpcbName)));
				lpcbName = span.Length;
			}
			else
			{
				Win32Error(num, null);
			}
		}
		return list.ToArray();
	}

	public string[] GetValueNames()
	{
		List<string> list = new List<string>();
		char[] array = ArrayPool<char>.Shared.Rent(100);
		try
		{
			int lpcbValueName = array.Length;
			int num;
			while ((num = Interop.Advapi32.RegEnumValue(_hkey, list.Count, array, ref lpcbValueName, IntPtr.Zero, null, null, null)) != 259)
			{
				switch (num)
				{
				case 0:
					list.Add(new string(array, 0, lpcbValueName));
					break;
				case 234:
				{
					char[] array2 = array;
					int num2 = array2.Length;
					array = null;
					ArrayPool<char>.Shared.Return(array2);
					array = ArrayPool<char>.Shared.Rent(checked(num2 * 2));
					break;
				}
				default:
					Win32Error(num, null);
					break;
				}
				lpcbValueName = array.Length;
			}
		}
		finally
		{
			if (array != null)
			{
				ArrayPool<char>.Shared.Return(array);
			}
		}
		return list.ToArray();
	}

	public object GetValue(string name)
	{
		return GetValue(name, null);
	}

	[return: NotNullIfNotNull("defaultValue")]
	public unsafe object GetValue(string name, object defaultValue)
	{
		Span<byte> span = stackalloc byte[512];
		byte[] array = null;
		try
		{
			while (true)
			{
				int num = 0;
				int length = span.Length;
				int num2;
				fixed (byte* reference = &MemoryMarshal.GetReference(span))
				{
					num2 = Interop.Advapi32.RegQueryValueEx(_hkey, name, null, &num, reference, (uint*)(&length));
					if (length < 0)
					{
						throw new IOException(SR.Arg_RegValueTooLarge);
					}
				}
				switch (num2)
				{
				case 234:
					if (array != null)
					{
						byte[] array5 = array;
						array = null;
						ArrayPool<byte>.Shared.Return(array5);
					}
					if (length < 0)
					{
						throw new IOException(SR.Arg_RegValueTooLarge);
					}
					break;
				default:
					return defaultValue;
				case 0:
					switch (num)
					{
					case 0:
					case 3:
					case 5:
						return span.Slice(0, length).ToArray();
					case 4:
					case 11:
						return length switch
						{
							4 => (object)MemoryMarshal.Read<int>(span), 
							8 => MemoryMarshal.Read<long>(span), 
							_ => span.Slice(0, length).ToArray(), 
						};
					case 1:
					case 2:
					case 7:
					{
						if (length % 2 == 1)
						{
							if (length == int.MaxValue)
							{
								throw new IOException(SR.Arg_RegValueTooLarge);
							}
							if (length >= span.Length)
							{
								byte[] array2 = ArrayPool<byte>.Shared.Rent(length + 1);
								span.CopyTo(array2);
								if (array != null)
								{
									byte[] array3 = array;
									array = null;
									ArrayPool<byte>.Shared.Return(array3);
								}
								span = (array = array2);
							}
							span[length++] = 0;
						}
						ReadOnlySpan<char> span2 = MemoryMarshal.Cast<byte, char>(span.Slice(0, length));
						if (num == 7)
						{
							string[] array4 = Array.Empty<string>();
							int num3 = 0;
							while (span2.Length > 1 || (span2.Length == 1 && span2[0] != '\0'))
							{
								int num4 = span2.IndexOf('\0');
								string text;
								if (num4 < 0)
								{
									text = span2.ToString();
									span2 = default;
								}
								else
								{
									text = span2.Slice(0, num4).ToString();
									span2 = span2.Slice(num4 + 1);
								}
								if (num3 == array4.Length)
								{
									Array.Resize(ref array4, (num3 == 0) ? 4 : (num3 * 2));
								}
								array4[num3++] = text;
							}
							if (num3 != 0)
							{
								Array.Resize(ref array4, num3);
							}
							return array4;
						}
						if (span2.Length == 0)
						{
							return string.Empty;
						}
						if (span2[span2.Length - 1] == '\0')
						{
							span2 = span2.Slice(0, span2.Length - 1);
						}
						string text2 = span2.ToString();
						if (num == 2)
						{
							text2 = Environment.ExpandEnvironmentVariables(text2);
						}
						return text2;
					}
					default:
						return defaultValue;
					}
				}
				span = (array = ArrayPool<byte>.Shared.Rent(length));
			}
		}
		finally
		{
			if (array != null)
			{
				ArrayPool<byte>.Shared.Return(array);
			}
		}
	}

	internal void SetValue(string name, string value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		if (name != null && name.Length > 16383)
		{
			throw new ArgumentException(SR.Arg_RegValStrLenBug, "name");
		}
		int num = Interop.Advapi32.RegSetValueEx(_hkey, name, 0, 1, value, checked(value.Length * 2 + 2));
		if (num != 0)
		{
			Win32Error(num, null);
		}
	}

	internal static void Win32Error(int errorCode, string str)
	{
		switch (errorCode)
		{
		case 5:
			if (str != null)
			{
				throw new UnauthorizedAccessException(SR.Format(SR.UnauthorizedAccess_RegistryKeyGeneric_Key, str));
			}
			throw new UnauthorizedAccessException();
		case 2:
			throw new IOException(SR.Arg_RegKeyNotFound, errorCode);
		default:
			throw new IOException(Interop.Kernel32.GetMessage(errorCode), errorCode);
		}
	}
}
