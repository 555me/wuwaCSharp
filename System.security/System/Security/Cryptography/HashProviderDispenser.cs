using System.Runtime.InteropServices;
using Internal.Cryptography;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal static class HashProviderDispenser
{
	public static class OneShotHashProvider
	{
		public static void KmacData(string algorithmId, ReadOnlySpan<byte> key, ReadOnlySpan<byte> source, Span<byte> destination, ReadOnlySpan<byte> customizationString, bool xof)
		{
			using LiteKmac liteKmac = LiteHashProvider.CreateKmac(algorithmId, key, customizationString, xof);
			liteKmac.Append(source);
			liteKmac.Finalize(destination);
		}

		public static int MacData(string hashAlgorithmId, ReadOnlySpan<byte> key, ReadOnlySpan<byte> source, Span<byte> destination)
		{
			int hashSizeInBytes;
			if (Interop.BCrypt.PseudoHandlesSupported)
			{
				HashDataUsingPseudoHandle(hashAlgorithmId, source, key, isHmac: true, destination, out hashSizeInBytes);
				return hashSizeInBytes;
			}
			SafeBCryptAlgorithmHandle cachedBCryptAlgorithmHandle = Interop.BCrypt.BCryptAlgorithmCache.GetCachedBCryptAlgorithmHandle(hashAlgorithmId, Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.BCRYPT_ALG_HANDLE_HMAC_FLAG, out hashSizeInBytes);
			if (destination.Length < hashSizeInBytes)
			{
				throw new CryptographicException();
			}
			HashUpdateAndFinish(cachedBCryptAlgorithmHandle, hashSizeInBytes, key, source, destination);
			return hashSizeInBytes;
		}

		public static void HashDataXof(string hashAlgorithmId, ReadOnlySpan<byte> source, Span<byte> destination)
		{
			HashDataUsingPseudoHandle(hashAlgorithmId, source, default, isHmac: false, destination, out var _);
		}

		public static int HashData(string hashAlgorithmId, ReadOnlySpan<byte> source, Span<byte> destination)
		{
			int hashSizeInBytes;
			if (Interop.BCrypt.PseudoHandlesSupported)
			{
				HashDataUsingPseudoHandle(hashAlgorithmId, source, default, isHmac: false, destination, out hashSizeInBytes);
				return hashSizeInBytes;
			}
			SafeBCryptAlgorithmHandle cachedBCryptAlgorithmHandle = Interop.BCrypt.BCryptAlgorithmCache.GetCachedBCryptAlgorithmHandle(hashAlgorithmId, Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.None, out hashSizeInBytes);
			if (destination.Length < hashSizeInBytes)
			{
				throw new CryptographicException();
			}
			HashUpdateAndFinish(cachedBCryptAlgorithmHandle, hashSizeInBytes, default, source, destination);
			return hashSizeInBytes;
		}

		private unsafe static void HashDataUsingPseudoHandle(string hashAlgorithmId, ReadOnlySpan<byte> source, ReadOnlySpan<byte> key, bool isHmac, Span<byte> destination, out int hashSize)
		{
			hashSize = 0;
			Interop.BCrypt.BCryptAlgPseudoHandle bCryptAlgPseudoHandle;
			int num;
			switch (hashAlgorithmId)
			{
			case "MD5":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_MD5_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_MD5_ALG_HANDLE);
				num = 16;
				break;
			case "SHA1":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA1_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA1_ALG_HANDLE);
				num = 20;
				break;
			case "SHA256":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA256_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA256_ALG_HANDLE);
				num = 32;
				break;
			case "SHA384":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA384_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA384_ALG_HANDLE);
				num = 48;
				break;
			case "SHA512":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA512_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA512_ALG_HANDLE);
				num = 64;
				break;
			case "SHA3-256":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA3_256_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA3_256_ALG_HANDLE);
				num = 32;
				break;
			case "SHA3-384":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA3_384_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA3_384_ALG_HANDLE);
				num = 48;
				break;
			case "SHA3-512":
				bCryptAlgPseudoHandle = (isHmac ? Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_HMAC_SHA3_512_ALG_HANDLE : Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_SHA3_512_ALG_HANDLE);
				num = 64;
				break;
			case "CSHAKE128":
				bCryptAlgPseudoHandle = Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_CSHAKE128_ALG_HANDLE;
				num = destination.Length;
				break;
			case "CSHAKE256":
				bCryptAlgPseudoHandle = Interop.BCrypt.BCryptAlgPseudoHandle.BCRYPT_CSHAKE256_ALG_HANDLE;
				num = destination.Length;
				break;
			default:
				throw new CryptographicException();
			}
			if (destination.Length < num)
			{
				throw new CryptographicException();
			}
			fixed (byte* reference = &MemoryMarshal.GetReference(key))
			{
				fixed (byte* reference2 = &MemoryMarshal.GetReference(source))
				{
					fixed (byte* nonNullPinnableReference = &Helpers.GetNonNullPinnableReference(destination))
					{
						Interop.BCrypt.NTSTATUS nTSTATUS = Interop.BCrypt.BCryptHash((nuint)bCryptAlgPseudoHandle, reference, key.Length, reference2, source.Length, nonNullPinnableReference, num);
						if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
						{
							throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
						}
					}
				}
			}
			hashSize = num;
		}

		private static void HashUpdateAndFinish(SafeBCryptAlgorithmHandle algHandle, int hashSize, ReadOnlySpan<byte> key, ReadOnlySpan<byte> source, Span<byte> destination)
		{
			Interop.BCrypt.NTSTATUS nTSTATUS = Interop.BCrypt.BCryptCreateHash(algHandle, out var phHash, IntPtr.Zero, 0, key, key.Length, Interop.BCrypt.BCryptCreateHashFlags.None);
			if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
			{
				phHash.Dispose();
				throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
			}
			using (phHash)
			{
				nTSTATUS = Interop.BCrypt.BCryptHashData(phHash, source, source.Length, 0);
				if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
				{
					throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
				}
				Interop.BCrypt.BCryptFinishHash(phHash, destination, hashSize, 0);
			}
		}
	}

	public static HashProvider CreateHashProvider(string hashAlgorithmId)
	{
		return new HashProviderCng(hashAlgorithmId, null);
	}

	public static HashProvider CreateMacProvider(string hashAlgorithmId, ReadOnlySpan<byte> key)
	{
		return new HashProviderCng(hashAlgorithmId, key, isHmac: true);
	}

	internal static bool HashSupported(string hashAlgorithmId)
	{
		switch (hashAlgorithmId)
		{
		case "SHA256":
		case "SHA384":
		case "SHA512":
		case "MD5":
		case "SHA1":
			return true;
		case "SHA3-256":
		case "SHA3-384":
		case "SHA3-512":
		case "CSHAKE128":
		case "CSHAKE256":
			return Interop.BCrypt.BCryptAlgorithmCache.IsBCryptAlgorithmSupported(hashAlgorithmId, Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.None);
		default:
			return false;
		}
	}

	internal static bool MacSupported(string hashAlgorithmId)
	{
		switch (hashAlgorithmId)
		{
		case "SHA256":
		case "SHA384":
		case "SHA512":
		case "MD5":
		case "SHA1":
			return true;
		case "SHA3-256":
		case "SHA3-384":
		case "SHA3-512":
			return Interop.BCrypt.BCryptAlgorithmCache.IsBCryptAlgorithmSupported(hashAlgorithmId, Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.BCRYPT_ALG_HANDLE_HMAC_FLAG);
		default:
			return false;
		}
	}

	internal static bool KmacSupported(string algorithmId)
	{
		if (!(algorithmId == "KMAC128") && !(algorithmId == "KMAC256"))
		{
			return false;
		}
		if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26016))
		{
			return Interop.BCrypt.BCryptAlgorithmCache.IsBCryptAlgorithmSupported(algorithmId, Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.None);
		}
		return false;
	}
}
