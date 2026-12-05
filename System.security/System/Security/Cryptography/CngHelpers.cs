using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Internal.Cryptography;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal static class CngHelpers
{
	private static readonly CngKeyBlobFormat s_cipherKeyBlobFormat = new CngKeyBlobFormat("CipherKeyBlob");

	internal static CryptographicException ToCryptographicException(this Interop.NCrypt.ErrorCode errorCode)
	{
		return ((int)errorCode).ToCryptographicException();
	}

	internal static SafeNCryptProviderHandle OpenStorageProvider(this CngProvider provider)
	{
		string provider2 = provider.Provider;
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptOpenStorageProvider(out var phProvider, provider2, 0);
		if (errorCode != Interop.NCrypt.ErrorCode.ERROR_SUCCESS)
		{
			phProvider.Dispose();
			throw errorCode.ToCryptographicException();
		}
		return phProvider;
	}

	public unsafe static void SetExportPolicy(this SafeNCryptKeyHandle keyHandle, CngExportPolicies exportPolicy)
	{
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptSetProperty(keyHandle, "Export Policy", &exportPolicy, 4, CngPropertyOptions.Persist);
		if (errorCode != Interop.NCrypt.ErrorCode.ERROR_SUCCESS)
		{
			throw errorCode.ToCryptographicException();
		}
	}

	internal unsafe static byte[] GetProperty(this SafeNCryptHandle ncryptHandle, string propertyName, CngPropertyOptions options)
	{
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptGetProperty(ncryptHandle, propertyName, null, 0, out var pcbResult, options);
		switch (errorCode)
		{
		case Interop.NCrypt.ErrorCode.NTE_NOT_FOUND:
			return null;
		default:
			throw errorCode.ToCryptographicException();
		case Interop.NCrypt.ErrorCode.ERROR_SUCCESS:
		{
			byte[] array = new byte[pcbResult];
			fixed (byte* pbOutput = array)
			{
				errorCode = Interop.NCrypt.NCryptGetProperty(ncryptHandle, propertyName, pbOutput, array.Length, out pcbResult, options);
			}
			switch (errorCode)
			{
			case Interop.NCrypt.ErrorCode.NTE_NOT_FOUND:
				return null;
			default:
				throw errorCode.ToCryptographicException();
			case Interop.NCrypt.ErrorCode.ERROR_SUCCESS:
				Array.Resize(ref array, pcbResult);
				return array;
			}
		}
		}
	}

	internal unsafe static string GetPropertyAsString(this SafeNCryptHandle ncryptHandle, string propertyName, CngPropertyOptions options)
	{
		byte[] property = ncryptHandle.GetProperty(propertyName, options);
		if (property == null)
		{
			return null;
		}
		if (property.Length == 0)
		{
			return string.Empty;
		}
		fixed (byte* ptr = &property[0])
		{
			return Marshal.PtrToStringUni((nint)ptr);
		}
	}

	public static int GetPropertyAsDword(this SafeNCryptHandle ncryptHandle, string propertyName, CngPropertyOptions options)
	{
		return GetPropertyAsPrimitive<int>(ncryptHandle, propertyName, options);
	}

	internal static nint GetPropertyAsIntPtr(this SafeNCryptHandle ncryptHandle, string propertyName, CngPropertyOptions options)
	{
		return GetPropertyAsPrimitive<nint>(ncryptHandle, propertyName, options);
	}

	private unsafe static T GetPropertyAsPrimitive<T>(SafeNCryptHandle ncryptHandle, string propertyName, CngPropertyOptions options) where T : unmanaged
	{
		Unsafe.SkipInit(out T val);
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptGetProperty(ncryptHandle, propertyName, &val, sizeof(T), out var _, options);
		return errorCode switch
		{
			Interop.NCrypt.ErrorCode.NTE_NOT_FOUND => default, 
			Interop.NCrypt.ErrorCode.ERROR_SUCCESS => val, 
			_ => throw errorCode.ToCryptographicException(), 
		};
	}

	internal static byte[] GetSymmetricKeyDataIfExportable(this CngKey cngKey, string algorithm)
	{
		using MemoryStream input = new MemoryStream(cngKey.Export(s_cipherKeyBlobFormat));
		using BinaryReader binaryReader = new BinaryReader(input, Encoding.Unicode);
		if (binaryReader.ReadInt32() != 16)
		{
			throw new CryptographicException(SR.Cryptography_KeyBlobParsingError);
		}
		if (binaryReader.ReadInt32() != 1380470851)
		{
			throw new CryptographicException(SR.Cryptography_KeyBlobParsingError);
		}
		int num = binaryReader.ReadInt32();
		binaryReader.ReadInt32();
		string text = new string(binaryReader.ReadChars(num / 2 - 1));
		if (text != algorithm)
		{
			throw new CryptographicException(SR.Format(SR.Cryptography_CngKeyWrongAlgorithm, text, algorithm));
		}
		if (binaryReader.ReadChar() != '\0')
		{
			throw new CryptographicException(SR.Cryptography_KeyBlobParsingError);
		}
		if ((long)binaryReader.ReadInt32() != 1296188491)
		{
			throw new CryptographicException(SR.Cryptography_KeyBlobParsingError);
		}
		if ((long)binaryReader.ReadInt32() != 1)
		{
			throw new CryptographicException(SR.Cryptography_KeyBlobParsingError);
		}
		int count = binaryReader.ReadInt32();
		return binaryReader.ReadBytes(count);
	}

	internal unsafe static ArraySegment<byte> ToBCryptBlob(this in RSAParameters parameters)
	{
		if (parameters.Exponent == null || parameters.Modulus == null)
		{
			throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
		}
		bool flag;
		if (parameters.D == null)
		{
			flag = false;
			if (parameters.P != null || parameters.DP != null || parameters.Q != null || parameters.DQ != null || parameters.InverseQ != null)
			{
				throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
			}
		}
		else
		{
			flag = true;
			if (parameters.P == null || parameters.DP == null || parameters.Q == null || parameters.DQ == null || parameters.InverseQ == null)
			{
				throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
			}
			int num = (parameters.Modulus.Length + 1) / 2;
			if (parameters.D.Length != parameters.Modulus.Length || parameters.P.Length != num || parameters.Q.Length != num || parameters.DP.Length != num || parameters.DQ.Length != num || parameters.InverseQ.Length != num)
			{
				throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
			}
		}
		int num2 = sizeof(Interop.BCrypt.BCRYPT_RSAKEY_BLOB) + parameters.Exponent.Length + parameters.Modulus.Length;
		if (flag)
		{
			num2 += parameters.P.Length + parameters.Q.Length;
		}
		byte[] array = CryptoPool.Rent(num2);
		fixed (byte* ptr = &array[0])
		{
			Interop.BCrypt.BCRYPT_RSAKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_RSAKEY_BLOB*)ptr;
			ptr2->Magic = (flag ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAPRIVATE_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAPUBLIC_MAGIC);
			ptr2->BitLength = parameters.Modulus.Length * 8;
			ptr2->cbPublicExp = parameters.Exponent.Length;
			ptr2->cbModulus = parameters.Modulus.Length;
			if (flag)
			{
				ptr2->cbPrime1 = parameters.P.Length;
				ptr2->cbPrime2 = parameters.Q.Length;
			}
			else
			{
				ptr2->cbPrime1 = (ptr2->cbPrime2 = 0);
			}
			int offset = sizeof(Interop.BCrypt.BCRYPT_RSAKEY_BLOB);
			Interop.BCrypt.Emit(array, ref offset, parameters.Exponent);
			Interop.BCrypt.Emit(array, ref offset, parameters.Modulus);
			if (flag)
			{
				Interop.BCrypt.Emit(array, ref offset, parameters.P);
				Interop.BCrypt.Emit(array, ref offset, parameters.Q);
			}
		}
		return new ArraySegment<byte>(array, 0, num2);
	}

	internal unsafe static void FromBCryptBlob(this ref RSAParameters rsaParams, ReadOnlySpan<byte> rsaBlob, bool includePrivateParameters)
	{
		if (rsaBlob.Length < sizeof(Interop.BCrypt.BCRYPT_RSAKEY_BLOB))
		{
			throw Interop.NCrypt.ErrorCode.E_FAIL.ToCryptographicException();
		}
		fixed (byte* ptr = &rsaBlob[0])
		{
			CheckMagicValueOfKey((Interop.BCrypt.KeyBlobMagicNumber)Unsafe.ReadUnaligned<int>(ptr), includePrivateParameters);
			Interop.BCrypt.BCRYPT_RSAKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_RSAKEY_BLOB*)ptr;
			int offset = sizeof(Interop.BCrypt.BCRYPT_RSAKEY_BLOB);
			rsaParams.Exponent = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPublicExp);
			rsaParams.Modulus = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbModulus);
			if (includePrivateParameters)
			{
				rsaParams.P = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPrime1);
				rsaParams.Q = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPrime2);
				rsaParams.DP = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPrime1);
				rsaParams.DQ = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPrime2);
				rsaParams.InverseQ = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbPrime1);
				rsaParams.D = Interop.BCrypt.Consume(rsaBlob, ref offset, ptr2->cbModulus);
			}
		}
		static void CheckMagicValueOfKey(Interop.BCrypt.KeyBlobMagicNumber magic, bool flag)
		{
			if (flag)
			{
				if (magic != Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAPRIVATE_MAGIC && magic != Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAFULLPRIVATE_MAGIC)
				{
					throw new CryptographicException(SR.Cryptography_NotValidPrivateKey);
				}
			}
			else if (magic != Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAPUBLIC_MAGIC && magic != Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAPRIVATE_MAGIC && magic != Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_RSAFULLPRIVATE_MAGIC)
			{
				throw new CryptographicException(SR.Cryptography_NotValidPublicOrPrivateKey);
			}
		}
	}
}
