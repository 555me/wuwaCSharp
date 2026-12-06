using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using Microsoft.Win32.SafeHandles;

internal static class Interop
{
	internal static class Kernel32
	{
		internal struct SECURITY_ATTRIBUTES
		{
			internal uint nLength;

			internal unsafe void* lpSecurityDescriptor;

			internal BOOL bInheritHandle;
		}

		internal struct SYSTEM_INFO
		{
			internal ushort wProcessorArchitecture;

			internal ushort wReserved;

			internal int dwPageSize;

			internal nint lpMinimumApplicationAddress;

			internal nint lpMaximumApplicationAddress;

			internal nint dwActiveProcessorMask;

			internal int dwNumberOfProcessors;

			internal int dwProcessorType;

			internal int dwAllocationGranularity;

			internal short wProcessorLevel;

			internal short wProcessorRevision;
		}

		internal struct MEMORY_BASIC_INFORMATION
		{
			internal unsafe void* BaseAddress;

			internal unsafe void* AllocationBase;

			internal uint AllocationProtect;

			internal nuint RegionSize;

			internal uint State;

			internal uint Protect;

			internal uint Type;
		}

		internal struct MEMORYSTATUSEX
		{
			internal uint dwLength;

			internal uint dwMemoryLoad;

			internal ulong ullTotalPhys;

			internal ulong ullAvailPhys;

			internal ulong ullTotalPageFile;

			internal ulong ullAvailPageFile;

			internal ulong ullTotalVirtual;

			internal ulong ullAvailVirtual;

