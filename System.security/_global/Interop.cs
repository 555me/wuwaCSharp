using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Internal.Cryptography;
using Internal.NativeCrypto;
using Microsoft.Win32.SafeHandles;

internal static class Interop
{
	internal static class Advapi32
	{
		[Flags]
		internal enum CryptCreateHashFlags
		{
			None = 0
		}

		internal enum GetDefaultProviderFlags
		{
			CRYPT_MACHINE_DEFAULT = 1,
			CRYPT_USER_DEFAULT
		}

		internal enum CryptHashProperty
		{
			HP_ALGID = 1,
			HP_HASHVAL = 2,
			HP_HASHSIZE = 4,
			HP_HMAC_INFO = 5,
			HP_TLS1PRF_LABEL = 6,
			HP_TLS1PRF_SEED = 7
		}

		internal enum CryptGetKeyParamFlags
		{
			CRYPT_EXPORT = 4,
			KP_IV = 1,
			KP_PERMISSIONS = 6,
			KP_ALGID = 7,
			KP_KEYLEN = 9
		}

		internal enum CryptProvParam
		{
			PP_CLIENT_HWND = 1,
			PP_IMPTYPE = 3,
			PP_NAME = 4,
			PP_CONTAINER = 6,
			PP_PROVTYPE = 16,
			PP_KEYSET_TYPE = 27,
			PP_KEYEXCHANGE_PIN = 32,
			PP_SIGNATURE_PIN = 33,
			PP_UNIQUE_CONTAINER = 36
		}

		internal enum KeySpec
		{
			AT_KEYEXCHANGE = 1,
			AT_SIGNATURE
		}

		[Flags]
		internal enum CryptSignAndVerifyHashFlags
		{
			None = 0,
			CRYPT_NOHASHOID = 1,
			CRYPT_TYPE2_FORMAT = 2,
			CRYPT_X931_FORMAT = 4
		}

