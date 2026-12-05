using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal static class ECCng
{
	internal static Interop.BCrypt.ECC_CURVE_ALG_ID_ENUM GetHashAlgorithmId(HashAlgorithmName? name)
	{
		if (!name.HasValue || string.IsNullOrEmpty(name.Value.Name))
		{
			return Interop.BCrypt.ECC_CURVE_ALG_ID_ENUM.BCRYPT_NO_CURVE_GENERATION_ALG_ID;
		}
		Interop.Crypt32.CRYPT_OID_INFO cRYPT_OID_INFO = Interop.Crypt32.FindOidInfo(Interop.Crypt32.CryptOidInfoKeyType.CRYPT_OID_INFO_NAME_KEY, name.Value.Name, OidGroup.HashAlgorithm, fallBackToAllGroups: false);
		if (cRYPT_OID_INFO.AlgId == -1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, name.Value.Name);
		}
		return (Interop.BCrypt.ECC_CURVE_ALG_ID_ENUM)cRYPT_OID_INFO.AlgId;
	}

	internal static HashAlgorithmName? GetHashAlgorithmName(Interop.BCrypt.ECC_CURVE_ALG_ID_ENUM hashId)
	{
		Interop.Crypt32.CRYPT_OID_INFO cRYPT_OID_INFO = Interop.Crypt32.FindAlgIdOidInfo(hashId);
		if (cRYPT_OID_INFO.AlgId == -1)
		{
			return null;
		}
		return new HashAlgorithmName(cRYPT_OID_INFO.Name);
	}

	internal unsafe static byte[] GetNamedCurveBlob(ref ECParameters parameters, bool ecdh)
	{
		bool flag = parameters.D != null;
		int num = sizeof(Interop.BCrypt.BCRYPT_ECCKEY_BLOB) + parameters.Q.X.Length + parameters.Q.Y.Length;
		if (flag)
		{
			num += parameters.D.Length;
		}
		byte[] array = new byte[num];
		fixed (byte* ptr = &array[0])
		{
			Interop.BCrypt.BCRYPT_ECCKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_ECCKEY_BLOB*)ptr;
			ptr2->Magic = (ecdh ? EcdhCurveNameToMagicNumber(parameters.Curve.Oid.FriendlyName, flag) : EcdsaCurveNameToMagicNumber(parameters.Curve.Oid.FriendlyName, flag));
			ptr2->cbKey = parameters.Q.X.Length;
			int offset = sizeof(Interop.BCrypt.BCRYPT_ECCKEY_BLOB);
			Interop.BCrypt.Emit(array, ref offset, parameters.Q.X);
			Interop.BCrypt.Emit(array, ref offset, parameters.Q.Y);
			if (flag)
			{
				Interop.BCrypt.Emit(array, ref offset, parameters.D);
			}
		}
		return array;
	}

	internal unsafe static byte[] GetPrimeCurveBlob(ref ECParameters parameters, bool ecdh)
	{
		bool flag = parameters.D != null;
		ECCurve curve = parameters.Curve;
		int num = sizeof(Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB) + curve.Prime.Length + curve.A.Length + curve.B.Length + curve.G.X.Length + curve.G.Y.Length + curve.Order.Length + curve.Cofactor.Length + ((curve.Seed != null) ? curve.Seed.Length : 0) + parameters.Q.X.Length + parameters.Q.Y.Length;
		if (flag)
		{
			num += parameters.D.Length;
		}
		byte[] array = new byte[num];
		fixed (byte* ptr = &array[0])
		{
			Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB*)ptr;
			ptr2->Version = 1;
			Interop.BCrypt.KeyBlobMagicNumber* magic = &ptr2->Magic;
			Interop.BCrypt.KeyBlobMagicNumber keyBlobMagicNumber;
			if (flag)
			{
				keyBlobMagicNumber = (ecdh ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_GENERIC_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_GENERIC_MAGIC);
			}
			else
			{
				keyBlobMagicNumber = (ecdh ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_GENERIC_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_GENERIC_MAGIC);
			}
			*magic = keyBlobMagicNumber;
			ptr2->cbCofactor = curve.Cofactor.Length;
			ptr2->cbFieldLength = parameters.Q.X.Length;
			ptr2->cbSeed = ((curve.Seed != null) ? curve.Seed.Length : 0);
			ptr2->cbSubgroupOrder = curve.Order.Length;
			ptr2->CurveGenerationAlgId = GetHashAlgorithmId(curve.Hash);
			ptr2->CurveType = ConvertToCurveTypeEnum(curve.CurveType);
			int offset = sizeof(Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB);
			Interop.BCrypt.Emit(array, ref offset, curve.Prime);
			Interop.BCrypt.Emit(array, ref offset, curve.A);
			Interop.BCrypt.Emit(array, ref offset, curve.B);
			Interop.BCrypt.Emit(array, ref offset, curve.G.X);
			Interop.BCrypt.Emit(array, ref offset, curve.G.Y);
			Interop.BCrypt.Emit(array, ref offset, curve.Order);
			Interop.BCrypt.Emit(array, ref offset, curve.Cofactor);
			if (curve.Seed != null)
			{
				Interop.BCrypt.Emit(array, ref offset, curve.Seed);
			}
			Interop.BCrypt.Emit(array, ref offset, parameters.Q.X);
			Interop.BCrypt.Emit(array, ref offset, parameters.Q.Y);
			if (flag)
			{
				Interop.BCrypt.Emit(array, ref offset, parameters.D);
			}
		}
		return array;
	}

	internal unsafe static void ExportNamedCurveParameters(ref ECParameters ecParams, byte[] ecBlob, bool includePrivateParameters)
	{
		CheckMagicValueOfKey((Interop.BCrypt.KeyBlobMagicNumber)BitConverter.ToInt32(ecBlob, 0), includePrivateParameters);
		if (ecBlob.Length < sizeof(Interop.BCrypt.BCRYPT_ECCKEY_BLOB))
		{
			throw Interop.NCrypt.ErrorCode.E_FAIL.ToCryptographicException();
		}
		fixed (byte* ptr = &ecBlob[0])
		{
			Interop.BCrypt.BCRYPT_ECCKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_ECCKEY_BLOB*)ptr;
			int offset = sizeof(Interop.BCrypt.BCRYPT_ECCKEY_BLOB);
			ecParams.Q = new ECPoint
			{
				X = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbKey),
				Y = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbKey)
			};
			if (includePrivateParameters)
			{
				ecParams.D = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbKey);
			}
		}
	}

	internal unsafe static void ExportPrimeCurveParameters(ref ECParameters ecParams, byte[] ecBlob, bool includePrivateParameters)
	{
		CheckMagicValueOfKey((Interop.BCrypt.KeyBlobMagicNumber)BitConverter.ToInt32(ecBlob, 0), includePrivateParameters);
		if (ecBlob.Length < sizeof(Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB))
		{
			throw Interop.NCrypt.ErrorCode.E_FAIL.ToCryptographicException();
		}
		fixed (byte* ptr = &ecBlob[0])
		{
			Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB*)ptr;
			ECCurve curve = new ECCurve
			{
				CurveType = ConvertToCurveTypeEnum(ptr2->CurveType),
				Hash = GetHashAlgorithmName(ptr2->CurveGenerationAlgId)
			};
			int offset = sizeof(Interop.BCrypt.BCRYPT_ECCFULLKEY_BLOB);
			curve.Prime = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength);
			curve.A = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength);
			curve.B = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength);
			curve.G = new ECPoint
			{
				X = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength),
				Y = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength)
			};
			curve.Order = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbSubgroupOrder);
			curve.Cofactor = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbCofactor);
			curve.Seed = ((ptr2->cbSeed == 0) ? null : Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbSeed));
			ecParams.Q = new ECPoint
			{
				X = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength),
				Y = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbFieldLength)
			};
			if (includePrivateParameters)
			{
				ecParams.D = Interop.BCrypt.Consume(ecBlob, ref offset, ptr2->cbSubgroupOrder);
			}
			ecParams.Curve = curve;
		}
	}

	internal unsafe static byte[] GetPrimeCurveParameterBlob(ref ECCurve curve)
	{
		byte[] array = new byte[sizeof(Interop.BCrypt.BCRYPT_ECC_PARAMETER_HEADER) + curve.Prime.Length + curve.A.Length + curve.B.Length + curve.G.X.Length + curve.G.Y.Length + curve.Order.Length + curve.Cofactor.Length + ((curve.Seed != null) ? curve.Seed.Length : 0)];
		fixed (byte* ptr = &array[0])
		{
			Interop.BCrypt.BCRYPT_ECC_PARAMETER_HEADER* ptr2 = (Interop.BCrypt.BCRYPT_ECC_PARAMETER_HEADER*)ptr;
			ptr2->Version = 1;
			ptr2->cbCofactor = curve.Cofactor.Length;
			ptr2->cbFieldLength = curve.A.Length;
			ptr2->cbSeed = ((curve.Seed != null) ? curve.Seed.Length : 0);
			ptr2->cbSubgroupOrder = curve.Order.Length;
			ptr2->CurveGenerationAlgId = GetHashAlgorithmId(curve.Hash);
			ptr2->CurveType = ConvertToCurveTypeEnum(curve.CurveType);
			int offset = sizeof(Interop.BCrypt.BCRYPT_ECC_PARAMETER_HEADER);
			Interop.BCrypt.Emit(array, ref offset, curve.Prime);
			Interop.BCrypt.Emit(array, ref offset, curve.A);
			Interop.BCrypt.Emit(array, ref offset, curve.B);
			Interop.BCrypt.Emit(array, ref offset, curve.G.X);
			Interop.BCrypt.Emit(array, ref offset, curve.G.Y);
			Interop.BCrypt.Emit(array, ref offset, curve.Order);
			Interop.BCrypt.Emit(array, ref offset, curve.Cofactor);
			if (curve.Seed != null)
			{
				Interop.BCrypt.Emit(array, ref offset, curve.Seed);
			}
		}
		return array;
	}

	private static void CheckMagicValueOfKey(Interop.BCrypt.KeyBlobMagicNumber magic, bool includePrivateParameters)
	{
		if (includePrivateParameters)
		{
			if (!IsMagicValueOfKeyPrivate(magic))
			{
				throw new CryptographicException(SR.Cryptography_NotValidPrivateKey);
			}
		}
		else if (!IsMagicValueOfKeyPublic(magic))
		{
			throw new CryptographicException(SR.Cryptography_NotValidPublicOrPrivateKey);
		}
	}

	private static bool IsMagicValueOfKeyPrivate(Interop.BCrypt.KeyBlobMagicNumber magic)
	{
		switch (magic)
		{
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P256_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P256_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P384_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P384_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P521_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P521_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_GENERIC_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_GENERIC_MAGIC:
			return true;
		default:
			return false;
		}
	}

	private static bool IsMagicValueOfKeyPublic(Interop.BCrypt.KeyBlobMagicNumber magic)
	{
		switch (magic)
		{
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P256_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P256_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P384_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P384_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P521_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P521_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_GENERIC_MAGIC:
		case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_GENERIC_MAGIC:
			return true;
		default:
			return IsMagicValueOfKeyPrivate(magic);
		}
	}

	private static Interop.BCrypt.KeyBlobMagicNumber EcdsaCurveNameToMagicNumber(string name, bool includePrivateParameters)
	{
		return CngKey.EcdsaCurveNameToAlgorithm(name).Algorithm switch
		{
			"ECDSA_P256" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P256_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P256_MAGIC, 
			"ECDSA_P384" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P384_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P384_MAGIC, 
			"ECDSA_P521" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P521_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P521_MAGIC, 
			_ => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_GENERIC_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_GENERIC_MAGIC, 
		};
	}

	private static Interop.BCrypt.KeyBlobMagicNumber EcdhCurveNameToMagicNumber(string name, bool includePrivateParameters)
	{
		return CngKey.EcdhCurveNameToAlgorithm(name).Algorithm switch
		{
			"ECDH_P256" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P256_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P256_MAGIC, 
			"ECDH_P384" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P384_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P384_MAGIC, 
			"ECDH_P521" => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P521_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P521_MAGIC, 
			_ => includePrivateParameters ? Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_GENERIC_MAGIC : Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_GENERIC_MAGIC, 
		};
	}

	private static Interop.BCrypt.ECC_CURVE_TYPE_ENUM ConvertToCurveTypeEnum(ECCurve.ECCurveType value)
	{
		return (Interop.BCrypt.ECC_CURVE_TYPE_ENUM)value;
	}

	private static ECCurve.ECCurveType ConvertToCurveTypeEnum(Interop.BCrypt.ECC_CURVE_TYPE_ENUM value)
	{
		return (ECCurve.ECCurveType)value;
	}

	internal static SafeNCryptKeyHandle ImportKeyBlob(string blobType, ReadOnlySpan<byte> keyBlob, string curveName, SafeNCryptProviderHandle provider)
	{
		Interop.NCrypt.ErrorCode errorCode;
		SafeNCryptKeyHandle phKey;
		using (SafeUnicodeStringHandle safeUnicodeStringHandle = new SafeUnicodeStringHandle(curveName))
		{
			Interop.BCrypt.BCryptBufferDesc structure = default;
			Interop.BCrypt.BCryptBuffer structure2 = default;
			nint num = IntPtr.Zero;
			nint num2 = IntPtr.Zero;
			try
			{
				num = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
				num2 = Marshal.AllocHGlobal(Marshal.SizeOf(structure2));
				structure2.cbBuffer = (curveName.Length + 1) * 2;
				structure2.BufferType = Interop.BCrypt.CngBufferDescriptors.NCRYPTBUFFER_ECC_CURVE_NAME;
				structure2.pvBuffer = safeUnicodeStringHandle.DangerousGetHandle();
				Marshal.StructureToPtr(structure2, num2, fDeleteOld: false);
				structure.cBuffers = 1;
				structure.pBuffers = num2;
				structure.ulVersion = 0;
				Marshal.StructureToPtr(structure, num, fDeleteOld: false);
				errorCode = Interop.NCrypt.NCryptImportKey(provider, IntPtr.Zero, blobType, num, out phKey, ref MemoryMarshal.GetReference(keyBlob), keyBlob.Length, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(num);
				Marshal.FreeHGlobal(num2);
			}
		}
		if (errorCode != Interop.NCrypt.ErrorCode.ERROR_SUCCESS)
		{
			Exception ex = errorCode.ToCryptographicException();
			phKey.Dispose();
			if (errorCode == Interop.NCrypt.ErrorCode.NTE_INVALID_PARAMETER)
			{
				throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CurveNotSupported, curveName), ex);
			}
			throw ex;
		}
		return phKey;
	}

	internal static CngKey ImportKeyBlob(byte[] ecBlob, string curveName, bool includePrivateParameters)
	{
		CngKeyBlobFormat format = (includePrivateParameters ? CngKeyBlobFormat.EccPrivateBlob : CngKeyBlobFormat.EccPublicBlob);
		CngKey cngKey = CngKey.Import(ecBlob, curveName, format);
		cngKey.ExportPolicy |= CngExportPolicies.AllowPlaintextExport;
		return cngKey;
	}

	internal static CngKey ImportFullKeyBlob(byte[] ecBlob, bool includePrivateParameters)
	{
		CngKeyBlobFormat format = (includePrivateParameters ? CngKeyBlobFormat.EccFullPrivateBlob : CngKeyBlobFormat.EccFullPublicBlob);
		CngKey cngKey = CngKey.Import(ecBlob, format);
		cngKey.ExportPolicy |= CngExportPolicies.AllowPlaintextExport;
		return cngKey;
	}

	internal static byte[] ExportKeyBlob(CngKey key, bool includePrivateParameters)
	{
		CngKeyBlobFormat format = (includePrivateParameters ? CngKeyBlobFormat.EccPrivateBlob : CngKeyBlobFormat.EccPublicBlob);
		return key.Export(format);
	}

	internal static byte[] ExportFullKeyBlob(CngKey key, bool includePrivateParameters)
	{
		CngKeyBlobFormat format = (includePrivateParameters ? CngKeyBlobFormat.EccFullPrivateBlob : CngKeyBlobFormat.EccFullPublicBlob);
		return key.Export(format);
	}

	internal static byte[] ExportKeyBlob(CngKey key, bool includePrivateParameters, out CngKeyBlobFormat format, out string curveName)
	{
		curveName = key.GetCurveName(out var _);
		bool flag = false;
		if (string.IsNullOrEmpty(curveName))
		{
			curveName = null;
			flag = true;
			format = (includePrivateParameters ? CngKeyBlobFormat.EccFullPrivateBlob : CngKeyBlobFormat.EccFullPublicBlob);
		}
		else
		{
			format = (includePrivateParameters ? CngKeyBlobFormat.EccPrivateBlob : CngKeyBlobFormat.EccPublicBlob);
		}
		byte[] array = key.Export(format);
		if (flag)
		{
			FixupGenericBlob(array);
		}
		return array;
	}

	internal static ECParameters ExportExplicitParameters(CngKey key, bool includePrivateParameters)
	{
		if (includePrivateParameters)
		{
			return ExportPrivateExplicitParameters(key);
		}
		byte[] ecBlob = ExportFullKeyBlob(key, includePrivateParameters: false);
		ECParameters ecParams = default;
		ExportPrimeCurveParameters(ref ecParams, ecBlob, includePrivateParameters: false);
		return ecParams;
	}

	internal static ECParameters ExportParameters(CngKey key, bool includePrivateParameters)
	{
		ECParameters ecParams = default;
		string curveName = key.GetCurveName(out var oidValue);
		if (string.IsNullOrEmpty(curveName))
		{
			if (includePrivateParameters)
			{
				return ExportPrivateExplicitParameters(key);
			}
			byte[] ecBlob = ExportFullKeyBlob(key, includePrivateParameters: false);
			ExportPrimeCurveParameters(ref ecParams, ecBlob, includePrivateParameters: false);
		}
		else
		{
			bool flag = CngPkcs8.AllowsOnlyEncryptedExport(key);
			if (includePrivateParameters & flag)
			{
				EccKeyFormatHelper.ReadEncryptedPkcs8(key.ExportPkcs8KeyBlob("DotnetExportPhrase", 1), "DotnetExportPhrase", out var _, out ecParams);
			}
			else
			{
				byte[] ecBlob2 = ExportKeyBlob(key, includePrivateParameters);
				ExportNamedCurveParameters(ref ecParams, ecBlob2, includePrivateParameters);
				ecParams.Curve = ECCurve.CreateFromOid(new Oid(oidValue, curveName));
			}
		}
		return ecParams;
	}

	private static ECParameters ExportPrivateExplicitParameters(CngKey key)
	{
		bool flag = CngPkcs8.AllowsOnlyEncryptedExport(key);
		ECParameters ecParams = default;
		if (flag)
		{
			byte[] ecBlob = ExportFullKeyBlob(key, includePrivateParameters: false);
			ExportPrimeCurveParameters(ref ecParams, ecBlob, includePrivateParameters: false);
			EccKeyFormatHelper.ReadEncryptedPkcs8(key.ExportPkcs8KeyBlob("DotnetExportPhrase", 1), "DotnetExportPhrase", out var _, out var key2);
			ecParams.D = key2.D;
		}
		else
		{
			byte[] ecBlob2 = ExportFullKeyBlob(key, includePrivateParameters: true);
			ExportPrimeCurveParameters(ref ecParams, ecBlob2, includePrivateParameters: true);
		}
		return ecParams;
	}

	private unsafe static void FixupGenericBlob(byte[] blob)
	{
		if (blob.Length <= sizeof(Interop.BCrypt.BCRYPT_ECCKEY_BLOB))
		{
			return;
		}
		fixed (byte* ptr = blob)
		{
			Interop.BCrypt.BCRYPT_ECCKEY_BLOB* ptr2 = (Interop.BCrypt.BCRYPT_ECCKEY_BLOB*)ptr;
			switch (ptr2->Magic)
			{
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P256_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P384_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_P521_MAGIC:
				ptr2->Magic = Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PUBLIC_GENERIC_MAGIC;
				break;
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P256_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P384_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_P521_MAGIC:
				ptr2->Magic = Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDH_PRIVATE_GENERIC_MAGIC;
				break;
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P256_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P384_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_P521_MAGIC:
				ptr2->Magic = Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PUBLIC_GENERIC_MAGIC;
				break;
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P256_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P384_MAGIC:
			case Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_P521_MAGIC:
				ptr2->Magic = Interop.BCrypt.KeyBlobMagicNumber.BCRYPT_ECDSA_PRIVATE_GENERIC_MAGIC;
				break;
			}
		}
	}
}