			internal ulong ullAvailExtendedVirtual;
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateFileMappingW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeMemoryMappedFileHandle CreateFileMapping(SafeFileHandle hFile, ref SECURITY_ATTRIBUTES lpFileMappingAttributes, int flProtect, int dwMaximumSizeHigh, int dwMaximumSizeLow, string lpName)
		{
			bool flag = false;
			SafeMemoryMappedFileHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpName))
				{
					void* _lpName_native = ptr;
					fixed (SECURITY_ATTRIBUTES* _lpFileMappingAttributes_native = &lpFileMappingAttributes)
					{
						nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						value = __PInvoke(_hFile_native, _lpFileMappingAttributes_native, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, (ushort*)_lpName_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateFileMappingW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __hFile_native, SECURITY_ATTRIBUTES* __lpFileMappingAttributes_native, int __flProtect_native, int __dwMaximumSizeHigh_native, int __dwMaximumSizeLow_native, ushort* __lpName_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateFileMappingW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeMemoryMappedFileHandle CreateFileMapping(nint hFile, ref SECURITY_ATTRIBUTES lpFileMappingAttributes, int flProtect, int dwMaximumSizeHigh, int dwMaximumSizeLow, string lpName)
		{
			bool flag = false;
			SafeMemoryMappedFileHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpName))
				{
					void* _lpName_native = ptr;
					fixed (SECURITY_ATTRIBUTES* _lpFileMappingAttributes_native = &lpFileMappingAttributes)
					{
						Marshal.SetLastSystemError(0);
						value = __PInvoke(hFile, _lpFileMappingAttributes_native, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, (ushort*)_lpName_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateFileMappingW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __hFile_native, SECURITY_ATTRIBUTES* __lpFileMappingAttributes_native, int __flProtect_native, int __dwMaximumSizeHigh_native, int __dwMaximumSizeLow_native, ushort* __lpName_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "MapViewOfFile", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeMemoryMappedViewHandle MapViewOfFile(SafeMemoryMappedFileHandle hFileMappingObject, int dwDesiredAccess, int dwFileOffsetHigh, int dwFileOffsetLow, nuint dwNumberOfBytesToMap)
		{
			bool flag = false;
			SafeMemoryMappedViewHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeMemoryMappedViewHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeMemoryMappedViewHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFileMappingObject);
				nint _hFileMappingObject_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				num = __PInvoke(_hFileMappingObject_native, dwDesiredAccess, dwFileOffsetHigh, dwFileOffsetLow, dwNumberOfBytesToMap);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(num);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "MapViewOfFile", ExactSpelling = true)]
			static extern nint __PInvoke(nint __hFileMappingObject_native, int __dwDesiredAccess_native, int __dwFileOffsetHigh_native, int __dwFileOffsetLow_native, nuint __dwNumberOfBytesToMap_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "OpenFileMappingW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeMemoryMappedFileHandle OpenFileMapping(int dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, string lpName)
		{
			bool flag = false;
			int num = 0;
			SafeMemoryMappedFileHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeMemoryMappedFileHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				num = (bInheritHandle ? 1 : 0);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpName))
				{
					void* _lpName_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(dwDesiredAccess, num, (ushort*)_lpName_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "OpenFileMappingW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(int __dwDesiredAccess_native, int __bInheritHandle_native, ushort* __lpName_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static nint VirtualAlloc(SafeHandle lpAddress, nuint dwSize, int flAllocationType, int flProtect)
		{
			nint result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(lpAddress);
				nint _lpAddress_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_lpAddress_native, dwSize, flAllocationType, flProtect);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "VirtualAlloc", ExactSpelling = true)]
			static extern nint __PInvoke(nint __lpAddress_native, nuint __dwSize_native, int __flAllocationType_native, int __flProtect_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL GlobalMemoryStatusEx(MEMORYSTATUSEX* lpBuffer);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CloseHandle(nint handle)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(handle);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool FlushViewOfFile(nint lpBaseAddress, nuint dwNumberOfBytesToFlush)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(lpBaseAddress, dwNumberOfBytesToFlush);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FlushViewOfFile", ExactSpelling = true)]
			static extern int __PInvoke(nint __lpBaseAddress_native, nuint __dwNumberOfBytesToFlush_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void GetSystemInfo(SYSTEM_INFO* lpSystemInfo);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool UnmapViewOfFile(nint lpBaseAddress)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(lpBaseAddress);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "UnmapViewOfFile", ExactSpelling = true)]
			static extern int __PInvoke(nint __lpBaseAddress_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static nuint VirtualQuery(SafeHandle lpAddress, ref MEMORY_BASIC_INFORMATION lpBuffer, nuint dwLength)
		{
			nuint result = 0u;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(lpAddress);
				fixed (MEMORY_BASIC_INFORMATION* _lpBuffer_native = &lpBuffer)
				{
					nint _lpAddress_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_lpAddress_native, _lpBuffer_native, dwLength);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "VirtualQuery", ExactSpelling = true)]
			unsafe static extern nuint __PInvoke(nint __lpAddress_native, MEMORY_BASIC_INFORMATION* __lpBuffer_native, nuint __dwLength_native);
		}
	}

	internal enum BOOL
	{
		FALSE,
		TRUE
	}

	public unsafe static void CheckForAvailableVirtualMemory(ulong nativeSize)
	{
		Kernel32.MEMORYSTATUSEX mEMORYSTATUSEX = new Kernel32.MEMORYSTATUSEX
		{
			dwLength = (uint)sizeof(Kernel32.MEMORYSTATUSEX)
		};
		if (Kernel32.GlobalMemoryStatusEx(&mEMORYSTATUSEX) != BOOL.FALSE)
		{
			ulong ullTotalVirtual = mEMORYSTATUSEX.ullTotalVirtual;
			if (nativeSize >= ullTotalVirtual)
			{
				throw new IOException(SR.IO_NotEnoughMemory);
			}
		}
	}

	public static SafeMemoryMappedFileHandle CreateFileMapping(SafeFileHandle hFile, ref Kernel32.SECURITY_ATTRIBUTES securityAttributes, int pageProtection, long maximumSize, string name)
	{
		SplitLong(maximumSize, out var high, out var low);
		return Kernel32.CreateFileMapping(hFile, ref securityAttributes, pageProtection, high, low, name);
	}

	public static SafeMemoryMappedFileHandle CreateFileMapping(nint hFile, ref Kernel32.SECURITY_ATTRIBUTES securityAttributes, int pageProtection, long maximumSize, string name)
	{
		SplitLong(maximumSize, out var high, out var low);
		return Kernel32.CreateFileMapping(hFile, ref securityAttributes, pageProtection, high, low, name);
	}

	public static SafeMemoryMappedViewHandle MapViewOfFile(SafeMemoryMappedFileHandle hFileMappingObject, int desiredAccess, long fileOffset, nuint numberOfBytesToMap)
	{
		SplitLong(fileOffset, out var high, out var low);
		return Kernel32.MapViewOfFile(hFileMappingObject, desiredAccess, high, low, numberOfBytesToMap);
	}

	public static SafeMemoryMappedFileHandle OpenFileMapping(int desiredAccess, bool inheritHandle, string name)
	{
		return Kernel32.OpenFileMapping(desiredAccess, inheritHandle, name);
	}

	public static nint VirtualAlloc(SafeHandle baseAddress, nuint size, int allocationType, int protection)
	{
		return Kernel32.VirtualAlloc(baseAddress, size, allocationType, protection);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void SplitLong(long number, out int high, out int low)
	{
		high = (int)(number >> 32);
		low = (int)(number & 0xFFFFFFFFu);
	}
}