		[LibraryImport("advapi32.dll", EntryPoint = "CryptAcquireContextW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptAcquireContext(out SafeProvHandle phProv, string szContainer, string szProvider, int dwProvType, uint dwFlags)
		{
			bool flag = false;
			phProv = null;
			nint value = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(szProvider))
				{
					void* _szProvider_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(szContainer))
					{
						void* _szContainer_native = ptr2;
						Marshal.SetLastSystemError(0);
						num = __PInvoke(&value, (ushort*)_szContainer_native, (ushort*)_szProvider_native, dwProvType, dwFlags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				phProv = managedToUnmanagedOut.ToManaged();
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
			[DllImport("advapi32.dll", EntryPoint = "CryptAcquireContextW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint* __phProv_native, ushort* __szContainer_native, ushort* __szProvider_native, int __dwProvType_native, uint __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "CryptAcquireContextW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptAcquireContext(out nint psafeProvHandle, char* pszContainer, char* pszProvider, int dwProvType, Crypt32.CryptAcquireContextFlags dwFlags)
		{
			psafeProvHandle = 0;
			int num;
			int lastSystemError;
			fixed (nint* _psafeProvHandle_native = &psafeProvHandle)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(_psafeProvHandle_native, pszContainer, pszProvider, dwProvType, dwFlags);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptAcquireContextW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint* __psafeProvHandle_native, char* __pszContainer_native, char* __pszProvider_native, int __dwProvType_native, Crypt32.CryptAcquireContextFlags __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptCreateHash(SafeProvHandle hProv, int Algid, SafeCapiKeyHandle hKey, CryptCreateHashFlags dwFlags, out SafeHashHandle phHash)
		{
			bool flag = false;
			phHash = null;
			nint num = 0;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				managedToUnmanagedIn2.FromManaged(hProv);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _hProv_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_hProv_native, Algid, num, dwFlags, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num2 != 0;
				phHash = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptCreateHash", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, int __Algid_native, nint __hKey_native, CryptCreateHashFlags __dwFlags_native, nint* __phHash_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptDecrypt(SafeCapiKeyHandle hKey, SafeHashHandle hHash, [MarshalAs(UnmanagedType.Bool)] bool Final, int dwFlags, byte[] pbData, ref int pdwDataLen)
		{
			nint num = 0;
			int num2 = 0;
			bool result = false;
			int num3 = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				num2 = (Final ? 1 : 0);
				managedToUnmanagedIn.FromManaged(hHash);
				managedToUnmanagedIn2.FromManaged(hKey);
				fixed (int* _pdwDataLen_native = &pdwDataLen)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
					{
						void* _pbData_native = ptr;
						num = managedToUnmanagedIn.ToUnmanaged();
						nint _hKey_native = managedToUnmanagedIn2.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num3 = __PInvoke(_hKey_native, num, num2, dwFlags, (byte*)_pbData_native, _pdwDataLen_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num3 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptDecrypt", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, nint __hHash_native, int __Final_native, int __dwFlags_native, byte* __pbData_native, int* __pdwDataLen_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptDeriveKey(SafeProvHandle hProv, int Algid, SafeHashHandle hBaseData, int dwFlags, out SafeCapiKeyHandle phKey)
		{
			bool flag = false;
			phKey = null;
			nint num = 0;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hBaseData);
				managedToUnmanagedIn2.FromManaged(hProv);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _hProv_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_hProv_native, Algid, num, dwFlags, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num2 != 0;
				phKey = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptDeriveKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, int __Algid_native, nint __hBaseData_native, int __dwFlags_native, nint* __phKey_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static bool CryptDestroyHash(nint hHash)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hHash);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptDestroyHash", ExactSpelling = true)]
			static extern int __PInvoke(nint __hHash_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static bool CryptDestroyKey(nint hKey)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hKey);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptDestroyKey", ExactSpelling = true)]
			static extern int __PInvoke(nint __hKey_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptEncrypt(SafeCapiKeyHandle hKey, SafeHashHandle hHash, [MarshalAs(UnmanagedType.Bool)] bool Final, int dwFlags, byte[] pbData, ref int pdwDataLen, int dwBufLen)
		{
			nint num = 0;
			int num2 = 0;
			bool result = false;
			int num3 = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				num2 = (Final ? 1 : 0);
				managedToUnmanagedIn.FromManaged(hHash);
				managedToUnmanagedIn2.FromManaged(hKey);
				fixed (int* _pdwDataLen_native = &pdwDataLen)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
					{
						void* _pbData_native = ptr;
						num = managedToUnmanagedIn.ToUnmanaged();
						nint _hKey_native = managedToUnmanagedIn2.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num3 = __PInvoke(_hKey_native, num, num2, dwFlags, (byte*)_pbData_native, _pdwDataLen_native, dwBufLen);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num3 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptEncrypt", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, nint __hHash_native, int __Final_native, int __dwFlags_native, byte* __pbData_native, int* __pdwDataLen_native, int __dwBufLen_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptExportKey(SafeCapiKeyHandle hKey, SafeCapiKeyHandle hExpKey, int dwBlobType, int dwFlags, byte[] pbData, ref int dwDataLen)
		{
			nint num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hExpKey);
				managedToUnmanagedIn2.FromManaged(hKey);
				fixed (int* _dwDataLen_native = &dwDataLen)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
					{
						void* _pbData_native = ptr;
						num = managedToUnmanagedIn.ToUnmanaged();
						nint _hKey_native = managedToUnmanagedIn2.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num2 = __PInvoke(_hKey_native, num, dwBlobType, dwFlags, (byte*)_pbData_native, _dwDataLen_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptExportKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, nint __hExpKey_native, int __dwBlobType_native, int __dwFlags_native, byte* __pbData_native, int* __dwDataLen_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptGenKey(SafeProvHandle hProv, int Algid, int dwFlags, out SafeCapiKeyHandle phKey)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hProv);
				nint _hProv_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hProv_native, Algid, dwFlags, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				phKey = managedToUnmanagedOut.ToManaged();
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
			[DllImport("advapi32.dll", EntryPoint = "CryptGenKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, int __Algid_native, int __dwFlags_native, nint* __phKey_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "CryptGetDefaultProviderW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptGetDefaultProvider(int dwProvType, nint pdwReserved, GetDefaultProviderFlags dwFlags, [Out] char[] pszProvName, ref int pcbProvName)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbProvName_native = &pcbProvName)
			{
				fixed (char* ptr = &ArrayMarshaller<char, char>.ManagedToUnmanagedIn.GetPinnableReference(pszProvName))
				{
					void* _pszProvName_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwProvType, pdwReserved, dwFlags, (char*)_pszProvName_native, _pcbProvName_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptGetDefaultProviderW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __dwProvType_native, nint __pdwReserved_native, GetDefaultProviderFlags __dwFlags_native, char* __pszProvName_native, int* __pcbProvName_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptGetHashParam(SafeHashHandle hHash, CryptHashProperty dwParam, out int pbData, ref int pdwDataLen, int dwFlags)
		{
			pbData = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (int* _pdwDataLen_native = &pdwDataLen)
				{
					fixed (int* _pbData_native = &pbData)
					{
						nint _hHash_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_hHash_native, dwParam, _pbData_native, _pdwDataLen_native, dwFlags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptGetHashParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hHash_native, CryptHashProperty __dwParam_native, int* __pbData_native, int* __pdwDataLen_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptSetHashParam(SafeHashHandle hHash, CryptHashProperty dwParam, byte[] buffer, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(buffer))
				{
					void* _buffer_native = ptr;
					nint _hHash_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hHash_native, dwParam, (byte*)_buffer_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSetHashParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hHash_native, CryptHashProperty __dwParam_native, byte* __buffer_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptGetKeyParam(SafeCapiKeyHandle hKey, CryptGetKeyParamFlags dwParam, byte[] pbData, ref int pdwDataLen, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pdwDataLen_native = &pdwDataLen)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
					{
						void* _pbData_native = ptr;
						nint _hKey_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_hKey_native, dwParam, (byte*)_pbData_native, _pdwDataLen_native, dwFlags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptGetKeyParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, CryptGetKeyParamFlags __dwParam_native, byte* __pbData_native, int* __pdwDataLen_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static bool CryptSetProvParam(SafeHandle safeProvHandle, CryptProvParam dwParam, nint pbData, int dwFlags)
		{
			bool result = false;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(safeProvHandle);
				nint _safeProvHandle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_safeProvHandle_native, dwParam, pbData, dwFlags);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSetProvParam", ExactSpelling = true)]
			static extern int __PInvoke(nint __safeProvHandle_native, CryptProvParam __dwParam_native, nint __pbData_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptSetProvParam(SafeProvHandle hProv, CryptProvParam dwParam, ref nint pbData, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hProv);
				fixed (nint* _pbData_native = &pbData)
				{
					nint _hProv_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hProv_native, dwParam, _pbData_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSetProvParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, CryptProvParam __dwParam_native, nint* __pbData_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptGetProvParam(SafeHandle safeProvHandle, CryptProvParam dwParam, nint pbData, ref int dwDataLen, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(safeProvHandle);
				fixed (int* _dwDataLen_native = &dwDataLen)
				{
					nint _safeProvHandle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_safeProvHandle_native, dwParam, pbData, _dwDataLen_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptGetProvParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __safeProvHandle_native, CryptProvParam __dwParam_native, nint __pbData_native, int* __dwDataLen_native, int __dwFlags_native);
		}

		public unsafe static bool CryptGetProvParam(SafeHandle safeProvHandle, CryptProvParam dwParam, Span<byte> pbData, ref int dwDataLen)
		{
			if (pbData.IsEmpty)
			{
				return CryptGetProvParam(safeProvHandle, dwParam, IntPtr.Zero, ref dwDataLen, 0);
			}
			if (dwDataLen > pbData.Length)
			{
				throw new IndexOutOfRangeException();
			}
			fixed (byte* reference = &MemoryMarshal.GetReference(pbData))
			{
				return CryptGetProvParam(safeProvHandle, dwParam, (nint)reference, ref dwDataLen, 0);
			}
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptGetUserKey(SafeProvHandle hProv, int dwKeySpec, out SafeCapiKeyHandle phUserKey)
		{
			bool flag = false;
			phUserKey = null;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hProv);
				nint _hProv_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hProv_native, dwKeySpec, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				phUserKey = managedToUnmanagedOut.ToManaged();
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
			[DllImport("advapi32.dll", EntryPoint = "CryptGetUserKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, int __dwKeySpec_native, nint* __phUserKey_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptHashData(SafeHashHandle hHash, byte[] pbData, int dwDataLen, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
				{
					void* _pbData_native = ptr;
					nint _hHash_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hHash_native, (byte*)_pbData_native, dwDataLen, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptHashData", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hHash_native, byte* __pbData_native, int __dwDataLen_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptImportKey(SafeProvHandle hProv, byte* pbData, int dwDataLen, SafeCapiKeyHandle hPubKey, int dwFlags, out SafeCapiKeyHandle phKey)
		{
			bool flag = false;
			phKey = null;
			nint num = 0;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeProvHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hPubKey);
				managedToUnmanagedIn2.FromManaged(hProv);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _hProv_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_hProv_native, pbData, dwDataLen, num, dwFlags, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num2 != 0;
				phKey = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptImportKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hProv_native, byte* __pbData_native, int __dwDataLen_native, nint __hPubKey_native, int __dwFlags_native, nint* __phKey_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static bool CryptReleaseContext(nint hProv, int dwFlags)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hProv, dwFlags);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptReleaseContext", ExactSpelling = true)]
			static extern int __PInvoke(nint __hProv_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptSetKeyParam(SafeCapiKeyHandle hKey, int dwParam, byte[] pbData, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbData))
				{
					void* _pbData_native = ptr;
					nint _hKey_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hKey_native, dwParam, (byte*)_pbData_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSetKeyParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, int __dwParam_native, byte* __pbData_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptSetKeyParam(SafeCapiKeyHandle safeKeyHandle, int dwParam, ref int pdw, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(safeKeyHandle);
				fixed (int* _pdw_native = &pdw)
				{
					nint _safeKeyHandle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_safeKeyHandle_native, dwParam, _pdw_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSetKeyParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __safeKeyHandle_native, int __dwParam_native, int* __pdw_native, int __dwFlags_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "CryptSignHashW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptSignHash(SafeHashHandle hHash, KeySpec dwKeySpec, string szDescription, CryptSignAndVerifyHashFlags dwFlags, byte[] pbSignature, ref int pdwSigLen)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (int* _pdwSigLen_native = &pdwSigLen)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbSignature))
					{
						void* _pbSignature_native = ptr;
						fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(szDescription))
						{
							void* _szDescription_native = ptr2;
							nint _hHash_native = managedToUnmanagedIn.ToUnmanaged();
							Marshal.SetLastSystemError(0);
							num = __PInvoke(_hHash_native, dwKeySpec, (ushort*)_szDescription_native, dwFlags, (byte*)_pbSignature_native, _pdwSigLen_native);
							lastSystemError = Marshal.GetLastSystemError();
						}
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptSignHashW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hHash_native, KeySpec __dwKeySpec_native, ushort* __szDescription_native, CryptSignAndVerifyHashFlags __dwFlags_native, byte* __pbSignature_native, int* __pdwSigLen_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "CryptVerifySignatureW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptVerifySignature(SafeHashHandle hHash, byte[] pbSignature, int dwSigLen, SafeCapiKeyHandle hPubKey, string szDescription, CryptSignAndVerifyHashFlags dwFlags)
		{
			nint num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafeCapiKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hPubKey);
				managedToUnmanagedIn2.FromManaged(hHash);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(szDescription))
				{
					void* _szDescription_native = ptr;
					fixed (byte* ptr2 = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbSignature))
					{
						void* _pbSignature_native = ptr2;
						num = managedToUnmanagedIn.ToUnmanaged();
						nint _hHash_native = managedToUnmanagedIn2.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num2 = __PInvoke(_hHash_native, (byte*)_pbSignature_native, dwSigLen, num, (ushort*)_szDescription_native, dwFlags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "CryptVerifySignatureW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hHash_native, byte* __pbSignature_native, int __dwSigLen_native, nint __hPubKey_native, ushort* __szDescription_native, CryptSignAndVerifyHashFlags __dwFlags_native);
		}
	}

	internal static class BCrypt
	{
		internal static class BCryptAlgorithmCache
		{
			private static readonly ConcurrentDictionary<(string HashAlgorithmId, BCryptOpenAlgorithmProviderFlags Flags), (SafeBCryptAlgorithmHandle Handle, int HashSizeInBytes)> s_handles = new ConcurrentDictionary<(string, BCryptOpenAlgorithmProviderFlags), (SafeBCryptAlgorithmHandle, int)>();

			private static readonly ConcurrentDictionary<(string HashAlgorithmId, BCryptOpenAlgorithmProviderFlags Flags), bool> s_supported = new ConcurrentDictionary<(string, BCryptOpenAlgorithmProviderFlags), bool>();

			public static SafeBCryptAlgorithmHandle GetCachedBCryptAlgorithmHandle(string hashAlgorithmId, BCryptOpenAlgorithmProviderFlags flags, out int hashSizeInBytes)
			{
				(string, BCryptOpenAlgorithmProviderFlags) key = (hashAlgorithmId, flags);
				(SafeBCryptAlgorithmHandle, int) value;
				while (!s_handles.TryGetValue(key, out value))
				{
					SafeBCryptAlgorithmHandle safeBCryptAlgorithmHandle = BCryptOpenAlgorithmProvider(key.Item1, null, key.Item2);
					int item = BCryptGetDWordProperty(safeBCryptAlgorithmHandle, "HashDigestLength");
					if (!s_handles.TryAdd(key, (safeBCryptAlgorithmHandle, item)))
					{
						safeBCryptAlgorithmHandle.Dispose();
					}
				}
				hashSizeInBytes = value.Item2;
				return value.Item1;
			}

			public static bool IsBCryptAlgorithmSupported(string hashAlgorithmId, BCryptOpenAlgorithmProviderFlags flags)
			{
				(string, BCryptOpenAlgorithmProviderFlags) key = (hashAlgorithmId, flags);
				if (s_supported.TryGetValue(key, out var value))
				{
					return value;
				}
				bool flag = BCryptOpenAlgorithmProvider(out var phAlgorithm, key.Item1, null, key.Item2) == NTSTATUS.STATUS_SUCCESS;
				if (s_supported.TryAdd(key, flag) & flag)
				{
					int item = BCryptGetDWordProperty(phAlgorithm, "HashDigestLength");
					if (s_handles.TryAdd(key, (phAlgorithm, item)))
					{
						return flag;
					}
				}
				phAlgorithm.Dispose();
				return flag;
			}
		}

		internal struct BCRYPT_OAEP_PADDING_INFO
		{
			internal nint pszAlgId;

			internal nint pbLabel;

			internal int cbLabel;
		}

		internal struct BCRYPT_PKCS1_PADDING_INFO
		{
			internal nint pszAlgId;
		}

		internal struct BCRYPT_PSS_PADDING_INFO
		{
			internal nint pszAlgId;

			internal int cbSalt;
		}

		public enum BCryptAlgPseudoHandle : uint
		{
			BCRYPT_MD5_ALG_HANDLE = 33u,
			BCRYPT_SHA1_ALG_HANDLE = 49u,
			BCRYPT_SHA256_ALG_HANDLE = 65u,
			BCRYPT_SHA384_ALG_HANDLE = 81u,
			BCRYPT_SHA512_ALG_HANDLE = 97u,
			BCRYPT_HMAC_MD5_ALG_HANDLE = 145u,
			BCRYPT_HMAC_SHA1_ALG_HANDLE = 161u,
			BCRYPT_HMAC_SHA256_ALG_HANDLE = 177u,
			BCRYPT_HMAC_SHA384_ALG_HANDLE = 193u,
			BCRYPT_HMAC_SHA512_ALG_HANDLE = 209u,
			BCRYPT_PBKDF2_ALG_HANDLE = 817u,
			BCRYPT_SHA3_256_ALG_HANDLE = 945u,
			BCRYPT_SHA3_384_ALG_HANDLE = 961u,
			BCRYPT_SHA3_512_ALG_HANDLE = 977u,
			BCRYPT_HMAC_SHA3_256_ALG_HANDLE = 993u,
			BCRYPT_HMAC_SHA3_384_ALG_HANDLE = 1009u,
			BCRYPT_HMAC_SHA3_512_ALG_HANDLE = 1025u,
			BCRYPT_CSHAKE128_ALG_HANDLE = 1041u,
			BCRYPT_CSHAKE256_ALG_HANDLE = 1057u,
			BCRYPT_KMAC128_ALG_HANDLE = 1073u,
			BCRYPT_KMAC256_ALG_HANDLE = 1089u
		}

		[Flags]
		internal enum BCryptCreateHashFlags
		{
			None = 0,
			BCRYPT_HASH_REUSABLE_FLAG = 0x20
		}

		[Flags]
		private enum BCryptEncryptFlags : uint
		{
			BCRYPT_PAD_PKCS1 = 2u,
			BCRYPT_PAD_OAEP = 4u
		}

		internal struct BCRYPT_KEY_DATA_BLOB_HEADER
		{
			public uint dwMagic;

			public uint dwVersion;

			public uint cbKeyData;
		}

		[Flags]
		internal enum BCryptOpenAlgorithmProviderFlags
		{
			None = 0,
			BCRYPT_ALG_HANDLE_HMAC_FLAG = 8
		}

		[Flags]
		private enum BCryptSignVerifyFlags : uint
		{
			BCRYPT_PAD_PKCS1 = 2u,
			BCRYPT_PAD_PSS = 8u
		}

		internal enum KeyBlobMagicNumber
		{
			BCRYPT_DSA_PUBLIC_MAGIC = 1112560452,
			BCRYPT_DSA_PRIVATE_MAGIC = 1448104772,
			BCRYPT_DSA_PUBLIC_MAGIC_V2 = 843206724,
			BCRYPT_DSA_PRIVATE_MAGIC_V2 = 844517444,
			BCRYPT_ECDH_PUBLIC_P256_MAGIC = 827016005,
			BCRYPT_ECDH_PRIVATE_P256_MAGIC = 843793221,
			BCRYPT_ECDH_PUBLIC_P384_MAGIC = 860570437,
			BCRYPT_ECDH_PRIVATE_P384_MAGIC = 877347653,
			BCRYPT_ECDH_PUBLIC_P521_MAGIC = 894124869,
			BCRYPT_ECDH_PRIVATE_P521_MAGIC = 910902085,
			BCRYPT_ECDH_PUBLIC_GENERIC_MAGIC = 1347109701,
			BCRYPT_ECDH_PRIVATE_GENERIC_MAGIC = 1447772997,
			BCRYPT_ECDSA_PUBLIC_P256_MAGIC = 827540293,
			BCRYPT_ECDSA_PRIVATE_P256_MAGIC = 844317509,
			BCRYPT_ECDSA_PUBLIC_P384_MAGIC = 861094725,
			BCRYPT_ECDSA_PRIVATE_P384_MAGIC = 877871941,
			BCRYPT_ECDSA_PUBLIC_P521_MAGIC = 894649157,
			BCRYPT_ECDSA_PRIVATE_P521_MAGIC = 911426373,
			BCRYPT_ECDSA_PUBLIC_GENERIC_MAGIC = 1346650949,
			BCRYPT_ECDSA_PRIVATE_GENERIC_MAGIC = 1447314245,
			BCRYPT_RSAPUBLIC_MAGIC = 826364754,
			BCRYPT_RSAPRIVATE_MAGIC = 843141970,
			BCRYPT_RSAFULLPRIVATE_MAGIC = 859919186,
			BCRYPT_KEY_DATA_BLOB_MAGIC = 1296188491
		}

		internal struct BCRYPT_RSAKEY_BLOB
		{
			internal KeyBlobMagicNumber Magic;

			internal int BitLength;

			internal int cbPublicExp;

			internal int cbModulus;

			internal int cbPrime1;

			internal int cbPrime2;
		}

		internal struct BCRYPT_DSA_KEY_BLOB
		{
			internal KeyBlobMagicNumber Magic;

			internal int cbKey;

			internal unsafe fixed byte Count[4];

			internal unsafe fixed byte Seed[20];

			internal unsafe fixed byte q[20];
		}

		internal struct BCRYPT_DSA_KEY_BLOB_V2
		{
			internal KeyBlobMagicNumber Magic;

			internal int cbKey;

			internal HASHALGORITHM_ENUM hashAlgorithm;

			internal DSAFIPSVERSION_ENUM standardVersion;

			internal int cbSeedLength;

			internal int cbGroupSize;

			internal unsafe fixed byte Count[4];
		}

		public enum HASHALGORITHM_ENUM
		{
			DSA_HASH_ALGORITHM_SHA1,
			DSA_HASH_ALGORITHM_SHA256,
			DSA_HASH_ALGORITHM_SHA512
		}

		public enum DSAFIPSVERSION_ENUM
		{
			DSA_FIPS186_2,
			DSA_FIPS186_3
		}

		internal struct BCRYPT_ECCKEY_BLOB
		{
			internal KeyBlobMagicNumber Magic;

			internal int cbKey;
		}

		internal enum ECC_CURVE_TYPE_ENUM
		{
			BCRYPT_ECC_PRIME_SHORT_WEIERSTRASS_CURVE = 1,
			BCRYPT_ECC_PRIME_TWISTED_EDWARDS_CURVE,
			BCRYPT_ECC_PRIME_MONTGOMERY_CURVE
		}

		internal enum ECC_CURVE_ALG_ID_ENUM
		{
			BCRYPT_NO_CURVE_GENERATION_ALG_ID
		}

		internal struct BCRYPT_ECCFULLKEY_BLOB
		{
			internal KeyBlobMagicNumber Magic;

			internal int Version;

			internal ECC_CURVE_TYPE_ENUM CurveType;

			internal ECC_CURVE_ALG_ID_ENUM CurveGenerationAlgId;

			internal int cbFieldLength;

			internal int cbSubgroupOrder;

			internal int cbCofactor;

			internal int cbSeed;
		}

		internal enum CngBufferDescriptors
		{
			KDF_HASH_ALGORITHM = 0,
			KDF_SECRET_PREPEND = 1,
			KDF_SECRET_APPEND = 2,
			KDF_HMAC_KEY = 3,
			KDF_TLS_PRF_LABEL = 4,
			KDF_TLS_PRF_SEED = 5,
			KDF_SECRET_HANDLE = 6,
			KDF_TLS_PRF_PROTOCOL = 7,
			KDF_ALGORITHMID = 8,
			KDF_PARTYUINFO = 9,
			KDF_PARTYVINFO = 10,
			KDF_SUPPPUBINFO = 11,
			KDF_SUPPPRIVINFO = 12,
			KDF_LABEL = 13,
			KDF_CONTEXT = 14,
			KDF_SALT = 15,
			KDF_ITERATION_COUNT = 16,
			NCRYPTBUFFER_ECC_CURVE_NAME = 60
		}

		internal struct BCryptBuffer
		{
			internal int cbBuffer;

			internal CngBufferDescriptors BufferType;

			internal nint pvBuffer;
		}

		internal struct BCryptBufferDesc
		{
			internal int ulVersion;

			internal int cBuffers;

			internal nint pBuffers;
		}

		internal struct BCRYPT_ECC_PARAMETER_HEADER
		{
			internal int Version;

			internal ECC_CURVE_TYPE_ENUM CurveType;

			internal ECC_CURVE_ALG_ID_ENUM CurveGenerationAlgId;

			internal int cbFieldLength;

			internal int cbSubgroupOrder;

			internal int cbCofactor;

			internal int cbSeed;
		}

		internal struct BCRYPT_AUTHENTICATED_CIPHER_MODE_INFO
		{
			private int cbSize;

			private uint dwInfoVersion;

			internal unsafe byte* pbNonce;

			internal int cbNonce;

			internal unsafe byte* pbAuthData;

			internal int cbAuthData;

			internal unsafe byte* pbTag;

			internal int cbTag;

			internal unsafe byte* pbMacContext;

			internal int cbMacContext;

			internal int cbAAD;

			internal ulong cbData;

			internal uint dwFlags;

			public unsafe static BCRYPT_AUTHENTICATED_CIPHER_MODE_INFO Create()
			{
				return new BCRYPT_AUTHENTICATED_CIPHER_MODE_INFO
				{
					cbSize = sizeof(BCRYPT_AUTHENTICATED_CIPHER_MODE_INFO),
					dwInfoVersion = 1u
				};
			}
		}

		internal enum NTSTATUS : uint
		{
			STATUS_SUCCESS = 0u,
			STATUS_UNSUCCESSFUL = 3221225473u,
			STATUS_NOT_FOUND = 3221226021u,
			STATUS_INVALID_PARAMETER = 3221225485u,
			STATUS_NO_MEMORY = 3221225495u,
			STATUS_BUFFER_TOO_SMALL = 3221225507u,
			STATUS_AUTH_TAG_MISMATCH = 3221266434u
		}

		internal static bool PseudoHandlesSupported { get; } = OperatingSystem.IsWindowsVersionAtLeast(10);

		[DllImport("BCrypt.dll", ExactSpelling = true)]
		[LibraryImport("BCrypt.dll")]
		internal static extern NTSTATUS BCryptCloseAlgorithmProvider(nint hAlgorithm, int dwFlags);

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptCreateHash(SafeBCryptAlgorithmHandle hAlgorithm, out SafeBCryptHashHandle phHash, nint pbHashObject, int cbHashObject, ReadOnlySpan<byte> secret, int cbSecret, BCryptCreateHashFlags dwFlags)
		{
			bool flag = false;
			phHash = null;
			nint value = 0;
			NTSTATUS result = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hAlgorithm);
				fixed (byte* ptr = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(secret))
				{
					void* _secret_native = ptr;
					result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, pbHashObject, cbHashObject, (byte*)_secret_native, cbSecret, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phHash = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptCreateHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hAlgorithm_native, nint* __phHash_native, nint __pbHashObject_native, int __cbHashObject_native, byte* __secret_native, int __cbSecret_native, BCryptCreateHashFlags __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptCreateHash(nuint hAlgorithm, out SafeBCryptHashHandle phHash, nint pbHashObject, int cbHashObject, ReadOnlySpan<byte> secret, int cbSecret, BCryptCreateHashFlags dwFlags)
		{
			bool flag = false;
			phHash = null;
			nint value = 0;
			NTSTATUS result = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut();
			try
			{
				fixed (byte* ptr = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(secret))
				{
					void* _secret_native = ptr;
					result = __PInvoke(hAlgorithm, &value, pbHashObject, cbHashObject, (byte*)_secret_native, cbSecret, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phHash = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptCreateHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nuint __hAlgorithm_native, nint* __phHash_native, nint __pbHashObject_native, int __cbHashObject_native, byte* __secret_native, int __cbSecret_native, BCryptCreateHashFlags __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptDeriveKeyPBKDF2(SafeBCryptAlgorithmHandle hPrf, byte* pbPassword, int cbPassword, byte* pbSalt, int cbSalt, ulong cIterations, byte* pbDerivedKey, int cbDerivedKey, uint dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hPrf);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbPassword, cbPassword, pbSalt, cbSalt, cIterations, pbDerivedKey, cbDerivedKey, dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptDeriveKeyPBKDF2", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hPrf_native, byte* __pbPassword_native, int __cbPassword_native, byte* __pbSalt_native, int __cbSalt_native, ulong __cIterations_native, byte* __pbDerivedKey_native, int __cbDerivedKey_native, uint __dwFlags_native);
		}

		[DllImport("BCrypt.dll", ExactSpelling = true)]
		[LibraryImport("BCrypt.dll")]
		internal static extern NTSTATUS BCryptDestroyHash(nint hHash);

		[DllImport("BCrypt.dll", ExactSpelling = true)]
		[LibraryImport("BCrypt.dll")]
		internal static extern NTSTATUS BCryptDestroyKey(nint hKey);

		internal static SafeBCryptHashHandle BCryptDuplicateHash(SafeBCryptHashHandle hHash)
		{
			NTSTATUS nTSTATUS = BCryptDuplicateHash(hHash, out var phNewHash, IntPtr.Zero, 0, 0);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				phNewHash.Dispose();
				throw CreateCryptographicException(nTSTATUS);
			}
			return phNewHash;
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptDuplicateHash(SafeBCryptHashHandle hHash, out SafeBCryptHashHandle phNewHash, nint pbHashObject, int cbHashObject, int dwFlags)
		{
			bool flag = false;
			phNewHash = null;
			nint value = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				nTSTATUS = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, pbHashObject, cbHashObject, dwFlags);
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phNewHash = managedToUnmanagedOut.ToManaged();
				return nTSTATUS;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptDuplicateHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hHash_native, nint* __phNewHash_native, nint __pbHashObject_native, int __cbHashObject_native, int __dwFlags_native);
		}

		internal unsafe static int BCryptEncrypt(SafeKeyHandle hKey, ReadOnlySpan<byte> input, byte[] iv, Span<byte> output)
		{
			fixed (byte* pbInput = input)
			{
				fixed (byte* pbOutput = output)
				{
					NTSTATUS nTSTATUS = BCryptEncrypt(hKey, pbInput, input.Length, IntPtr.Zero, iv, iv?.Length ?? 0, pbOutput, output.Length, out var cbResult, 0);
					if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
					{
						throw CreateCryptographicException(nTSTATUS);
					}
					return cbResult;
				}
			}
		}

		internal unsafe static int BCryptDecrypt(SafeKeyHandle hKey, ReadOnlySpan<byte> input, byte[] iv, Span<byte> output)
		{
			fixed (byte* pbInput = input)
			{
				fixed (byte* pbOutput = output)
				{
					NTSTATUS nTSTATUS = BCryptDecrypt(hKey, pbInput, input.Length, IntPtr.Zero, iv, iv?.Length ?? 0, pbOutput, output.Length, out var cbResult, 0);
					if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
					{
						throw CreateCryptographicException(nTSTATUS);
					}
					return cbResult;
				}
			}
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		public unsafe static NTSTATUS BCryptEncrypt(SafeKeyHandle hKey, byte* pbInput, int cbInput, nint paddingInfo, byte[] pbIV, int cbIV, byte* pbOutput, int cbOutput, out int cbResult, int dwFlags)
		{
			cbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _cbResult_native = &cbResult)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbIV))
					{
						void* _pbIV_native = ptr;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbInput, cbInput, paddingInfo, (byte*)_pbIV_native, cbIV, pbOutput, cbOutput, _cbResult_native, dwFlags);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptEncrypt", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, nint __paddingInfo_native, byte* __pbIV_native, int __cbIV_native, byte* __pbOutput_native, int __cbOutput_native, int* __cbResult_native, int __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		public unsafe static NTSTATUS BCryptDecrypt(SafeKeyHandle hKey, byte* pbInput, int cbInput, nint paddingInfo, byte[] pbIV, int cbIV, byte* pbOutput, int cbOutput, out int cbResult, int dwFlags)
		{
			cbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _cbResult_native = &cbResult)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbIV))
					{
						void* _pbIV_native = ptr;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbInput, cbInput, paddingInfo, (byte*)_pbIV_native, cbIV, pbOutput, cbOutput, _cbResult_native, dwFlags);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptDecrypt", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, nint __paddingInfo_native, byte* __pbIV_native, int __cbIV_native, byte* __pbOutput_native, int __cbOutput_native, int* __cbResult_native, int __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptEncrypt(SafeBCryptKeyHandle hKey, byte* pbInput, int cbInput, void* paddingInfo, byte* pbIV, int cbIV, byte* pbOutput, int cbOutput, out int cbResult, BCryptEncryptFlags dwFlags)
		{
			cbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _cbResult_native = &cbResult)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbInput, cbInput, paddingInfo, pbIV, cbIV, pbOutput, cbOutput, _cbResult_native, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptEncrypt", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, void* __paddingInfo_native, byte* __pbIV_native, int __cbIV_native, byte* __pbOutput_native, int __cbOutput_native, int* __cbResult_native, BCryptEncryptFlags __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptDecrypt(SafeBCryptKeyHandle hKey, byte* pbInput, int cbInput, void* paddingInfo, byte* pbIV, int cbIV, byte* pbOutput, int cbOutput, out int cbResult, BCryptEncryptFlags dwFlags)
		{
			cbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _cbResult_native = &cbResult)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbInput, cbInput, paddingInfo, pbIV, cbIV, pbOutput, cbOutput, _cbResult_native, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptDecrypt", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, void* __paddingInfo_native, byte* __pbIV_native, int __cbIV_native, byte* __pbOutput_native, int __cbOutput_native, int* __cbResult_native, BCryptEncryptFlags __dwFlags_native);
		}

		private unsafe static int BCryptEncryptRsa(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination, void* pPaddingInfo, BCryptEncryptFlags dwFlags)
		{
			ReadOnlySpan<byte> readOnlySpan = stackalloc byte[1];
			ReadOnlySpan<byte> span = ((!source.IsEmpty) ? source : readOnlySpan.Slice(1));
			NTSTATUS nTSTATUS;
			int cbResult;
			fixed (byte* reference = &MemoryMarshal.GetReference(span))
			{
				fixed (byte* reference2 = &MemoryMarshal.GetReference(destination))
				{
					nTSTATUS = BCryptEncrypt(key, reference, source.Length, pPaddingInfo, null, 0, reference2, destination.Length, out cbResult, dwFlags);
				}
			}
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw CreateCryptographicException(nTSTATUS);
			}
			return cbResult;
		}

		private unsafe static bool BCryptDecryptRsa(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination, void* pPaddingInfo, BCryptEncryptFlags dwFlags, out int bytesWritten)
		{
			NTSTATUS nTSTATUS;
			int cbResult;
			fixed (byte* reference = &MemoryMarshal.GetReference(source))
			{
				fixed (byte* reference2 = &MemoryMarshal.GetReference(destination))
				{
					nTSTATUS = BCryptDecrypt(key, reference, source.Length, pPaddingInfo, null, 0, reference2, destination.Length, out cbResult, dwFlags);
				}
			}
			if (nTSTATUS == NTSTATUS.STATUS_SUCCESS && cbResult > destination.Length)
			{
				CryptographicOperations.ZeroMemory(destination);
				bytesWritten = 0;
				return false;
			}
			switch (nTSTATUS)
			{
			case NTSTATUS.STATUS_SUCCESS:
				bytesWritten = cbResult;
				return true;
			case NTSTATUS.STATUS_BUFFER_TOO_SMALL:
				bytesWritten = 0;
				return false;
			default:
				throw CreateCryptographicException(nTSTATUS);
			}
		}

		internal unsafe static int BCryptEncryptPkcs1(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination)
		{
			return BCryptEncryptRsa(key, source, destination, null, BCryptEncryptFlags.BCRYPT_PAD_PKCS1);
		}

		internal unsafe static int BCryptEncryptOaep(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination, string hashAlgorithmName)
		{
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				BCRYPT_OAEP_PADDING_INFO bCRYPT_OAEP_PADDING_INFO = new BCRYPT_OAEP_PADDING_INFO
				{
					pszAlgId = (nint)pszAlgId
				};
				return BCryptEncryptRsa(key, source, destination, &bCRYPT_OAEP_PADDING_INFO, BCryptEncryptFlags.BCRYPT_PAD_OAEP);
			}
		}

		internal unsafe static bool BCryptDecryptPkcs1(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination, out int bytesWritten)
		{
			return BCryptDecryptRsa(key, source, destination, null, BCryptEncryptFlags.BCRYPT_PAD_PKCS1, out bytesWritten);
		}

		internal unsafe static bool BCryptDecryptOaep(SafeBCryptKeyHandle key, ReadOnlySpan<byte> source, Span<byte> destination, string hashAlgorithmName, out int bytesWritten)
		{
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				BCRYPT_OAEP_PADDING_INFO bCRYPT_OAEP_PADDING_INFO = new BCRYPT_OAEP_PADDING_INFO
				{
					pszAlgId = (nint)pszAlgId
				};
				return BCryptDecryptRsa(key, source, destination, &bCRYPT_OAEP_PADDING_INFO, BCryptEncryptFlags.BCRYPT_PAD_OAEP, out bytesWritten);
			}
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptExportKey(SafeBCryptKeyHandle hKey, nint hExportKey, string pszBlobType, byte[] pbOutput, int cbOutput, out int pcbResult, int dwFlags)
		{
			pcbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbOutput))
					{
						void* _pbOutput_native = ptr;
						fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
						{
							void* _pszBlobType_native = ptr2;
							return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hExportKey, (ushort*)_pszBlobType_native, (byte*)_pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptExportKey", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, nint __hExportKey_native, ushort* __pszBlobType_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, int __dwFlags_native);
		}

		internal static ArraySegment<byte> BCryptExportKey(SafeBCryptKeyHandle key, string blobType)
		{
			NTSTATUS nTSTATUS = BCryptExportKey(key, IntPtr.Zero, blobType, null, 0, out var pcbResult, 0);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw CreateCryptographicException(nTSTATUS);
			}
			byte[] array = CryptoPool.Rent(pcbResult);
			nTSTATUS = BCryptExportKey(key, IntPtr.Zero, blobType, array, pcbResult, out pcbResult, 0);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw CreateCryptographicException(nTSTATUS);
			}
			return new ArraySegment<byte>(array, 0, pcbResult);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private static NTSTATUS BCryptFinalizeKeyPair(SafeBCryptKeyHandle hKey, uint dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptFinalizeKeyPair", ExactSpelling = true)]
			static extern NTSTATUS __PInvoke(nint __hKey_native, uint __dwFlags_native);
		}

		internal static void BCryptFinalizeKeyPair(SafeBCryptKeyHandle key)
		{
			NTSTATUS nTSTATUS = BCryptFinalizeKeyPair(key, 0u);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw CreateCryptographicException(nTSTATUS);
			}
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptFinishHash(SafeBCryptHashHandle hHash, Span<byte> pbOutput, int cbOutput, int dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (byte* ptr = &SpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbOutput))
				{
					void* _pbOutput_native = ptr;
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (byte*)_pbOutput_native, cbOutput, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptFinishHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hHash_native, byte* __pbOutput_native, int __cbOutput_native, int __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptFinishHash(SafeBCryptHashHandle hHash, byte* pbOutput, int cbOutput, int dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pbOutput, cbOutput, dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptFinishHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hHash_native, byte* __pbOutput_native, int __cbOutput_native, int __dwFlags_native);
		}

		[DllImport("BCrypt.dll", ExactSpelling = true)]
		[LibraryImport("BCrypt.dll")]
		internal unsafe static extern NTSTATUS BCryptGenRandom(nint hAlgorithm, byte* pbBuffer, int cbBuffer, int dwFlags);

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptGenerateKeyPair(SafeBCryptAlgorithmHandle hAlgorithm, out SafeBCryptKeyHandle phKey, int dwLength, uint dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hAlgorithm);
				nTSTATUS = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, dwLength, dwFlags);
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return nTSTATUS;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptGenerateKeyPair", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hAlgorithm_native, nint* __phKey_native, int __dwLength_native, uint __dwFlags_native);
		}

		internal static SafeBCryptKeyHandle BCryptGenerateKeyPair(SafeBCryptAlgorithmHandle hAlgorithm, int keyLength)
		{
			NTSTATUS nTSTATUS = BCryptGenerateKeyPair(hAlgorithm, out var phKey, keyLength, 0u);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				phKey.Dispose();
				throw CreateCryptographicException(nTSTATUS);
			}
			return phKey;
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptGenerateSymmetricKey(SafeBCryptAlgorithmHandle hAlgorithm, out SafeBCryptKeyHandle phKey, nint pbKeyObject, int cbKeyObject, byte* pbSecret, int cbSecret, uint dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hAlgorithm);
				nTSTATUS = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, pbKeyObject, cbKeyObject, pbSecret, cbSecret, dwFlags);
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return nTSTATUS;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptGenerateSymmetricKey", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hAlgorithm_native, nint* __phKey_native, nint __pbKeyObject_native, int __cbKeyObject_native, byte* __pbSecret_native, int __cbSecret_native, uint __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptGenerateSymmetricKey(nuint hAlgorithm, out SafeBCryptKeyHandle phKey, nint pbKeyObject, int cbKeyObject, byte* pbSecret, int cbSecret, uint dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut();
			try
			{
				nTSTATUS = __PInvoke(hAlgorithm, &value, pbKeyObject, cbKeyObject, pbSecret, cbSecret, dwFlags);
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return nTSTATUS;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptGenerateSymmetricKey", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nuint __hAlgorithm_native, nint* __phKey_native, nint __pbKeyObject_native, int __cbKeyObject_native, byte* __pbSecret_native, int __cbSecret_native, uint __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptGetProperty(SafeBCryptHandle hObject, string pszProperty, void* pbOutput, int cbOutput, out int pcbResult, int dwFlags)
		{
			pcbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hObject);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszProperty))
					{
						void* _pszProperty_native = ptr;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_pszProperty_native, pbOutput, cbOutput, _pcbResult_native, dwFlags);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptGetProperty", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hObject_native, ushort* __pszProperty_native, void* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, int __dwFlags_native);
		}

		internal unsafe static int BCryptGetDWordProperty(SafeBCryptHandle hObject, string pszProperty)
		{
			int result = 0;
			NTSTATUS nTSTATUS = BCryptGetProperty(hObject, pszProperty, &result, 4, out var pcbResult, 0);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw CreateCryptographicException(nTSTATUS);
			}
			if (pcbResult != 4)
			{
				throw new CryptographicException();
			}
			return result;
		}

		[DllImport("BCrypt.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern NTSTATUS BCryptHash(nuint hAlgorithm, byte* pbSecret, int cbSecret, byte* pbInput, int cbInput, byte* pbOutput, int cbOutput);

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptHashData(SafeBCryptHashHandle hHash, ReadOnlySpan<byte> pbInput, int cbInput, int dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptHashHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hHash);
				fixed (byte* ptr = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbInput))
				{
					void* _pbInput_native = ptr;
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (byte*)_pbInput_native, cbInput, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptHashData", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hHash_native, byte* __pbInput_native, int __cbInput_native, int __dwFlags_native);
		}

		internal unsafe static SafeKeyHandle BCryptImportKey(SafeAlgorithmHandle hAlg, ReadOnlySpan<byte> key)
		{
			int length = key.Length;
			int num = sizeof(BCRYPT_KEY_DATA_BLOB_HEADER) + length;
			int num2 = 64;
			Span<byte> span = stackalloc byte[num2];
			if (num > num2)
			{
				span = new byte[num];
			}
			else
			{
				span.Clear();
			}
			fixed (byte* ptr = span)
			{
				BCRYPT_KEY_DATA_BLOB_HEADER* ptr2 = (BCRYPT_KEY_DATA_BLOB_HEADER*)ptr;
				ptr2->dwMagic = 1296188491u;
				ptr2->dwVersion = 1u;
				ptr2->cbKeyData = (uint)length;
				key.CopyTo(span.Slice(sizeof(BCRYPT_KEY_DATA_BLOB_HEADER)));
				NTSTATUS nTSTATUS = BCryptImportKey(hAlg, IntPtr.Zero, "KeyDataBlob", out var hKey, IntPtr.Zero, 0, ptr, num, 0);
				if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
				{
					throw CreateCryptographicException(nTSTATUS);
				}
				return hKey;
			}
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptImportKey(SafeAlgorithmHandle hAlgorithm, nint hImportKey, string pszBlobType, out SafeKeyHandle hKey, nint pbKeyObject, int cbKeyObject, byte* pbInput, int cbInput, int dwFlags)
		{
			bool flag = false;
			hKey = null;
			nint value = 0;
			NTSTATUS result = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hAlgorithm);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
				{
					void* _pszBlobType_native = ptr;
					result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hImportKey, (ushort*)_pszBlobType_native, &value, pbKeyObject, cbKeyObject, pbInput, cbInput, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				hKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptImportKey", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hAlgorithm_native, nint __hImportKey_native, ushort* __pszBlobType_native, nint* __hKey_native, nint __pbKeyObject_native, int __cbKeyObject_native, byte* __pbInput_native, int __cbInput_native, int __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptImportKeyPair(SafeBCryptAlgorithmHandle hAlgorithm, nint hImportKey, string pszBlobType, out SafeBCryptKeyHandle phKey, byte* pbInput, int cbInput, uint dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			NTSTATUS result = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hAlgorithm);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
				{
					void* _pszBlobType_native = ptr;
					result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hImportKey, (ushort*)_pszBlobType_native, &value, pbInput, cbInput, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptImportKeyPair", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hAlgorithm_native, nint __hImportKey_native, ushort* __pszBlobType_native, nint* __phKey_native, byte* __pbInput_native, int __cbInput_native, uint __dwFlags_native);
		}

		internal unsafe static SafeBCryptKeyHandle BCryptImportKeyPair(SafeBCryptAlgorithmHandle algorithm, string blobType, ReadOnlySpan<byte> keyBlob)
		{
			NTSTATUS nTSTATUS;
			SafeBCryptKeyHandle phKey;
			fixed (byte* pbInput = keyBlob)
			{
				nTSTATUS = BCryptImportKeyPair(algorithm, IntPtr.Zero, blobType, out phKey, pbInput, keyBlob.Length, 0u);
			}
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				phKey.Dispose();
				throw CreateCryptographicException(nTSTATUS);
			}
			return phKey;
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptKeyDerivation(SafeBCryptKeyHandle hKey, BCryptBufferDesc* pParameterList, byte* pbDerivedKey, int cbDerivedKey, out uint pcbResult, int dwFlags)
		{
			pcbResult = 0u;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (uint* _pcbResult_native = &pcbResult)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pParameterList, pbDerivedKey, cbDerivedKey, _pcbResult_native, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptKeyDerivation", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, BCryptBufferDesc* __pParameterList_native, byte* __pbDerivedKey_native, int __cbDerivedKey_native, uint* __pcbResult_native, int __dwFlags_native);
		}

		[LibraryImport("BCrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static NTSTATUS BCryptOpenAlgorithmProvider(out SafeBCryptAlgorithmHandle phAlgorithm, string pszAlgId, string pszImplementation, BCryptOpenAlgorithmProviderFlags dwFlags)
		{
			bool flag = false;
			phAlgorithm = null;
			nint value = 0;
			NTSTATUS result = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptAlgorithmHandle>.ManagedToUnmanagedOut();
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszImplementation))
				{
					void* _pszImplementation_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pszAlgId))
					{
						void* _pszAlgId_native = ptr2;
						result = __PInvoke(&value, (ushort*)_pszAlgId_native, (ushort*)_pszImplementation_native, dwFlags);
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phAlgorithm = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptOpenAlgorithmProvider", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint* __phAlgorithm_native, ushort* __pszAlgId_native, ushort* __pszImplementation_native, BCryptOpenAlgorithmProviderFlags __dwFlags_native);
		}

		internal static SafeBCryptAlgorithmHandle BCryptOpenAlgorithmProvider(string pszAlgId, string pszImplementation = null, BCryptOpenAlgorithmProviderFlags dwFlags = BCryptOpenAlgorithmProviderFlags.None)
		{
			NTSTATUS nTSTATUS = BCryptOpenAlgorithmProvider(out var phAlgorithm, pszAlgId, pszImplementation, dwFlags);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				phAlgorithm.Dispose();
				throw CreateCryptographicException(nTSTATUS);
			}
			return phAlgorithm;
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptSignHash(SafeBCryptKeyHandle hKey, void* pPaddingInfo, byte* pbInput, int cbInput, byte* pbOutput, int cbOutput, out int pcbResult, BCryptSignVerifyFlags dwFlags)
		{
			pcbResult = 0;
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pPaddingInfo, pbInput, cbInput, pbOutput, cbOutput, _pcbResult_native, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptSignHash", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, void* __pPaddingInfo_native, byte* __pbInput_native, int __cbInput_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, BCryptSignVerifyFlags __dwFlags_native);
		}

		internal unsafe static NTSTATUS BCryptSignHashPkcs1(SafeBCryptKeyHandle key, ReadOnlySpan<byte> hash, Span<byte> destination, string hashAlgorithmName, out int bytesWritten)
		{
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				fixed (byte* reference = &MemoryMarshal.GetReference(hash))
				{
					fixed (byte* nonNullPinnableReference = &Helpers.GetNonNullPinnableReference(destination))
					{
						BCRYPT_PKCS1_PADDING_INFO bCRYPT_PKCS1_PADDING_INFO = new BCRYPT_PKCS1_PADDING_INFO
						{
							pszAlgId = (nint)pszAlgId
						};
						return BCryptSignHash(key, &bCRYPT_PKCS1_PADDING_INFO, reference, hash.Length, nonNullPinnableReference, destination.Length, out bytesWritten, BCryptSignVerifyFlags.BCRYPT_PAD_PKCS1);
					}
				}
			}
		}

		internal unsafe static NTSTATUS BCryptSignHashPss(SafeBCryptKeyHandle key, ReadOnlySpan<byte> hash, Span<byte> destination, string hashAlgorithmName, out int bytesWritten)
		{
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				fixed (byte* reference = &MemoryMarshal.GetReference(hash))
				{
					fixed (byte* nonNullPinnableReference = &Helpers.GetNonNullPinnableReference(destination))
					{
						BCRYPT_PSS_PADDING_INFO bCRYPT_PSS_PADDING_INFO = new BCRYPT_PSS_PADDING_INFO
						{
							pszAlgId = (nint)pszAlgId,
							cbSalt = hash.Length
						};
						return BCryptSignHash(key, &bCRYPT_PSS_PADDING_INFO, reference, hash.Length, nonNullPinnableReference, destination.Length, out bytesWritten, BCryptSignVerifyFlags.BCRYPT_PAD_PSS);
					}
				}
			}
		}

		[LibraryImport("BCrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static NTSTATUS BCryptVerifySignature(SafeBCryptKeyHandle hKey, void* pPaddingInfo, byte* pbHash, int cbHash, byte* pbSignature, int cbSignature, BCryptSignVerifyFlags dwFlags)
		{
			NTSTATUS nTSTATUS = NTSTATUS.STATUS_SUCCESS;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pPaddingInfo, pbHash, cbHash, pbSignature, cbSignature, dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("BCrypt.dll", EntryPoint = "BCryptVerifySignature", ExactSpelling = true)]
			unsafe static extern NTSTATUS __PInvoke(nint __hKey_native, void* __pPaddingInfo_native, byte* __pbHash_native, int __cbHash_native, byte* __pbSignature_native, int __cbSignature_native, BCryptSignVerifyFlags __dwFlags_native);
		}

		internal unsafe static bool BCryptVerifySignaturePkcs1(SafeBCryptKeyHandle key, ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, string hashAlgorithmName)
		{
			NTSTATUS nTSTATUS;
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				fixed (byte* reference = &MemoryMarshal.GetReference(hash))
				{
					fixed (byte* reference2 = &MemoryMarshal.GetReference(signature))
					{
						BCRYPT_PKCS1_PADDING_INFO bCRYPT_PKCS1_PADDING_INFO = new BCRYPT_PKCS1_PADDING_INFO
						{
							pszAlgId = (nint)pszAlgId
						};
						nTSTATUS = BCryptVerifySignature(key, &bCRYPT_PKCS1_PADDING_INFO, reference, hash.Length, reference2, signature.Length, BCryptSignVerifyFlags.BCRYPT_PAD_PKCS1);
					}
				}
			}
			return nTSTATUS == NTSTATUS.STATUS_SUCCESS;
		}

		internal unsafe static bool BCryptVerifySignaturePss(SafeBCryptKeyHandle key, ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, string hashAlgorithmName)
		{
			NTSTATUS nTSTATUS;
			fixed (char* pszAlgId = hashAlgorithmName)
			{
				fixed (byte* reference = &MemoryMarshal.GetReference(hash))
				{
					fixed (byte* reference2 = &MemoryMarshal.GetReference(signature))
					{
						BCRYPT_PSS_PADDING_INFO bCRYPT_PSS_PADDING_INFO = new BCRYPT_PSS_PADDING_INFO
						{
							pszAlgId = (nint)pszAlgId,
							cbSalt = hash.Length
						};
						nTSTATUS = BCryptVerifySignature(key, &bCRYPT_PSS_PADDING_INFO, reference, hash.Length, reference2, signature.Length, BCryptSignVerifyFlags.BCRYPT_PAD_PSS);
					}
				}
			}
			return nTSTATUS == NTSTATUS.STATUS_SUCCESS;
		}

		internal static void Emit(byte[] blob, ref int offset, byte[] value)
		{
			Buffer.BlockCopy(value, 0, blob, offset, value.Length);
			offset += value.Length;
		}

		internal static void EmitByte(byte[] blob, ref int offset, byte value, int count = 1)
		{
			int num = offset + count;
			for (int i = offset; i < num; i++)
			{
				blob[i] = value;
			}
			offset = num;
		}

		internal static void EmitBigEndian(byte[] blob, ref int offset, int value)
		{
			blob[offset++] = (byte)(value >> 24);
			blob[offset++] = (byte)(value >> 16);
			blob[offset++] = (byte)(value >> 8);
			blob[offset++] = (byte)value;
		}

		internal static byte[] Consume(byte[] blob, ref int offset, int count)
		{
			byte[] result = new ReadOnlySpan<byte>(blob, offset, count).ToArray();
			offset += count;
			return result;
		}

		internal static byte[] Consume(ReadOnlySpan<byte> blob, ref int offset, int count)
		{
			byte[] result = blob.Slice(offset, count).ToArray();
			offset += count;
			return result;
		}

		internal static Exception CreateCryptographicException(NTSTATUS ntStatus)
		{
			return ((int)(ntStatus | (NTSTATUS)0x1000000u)).ToCryptographicException();
		}
	}

	internal static class Crypt32
	{
		internal struct CERT_CHAIN_ENGINE_CONFIG
		{
			public int cbSize;

			public nint hRestrictedRoot;

			public nint hRestrictedTrust;

			public nint hRestrictedOther;

			public int cAdditionalStore;

			public nint rghAdditionalStore;

			public ChainEngineConfigFlags dwFlags;

			public int dwUrlRetrievalTimeout;

			public int MaximumCachedCertificates;

			public int CycleDetectionModulus;

			public nint hExclusiveRoot;

			public nint hExclusiveTrustedPeople;
		}

		internal struct CERT_CONTEXT
		{
			internal MsgEncodingType dwCertEncodingType;

			internal unsafe byte* pbCertEncoded;

			internal int cbCertEncoded;

			internal unsafe CERT_INFO* pCertInfo;

			internal nint hCertStore;
		}

		internal struct CERT_EXTENSION
		{
			internal nint pszObjId;

			internal int fCritical;

			internal DATA_BLOB Value;
		}

		internal struct CERT_INFO
		{
			internal int dwVersion;

			internal DATA_BLOB SerialNumber;

			internal CRYPT_ALGORITHM_IDENTIFIER SignatureAlgorithm;

			internal DATA_BLOB Issuer;

			internal FILETIME NotBefore;

			internal FILETIME NotAfter;

			internal DATA_BLOB Subject;

			internal CERT_PUBLIC_KEY_INFO SubjectPublicKeyInfo;

			internal CRYPT_BIT_BLOB IssuerUniqueId;

			internal CRYPT_BIT_BLOB SubjectUniqueId;

			internal int cExtension;

			internal nint rgExtension;
		}

		internal struct FILETIME
		{
			internal uint ftTimeLow;

			internal uint ftTimeHigh;

			internal DateTime ToDateTime()
			{
				return DateTime.FromFileTime((long)(((ulong)ftTimeHigh << 32) + ftTimeLow));
			}

			internal static FILETIME FromDateTime(DateTime dt)
			{
				long num = dt.ToFileTime();
				return new FILETIME
				{
					ftTimeLow = (uint)num,
					ftTimeHigh = (uint)(num >> 32)
				};
			}
		}

		internal struct CERT_PUBLIC_KEY_INFO
		{
			internal CRYPT_ALGORITHM_IDENTIFIER Algorithm;

			internal CRYPT_BIT_BLOB PublicKey;
		}

		[Flags]
		internal enum CertChainFlags
		{
			None = 0,
			CERT_CHAIN_DISABLE_AUTH_ROOT_AUTO_UPDATE = 0x100,
			CERT_CHAIN_DISABLE_AIA = 0x2000,
			CERT_CHAIN_REVOCATION_CHECK_END_CERT = 0x10000000,
			CERT_CHAIN_REVOCATION_CHECK_CHAIN = 0x20000000,
			CERT_CHAIN_REVOCATION_CHECK_CHAIN_EXCLUDE_ROOT = 0x40000000,
			CERT_CHAIN_REVOCATION_CHECK_CACHE_ONLY = int.MinValue
		}

		internal enum CertContextPropId
		{
			CERT_KEY_PROV_INFO_PROP_ID = 2,
			CERT_SHA1_HASH_PROP_ID = 3,
			CERT_KEY_CONTEXT_PROP_ID = 5,
			CERT_FRIENDLY_NAME_PROP_ID = 11,
			CERT_ARCHIVED_PROP_ID = 19,
			CERT_KEY_IDENTIFIER_PROP_ID = 20,
			CERT_PUBKEY_ALG_PARA_PROP_ID = 22,
			CERT_OCSP_RESPONSE_PROP_ID = 70,
			CERT_NCRYPT_KEY_HANDLE_PROP_ID = 78,
			CERT_DELETE_KEYSET_PROP_ID = 101,
			CERT_CLR_DELETE_KEY_PROP_ID = 125
		}

		[Flags]
		internal enum CertControlStoreFlags
		{
			None = 0
		}

		internal enum CertControlStoreType
		{
			CERT_STORE_CTRL_AUTO_RESYNC = 4
		}

		internal enum CertEncodingType
		{
			PKCS_7_ASN_ENCODING = 65536,
			X509_ASN_ENCODING = 1,
			All = 65537
		}

		[Flags]
		internal enum CertFindFlags
		{
			None = 0
		}

		internal enum CertFindType
		{
			CERT_FIND_SUBJECT_CERT = 720896,
			CERT_FIND_HASH = 65536,
			CERT_FIND_SUBJECT_STR = 524295,
			CERT_FIND_ISSUER_STR = 524292,
			CERT_FIND_EXISTING = 851968,
			CERT_FIND_ANY = 0
		}

		internal struct CERT_CHAIN_PARA
		{
			public int cbSize;

			public CERT_USAGE_MATCH RequestedUsage;

			public CERT_USAGE_MATCH RequestedIssuancePolicy;

			public int dwUrlRetrievalTimeout;

			public int fCheckRevocationFreshnessTime;

			public int dwRevocationFreshnessTime;

			public unsafe FILETIME* pftCacheResync;

			public int pStrongSignPara;

			public int dwStrongSignFlags;
		}

		internal struct CERT_USAGE_MATCH
		{
			public CertUsageMatchType dwType;

			public CTL_USAGE Usage;
		}

		internal enum CertUsageMatchType
		{
			USAGE_MATCH_TYPE_AND,
			USAGE_MATCH_TYPE_OR
		}

		internal struct CTL_USAGE
		{
			public int cUsageIdentifier;

			public nint rgpszUsageIdentifier;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct SSL_EXTRA_CERT_CHAIN_POLICY_PARA
		{
			internal uint cbSize;

			internal uint dwAuthType;

			internal uint fdwChecks;

			internal unsafe ushort* pwszServerName;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CERT_CHAIN_POLICY_PARA
		{
			public uint cbSize;

			public uint dwFlags;

			public unsafe SSL_EXTRA_CERT_CHAIN_POLICY_PARA* pvExtraPolicyPara;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CERT_CHAIN_POLICY_STATUS
		{
			public uint cbSize;

			public uint dwError;

			public int lChainIndex;

			public int lElementIndex;

			public unsafe void* pvExtraPolicyStatus;
		}

		[Flags]
		internal enum CertNameFlags
		{
			None = 0,
			CERT_NAME_ISSUER_FLAG = 1
		}

		internal enum CertNameStringType
		{
			CERT_X500_NAME_STR = 3,
			CERT_NAME_STR_REVERSE_FLAG = 33554432
		}

		[Flags]
		internal enum CertNameStrTypeAndFlags
		{
			CERT_SIMPLE_NAME_STR = 1,
			CERT_OID_NAME_STR = 2,
			CERT_X500_NAME_STR = CERT_SIMPLE_NAME_STR | CERT_OID_NAME_STR,
			CERT_NAME_STR_SEMICOLON_FLAG = 0x40000000,
			CERT_NAME_STR_NO_PLUS_FLAG = 0x20000000,
			CERT_NAME_STR_NO_QUOTING_FLAG = 0x10000000,
			CERT_NAME_STR_CRLF_FLAG = 0x8000000,
			CERT_NAME_STR_COMMA_FLAG = 0x4000000,
			CERT_NAME_STR_REVERSE_FLAG = 0x2000000,
			CERT_NAME_STR_DISABLE_IE4_UTF8_FLAG = 0x10000,
			CERT_NAME_STR_ENABLE_T61_UNICODE_FLAG = 0x20000,
			CERT_NAME_STR_ENABLE_UTF8_UNICODE_FLAG = 0x40000,
			CERT_NAME_STR_FORCE_UTF8_DIR_STR_FLAG = 0x80000
		}

		internal enum CertNameType
		{
			CERT_NAME_EMAIL_TYPE = 1,
			CERT_NAME_RDN_TYPE,
			CERT_NAME_ATTR_TYPE,
			CERT_NAME_SIMPLE_DISPLAY_TYPE,
			CERT_NAME_FRIENDLY_DISPLAY_TYPE,
			CERT_NAME_DNS_TYPE,
			CERT_NAME_URL_TYPE,
			CERT_NAME_UPN_TYPE
		}

		[Flags]
		internal enum CertSetPropertyFlags
		{
			CERT_SET_PROPERTY_INHIBIT_PERSIST_FLAG = 0x40000000,
			None = 0
		}

		internal enum CertStoreAddDisposition
		{
			CERT_STORE_ADD_NEW = 1,
			CERT_STORE_ADD_USE_EXISTING,
			CERT_STORE_ADD_REPLACE_EXISTING,
			CERT_STORE_ADD_ALWAYS,
			CERT_STORE_ADD_REPLACE_EXISTING_INHERIT_PROPERTIES,
			CERT_STORE_ADD_NEWER,
			CERT_STORE_ADD_NEWER_INHERIT_PROPERTIES
		}

		[Flags]
		internal enum CertStoreFlags
		{
			CERT_STORE_NO_CRYPT_RELEASE_FLAG = 1,
			CERT_STORE_SET_LOCALIZED_NAME_FLAG = 2,
			CERT_STORE_DEFER_CLOSE_UNTIL_LAST_FREE_FLAG = 4,
			CERT_STORE_DELETE_FLAG = 0x10,
			CERT_STORE_UNSAFE_PHYSICAL_FLAG = 0x20,
			CERT_STORE_SHARE_STORE_FLAG = 0x40,
			CERT_STORE_SHARE_CONTEXT_FLAG = 0x80,
			CERT_STORE_MANIFOLD_FLAG = 0x100,
			CERT_STORE_ENUM_ARCHIVED_FLAG = 0x200,
			CERT_STORE_UPDATE_KEYID_FLAG = 0x400,
			CERT_STORE_BACKUP_RESTORE_FLAG = 0x800,
			CERT_STORE_READONLY_FLAG = 0x8000,
			CERT_STORE_OPEN_EXISTING_FLAG = 0x4000,
			CERT_STORE_CREATE_NEW_FLAG = 0x2000,
			CERT_STORE_MAXIMUM_ALLOWED_FLAG = 0x1000,
			CERT_SYSTEM_STORE_CURRENT_USER = 0x10000,
			CERT_SYSTEM_STORE_LOCAL_MACHINE = 0x20000,
			None = 0
		}

		internal enum CertStoreSaveAs
		{
			CERT_STORE_SAVE_AS_STORE = 1,
			CERT_STORE_SAVE_AS_PKCS7
		}

		internal enum CertStoreSaveTo
		{
			CERT_STORE_SAVE_TO_MEMORY = 2
		}

		[Flags]
		internal enum ChainEngineConfigFlags
		{
			CERT_CHAIN_CACHE_END_CERT = 1,
			CERT_CHAIN_CACHE_ONLY_URL_RETRIEVAL = 4,
			CERT_CHAIN_USE_LOCAL_MACHINE_STORE = 8,
			CERT_CHAIN_ENABLE_CACHE_AUTO_UPDATE = 0x10,
			CERT_CHAIN_ENABLE_SHARE_STORE = 0x20,
			CERT_CHAIN_DISABLE_AIA = 0x2000
		}

		internal enum ContentType
		{
			CERT_QUERY_CONTENT_CERT = 1,
			CERT_QUERY_CONTENT_CTL,
			CERT_QUERY_CONTENT_CRL,
			CERT_QUERY_CONTENT_SERIALIZED_STORE,
			CERT_QUERY_CONTENT_SERIALIZED_CERT,
			CERT_QUERY_CONTENT_SERIALIZED_CTL,
			CERT_QUERY_CONTENT_SERIALIZED_CRL,
			CERT_QUERY_CONTENT_PKCS7_SIGNED,
			CERT_QUERY_CONTENT_PKCS7_UNSIGNED,
			CERT_QUERY_CONTENT_PKCS7_SIGNED_EMBED,
			CERT_QUERY_CONTENT_PKCS10,
			CERT_QUERY_CONTENT_PFX,
			CERT_QUERY_CONTENT_CERT_PAIR,
			CERT_QUERY_CONTENT_PFX_AND_LOAD
		}

		internal struct CRYPT_ALGORITHM_IDENTIFIER
		{
			internal nint pszObjId;

			internal DATA_BLOB Parameters;
		}

		internal struct CRYPT_BIT_BLOB
		{
			internal int cbData;

			internal nint pbData;

			internal int cUnusedBits;

			internal byte[] ToByteArray()
			{
				int num = cbData;
				byte[] array = new byte[num];
				Marshal.Copy(pbData, array, 0, num);
				return array;
			}
		}

		internal struct CRYPT_KEY_PROV_INFO
		{
			internal unsafe char* pwszContainerName;

			internal unsafe char* pwszProvName;

			internal int dwProvType;

			internal CryptAcquireContextFlags dwFlags;

			internal int cProvParam;

			internal nint rgProvParam;

			internal int dwKeySpec;
		}

		[Flags]
		internal enum CryptAcquireCertificatePrivateKeyFlags
		{
			CRYPT_ACQUIRE_CACHE_FLAG = 1,
			CRYPT_ACQUIRE_USE_PROV_INFO_FLAG = 2,
			CRYPT_ACQUIRE_COMPARE_KEY_FLAG = 4,
			CRYPT_ACQUIRE_NO_HEALING = 8,
			CRYPT_ACQUIRE_SILENT_FLAG = 0x40,
			CRYPT_ACQUIRE_WINDOW_HANDLE_FLAG = 0x80,
			CRYPT_ACQUIRE_NCRYPT_KEY_FLAGS_MASK = 0x70000,
			CRYPT_ACQUIRE_ALLOW_NCRYPT_KEY_FLAG = 0x10000,
			CRYPT_ACQUIRE_PREFER_NCRYPT_KEY_FLAG = 0x20000,
			CRYPT_ACQUIRE_ONLY_NCRYPT_KEY_FLAG = 0x40000
		}

		[Flags]
		internal enum CryptAcquireContextFlags
		{
			CRYPT_DELETEKEYSET = 0x10,
			CRYPT_MACHINE_KEYSET = 0x20,
			None = 0
		}

		[Flags]
		internal enum CryptDecodeObjectFlags
		{
			None = 0
		}

		[Flags]
		internal enum CryptImportPublicKeyInfoFlags
		{
			NONE = 0,
			CRYPT_OID_INFO_PUBKEY_ENCRYPT_KEY_FLAG = 0x40000000
		}

		internal enum CryptKeySpec
		{
			AT_KEYEXCHANGE = 1,
			AT_SIGNATURE = 2,
			CERT_NCRYPT_KEY_SPEC = -1
		}

		internal enum CryptMsgParamType
		{
			CMSG_TYPE_PARAM = 1,
			CMSG_CONTENT_PARAM = 2,
			CMSG_BARE_CONTENT_PARAM = 3,
			CMSG_INNER_CONTENT_TYPE_PARAM = 4,
			CMSG_SIGNER_COUNT_PARAM = 5,
			CMSG_SIGNER_INFO_PARAM = 6,
			CMSG_SIGNER_CERT_INFO_PARAM = 7,
			CMSG_SIGNER_HASH_ALGORITHM_PARAM = 8,
			CMSG_SIGNER_AUTH_ATTR_PARAM = 9,
			CMSG_SIGNER_UNAUTH_ATTR_PARAM = 10,
			CMSG_CERT_COUNT_PARAM = 11,
			CMSG_CERT_PARAM = 12,
			CMSG_CRL_COUNT_PARAM = 13,
			CMSG_CRL_PARAM = 14,
			CMSG_ENVELOPE_ALGORITHM_PARAM = 15,
			CMSG_RECIPIENT_COUNT_PARAM = 17,
			CMSG_RECIPIENT_INDEX_PARAM = 18,
			CMSG_RECIPIENT_INFO_PARAM = 19,
			CMSG_HASH_ALGORITHM_PARAM = 20,
			CMSG_HASH_DATA_PARAM = 21,
			CMSG_COMPUTED_HASH_PARAM = 22,
			CMSG_ENCRYPT_PARAM = 26,
			CMSG_ENCRYPTED_DIGEST = 27,
			CMSG_ENCODED_SIGNER = 28,
			CMSG_ENCODED_MESSAGE = 29,
			CMSG_VERSION_PARAM = 30,
			CMSG_ATTR_CERT_COUNT_PARAM = 31,
			CMSG_ATTR_CERT_PARAM = 32,
			CMSG_CMS_RECIPIENT_COUNT_PARAM = 33,
			CMSG_CMS_RECIPIENT_INDEX_PARAM = 34,
			CMSG_CMS_RECIPIENT_ENCRYPTED_KEY_INDEX_PARAM = 35,
			CMSG_CMS_RECIPIENT_INFO_PARAM = 36,
			CMSG_UNPROTECTED_ATTR_PARAM = 37,
			CMSG_SIGNER_CERT_ID_PARAM = 38,
			CMSG_CMS_SIGNER_INFO_PARAM = 39
		}

		internal enum CertQueryObjectType
		{
			CERT_QUERY_OBJECT_FILE = 1,
			CERT_QUERY_OBJECT_BLOB
		}

		internal struct DATA_BLOB
		{
			internal uint cbData;

			internal nint pbData;

			internal DATA_BLOB(nint handle, uint size)
			{
				cbData = size;
				pbData = handle;
			}

			internal byte[] ToByteArray()
			{
				if (cbData == 0)
				{
					return Array.Empty<byte>();
				}
				byte[] array = new byte[cbData];
				Marshal.Copy(pbData, array, 0, (int)cbData);
				return array;
			}

			internal unsafe ReadOnlySpan<byte> DangerousAsSpan()
			{
				return new ReadOnlySpan<byte>((void*)pbData, (int)cbData);
			}
		}

		[Flags]
		internal enum ExpectedContentTypeFlags
		{
			CERT_QUERY_CONTENT_FLAG_CERT = 2,
			CERT_QUERY_CONTENT_FLAG_CTL = 4,
			CERT_QUERY_CONTENT_FLAG_CRL = 8,
			CERT_QUERY_CONTENT_FLAG_SERIALIZED_STORE = 0x10,
			CERT_QUERY_CONTENT_FLAG_SERIALIZED_CERT = 0x20,
			CERT_QUERY_CONTENT_FLAG_SERIALIZED_CTL = 0x40,
			CERT_QUERY_CONTENT_FLAG_SERIALIZED_CRL = 0x80,
			CERT_QUERY_CONTENT_FLAG_PKCS7_SIGNED = 0x100,
			CERT_QUERY_CONTENT_FLAG_PKCS7_UNSIGNED = 0x200,
			CERT_QUERY_CONTENT_FLAG_PKCS7_SIGNED_EMBED = 0x400,
			CERT_QUERY_CONTENT_FLAG_PKCS10 = 0x800,
			CERT_QUERY_CONTENT_FLAG_PFX = 0x1000,
			CERT_QUERY_CONTENT_FLAG_CERT_PAIR = 0x2000,
			CERT_QUERY_CONTENT_FLAG_PFX_AND_LOAD = 0x4000,
			CERT_QUERY_CONTENT_FLAG_ALL = CERT_QUERY_CONTENT_FLAG_CERT | CERT_QUERY_CONTENT_FLAG_CTL | CERT_QUERY_CONTENT_FLAG_CRL | CERT_QUERY_CONTENT_FLAG_SERIALIZED_STORE | CERT_QUERY_CONTENT_FLAG_SERIALIZED_CERT | CERT_QUERY_CONTENT_FLAG_SERIALIZED_CTL | CERT_QUERY_CONTENT_FLAG_SERIALIZED_CRL | CERT_QUERY_CONTENT_FLAG_PKCS7_SIGNED | CERT_QUERY_CONTENT_FLAG_PKCS7_UNSIGNED | CERT_QUERY_CONTENT_FLAG_PKCS7_SIGNED_EMBED | CERT_QUERY_CONTENT_FLAG_PKCS10 | CERT_QUERY_CONTENT_FLAG_PFX | CERT_QUERY_CONTENT_FLAG_CERT_PAIR
		}

		[Flags]
		internal enum ExpectedFormatTypeFlags
		{
			CERT_QUERY_FORMAT_FLAG_BINARY = 2,
			CERT_QUERY_FORMAT_FLAG_BASE64_ENCODED = 4,
			CERT_QUERY_FORMAT_FLAG_ASN_ASCII_HEX_ENCODED = 8,
			CERT_QUERY_FORMAT_FLAG_ALL = CERT_QUERY_FORMAT_FLAG_BINARY | CERT_QUERY_FORMAT_FLAG_BASE64_ENCODED | CERT_QUERY_FORMAT_FLAG_ASN_ASCII_HEX_ENCODED
		}

		internal struct CRYPT_OID_INFO
		{
			public int cbSize;

			public nint pszOID;

			public nint pwszName;

			public OidGroup dwGroupId;

			public int AlgId;

			public int cbData;

			public nint pbData;

			public string OID => Marshal.PtrToStringAnsi(pszOID);

			public string Name => Marshal.PtrToStringUni(pwszName);
		}

		internal enum CryptOidInfoKeyType
		{
			CRYPT_OID_INFO_OID_KEY = 1,
			CRYPT_OID_INFO_NAME_KEY,
			CRYPT_OID_INFO_ALGID_KEY,
			CRYPT_OID_INFO_SIGN_KEY,
			CRYPT_OID_INFO_CNG_ALGID_KEY,
			CRYPT_OID_INFO_CNG_SIGN_KEY
		}

		internal enum FormatType
		{
			CERT_QUERY_FORMAT_BINARY = 1,
			CERT_QUERY_FORMAT_BASE64_ENCODED,
			CERT_QUERY_FORMAT_ASN_ASCII_HEX_ENCODED
		}

		[Flags]
		internal enum MsgEncodingType
		{
			PKCS_7_ASN_ENCODING = 0x10000,
			X509_ASN_ENCODING = 1,
			All = PKCS_7_ASN_ENCODING | X509_ASN_ENCODING
		}

		[Flags]
		internal enum PfxCertStoreFlags
		{
			CRYPT_EXPORTABLE = 1,
			CRYPT_USER_PROTECTED = 2,
			CRYPT_MACHINE_KEYSET = 0x20,
			CRYPT_USER_KEYSET = 0x1000,
			PKCS12_PREFER_CNG_KSP = 0x100,
			PKCS12_ALWAYS_CNG_KSP = 0x200,
			PKCS12_ALLOW_OVERWRITE_KEY = 0x4000,
			PKCS12_NO_PERSIST_KEY = 0x8000,
			PKCS12_INCLUDE_EXTENDED_PROPERTIES = 0x10,
			None = 0
		}

		[Flags]
		internal enum PFXExportFlags
		{
			REPORT_NO_PRIVATE_KEY = 1,
			REPORT_NOT_ABLE_TO_EXPORT_PRIVATE_KEY = 2,
			EXPORT_PRIVATE_KEYS = 4,
			None = 0
		}

		[Flags]
		public enum X509KeyUsageFlags
		{
			None = 0,
			EncipherOnly = 1,
			CrlSign = 2,
			KeyCertSign = 4,
			KeyAgreement = 8,
			DataEncipherment = 0x10,
			KeyEncipherment = 0x20,
			NonRepudiation = 0x40,
			DigitalSignature = 0x80,
			DecipherOnly = 0x8000
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertAddCertificateContextToStore(SafeCertStoreHandle hCertStore, SafeCertContextHandle pCertContext, CertStoreAddDisposition dwAddDisposition, nint ppStoreContext)
		{
			nint num = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				managedToUnmanagedIn2.FromManaged(hCertStore);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _hCertStore_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_hCertStore_native, num, dwAddDisposition, ppStoreContext);
				lastSystemError = Marshal.GetLastSystemError();
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertAddCertificateContextToStore", ExactSpelling = true)]
			static extern int __PInvoke(nint __hCertStore_native, nint __pCertContext_native, CertStoreAddDisposition __dwAddDisposition_native, nint __ppStoreContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertAddCertificateLinkToStore(SafeCertStoreHandle hCertStore, SafeCertContextHandle pCertContext, CertStoreAddDisposition dwAddDisposition, nint ppStoreContext)
		{
			nint num = 0;
			bool result = false;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				managedToUnmanagedIn2.FromManaged(hCertStore);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _hCertStore_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_hCertStore_native, num, dwAddDisposition, ppStoreContext);
				lastSystemError = Marshal.GetLastSystemError();
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertAddCertificateLinkToStore", ExactSpelling = true)]
			static extern int __PInvoke(nint __hCertStore_native, nint __pCertContext_native, CertStoreAddDisposition __dwAddDisposition_native, nint __ppStoreContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertCloseStore(nint hCertStore, uint dwFlags)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hCertStore, dwFlags);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertCloseStore", ExactSpelling = true)]
			static extern int __PInvoke(nint __hCertStore_native, uint __dwFlags_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertControlStore(SafeCertStoreHandle hCertStore, CertControlStoreFlags dwFlags, CertControlStoreType dwControlType, nint pvCtrlPara)
		{
			bool result = false;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCertStore);
				nint _hCertStore_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hCertStore_native, dwFlags, dwControlType, pvCtrlPara);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertControlStore", ExactSpelling = true)]
			static extern int __PInvoke(nint __hCertStore_native, CertControlStoreFlags __dwFlags_native, CertControlStoreType __dwControlType_native, nint __pvCtrlPara_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertCreateCertificateChainEngine(ref CERT_CHAIN_ENGINE_CONFIG pConfig, out SafeChainEngineHandle hChainEngineHandle)
		{
			bool flag = false;
			hChainEngineHandle = null;
			nint value = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeChainEngineHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeChainEngineHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (CERT_CHAIN_ENGINE_CONFIG* _pConfig_native = &pConfig)
				{
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_pConfig_native, &value);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				hChainEngineHandle = managedToUnmanagedOut.ToManaged();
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
			[DllImport("crypt32.dll", EntryPoint = "CertCreateCertificateChainEngine", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CERT_CHAIN_ENGINE_CONFIG* __pConfig_native, nint* __hChainEngineHandle_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertDeleteCertificateFromStore(CERT_CONTEXT* pCertContext)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(pCertContext);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertDeleteCertificateFromStore", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CERT_CONTEXT* __pCertContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeX509ChainHandle CertDuplicateCertificateChain(nint pChainContext)
		{
			bool flag = false;
			SafeX509ChainHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeX509ChainHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeX509ChainHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(pChainContext);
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
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertDuplicateCertificateChain", ExactSpelling = true)]
			static extern nint __PInvoke(nint __pChainContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeCertContextHandle CertDuplicateCertificateContext(nint pCertContext)
		{
			bool flag = false;
			SafeCertContextHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(pCertContext);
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
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertDuplicateCertificateContext", ExactSpelling = true)]
			static extern nint __PInvoke(nint __pCertContext_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CertDuplicateCertificateContext", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeCertContextHandleWithKeyContainerDeletion CertDuplicateCertificateContextWithKeyContainerDeletion(nint pCertContext)
		{
			bool flag = false;
			SafeCertContextHandleWithKeyContainerDeletion result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeCertContextHandleWithKeyContainerDeletion>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertContextHandleWithKeyContainerDeletion>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(pCertContext);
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
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertDuplicateCertificateContext", ExactSpelling = true)]
			static extern nint __PInvoke(nint __pCertContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeCertStoreHandle CertDuplicateStore(nint hCertStore)
		{
			bool flag = false;
			SafeCertStoreHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(hCertStore);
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
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertDuplicateStore", ExactSpelling = true)]
			static extern nint __PInvoke(nint __hCertStore_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static CERT_CONTEXT* CertEnumCertificatesInStore(SafeCertStoreHandle hCertStore, CERT_CONTEXT* pPrevCertContext)
		{
			CERT_CONTEXT* result = default;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCertStore);
				nint _hCertStore_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_hCertStore_native, pPrevCertContext);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertEnumCertificatesInStore", ExactSpelling = true)]
			unsafe static extern CERT_CONTEXT* __PInvoke(nint __hCertStore_native, CERT_CONTEXT* __pPrevCertContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeCertContextHandle CertFindCertificateInStore(SafeCertStoreHandle hCertStore, CertEncodingType dwCertEncodingType, CertFindFlags dwFindFlags, CertFindType dwFindType, void* pvFindPara, CERT_CONTEXT* pPrevCertContext)
		{
			bool flag = false;
			SafeCertContextHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCertStore);
				nint _hCertStore_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				num = __PInvoke(_hCertStore_native, dwCertEncodingType, dwFindFlags, dwFindType, pvFindPara, pPrevCertContext);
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
			[DllImport("crypt32.dll", EntryPoint = "CertFindCertificateInStore", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __hCertStore_native, CertEncodingType __dwCertEncodingType_native, CertFindFlags __dwFindFlags_native, CertFindType __dwFindType_native, void* __pvFindPara_native, CERT_CONTEXT* __pPrevCertContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static CERT_EXTENSION* CertFindExtension([MarshalAs(UnmanagedType.LPStr)] string pszObjId, int cExtensions, nint rgExtensions)
		{
			CERT_EXTENSION* result = default;
			scoped AnsiStringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				Span<byte> buffer = stackalloc byte[AnsiStringMarshaller.ManagedToUnmanagedIn.BufferSize];
				managedToUnmanagedIn.FromManaged(pszObjId, buffer);
				byte* _pszObjId_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_pszObjId_native, cExtensions, rgExtensions);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertFindExtension", ExactSpelling = true)]
			unsafe static extern CERT_EXTENSION* __PInvoke(byte* __pszObjId_native, int __cExtensions_native, nint __rgExtensions_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static void CertFreeCertificateChain(nint pChainContext)
		{
			Marshal.SetLastSystemError(0);
			__PInvoke(pChainContext);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			[DllImport("crypt32.dll", EntryPoint = "CertFreeCertificateChain", ExactSpelling = true)]
			static extern void __PInvoke(nint __pChainContext_native);
		}

		[DllImport("crypt32.dll", ExactSpelling = true)]
		[LibraryImport("crypt32.dll")]
		internal static extern void CertFreeCertificateChainEngine(nint hChainEngine);

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateChain(nint hChainEngine, SafeCertContextHandle pCertContext, FILETIME* pTime, SafeCertStoreHandle hStore, ref CERT_CHAIN_PARA pChainPara, CertChainFlags dwFlags, nint pvReserved, out SafeX509ChainHandle ppChainContext)
		{
			bool flag = false;
			ppChainContext = null;
			nint num = 0;
			nint num2 = 0;
			nint value = 0;
			bool result = false;
			int num3 = 0;
			SafeHandleMarshaller<SafeX509ChainHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeX509ChainHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hStore);
				managedToUnmanagedIn2.FromManaged(pCertContext);
				fixed (CERT_CHAIN_PARA* _pChainPara_native = &pChainPara)
				{
					num2 = managedToUnmanagedIn.ToUnmanaged();
					num = managedToUnmanagedIn2.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num3 = __PInvoke(hChainEngine, num, pTime, num2, _pChainPara_native, dwFlags, pvReserved, &value);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num3 != 0;
				ppChainContext = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateChain", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hChainEngine_native, nint __pCertContext_native, FILETIME* __pTime_native, nint __hStore_native, CERT_CHAIN_PARA* __pChainPara_native, CertChainFlags __dwFlags_native, nint __pvReserved_native, nint* __ppChainContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, byte[] pvData, ref int pcbData)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (int* _pcbData_native = &pcbData)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pvData))
					{
						void* _pvData_native = ptr;
						nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_pCertContext_native, dwPropId, (byte*)_pvData_native, _pcbData_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, byte* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true, EntryPoint = "CertGetCertificateContextProperty")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateContextPropertyPtr(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, byte* pvData, ref int pcbData)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (int* _pcbData_native = &pcbData)
				{
					nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_pCertContext_native, dwPropId, pvData, _pcbData_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, byte* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, out nint pvData, ref int pcbData)
		{
			pvData = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (int* _pcbData_native = &pcbData)
				{
					fixed (nint* _pvData_native = &pvData)
					{
						nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_pCertContext_native, dwPropId, _pvData_native, _pcbData_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, nint* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, out DATA_BLOB pvData, ref int pcbData)
		{
			pvData = default;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (int* _pcbData_native = &pcbData)
				{
					fixed (DATA_BLOB* _pvData_native = &pvData)
					{
						nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_pCertContext_native, dwPropId, _pvData_native, _pcbData_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, DATA_BLOB* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetCertificateContextPropertyString(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, byte* pvData, ref uint pcbData)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (uint* _pcbData_native = &pcbData)
				{
					nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_pCertContext_native, dwPropId, pvData, _pcbData_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, byte* __pvData_native, uint* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetIntendedKeyUsage(CertEncodingType dwCertEncodingType, CERT_INFO* pCertInfo, out X509KeyUsageFlags pbKeyUsage, int cbKeyUsage)
		{
			pbKeyUsage = X509KeyUsageFlags.None;
			int num;
			int lastSystemError;
			fixed (X509KeyUsageFlags* _pbKeyUsage_native = &pbKeyUsage)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(dwCertEncodingType, pCertInfo, _pbKeyUsage_native, cbKeyUsage);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetIntendedKeyUsage", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, CERT_INFO* __pCertInfo_native, X509KeyUsageFlags* __pbKeyUsage_native, int __cbKeyUsage_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CertGetNameStringW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CertGetNameString(SafeCertContextHandle pCertContext, CertNameType dwType, CertNameFlags dwFlags, in CertNameStringType pvTypePara, char* pszNameString, int cchNameString)
		{
			int result = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (CertNameStringType* _pvTypePara_native = &pvTypePara)
				{
					nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_pCertContext_native, dwType, dwFlags, _pvTypePara_native, pszNameString, cchNameString);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetNameStringW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertNameType __dwType_native, CertNameFlags __dwFlags_native, CertNameStringType* __pvTypePara_native, char* __pszNameString_native, int __cchNameString_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertGetValidUsages(int cCerts, ref SafeCertContextHandle rghCerts, out int cNumOIDs, void* rghOIDs, ref int pcbOIDs)
		{
			bool flag = false;
			cNumOIDs = 0;
			nint value = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedRef managedToUnmanagedRef = new SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedRef();
			int lastSystemError;
			try
			{
				managedToUnmanagedRef.FromManaged(rghCerts);
				fixed (int* _pcbOIDs_native = &pcbOIDs)
				{
					fixed (int* _cNumOIDs_native = &cNumOIDs)
					{
						value = managedToUnmanagedRef.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(cCerts, &value, _cNumOIDs_native, rghOIDs, _pcbOIDs_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				flag = true;
				managedToUnmanagedRef.OnInvoked();
				managedToUnmanagedRef.FromUnmanaged(value);
				result = num != 0;
			}
			finally
			{
				if (flag)
				{
					rghCerts = managedToUnmanagedRef.ToManagedFinally();
				}
				managedToUnmanagedRef.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertGetValidUsages", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __cCerts_native, nint* __rghCerts_native, int* __cNumOIDs_native, void* __rghOIDs_native, int* __pcbOIDs_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertFreeCertificateContext(nint pCertContext)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(pCertContext);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertFreeCertificateContext", ExactSpelling = true)]
			static extern int __PInvoke(nint __pCertContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertVerifyCertificateChainPolicy(nint pszPolicyOID, SafeX509ChainHandle pChainContext, ref CERT_CHAIN_POLICY_PARA pPolicyPara, ref CERT_CHAIN_POLICY_STATUS pPolicyStatus)
		{
			nint num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafeX509ChainHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pChainContext);
				fixed (CERT_CHAIN_POLICY_STATUS* _pPolicyStatus_native = &pPolicyStatus)
				{
					fixed (CERT_CHAIN_POLICY_PARA* _pPolicyPara_native = &pPolicyPara)
					{
						num = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num2 = __PInvoke(pszPolicyOID, num, _pPolicyPara_native, _pPolicyStatus_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertVerifyCertificateChainPolicy", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pszPolicyOID_native, nint __pChainContext_native, CERT_CHAIN_POLICY_PARA* __pPolicyPara_native, CERT_CHAIN_POLICY_STATUS* __pPolicyStatus_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CertNameToStrW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CertNameToStr(int dwCertEncodingType, void* pName, int dwStrType, char* psz, int csz)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(dwCertEncodingType, pName, dwStrType, psz, csz);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertNameToStrW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __dwCertEncodingType_native, void* __pName_native, int __dwStrType_native, char* __psz_native, int __csz_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeCertStoreHandle CertOpenStore(nint lpszStoreProvider, CertEncodingType dwMsgAndCertEncodingType, nint hCryptProv, CertStoreFlags dwFlags, [MarshalAs(UnmanagedType.LPWStr)] string pvPara)
		{
			bool flag = false;
			SafeCertStoreHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pvPara))
				{
					void* _pvPara_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(lpszStoreProvider, dwMsgAndCertEncodingType, hCryptProv, dwFlags, (ushort*)_pvPara_native);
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
			[DllImport("crypt32.dll", EntryPoint = "CertOpenStore", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __lpszStoreProvider_native, CertEncodingType __dwMsgAndCertEncodingType_native, nint __hCryptProv_native, CertStoreFlags __dwFlags_native, ushort* __pvPara_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CertSaveStore(SafeCertStoreHandle hCertStore, CertEncodingType dwMsgAndCertEncodingType, CertStoreSaveAs dwSaveAs, CertStoreSaveTo dwSaveTo, ref DATA_BLOB pvSaveToPara, int dwFlags)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCertStore);
				fixed (DATA_BLOB* _pvSaveToPara_native = &pvSaveToPara)
				{
					nint _hCertStore_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hCertStore_native, dwMsgAndCertEncodingType, dwSaveAs, dwSaveTo, _pvSaveToPara_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertSaveStore", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hCertStore_native, CertEncodingType __dwMsgAndCertEncodingType_native, CertStoreSaveAs __dwSaveAs_native, CertStoreSaveTo __dwSaveTo_native, DATA_BLOB* __pvSaveToPara_native, int __dwFlags_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertSerializeCertificateStoreElement(SafeCertContextHandle pCertContext, int dwFlags, byte[] pbElement, ref int pcbElement)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				fixed (int* _pcbElement_native = &pcbElement)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbElement))
					{
						void* _pbElement_native = ptr;
						nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_pCertContext_native, dwFlags, (byte*)_pbElement_native, _pcbElement_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertSerializeCertificateStoreElement", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, int __dwFlags_native, byte* __pbElement_native, int* __pcbElement_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertSetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, CertSetPropertyFlags dwFlags, CRYPT_KEY_PROV_INFO* pvData)
		{
			bool result = false;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_pCertContext_native, dwPropId, dwFlags, pvData);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertSetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, CertSetPropertyFlags __dwFlags_native, CRYPT_KEY_PROV_INFO* __pvData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertSetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, CertSetPropertyFlags dwFlags, DATA_BLOB* pvData)
		{
			bool result = false;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCertContext);
				nint _pCertContext_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_pCertContext_native, dwPropId, dwFlags, pvData);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertSetCertificateContextProperty", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, CertSetPropertyFlags __dwFlags_native, DATA_BLOB* __pvData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CertSetCertificateContextProperty(SafeCertContextHandle pCertContext, CertContextPropId dwPropId, CertSetPropertyFlags dwFlags, SafeNCryptKeyHandle keyHandle)
		{
			nint num = 0;
			bool result = false;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(keyHandle);
				managedToUnmanagedIn2.FromManaged(pCertContext);
				num = managedToUnmanagedIn.ToUnmanaged();
				nint _pCertContext_native = managedToUnmanagedIn2.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num2 = __PInvoke(_pCertContext_native, dwPropId, dwFlags, num);
				lastSystemError = Marshal.GetLastSystemError();
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertSetCertificateContextProperty", ExactSpelling = true)]
			static extern int __PInvoke(nint __pCertContext_native, CertContextPropId __dwPropId_native, CertSetPropertyFlags __dwFlags_native, nint __keyHandle_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CertStrToNameW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CertStrToName(CertEncodingType dwCertEncodingType, string pszX500, CertNameStrTypeAndFlags dwStrType, nint pvReserved, byte[] pbEncoded, ref int pcbEncoded, nint ppszError)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbEncoded_native = &pcbEncoded)
			{
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbEncoded))
				{
					void* _pbEncoded_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pszX500))
					{
						void* _pszX500_native = ptr2;
						Marshal.SetLastSystemError(0);
						num = __PInvoke(dwCertEncodingType, (ushort*)_pszX500_native, dwStrType, pvReserved, (byte*)_pbEncoded_native, _pcbEncoded_native, ppszError);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertStrToNameW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, ushort* __pszX500_native, CertNameStrTypeAndFlags __dwStrType_native, nint __pvReserved_native, byte* __pbEncoded_native, int* __pcbEncoded_native, nint __ppszError_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CertVerifyTimeValidity(ref FILETIME pTimeToVerify, CERT_INFO* pCertInfo)
		{
			int result;
			int lastSystemError;
			fixed (FILETIME* _pTimeToVerify_native = &pTimeToVerify)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_pTimeToVerify_native, pCertInfo);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CertVerifyTimeValidity", ExactSpelling = true)]
			unsafe static extern int __PInvoke(FILETIME* __pTimeToVerify_native, CERT_INFO* __pCertInfo_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool CryptAcquireCertificatePrivateKey(SafeCertContextHandle pCert, CryptAcquireCertificatePrivateKeyFlags dwFlags, nint pvParameters, out SafeNCryptKeyHandle phCryptProvOrNCryptKey, out CryptKeySpec pdwKeySpec, [MarshalAs(UnmanagedType.Bool)] out bool pfCallerFreeProvOrNCryptKey)
		{
			bool flag = false;
			phCryptProvOrNCryptKey = null;
			pdwKeySpec = (CryptKeySpec)0;
			pfCallerFreeProvOrNCryptKey = false;
			nint value = 0;
			int num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pCert);
				fixed (CryptKeySpec* _pdwKeySpec_native = &pdwKeySpec)
				{
					nint _pCert_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num2 = __PInvoke(_pCert_native, dwFlags, pvParameters, &value, _pdwKeySpec_native, &num);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num2 != 0;
				pfCallerFreeProvOrNCryptKey = num != 0;
				phCryptProvOrNCryptKey = managedToUnmanagedOut.ToManaged();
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
			[DllImport("crypt32.dll", EntryPoint = "CryptAcquireCertificatePrivateKey", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __pCert_native, CryptAcquireCertificatePrivateKeyFlags __dwFlags_native, nint __pvParameters_native, nint* __phCryptProvOrNCryptKey_native, CryptKeySpec* __pdwKeySpec_native, int* __pfCallerFreeProvOrNCryptKey_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CryptDecodeObject", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptDecodeObjectPointer(CertEncodingType dwCertEncodingType, nint lpszStructType, byte[] pbEncoded, int cbEncoded, CryptDecodeObjectFlags dwFlags, void* pvStructInfo, ref int pcbStructInfo)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbStructInfo_native = &pcbStructInfo)
			{
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbEncoded))
				{
					void* _pbEncoded_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwCertEncodingType, lpszStructType, (byte*)_pbEncoded_native, cbEncoded, dwFlags, pvStructInfo, _pcbStructInfo_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptDecodeObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, nint __lpszStructType_native, byte* __pbEncoded_native, int __cbEncoded_native, CryptDecodeObjectFlags __dwFlags_native, void* __pvStructInfo_native, int* __pcbStructInfo_native);
		}

		[LibraryImport("crypt32.dll", EntryPoint = "CryptDecodeObject", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptDecodeObjectPointer(CertEncodingType dwCertEncodingType, nint lpszStructType, byte* pbEncoded, int cbEncoded, CryptDecodeObjectFlags dwFlags, void* pvStructInfo, ref int pcbStructInfo)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbStructInfo_native = &pcbStructInfo)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(dwCertEncodingType, lpszStructType, pbEncoded, cbEncoded, dwFlags, pvStructInfo, _pcbStructInfo_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptDecodeObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, nint __lpszStructType_native, byte* __pbEncoded_native, int __cbEncoded_native, CryptDecodeObjectFlags __dwFlags_native, void* __pvStructInfo_native, int* __pcbStructInfo_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptEncodeObject(CertEncodingType dwCertEncodingType, nint lpszStructType, void* pvStructInfo, byte[] pbEncoded, ref int pcbEncoded)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbEncoded_native = &pcbEncoded)
			{
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbEncoded))
				{
					void* _pbEncoded_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwCertEncodingType, lpszStructType, pvStructInfo, (byte*)_pbEncoded_native, _pcbEncoded_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptEncodeObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, nint __lpszStructType_native, void* __pvStructInfo_native, byte* __pbEncoded_native, int* __pcbEncoded_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptEncodeObject(CertEncodingType dwCertEncodingType, [MarshalAs(UnmanagedType.LPStr)] string lpszStructType, void* pvStructInfo, byte[] pbEncoded, ref int pcbEncoded)
		{
			byte* ptr = default;
			bool result = false;
			int num = 0;
			scoped AnsiStringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				Span<byte> buffer = stackalloc byte[AnsiStringMarshaller.ManagedToUnmanagedIn.BufferSize];
				managedToUnmanagedIn.FromManaged(lpszStructType, buffer);
				fixed (int* _pcbEncoded_native = &pcbEncoded)
				{
					fixed (byte* ptr2 = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbEncoded))
					{
						void* _pbEncoded_native = ptr2;
						ptr = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(dwCertEncodingType, ptr, pvStructInfo, (byte*)_pbEncoded_native, _pcbEncoded_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptEncodeObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, byte* __lpszStructType_native, void* __pvStructInfo_native, byte* __pbEncoded_native, int* __pcbEncoded_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptFormatObject(int dwCertEncodingType, int dwFormatType, int dwFormatStrType, nint pFormatStruct, byte* lpszStructType, byte[] pbEncoded, int cbEncoded, void* pbFormat, ref int pcbFormat)
		{
			int num;
			int lastSystemError;
			fixed (int* _pcbFormat_native = &pcbFormat)
			{
				fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbEncoded))
				{
					void* _pbEncoded_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwCertEncodingType, dwFormatType, dwFormatStrType, pFormatStruct, lpszStructType, (byte*)_pbEncoded_native, cbEncoded, pbFormat, _pcbFormat_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptFormatObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __dwCertEncodingType_native, int __dwFormatType_native, int __dwFormatStrType_native, nint __pFormatStruct_native, byte* __lpszStructType_native, byte* __pbEncoded_native, int __cbEncoded_native, void* __pbFormat_native, int* __pcbFormat_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptImportPublicKeyInfoEx2(CertEncodingType dwCertEncodingType, CERT_PUBLIC_KEY_INFO* pInfo, CryptImportPublicKeyInfoFlags dwFlags, void* pvAuxInfo, out SafeBCryptKeyHandle phKey)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeBCryptKeyHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(dwCertEncodingType, pInfo, dwFlags, pvAuxInfo, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				phKey = managedToUnmanagedOut.ToManaged();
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
			[DllImport("crypt32.dll", EntryPoint = "CryptImportPublicKeyInfoEx2", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertEncodingType __dwCertEncodingType_native, CERT_PUBLIC_KEY_INFO* __pInfo_native, CryptImportPublicKeyInfoFlags __dwFlags_native, void* __pvAuxInfo_native, nint* __phKey_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CryptMsgClose(nint hCryptMsg)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hCryptMsg);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptMsgClose", ExactSpelling = true)]
			static extern int __PInvoke(nint __hCryptMsg_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptMsgGetParam(SafeCryptMsgHandle hCryptMsg, CryptMsgParamType dwParamType, int dwIndex, out int pvData, ref int pcbData)
		{
			pvData = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCryptMsgHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCryptMsg);
				fixed (int* _pcbData_native = &pcbData)
				{
					fixed (int* _pvData_native = &pvData)
					{
						nint _hCryptMsg_native = managedToUnmanagedIn.ToUnmanaged();
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_hCryptMsg_native, dwParamType, dwIndex, _pvData_native, _pcbData_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptMsgGetParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hCryptMsg_native, CryptMsgParamType __dwParamType_native, int __dwIndex_native, int* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptMsgGetParam(SafeCryptMsgHandle hCryptMsg, CryptMsgParamType dwParamType, int dwIndex, byte* pvData, ref int pcbData)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCryptMsgHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hCryptMsg);
				fixed (int* _pcbData_native = &pcbData)
				{
					nint _hCryptMsg_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hCryptMsg_native, dwParamType, dwIndex, pvData, _pcbData_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptMsgGetParam", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hCryptMsg_native, CryptMsgParamType __dwParamType_native, int __dwIndex_native, byte* __pvData_native, int* __pcbData_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptQueryObject(CertQueryObjectType dwObjectType, void* pvObject, ExpectedContentTypeFlags dwExpectedContentTypeFlags, ExpectedFormatTypeFlags dwExpectedFormatTypeFlags, int dwFlags, out CertEncodingType pdwMsgAndCertEncodingType, out ContentType pdwContentType, out FormatType pdwFormatType, out SafeCertStoreHandle phCertStore, out SafeCryptMsgHandle phMsg, out SafeCertContextHandle ppvContext)
		{
			bool flag = false;
			pdwMsgAndCertEncodingType = (CertEncodingType)0;
			pdwContentType = (ContentType)0;
			pdwFormatType = (FormatType)0;
			phCertStore = null;
			phMsg = null;
			ppvContext = null;
			nint value = 0;
			nint value2 = 0;
			nint value3 = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCryptMsgHandle>.ManagedToUnmanagedOut managedToUnmanagedOut2 = new SafeHandleMarshaller<SafeCryptMsgHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut managedToUnmanagedOut3 = new SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (FormatType* _pdwFormatType_native = &pdwFormatType)
				{
					fixed (ContentType* _pdwContentType_native = &pdwContentType)
					{
						fixed (CertEncodingType* _pdwMsgAndCertEncodingType_native = &pdwMsgAndCertEncodingType)
						{
							Marshal.SetLastSystemError(0);
							num = __PInvoke(dwObjectType, pvObject, dwExpectedContentTypeFlags, dwExpectedFormatTypeFlags, dwFlags, _pdwMsgAndCertEncodingType_native, _pdwContentType_native, _pdwFormatType_native, &value, &value2, &value3);
							lastSystemError = Marshal.GetLastSystemError();
						}
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value3);
				managedToUnmanagedOut2.FromUnmanaged(value2);
				managedToUnmanagedOut3.FromUnmanaged(value);
				result = num != 0;
				ppvContext = managedToUnmanagedOut.ToManaged();
				phMsg = managedToUnmanagedOut2.ToManaged();
				phCertStore = managedToUnmanagedOut3.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
					managedToUnmanagedOut2.Free();
					managedToUnmanagedOut3.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptQueryObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertQueryObjectType __dwObjectType_native, void* __pvObject_native, ExpectedContentTypeFlags __dwExpectedContentTypeFlags_native, ExpectedFormatTypeFlags __dwExpectedFormatTypeFlags_native, int __dwFlags_native, CertEncodingType* __pdwMsgAndCertEncodingType_native, ContentType* __pdwContentType_native, FormatType* __pdwFormatType_native, nint* __phCertStore_native, nint* __phMsg_native, nint* __ppvContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptQueryObject(CertQueryObjectType dwObjectType, void* pvObject, ExpectedContentTypeFlags dwExpectedContentTypeFlags, ExpectedFormatTypeFlags dwExpectedFormatTypeFlags, int dwFlags, nint pdwMsgAndCertEncodingType, out ContentType pdwContentType, nint pdwFormatType, nint phCertStore, nint phMsg, nint ppvContext)
		{
			pdwContentType = (ContentType)0;
			int num;
			int lastSystemError;
			fixed (ContentType* _pdwContentType_native = &pdwContentType)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(dwObjectType, pvObject, dwExpectedContentTypeFlags, dwExpectedFormatTypeFlags, dwFlags, pdwMsgAndCertEncodingType, _pdwContentType_native, pdwFormatType, phCertStore, phMsg, ppvContext);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptQueryObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertQueryObjectType __dwObjectType_native, void* __pvObject_native, ExpectedContentTypeFlags __dwExpectedContentTypeFlags_native, ExpectedFormatTypeFlags __dwExpectedFormatTypeFlags_native, int __dwFlags_native, nint __pdwMsgAndCertEncodingType_native, ContentType* __pdwContentType_native, nint __pdwFormatType_native, nint __phCertStore_native, nint __phMsg_native, nint __ppvContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptQueryObject(CertQueryObjectType dwObjectType, void* pvObject, ExpectedContentTypeFlags dwExpectedContentTypeFlags, ExpectedFormatTypeFlags dwExpectedFormatTypeFlags, int dwFlags, nint pdwMsgAndCertEncodingType, out ContentType pdwContentType, nint pdwFormatType, out SafeCertStoreHandle phCertStore, nint phMsg, nint ppvContext)
		{
			bool flag = false;
			pdwContentType = (ContentType)0;
			phCertStore = null;
			nint value = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (ContentType* _pdwContentType_native = &pdwContentType)
				{
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwObjectType, pvObject, dwExpectedContentTypeFlags, dwExpectedFormatTypeFlags, dwFlags, pdwMsgAndCertEncodingType, _pdwContentType_native, pdwFormatType, &value, phMsg, ppvContext);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				phCertStore = managedToUnmanagedOut.ToManaged();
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
			[DllImport("crypt32.dll", EntryPoint = "CryptQueryObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertQueryObjectType __dwObjectType_native, void* __pvObject_native, ExpectedContentTypeFlags __dwExpectedContentTypeFlags_native, ExpectedFormatTypeFlags __dwExpectedFormatTypeFlags_native, int __dwFlags_native, nint __pdwMsgAndCertEncodingType_native, ContentType* __pdwContentType_native, nint __pdwFormatType_native, nint* __phCertStore_native, nint __phMsg_native, nint __ppvContext_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CryptQueryObject(CertQueryObjectType dwObjectType, void* pvObject, ExpectedContentTypeFlags dwExpectedContentTypeFlags, ExpectedFormatTypeFlags dwExpectedFormatTypeFlags, int dwFlags, nint pdwMsgAndCertEncodingType, out ContentType pdwContentType, nint pdwFormatType, nint phCertStore, nint phMsg, out SafeCertContextHandle ppvContext)
		{
			bool flag = false;
			pdwContentType = (ContentType)0;
			ppvContext = null;
			nint value = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertContextHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (ContentType* _pdwContentType_native = &pdwContentType)
				{
					Marshal.SetLastSystemError(0);
					num = __PInvoke(dwObjectType, pvObject, dwExpectedContentTypeFlags, dwExpectedFormatTypeFlags, dwFlags, pdwMsgAndCertEncodingType, _pdwContentType_native, pdwFormatType, phCertStore, phMsg, &value);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				ppvContext = managedToUnmanagedOut.ToManaged();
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
			[DllImport("crypt32.dll", EntryPoint = "CryptQueryObject", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CertQueryObjectType __dwObjectType_native, void* __pvObject_native, ExpectedContentTypeFlags __dwExpectedContentTypeFlags_native, ExpectedFormatTypeFlags __dwExpectedFormatTypeFlags_native, int __dwFlags_native, nint __pdwMsgAndCertEncodingType_native, ContentType* __pdwContentType_native, nint __pdwFormatType_native, nint __phCertStore_native, nint __phMsg_native, nint* __ppvContext_native);
		}

		internal unsafe static CRYPT_OID_INFO FindOidInfo(CryptOidInfoKeyType keyType, string key, OidGroup group, bool fallBackToAllGroups)
		{
			nint num = IntPtr.Zero;
			try
			{
				num = keyType switch
				{
					CryptOidInfoKeyType.CRYPT_OID_INFO_OID_KEY => Marshal.StringToCoTaskMemAnsi(key), 
					CryptOidInfoKeyType.CRYPT_OID_INFO_NAME_KEY => Marshal.StringToCoTaskMemUni(key), 
					_ => throw new NotSupportedException(), 
				};
				if (!OidGroupWillNotUseActiveDirectory(group))
				{
					OidGroup oidGroup = group | (OidGroup)int.MinValue;
					CRYPT_OID_INFO* ptr = CryptFindOIDInfo(keyType, num, oidGroup);
					if (ptr != null)
					{
						return *ptr;
					}
				}
				CRYPT_OID_INFO* ptr2 = CryptFindOIDInfo(keyType, num, group);
				if (ptr2 != null)
				{
					return *ptr2;
				}
				if (fallBackToAllGroups && group != OidGroup.All)
				{
					CRYPT_OID_INFO* ptr3 = CryptFindOIDInfo(keyType, num, OidGroup.All);
					if (ptr3 != null)
					{
						return *ptr3;
					}
				}
				return new CRYPT_OID_INFO
				{
					AlgId = -1
				};
			}
			finally
			{
				if (num != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(num);
				}
			}
		}

		private static bool OidGroupWillNotUseActiveDirectory(OidGroup group)
		{
			if (group != OidGroup.HashAlgorithm && group != OidGroup.EncryptionAlgorithm && group != OidGroup.PublicKeyAlgorithm && group != OidGroup.SignatureAlgorithm && group != OidGroup.Attribute && group != OidGroup.ExtensionOrAttribute)
			{
				return group == OidGroup.KeyDerivationFunction;
			}
			return true;
		}

		[DllImport("crypt32.dll", ExactSpelling = true)]
		[LibraryImport("crypt32.dll")]
		private unsafe static extern CRYPT_OID_INFO* CryptFindOIDInfo(CryptOidInfoKeyType dwKeyType, nint pvKey, OidGroup group);

		[DllImport("crypt32.dll", ExactSpelling = true)]
		[LibraryImport("crypt32.dll")]
		private unsafe static extern CRYPT_OID_INFO* CryptFindOIDInfo(CryptOidInfoKeyType dwKeyType, void* pvKey, OidGroup group);

		public unsafe static CRYPT_OID_INFO FindAlgIdOidInfo(BCrypt.ECC_CURVE_ALG_ID_ENUM algId)
		{
			CRYPT_OID_INFO* ptr = CryptFindOIDInfo(CryptOidInfoKeyType.CRYPT_OID_INFO_ALGID_KEY, &algId, OidGroup.HashAlgorithm);
			if (ptr != null)
			{
				return *ptr;
			}
			return new CRYPT_OID_INFO
			{
				AlgId = -1
			};
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool PFXExportCertStore(SafeCertStoreHandle hStore, ref DATA_BLOB pPFX, SafePasswordHandle szPassword, PFXExportFlags dwFlags)
		{
			nint num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafePasswordHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(szPassword);
				managedToUnmanagedIn2.FromManaged(hStore);
				fixed (DATA_BLOB* _pPFX_native = &pPFX)
				{
					num = managedToUnmanagedIn.ToUnmanaged();
					nint _hStore_native = managedToUnmanagedIn2.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num2 = __PInvoke(_hStore_native, _pPFX_native, num, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "PFXExportCertStore", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hStore_native, DATA_BLOB* __pPFX_native, nint __szPassword_native, PFXExportFlags __dwFlags_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeCertStoreHandle PFXImportCertStore(ref DATA_BLOB pPFX, char* password, PfxCertStoreFlags dwFlags)
		{
			bool flag = false;
			SafeCertStoreHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeCertStoreHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (DATA_BLOB* _pPFX_native = &pPFX)
				{
					Marshal.SetLastSystemError(0);
					value = __PInvoke(_pPFX_native, password, dwFlags);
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
			[DllImport("crypt32.dll", EntryPoint = "PFXImportCertStore", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(DATA_BLOB* __pPFX_native, char* __password_native, PfxCertStoreFlags __dwFlags_native);
		}
	}

	internal static class Kernel32
	{
		[LibraryImport("kernel32.dll", EntryPoint = "FormatMessageW", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static int FormatMessage(int dwFlags, nint lpSource, uint dwMessageId, int dwLanguageId, void* lpBuffer, int nSize, nint arguments)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(dwFlags, lpSource, dwMessageId, dwLanguageId, lpBuffer, nSize, arguments);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FormatMessageW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __dwFlags_native, nint __lpSource_native, uint __dwMessageId_native, int __dwLanguageId_native, void* __lpBuffer_native, int __nSize_native, nint __arguments_native);
		}

		internal static string GetMessage(int errorCode)
		{
			return GetMessage(errorCode, IntPtr.Zero);
		}

		internal unsafe static string GetMessage(int errorCode, nint moduleHandle)
		{
			int num = 12800;
			if (moduleHandle != IntPtr.Zero)
			{
				num |= 0x800;
			}
			Span<char> span = stackalloc char[256];
			fixed (char* lpBuffer = span)
			{
				int num2 = FormatMessage(num, moduleHandle, (uint)errorCode, 0, lpBuffer, span.Length, IntPtr.Zero);
				if (num2 > 0)
				{
					return GetAndTrimString(span.Slice(0, num2));
				}
			}
			if (Marshal.GetLastWin32Error() == 122)
			{
				nint num3 = 0;
				try
				{
					int num4 = FormatMessage(num | 0x100, moduleHandle, (uint)errorCode, 0, &num3, 0, IntPtr.Zero);
					if (num4 > 0)
					{
						return GetAndTrimString(new ReadOnlySpan<char>((void*)num3, num4));
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num3);
				}
			}
			return $"Unknown error (0x{errorCode:x})";
		}

		private static string GetAndTrimString(ReadOnlySpan<char> buffer)
		{
			int num = buffer.Length;
			while (num > 0 && buffer[num - 1] <= ' ')
			{
				num--;
			}
			return buffer.Slice(0, num).ToString();
		}
	}

	internal static class NCrypt
	{
		internal enum AsymmetricPaddingMode
		{
			None = 0,
			NCRYPT_NO_PADDING_FLAG = 1,
			NCRYPT_PAD_PKCS1_FLAG = 2,
			NCRYPT_PAD_OAEP_FLAG = 4,
			NCRYPT_PAD_PSS_FLAG = 8
		}

		internal enum ErrorCode
		{
			ERROR_SUCCESS = 0,
			E_FAIL = -2147467259,
			NTE_BAD_SIGNATURE = -2146893818,
			NTE_NOT_FOUND = -2146893807,
			NTE_BAD_KEYSET = -2146893802,
			NTE_INVALID_PARAMETER = -2146893785,
			NTE_BUFFER_TOO_SMALL = -2146893784,
			NTE_NOT_SUPPORTED = -2146893783,
			NTE_NO_MORE_ITEMS = -2146893782,
			TPM_E_PCP_BUFFER_TOO_SMALL = -2144795642,
			STATUS_UNSUCCESSFUL = -1073741823
		}

		internal struct CRYPT_PKCS12_PBE_PARAMS
		{
			internal int iIterations;

			internal int cbSalt;
		}

		internal struct PBE_PARAMS
		{
			internal CRYPT_PKCS12_PBE_PARAMS Params;

			internal unsafe fixed byte rgbSalt[8];
		}

		internal enum BufferType
		{
			KdfHashAlgorithm = 0,
			KdfSecretPrepend = 1,
			KdfSecretAppend = 2,
			KdfHmacKey = 3,
			KdfTlsLabel = 4,
			KdfTlsSeed = 5,
			PkcsAlgOid = 41,
			PkcsAlgParam = 42,
			PkcsSecret = 46
		}

		internal struct NCryptBuffer
		{
			public int cbBuffer;

			public BufferType BufferType;

			public nint pvBuffer;
		}

		internal struct NCryptBufferDesc
		{
			public int ulVersion;

			public int cBuffers;

			public nint pBuffers;
		}

		[Flags]
		internal enum SecretAgreementFlags
		{
			None = 0,
			UseSecretAsHmacKey = 1
		}

		internal struct NCRYPT_UI_POLICY
		{
			public int dwVersion;

			public CngUIProtectionLevels dwFlags;

			public nint pszCreationTitle;

			public nint pszFriendlyName;

			public nint pszDescription;
		}

		[LibraryImport("ncrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptEncrypt(SafeNCryptKeyHandle hKey, ReadOnlySpan<byte> pbInput, int cbInput, void* pPaddingInfo, Span<byte> pbOutput, int cbOutput, out int pcbResult, AsymmetricPaddingMode dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* ptr = &SpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbOutput))
					{
						void* _pbOutput_native = ptr;
						fixed (byte* ptr2 = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbInput))
						{
							void* _pbInput_native = ptr2;
							return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (byte*)_pbInput_native, cbInput, pPaddingInfo, (byte*)_pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptEncrypt", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, void* __pPaddingInfo_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, AsymmetricPaddingMode __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptDecrypt(SafeNCryptKeyHandle hKey, ReadOnlySpan<byte> pbInput, int cbInput, void* pPaddingInfo, Span<byte> pbOutput, int cbOutput, out int pcbResult, AsymmetricPaddingMode dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* ptr = &SpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbOutput))
					{
						void* _pbOutput_native = ptr;
						fixed (byte* ptr2 = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbInput))
						{
							void* _pbInput_native = ptr2;
							return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (byte*)_pbInput_native, cbInput, pPaddingInfo, (byte*)_pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptDecrypt", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, byte* __pbInput_native, int __cbInput_native, void* __pPaddingInfo_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, AsymmetricPaddingMode __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptOpenKey(SafeNCryptProviderHandle hProvider, out SafeNCryptKeyHandle phKey, string pszKeyName, int dwLegacyKeySpec, CngKeyOpenOptions dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			ErrorCode result = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hProvider);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszKeyName))
				{
					void* _pszKeyName_native = ptr;
					result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, (ushort*)_pszKeyName_native, dwLegacyKeySpec, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptOpenKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hProvider_native, nint* __phKey_native, ushort* __pszKeyName_native, int __dwLegacyKeySpec_native, CngKeyOpenOptions __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptImportKey(SafeNCryptProviderHandle hProvider, nint hImportKey, string pszBlobType, nint pParameterList, out SafeNCryptKeyHandle phKey, ref byte pbData, int cbData, int dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			ErrorCode result = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hProvider);
				fixed (byte* _pbData_native = &pbData)
				{
					fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
					{
						void* _pszBlobType_native = ptr;
						result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hImportKey, (ushort*)_pszBlobType_native, pParameterList, &value, _pbData_native, cbData, dwFlags);
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptImportKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hProvider_native, nint __hImportKey_native, ushort* __pszBlobType_native, nint __pParameterList_native, nint* __phKey_native, byte* __pbData_native, int __cbData_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptImportKey(SafeNCryptProviderHandle hProvider, nint hImportKey, string pszBlobType, ref NCryptBufferDesc pParameterList, out SafeNCryptKeyHandle phKey, ref byte pbData, int cbData, int dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			ErrorCode result = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hProvider);
				fixed (byte* _pbData_native = &pbData)
				{
					fixed (NCryptBufferDesc* _pParameterList_native = &pParameterList)
					{
						fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
						{
							void* _pszBlobType_native = ptr;
							result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hImportKey, (ushort*)_pszBlobType_native, _pParameterList_native, &value, _pbData_native, cbData, dwFlags);
						}
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptImportKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hProvider_native, nint __hImportKey_native, ushort* __pszBlobType_native, NCryptBufferDesc* __pParameterList_native, nint* __phKey_native, byte* __pbData_native, int __cbData_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptExportKey(SafeNCryptKeyHandle hKey, nint hExportKey, string pszBlobType, nint pParameterList, byte[] pbOutput, int cbOutput, out int pcbResult, int dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbOutput))
					{
						void* _pbOutput_native = ptr;
						fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
						{
							void* _pszBlobType_native = ptr2;
							return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hExportKey, (ushort*)_pszBlobType_native, pParameterList, (byte*)_pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptExportKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, nint __hExportKey_native, ushort* __pszBlobType_native, nint __pParameterList_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptExportKey(SafeNCryptKeyHandle hKey, nint hExportKey, string pszBlobType, nint pParameterList, ref byte pbOutput, int cbOutput, out int pcbResult, int dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* _pbOutput_native = &pbOutput)
					{
						fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
						{
							void* _pszBlobType_native = ptr;
							return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hExportKey, (ushort*)_pszBlobType_native, pParameterList, _pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptExportKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, nint __hExportKey_native, ushort* __pszBlobType_native, nint __pParameterList_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptExportKey(SafeNCryptKeyHandle hKey, nint hExportKey, string pszBlobType, ref NCryptBufferDesc pParameterList, ref byte pbOutput, int cbOutput, out int pcbResult, int dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* _pbOutput_native = &pbOutput)
					{
						fixed (NCryptBufferDesc* _pParameterList_native = &pParameterList)
						{
							fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszBlobType))
							{
								void* _pszBlobType_native = ptr;
								return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), hExportKey, (ushort*)_pszBlobType_native, _pParameterList_native, _pbOutput_native, cbOutput, _pcbResult_native, dwFlags);
							}
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptExportKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, nint __hExportKey_native, ushort* __pszBlobType_native, NCryptBufferDesc* __pParameterList_native, byte* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static ErrorCode NCryptDeleteKey(SafeNCryptKeyHandle hKey, int dwFlags)
		{
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptDeleteKey", ExactSpelling = true)]
			static extern ErrorCode __PInvoke(nint __hKey_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptCreatePersistedKey(SafeNCryptProviderHandle hProvider, out SafeNCryptKeyHandle phKey, string pszAlgId, string pszKeyName, int dwLegacyKeySpec, CngKeyCreationOptions dwFlags)
		{
			bool flag = false;
			phKey = null;
			nint value = 0;
			ErrorCode result = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hProvider);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszKeyName))
				{
					void* _pszKeyName_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pszAlgId))
					{
						void* _pszAlgId_native = ptr2;
						result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), &value, (ushort*)_pszAlgId_native, (ushort*)_pszKeyName_native, dwLegacyKeySpec, dwFlags);
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phKey = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptCreatePersistedKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hProvider_native, nint* __phKey_native, ushort* __pszAlgId_native, ushort* __pszKeyName_native, int __dwLegacyKeySpec_native, CngKeyCreationOptions __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static ErrorCode NCryptFinalizeKey(SafeNCryptKeyHandle hKey, int dwFlags)
		{
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), dwFlags);
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptFinalizeKey", ExactSpelling = true)]
			static extern ErrorCode __PInvoke(nint __hKey_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static ErrorCode NCryptDeriveKey(SafeNCryptSecretHandle hSharedSecret, string pwszKDF, ref NCryptBufferDesc pParameterList, [MarshalAs(UnmanagedType.LPArray)] byte[] pbDerivedKey, int cbDerivedKey, out int pcbResult, SecretAgreementFlags dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptSecretHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hSharedSecret);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbDerivedKey))
					{
						void* _pbDerivedKey_native = ptr;
						fixed (NCryptBufferDesc* _pParameterList_native = &pParameterList)
						{
							fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(pwszKDF))
							{
								void* _pwszKDF_native = ptr2;
								return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_pwszKDF_native, _pParameterList_native, (byte*)_pbDerivedKey_native, cbDerivedKey, _pcbResult_native, dwFlags);
							}
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptDeriveKey", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hSharedSecret_native, ushort* __pwszKDF_native, NCryptBufferDesc* __pParameterList_native, byte* __pbDerivedKey_native, int __cbDerivedKey_native, int* __pcbResult_native, SecretAgreementFlags __dwFlags_native);
		}

		private unsafe static byte[] DeriveKeyMaterial(SafeNCryptSecretHandle secretAgreement, string kdf, string hashAlgorithm, byte[] hmacKey, byte[] secretPrepend, byte[] secretAppend, SecretAgreementFlags flags)
		{
			nint num = IntPtr.Zero;
			try
			{
				num = Marshal.StringToCoTaskMemUni(hashAlgorithm);
				Span<NCryptBuffer> span = stackalloc NCryptBuffer[4];
				int num2 = 0;
				NCryptBuffer nCryptBuffer = new NCryptBuffer
				{
					cbBuffer = (hashAlgorithm.Length + 1) * 2,
					BufferType = BufferType.KdfHashAlgorithm,
					pvBuffer = num
				};
				span[num2] = nCryptBuffer;
				num2++;
				fixed (byte* ptr = hmacKey)
				{
					fixed (byte* ptr2 = secretPrepend)
					{
						fixed (byte* ptr3 = secretAppend)
						{
							if (ptr != null)
							{
								NCryptBuffer nCryptBuffer2 = new NCryptBuffer
								{
									cbBuffer = hmacKey.Length,
									BufferType = BufferType.KdfHmacKey,
									pvBuffer = new IntPtr(ptr)
								};
								span[num2] = nCryptBuffer2;
								num2++;
							}
							if (ptr2 != null)
							{
								NCryptBuffer nCryptBuffer3 = new NCryptBuffer
								{
									cbBuffer = secretPrepend.Length,
									BufferType = BufferType.KdfSecretPrepend,
									pvBuffer = new IntPtr(ptr2)
								};
								span[num2] = nCryptBuffer3;
								num2++;
							}
							if (ptr3 != null)
							{
								NCryptBuffer nCryptBuffer4 = new NCryptBuffer
								{
									cbBuffer = secretAppend.Length,
									BufferType = BufferType.KdfSecretAppend,
									pvBuffer = new IntPtr(ptr3)
								};
								span[num2] = nCryptBuffer4;
								num2++;
							}
							return DeriveKeyMaterial(secretAgreement, kdf, span.Slice(0, num2), flags);
						}
					}
				}
			}
			finally
			{
				if (num != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(num);
				}
			}
		}

		private unsafe static byte[] DeriveKeyMaterial(SafeNCryptSecretHandle secretAgreement, string kdf, ReadOnlySpan<NCryptBuffer> parameters, SecretAgreementFlags flags)
		{
			fixed (NCryptBuffer* reference = &MemoryMarshal.GetReference(parameters))
			{
				NCryptBufferDesc pParameterList = new NCryptBufferDesc
				{
					ulVersion = 0,
					cBuffers = parameters.Length,
					pBuffers = new IntPtr(reference)
				};
				ErrorCode errorCode = NCryptDeriveKey(secretAgreement, kdf, ref pParameterList, null, 0, out var pcbResult, flags);
				if (errorCode != ErrorCode.ERROR_SUCCESS && !errorCode.IsBufferTooSmall())
				{
					throw errorCode.ToCryptographicException();
				}
				byte[] array = new byte[pcbResult];
				errorCode = NCryptDeriveKey(secretAgreement, kdf, ref pParameterList, array, array.Length, out pcbResult, flags);
				if (errorCode != ErrorCode.ERROR_SUCCESS)
				{
					throw errorCode.ToCryptographicException();
				}
				Array.Resize(ref array, Math.Min(pcbResult, array.Length));
				return array;
			}
		}

		internal static byte[] DeriveKeyMaterialHash(SafeNCryptSecretHandle secretAgreement, string hashAlgorithm, byte[] secretPrepend, byte[] secretAppend, SecretAgreementFlags flags)
		{
			return DeriveKeyMaterial(secretAgreement, "HASH", hashAlgorithm, null, secretPrepend, secretAppend, flags);
		}

		internal static byte[] DeriveKeyMaterialHmac(SafeNCryptSecretHandle secretAgreement, string hashAlgorithm, byte[] hmacKey, byte[] secretPrepend, byte[] secretAppend, SecretAgreementFlags flags)
		{
			return DeriveKeyMaterial(secretAgreement, "HMAC", hashAlgorithm, hmacKey, secretPrepend, secretAppend, flags);
		}

		internal unsafe static byte[] DeriveKeyMaterialTls(SafeNCryptSecretHandle secretAgreement, byte[] label, byte[] seed, SecretAgreementFlags flags)
		{
			fixed (byte* value = label)
			{
				fixed (byte* value2 = seed)
				{
					NCryptBuffer nCryptBuffer = new NCryptBuffer
					{
						cbBuffer = label.Length,
						BufferType = BufferType.KdfTlsLabel,
						pvBuffer = new IntPtr(value)
					};
					NCryptBuffer nCryptBuffer2 = new NCryptBuffer
					{
						cbBuffer = seed.Length,
						BufferType = BufferType.KdfTlsSeed,
						pvBuffer = new IntPtr(value2)
					};
					_003C_003Ey__InlineArray2<NCryptBuffer> buffer = default;
					buffer[0] = nCryptBuffer;
					buffer[1] = nCryptBuffer2;
					return DeriveKeyMaterial(secretAgreement, "TLS_PRF", buffer, flags);
				}
			}
		}

		internal static byte[] DeriveKeyMaterialTruncate(SafeNCryptSecretHandle secretAgreement, SecretAgreementFlags flags)
		{
			if (!OperatingSystem.IsWindowsVersionAtLeast(10))
			{
				throw new PlatformNotSupportedException();
			}
			byte[] array = DeriveKeyMaterial(secretAgreement, "TRUNCATE", ReadOnlySpan<NCryptBuffer>.Empty, flags);
			Array.Reverse(array);
			return array;
		}

		[LibraryImport("ncrypt.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static ErrorCode NCryptSecretAgreement(SafeNCryptKeyHandle hPrivKey, SafeNCryptKeyHandle hPubKey, out SafeNCryptSecretHandle phSecret, int dwFlags)
		{
			bool flag = false;
			phSecret = null;
			nint num = 0;
			nint value = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptSecretHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptSecretHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hPubKey);
				managedToUnmanagedIn2.FromManaged(hPrivKey);
				num = managedToUnmanagedIn.ToUnmanaged();
				errorCode = __PInvoke(managedToUnmanagedIn2.ToUnmanaged(), num, &value, dwFlags);
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phSecret = managedToUnmanagedOut.ToManaged();
				return errorCode;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptSecretAgreement", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hPrivKey_native, nint __hPubKey_native, nint* __phSecret_native, int __dwFlags_native);
		}

		internal static SafeNCryptSecretHandle DeriveSecretAgreement(SafeNCryptKeyHandle privateKey, SafeNCryptKeyHandle otherPartyPublicKey)
		{
			ErrorCode errorCode = NCryptSecretAgreement(privateKey, otherPartyPublicKey, out var phSecret, 0);
			if (errorCode != ErrorCode.ERROR_SUCCESS)
			{
				phSecret.Dispose();
				throw errorCode.ToCryptographicException();
			}
			return phSecret;
		}

		[DllImport("ncrypt.dll", ExactSpelling = true)]
		[LibraryImport("ncrypt.dll")]
		internal static extern ErrorCode NCryptFreeObject(nint hObject);

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptOpenStorageProvider(out SafeNCryptProviderHandle phProvider, string pszProviderName, int dwFlags)
		{
			bool flag = false;
			phProvider = null;
			nint value = 0;
			ErrorCode result = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeNCryptProviderHandle>.ManagedToUnmanagedOut();
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszProviderName))
				{
					void* _pszProviderName_native = ptr;
					result = __PInvoke(&value, (ushort*)_pszProviderName_native, dwFlags);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				phProvider = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptOpenStorageProvider", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint* __phProvider_native, ushort* __pszProviderName_native, int __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptGetProperty(SafeNCryptHandle hObject, string pszProperty, void* pbOutput, int cbOutput, out int pcbResult, CngPropertyOptions dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hObject);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszProperty))
					{
						void* _pszProperty_native = ptr;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_pszProperty_native, pbOutput, cbOutput, _pcbResult_native, dwFlags);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptGetProperty", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hObject_native, ushort* __pszProperty_native, void* __pbOutput_native, int __cbOutput_native, int* __pcbResult_native, CngPropertyOptions __dwFlags_native);
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptSetProperty(SafeNCryptHandle hObject, string pszProperty, void* pbInput, int cbInput, CngPropertyOptions dwFlags)
		{
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hObject);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(pszProperty))
				{
					void* _pszProperty_native = ptr;
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_pszProperty_native, pbInput, cbInput, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptSetProperty", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hObject_native, ushort* __pszProperty_native, void* __pbInput_native, int __cbInput_native, CngPropertyOptions __dwFlags_native);
		}

		internal unsafe static ErrorCode NCryptGetIntProperty(SafeNCryptHandle hObject, string pszProperty, ref int result)
		{
			fixed (int* pbOutput = &result)
			{
				int pcbResult;
				return NCryptGetProperty(hObject, pszProperty, pbOutput, 4, out pcbResult, CngPropertyOptions.None);
			}
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static ErrorCode NCryptSignHash(SafeNCryptKeyHandle hKey, void* pPaddingInfo, byte* pbHashValue, int cbHashValue, byte* pbSignature, int cbSignature, out int pcbResult, AsymmetricPaddingMode dwFlags)
		{
			pcbResult = 0;
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* _pcbResult_native = &pcbResult)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pPaddingInfo, pbHashValue, cbHashValue, pbSignature, cbSignature, _pcbResult_native, dwFlags);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptSignHash", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, void* __pPaddingInfo_native, byte* __pbHashValue_native, int __cbHashValue_native, byte* __pbSignature_native, int __cbSignature_native, int* __pcbResult_native, AsymmetricPaddingMode __dwFlags_native);
		}

		internal unsafe static ErrorCode NCryptSignHash(SafeNCryptKeyHandle hKey, void* pPaddingInfo, ReadOnlySpan<byte> pbHashValue, Span<byte> pbSignature, out int pcbResult, AsymmetricPaddingMode dwFlags)
		{
			fixed (byte* reference = &MemoryMarshal.GetReference(pbHashValue))
			{
				fixed (byte* nonNullPinnableReference = &Helpers.GetNonNullPinnableReference(pbSignature))
				{
					return NCryptSignHash(hKey, pPaddingInfo, reference, pbHashValue.Length, nonNullPinnableReference, pbSignature.Length, out pcbResult, dwFlags);
				}
			}
		}

		[LibraryImport("ncrypt.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ErrorCode NCryptVerifySignature(SafeNCryptKeyHandle hKey, void* pPaddingInfo, ReadOnlySpan<byte> pbHashValue, int cbHashValue, ReadOnlySpan<byte> pbSignature, int cbSignature, AsymmetricPaddingMode dwFlags)
		{
			ErrorCode errorCode = ErrorCode.ERROR_SUCCESS;
			SafeHandleMarshaller<SafeNCryptKeyHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (byte* ptr = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbSignature))
				{
					void* _pbSignature_native = ptr;
					fixed (byte* ptr2 = &ReadOnlySpanMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(pbHashValue))
					{
						void* _pbHashValue_native = ptr2;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), pPaddingInfo, (byte*)_pbHashValue_native, cbHashValue, (byte*)_pbSignature_native, cbSignature, dwFlags);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ncrypt.dll", EntryPoint = "NCryptVerifySignature", ExactSpelling = true)]
			unsafe static extern ErrorCode __PInvoke(nint __hKey_native, void* __pPaddingInfo_native, byte* __pbHashValue_native, int __cbHashValue_native, byte* __pbSignature_native, int __cbSignature_native, AsymmetricPaddingMode __dwFlags_native);
		}
	}

	public static class crypt32
	{
		public unsafe static string CertGetNameString(SafeCertContextHandle certContext, Crypt32.CertNameType certNameType, Crypt32.CertNameFlags certNameFlags, Crypt32.CertNameStringType strType)
		{
			int num = Crypt32.CertGetNameString(certContext, certNameType, certNameFlags, in strType, null, 0);
			if (num == 0)
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
			Span<char> span = ((num > 256) ? ((Span<char>)new char[num]) : stackalloc char[num]);
			Span<char> span2 = span;
			fixed (char* reference = &MemoryMarshal.GetReference(span2))
			{
				if (Crypt32.CertGetNameString(certContext, certNameType, certNameFlags, in strType, reference, num) == 0)
				{
					throw Marshal.GetLastPInvokeError().ToCryptographicException();
				}
				return new string(span2.Slice(0, num - 1));
			}
		}

		public static SafeCertStoreHandle CertOpenStore(CertStoreProvider lpszStoreProvider, Crypt32.CertEncodingType dwMsgAndCertEncodingType, nint hCryptProv, Crypt32.CertStoreFlags dwFlags, string pvPara)
		{
			return Crypt32.CertOpenStore((nint)lpszStoreProvider, dwMsgAndCertEncodingType, hCryptProv, dwFlags, pvPara);
		}

		public unsafe static bool CertEnumCertificatesInStore(SafeCertStoreHandle hCertStore, [NotNull] ref SafeCertContextHandle pCertContext)
		{
			Crypt32.CERT_CONTEXT* pPrevCertContext;
			if (pCertContext == null)
			{
				pCertContext = new SafeCertContextHandle();
				pPrevCertContext = null;
			}
			else
			{
				pPrevCertContext = pCertContext.Disconnect();
			}
			Marshal.InitHandle(pCertContext, (nint)Crypt32.CertEnumCertificatesInStore(hCertStore, pPrevCertContext));
			if (!pCertContext.IsInvalid)
			{
				return true;
			}
			pCertContext.Dispose();
			return false;
		}

		public unsafe static bool CryptDecodeObjectPointer(Crypt32.CertEncodingType dwCertEncodingType, CryptDecodeObjectStructType lpszStructType, byte[] pbEncoded, int cbEncoded, Crypt32.CryptDecodeObjectFlags dwFlags, void* pvStructInfo, ref int pcbStructInfo)
		{
			return Crypt32.CryptDecodeObjectPointer(dwCertEncodingType, (nint)lpszStructType, pbEncoded, cbEncoded, dwFlags, pvStructInfo, ref pcbStructInfo);
		}

		public unsafe static bool CryptDecodeObjectPointer(Crypt32.CertEncodingType dwCertEncodingType, CryptDecodeObjectStructType lpszStructType, ReadOnlySpan<byte> encoded, Crypt32.CryptDecodeObjectFlags dwFlags, void* pvStructInfo, ref int pcbStructInfo)
		{
			fixed (byte* pbEncoded = encoded)
			{
				return Crypt32.CryptDecodeObjectPointer(dwCertEncodingType, (nint)lpszStructType, pbEncoded, encoded.Length, dwFlags, pvStructInfo, ref pcbStructInfo);
			}
		}

		public unsafe static bool CryptEncodeObject(Crypt32.CertEncodingType dwCertEncodingType, CryptDecodeObjectStructType lpszStructType, void* pvStructInfo, byte[] pbEncoded, ref int pcbEncoded)
		{
			return Crypt32.CryptEncodeObject(dwCertEncodingType, (nint)lpszStructType, pvStructInfo, pbEncoded, ref pcbEncoded);
		}

		public unsafe static byte[] EncodeObject(CryptDecodeObjectStructType lpszStructType, void* decoded)
		{
			int pcbEncoded = 0;
			if (!CryptEncodeObject(Crypt32.CertEncodingType.All, lpszStructType, decoded, null, ref pcbEncoded))
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
			byte[] array = new byte[pcbEncoded];
			if (!CryptEncodeObject(Crypt32.CertEncodingType.All, lpszStructType, decoded, array, ref pcbEncoded))
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
			return array;
		}

		public unsafe static byte[] EncodeObject(string lpszStructType, void* decoded)
		{
			int pcbEncoded = 0;
			if (!Crypt32.CryptEncodeObject(Crypt32.CertEncodingType.All, lpszStructType, decoded, null, ref pcbEncoded))
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
			byte[] array = new byte[pcbEncoded];
			if (!Crypt32.CryptEncodeObject(Crypt32.CertEncodingType.All, lpszStructType, decoded, array, ref pcbEncoded))
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
			return array;
		}

		internal static SafeChainEngineHandle CertCreateCertificateChainEngine(ref Crypt32.CERT_CHAIN_ENGINE_CONFIG config)
		{
			if (!Crypt32.CertCreateCertificateChainEngine(ref config, out var hChainEngineHandle))
			{
				CryptographicException ex = Marshal.GetLastPInvokeError().ToCryptographicException();
				hChainEngineHandle.Dispose();
				throw ex;
			}
			return hChainEngineHandle;
		}

		public unsafe static bool CertFindCertificateInStore(SafeCertStoreHandle hCertStore, Crypt32.CertFindType dwFindType, void* pvFindPara, [NotNull] ref SafeCertContextHandle pCertContext)
		{
			Crypt32.CERT_CONTEXT* pPrevCertContext = null;
			if (pCertContext != null)
			{
				pPrevCertContext = pCertContext.Disconnect();
				pCertContext.Dispose();
			}
			pCertContext = Crypt32.CertFindCertificateInStore(hCertStore, Crypt32.CertEncodingType.All, Crypt32.CertFindFlags.None, dwFindType, pvFindPara, pPrevCertContext);
			return !pCertContext.IsInvalid;
		}

		public unsafe static bool CertGetIntendedKeyUsage(Crypt32.CertEncodingType dwCertEncodingType, Crypt32.CERT_INFO* pCertInfo, out X509KeyUsageFlags pbKeyUsage, int cbKeyUsage)
		{
			bool result = Crypt32.CertGetIntendedKeyUsage(dwCertEncodingType, pCertInfo, out var pbKeyUsage2, cbKeyUsage);
			pbKeyUsage = (X509KeyUsageFlags)pbKeyUsage2;
			return result;
		}

		public static bool CertVerifyCertificateChainPolicy(ChainPolicy pszPolicyOID, SafeX509ChainHandle pChainContext, ref Crypt32.CERT_CHAIN_POLICY_PARA pPolicyPara, ref Crypt32.CERT_CHAIN_POLICY_STATUS pPolicyStatus)
		{
			return Crypt32.CertVerifyCertificateChainPolicy((nint)pszPolicyOID, pChainContext, ref pPolicyPara, ref pPolicyStatus);
		}

		public static bool CryptAcquireCertificatePrivateKey(SafeCertContextHandle pCert, Crypt32.CryptAcquireCertificatePrivateKeyFlags dwFlags, nint pvParameters, out SafeNCryptKeyHandle phCryptProvOrNCryptKey, out int pdwKeySpec, out bool pfCallerFreeProvOrNCryptKey)
		{
			bool result = Crypt32.CryptAcquireCertificatePrivateKey(pCert, dwFlags, pvParameters, out phCryptProvOrNCryptKey, out var pdwKeySpec2, out pfCallerFreeProvOrNCryptKey);
			pdwKeySpec = (int)pdwKeySpec2;
			return result;
		}
	}

	internal static bool IsBufferTooSmall(this NCrypt.ErrorCode errorCode)
	{
		if (errorCode == NCrypt.ErrorCode.NTE_BUFFER_TOO_SMALL || errorCode == NCrypt.ErrorCode.TPM_E_PCP_BUFFER_TOO_SMALL)
		{
			return true;
		}
		return false;
	}
}
