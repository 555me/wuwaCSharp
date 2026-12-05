using System.Resources;
using FxResources.System.Security.Cryptography;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Security.Cryptography.SR)));

	internal static string Arg_CryptographyException => GetResourceString("Arg_CryptographyException");

	internal static string Arg_EmptyOrNullArray => GetResourceString("Arg_EmptyOrNullArray");

	internal static string Arg_EmptyOrNullString => GetResourceString("Arg_EmptyOrNullString");

	internal static string Arg_EmptySpan => GetResourceString("Arg_EmptySpan");

	internal static string Arg_EnumIllegalVal => GetResourceString("Arg_EnumIllegalVal");

	internal static string Arg_InvalidHandle => GetResourceString("Arg_InvalidHandle");

	internal static string Arg_InvalidType => GetResourceString("Arg_InvalidType");

	internal static string Arg_RankMultiDimNotSupported => GetResourceString("Arg_RankMultiDimNotSupported");

	internal static string Argument_Asn1_InvalidCharacterString => GetResourceString("Argument_Asn1_InvalidCharacterString");

	internal static string Argument_Asn1_InvalidStringContents => GetResourceString("Argument_Asn1_InvalidStringContents");

	internal static string Argument_DestinationTooShort => GetResourceString("Argument_DestinationTooShort");

	internal static string Argument_EmptyString => GetResourceString("Argument_EmptyString");

	internal static string Argument_Invalid_SafeHandleInvalidOrClosed => GetResourceString("Argument_Invalid_SafeHandleInvalidOrClosed");

	internal static string Argument_InvalidFlag => GetResourceString("Argument_InvalidFlag");

	internal static string Argument_InvalidHostnameOrIPAddress => GetResourceString("Argument_InvalidHostnameOrIPAddress");

	internal static string Argument_InvalidNameType => GetResourceString("Argument_InvalidNameType");

	internal static string Argument_InvalidOffLen => GetResourceString("Argument_InvalidOffLen");

	internal static string Argument_InvalidOidValue => GetResourceString("Argument_InvalidOidValue");

	internal static string Argument_InvalidRandomRange => GetResourceString("Argument_InvalidRandomRange");

	internal static string Argument_InvalidSerialNumberBytes => GetResourceString("Argument_InvalidSerialNumberBytes");

	internal static string Argument_InvalidValue => GetResourceString("Argument_InvalidValue");

	internal static string Argument_StreamNotReadable => GetResourceString("Argument_StreamNotReadable");

	internal static string Argument_StreamNotWritable => GetResourceString("Argument_StreamNotWritable");

	internal static string Argument_BitsMustBeWholeBytes => GetResourceString("Argument_BitsMustBeWholeBytes");

	internal static string Argument_PemEncoding_NoPemFound => GetResourceString("Argument_PemEncoding_NoPemFound");

	internal static string Argument_PemEncoding_InvalidLabel => GetResourceString("Argument_PemEncoding_InvalidLabel");

	internal static string Argument_PemEncoding_EncodedSizeTooLarge => GetResourceString("Argument_PemEncoding_EncodedSizeTooLarge");

	internal static string Argument_PemImport_NoPemFound => GetResourceString("Argument_PemImport_NoPemFound");

	internal static string Argument_PemImport_AmbiguousPem => GetResourceString("Argument_PemImport_AmbiguousPem");

	internal static string Argument_PemImport_EncryptedPem => GetResourceString("Argument_PemImport_EncryptedPem");

	internal static string Argument_X500_EmailTooLong => GetResourceString("Argument_X500_EmailTooLong");

	internal static string Argument_X500_InvalidCountryOrRegion => GetResourceString("Argument_X500_InvalidCountryOrRegion");

	internal static string ArgumentOutOfRange_IndexMustBeLess => GetResourceString("ArgumentOutOfRange_IndexMustBeLess");

	internal static string ArgumentOutOfRange_KOut_Too_Large => GetResourceString("ArgumentOutOfRange_KOut_Too_Large");

	internal static string ArgumentOutOfRange_NeedNonNegNum => GetResourceString("ArgumentOutOfRange_NeedNonNegNum");

	internal static string CryptoConfigNotSupported => GetResourceString("CryptoConfigNotSupported");

	internal static string Cryptography_AlgKdfRequiresChars => GetResourceString("Cryptography_AlgKdfRequiresChars");

	internal static string Cryptography_AlgorithmNotSupported => GetResourceString("Cryptography_AlgorithmNotSupported");

	internal static string Cryptography_AlgorithmTypesMustBeVisible => GetResourceString("Cryptography_AlgorithmTypesMustBeVisible");

	internal static string Cryptography_ArgDSARequiresDSAKey => GetResourceString("Cryptography_ArgDSARequiresDSAKey");

	internal static string Cryptography_ArgECDHKeySizeMismatch => GetResourceString("Cryptography_ArgECDHKeySizeMismatch");

	internal static string Cryptography_ArgECDHRequiresECDHKey => GetResourceString("Cryptography_ArgECDHRequiresECDHKey");

	internal static string Cryptography_ArgECDsaRequiresECDsaKey => GetResourceString("Cryptography_ArgECDsaRequiresECDsaKey");

	internal static string Cryptography_ArgRSARequiresRSAKey => GetResourceString("Cryptography_ArgRSARequiresRSAKey");

	internal static string Cryptography_AuthTagMismatch => GetResourceString("Cryptography_AuthTagMismatch");

	internal static string Cryptography_Cert_AlreadyHasPrivateKey => GetResourceString("Cryptography_Cert_AlreadyHasPrivateKey");

	internal static string Cryptography_CertReq_AlgorithmMustMatch => GetResourceString("Cryptography_CertReq_AlgorithmMustMatch");

	internal static string Cryptography_CertReq_BasicConstraintsRequired => GetResourceString("Cryptography_CertReq_BasicConstraintsRequired");

	internal static string Cryptography_CertReq_DatesReversed => GetResourceString("Cryptography_CertReq_DatesReversed");

	internal static string Cryptography_CertReq_DuplicateExtension => GetResourceString("Cryptography_CertReq_DuplicateExtension");

	internal static string Cryptography_CertReq_ExtensionRequestInOtherAttributes => GetResourceString("Cryptography_CertReq_ExtensionRequestInOtherAttributes");

	internal static string Cryptography_CertReq_IssuerBasicConstraintsInvalid => GetResourceString("Cryptography_CertReq_IssuerBasicConstraintsInvalid");

	internal static string Cryptography_CertReq_IssuerKeyUsageInvalid => GetResourceString("Cryptography_CertReq_IssuerKeyUsageInvalid");

	internal static string Cryptography_CertReq_IssuerRequiresPrivateKey => GetResourceString("Cryptography_CertReq_IssuerRequiresPrivateKey");

	internal static string Cryptography_CertReq_Load_DuplicateExtensionRequests => GetResourceString("Cryptography_CertReq_Load_DuplicateExtensionRequests");

	internal static string Cryptography_CertReq_Load_VersionTooNew => GetResourceString("Cryptography_CertReq_Load_VersionTooNew");

	internal static string Cryptography_CertReq_MissingOidInCollection => GetResourceString("Cryptography_CertReq_MissingOidInCollection");

	internal static string Cryptography_CertReq_NullValueInCollection => GetResourceString("Cryptography_CertReq_NullValueInCollection");

	internal static string Cryptography_CertReq_NoKeyProvided => GetResourceString("Cryptography_CertReq_NoKeyProvided");

	internal static string Cryptography_CertReq_NotAfterNotNested => GetResourceString("Cryptography_CertReq_NotAfterNotNested");

	internal static string Cryptography_CertReq_NotBeforeNotNested => GetResourceString("Cryptography_CertReq_NotBeforeNotNested");

	internal static string Cryptography_CertReq_RSAPaddingRequired => GetResourceString("Cryptography_CertReq_RSAPaddingRequired");

	internal static string Cryptography_CertReq_SignatureVerificationFailed => GetResourceString("Cryptography_CertReq_SignatureVerificationFailed");

	internal static string Cryptography_CipherModeFeedbackNotSupported => GetResourceString("Cryptography_CipherModeFeedbackNotSupported");

	internal static string Cryptography_CipherModeNotSupported => GetResourceString("Cryptography_CipherModeNotSupported");

	internal static string Cryptography_ConcurrentUseNotSupported => GetResourceString("Cryptography_ConcurrentUseNotSupported");

	internal static string Cryptography_CngKeyWrongAlgorithm => GetResourceString("Cryptography_CngKeyWrongAlgorithm");

	internal static string Cryptography_Config_EncodedOIDError => GetResourceString("Cryptography_Config_EncodedOIDError");

	internal static string Cryptography_CRLBuilder_DatesReversed => GetResourceString("Cryptography_CRLBuilder_DatesReversed");

	internal static string Cryptography_CRLBuilder_IssuerKeyUsageInvalid => GetResourceString("Cryptography_CRLBuilder_IssuerKeyUsageInvalid");

	internal static string Cryptography_CRLBuilder_ReasonNotSupported => GetResourceString("Cryptography_CRLBuilder_ReasonNotSupported");

	internal static string Cryptography_CryptoStream_FlushFinalBlockTwice => GetResourceString("Cryptography_CryptoStream_FlushFinalBlockTwice");

	internal static string Cryptography_CSP_NoPrivateKey => GetResourceString("Cryptography_CSP_NoPrivateKey");

	internal static string Cryptography_CSP_NotFound => GetResourceString("Cryptography_CSP_NotFound");

	internal static string Cryptography_CSP_WrongKeySpec => GetResourceString("Cryptography_CSP_WrongKeySpec");

	internal static string Cryptography_CurveNotSupported => GetResourceString("Cryptography_CurveNotSupported");

	internal static string Cryptography_CustomTrustCertsInSystemMode => GetResourceString("Cryptography_CustomTrustCertsInSystemMode");

	internal static string Cryptography_DefaultAlgorithm_NotSupported => GetResourceString("Cryptography_DefaultAlgorithm_NotSupported");

	internal static string Cryptography_Der_Invalid_Encoding => GetResourceString("Cryptography_Der_Invalid_Encoding");

	internal static string Cryptography_ECC_NamedCurvesOnly => GetResourceString("Cryptography_ECC_NamedCurvesOnly");

	internal static string Cryptography_ECXmlSerializationFormatRequired => GetResourceString("Cryptography_ECXmlSerializationFormatRequired");

	internal static string Cryptography_EncryptedIncorrectLength => GetResourceString("Cryptography_EncryptedIncorrectLength");

	internal static string Cryptography_ExceedKdfExtractLimit => GetResourceString("Cryptography_ExceedKdfExtractLimit");

	internal static string Cryptography_FeedbackSizeNotSupported => GetResourceString("Cryptography_FeedbackSizeNotSupported");

	internal static string Cryptography_FormatterMissingAlgorithm => GetResourceString("Cryptography_FormatterMissingAlgorithm");

	internal static string Cryptography_FormatterMissingKey => GetResourceString("Cryptography_FormatterMissingKey");

	internal static string Cryptography_FromXmlParseError => GetResourceString("Cryptography_FromXmlParseError");

	internal static string Cryptography_HashAlgorithmNameNullOrEmpty => GetResourceString("Cryptography_HashAlgorithmNameNullOrEmpty");

	internal static string Cryptography_HashNotYetFinalized => GetResourceString("Cryptography_HashNotYetFinalized");

	internal static string Cryptography_IncorrectTagLength => GetResourceString("Cryptography_IncorrectTagLength");

	internal static string Cryptography_InvalidBlockSize => GetResourceString("Cryptography_InvalidBlockSize");

	internal static string Cryptography_InvalidCipherMode => GetResourceString("Cryptography_InvalidCipherMode");

	internal static string Cryptography_InvalidContextHandle => GetResourceString("Cryptography_InvalidContextHandle");

	internal static string Cryptography_InvalidCurveKeyParameters => GetResourceString("Cryptography_InvalidCurveKeyParameters");

	internal static string Cryptography_InvalidCurveOid => GetResourceString("Cryptography_InvalidCurveOid");

	internal static string Cryptography_InvalidDsaParameters_MismatchedPGY => GetResourceString("Cryptography_InvalidDsaParameters_MismatchedPGY");

	internal static string Cryptography_InvalidDsaParameters_MismatchedPJ => GetResourceString("Cryptography_InvalidDsaParameters_MismatchedPJ");

	internal static string Cryptography_InvalidDsaParameters_MismatchedQX => GetResourceString("Cryptography_InvalidDsaParameters_MismatchedQX");

	internal static string Cryptography_InvalidDsaParameters_MissingFields => GetResourceString("Cryptography_InvalidDsaParameters_MissingFields");

	internal static string Cryptography_InvalidDsaParameters_QRestriction_LargeKey => GetResourceString("Cryptography_InvalidDsaParameters_QRestriction_LargeKey");

	internal static string Cryptography_InvalidDsaParameters_QRestriction_ShortKey => GetResourceString("Cryptography_InvalidDsaParameters_QRestriction_ShortKey");

	internal static string Cryptography_InvalidDsaParameters_SeedRestriction_ShortKey => GetResourceString("Cryptography_InvalidDsaParameters_SeedRestriction_ShortKey");

	internal static string Cryptography_InvalidDSASignatureSize => GetResourceString("Cryptography_InvalidDSASignatureSize");

	internal static string Cryptography_InvalidECCharacteristic2Curve => GetResourceString("Cryptography_InvalidECCharacteristic2Curve");

	internal static string Cryptography_InvalidECPrimeCurve => GetResourceString("Cryptography_InvalidECPrimeCurve");

	internal static string Cryptography_InvalidECNamedCurve => GetResourceString("Cryptography_InvalidECNamedCurve");

	internal static string Cryptography_InvalidFeedbackSize => GetResourceString("Cryptography_InvalidFeedbackSize");

	internal static string Cryptography_InvalidFromXmlString => GetResourceString("Cryptography_InvalidFromXmlString");

	internal static string Cryptography_InvalidHandle => GetResourceString("Cryptography_InvalidHandle");

	internal static string Cryptography_InvalidHashAlgorithmOid => GetResourceString("Cryptography_InvalidHashAlgorithmOid");

	internal static string Cryptography_InvalidHashSize => GetResourceString("Cryptography_InvalidHashSize");

	internal static string Cryptography_InvalidIVSize => GetResourceString("Cryptography_InvalidIVSize");

	internal static string Cryptography_InvalidKey_SemiWeak => GetResourceString("Cryptography_InvalidKey_SemiWeak");

	internal static string Cryptography_InvalidKey_Weak => GetResourceString("Cryptography_InvalidKey_Weak");

	internal static string Cryptography_InvalidKeySize => GetResourceString("Cryptography_InvalidKeySize");

	internal static string Cryptography_InvalidNonceLength => GetResourceString("Cryptography_InvalidNonceLength");

	internal static string Cryptography_InvalidOID => GetResourceString("Cryptography_InvalidOID");

	internal static string Cryptography_InvalidOperation => GetResourceString("Cryptography_InvalidOperation");

	internal static string Cryptography_InvalidPadding => GetResourceString("Cryptography_InvalidPadding");

	internal static string Cryptography_InvalidPaddingMode => GetResourceString("Cryptography_InvalidPaddingMode");

	internal static string Cryptography_InvalidStoreHandle => GetResourceString("Cryptography_InvalidStoreHandle");

	internal static string Cryptography_InvalidTagLength => GetResourceString("Cryptography_InvalidTagLength");

	internal static string Cryptography_InvalidTrustCertificate => GetResourceString("Cryptography_InvalidTrustCertificate");

	internal static string Cryptography_Invalid_IA5String => GetResourceString("Cryptography_Invalid_IA5String");

	internal static string Cryptography_KeyBlobParsingError => GetResourceString("Cryptography_KeyBlobParsingError");

	internal static string Cryptography_KeyTooSmall => GetResourceString("Cryptography_KeyTooSmall");

	internal static string Cryptography_MatchBlockSize => GetResourceString("Cryptography_MatchBlockSize");

	internal static string Cryptography_MatchFeedbackSize => GetResourceString("Cryptography_MatchFeedbackSize");

	internal static string Cryptography_Encryption_MessageTooLong => GetResourceString("Cryptography_Encryption_MessageTooLong");

	internal static string Cryptography_InvalidRsaParameters => GetResourceString("Cryptography_InvalidRsaParameters");

	internal static string Cryptography_MissingIV => GetResourceString("Cryptography_MissingIV");

	internal static string Cryptography_MustTransformWholeBlock => GetResourceString("Cryptography_MustTransformWholeBlock");

	internal static string Cryptography_NoPemOfLabel => GetResourceString("Cryptography_NoPemOfLabel");

	internal static string Cryptography_NotValidPrivateKey => GetResourceString("Cryptography_NotValidPrivateKey");

	internal static string Cryptography_NotValidPublicOrPrivateKey => GetResourceString("Cryptography_NotValidPublicOrPrivateKey");

	internal static string Cryptography_Oid_InvalidName => GetResourceString("Cryptography_Oid_InvalidName");

	internal static string Cryptography_Oid_InvalidValue => GetResourceString("Cryptography_Oid_InvalidValue");

	internal static string Cryptography_Oid_SetOnceFriendlyName => GetResourceString("Cryptography_Oid_SetOnceFriendlyName");

	internal static string Cryptography_Oid_SetOnceValue => GetResourceString("Cryptography_Oid_SetOnceValue");

	internal static string Cryptography_Okm_TooLarge => GetResourceString("Cryptography_Okm_TooLarge");

	internal static string Cryptography_OpenEphemeralKeyHandleWithoutEphemeralFlag => GetResourceString("Cryptography_OpenEphemeralKeyHandleWithoutEphemeralFlag");

	internal static string Cryptography_OpenInvalidHandle => GetResourceString("Cryptography_OpenInvalidHandle");

	internal static string Cryptography_PartialBlock => GetResourceString("Cryptography_PartialBlock");

	internal static string Cryptography_PasswordDerivedBytes_InvalidAlgorithm => GetResourceString("Cryptography_PasswordDerivedBytes_InvalidAlgorithm");

	internal static string Cryptography_PasswordDerivedBytes_InvalidIV => GetResourceString("Cryptography_PasswordDerivedBytes_InvalidIV");

	internal static string Cryptography_PasswordDerivedBytes_TooManyBytes => GetResourceString("Cryptography_PasswordDerivedBytes_TooManyBytes");

	internal static string Cryptography_PasswordDerivedBytes_ValuesFixed => GetResourceString("Cryptography_PasswordDerivedBytes_ValuesFixed");

	internal static string Cryptography_Pfx_BadPassword => GetResourceString("Cryptography_Pfx_BadPassword");

	internal static string Cryptography_Pfx_NoCertificates => GetResourceString("Cryptography_Pfx_NoCertificates");

	internal static string Cryptography_Pkcs_InvalidSignatureParameters => GetResourceString("Cryptography_Pkcs_InvalidSignatureParameters");

	internal static string Cryptography_Pkcs_PssParametersMgfHashMismatch => GetResourceString("Cryptography_Pkcs_PssParametersMgfHashMismatch");

	internal static string Cryptography_Pkcs_PssParametersMgfNotSupported => GetResourceString("Cryptography_Pkcs_PssParametersMgfNotSupported");

	internal static string Cryptography_Pkcs_PssParametersSaltMismatch => GetResourceString("Cryptography_Pkcs_PssParametersSaltMismatch");

	internal static string Cryptography_Pkcs8_EncryptedReadFailed => GetResourceString("Cryptography_Pkcs8_EncryptedReadFailed");

	internal static string Cryptography_PlaintextCiphertextLengthMismatch => GetResourceString("Cryptography_PlaintextCiphertextLengthMismatch");

	internal static string Cryptography_PlaintextTooLarge => GetResourceString("Cryptography_PlaintextTooLarge");

	internal static string Cryptography_PrivateKey_DoesNotMatch => GetResourceString("Cryptography_PrivateKey_DoesNotMatch");

	internal static string Cryptography_PrivateKey_WrongAlgorithm => GetResourceString("Cryptography_PrivateKey_WrongAlgorithm");

	internal static string Cryptography_Prk_TooSmall => GetResourceString("Cryptography_Prk_TooSmall");

	internal static string Cryptography_RC2_EKS40 => GetResourceString("Cryptography_RC2_EKS40");

	internal static string Cryptography_RC2_EKSKS => GetResourceString("Cryptography_RC2_EKSKS");

	internal static string Cryptography_RC2_EKSKS2 => GetResourceString("Cryptography_RC2_EKSKS2");

	internal static string Cryptography_Rijndael_BlockSize => GetResourceString("Cryptography_Rijndael_BlockSize");

	internal static string Cryptography_RSA_DecryptWrongSize => GetResourceString("Cryptography_RSA_DecryptWrongSize");

	internal static string Cryptography_RSAPrivateKey_VersionTooNew => GetResourceString("Cryptography_RSAPrivateKey_VersionTooNew");

	internal static string Cryptography_SignHash_WrongSize => GetResourceString("Cryptography_SignHash_WrongSize");

	internal static string Cryptography_TlsRequiresLabelAndSeed => GetResourceString("Cryptography_TlsRequiresLabelAndSeed");

	internal static string Cryptography_UnexpectedTransformTruncation => GetResourceString("Cryptography_UnexpectedTransformTruncation");

	internal static string Cryptography_UnknownAlgorithmIdentifier => GetResourceString("Cryptography_UnknownAlgorithmIdentifier");

	internal static string Cryptography_UnknownHashAlgorithm => GetResourceString("Cryptography_UnknownHashAlgorithm");

	internal static string Cryptography_UnknownKeyAlgorithm => GetResourceString("Cryptography_UnknownKeyAlgorithm");

	internal static string Cryptography_UnknownPaddingMode => GetResourceString("Cryptography_UnknownPaddingMode");

	internal static string Cryptography_UnknownSignatureFormat => GetResourceString("Cryptography_UnknownSignatureFormat");

	internal static string Cryptography_UnsupportedPaddingMode => GetResourceString("Cryptography_UnsupportedPaddingMode");

	internal static string Cryptography_X500_MultiValued => GetResourceString("Cryptography_X500_MultiValued");

	internal static string Cryptography_X509_AIA_MustNotBuildEmpty => GetResourceString("Cryptography_X509_AIA_MustNotBuildEmpty");

	internal static string Cryptography_X509_AIA_NullValue => GetResourceString("Cryptography_X509_AIA_NullValue");

	internal static string Cryptography_X509_AKID_NoSKID => GetResourceString("Cryptography_X509_AKID_NoSKID");

	internal static string Cryptography_X509_CDP_MustNotBuildEmpty => GetResourceString("Cryptography_X509_CDP_MustNotBuildEmpty");

	internal static string Cryptography_X509_CDP_NullValue => GetResourceString("Cryptography_X509_CDP_NullValue");

	internal static string Cryptography_X509_ChainBuildingFailed => GetResourceString("Cryptography_X509_ChainBuildingFailed");

	internal static string Cryptography_X509_ExportFailed => GetResourceString("Cryptography_X509_ExportFailed");

	internal static string Cryptography_X509_ExtensionMismatch => GetResourceString("Cryptography_X509_ExtensionMismatch");

	internal static string Cryptography_X509_InvalidContentType => GetResourceString("Cryptography_X509_InvalidContentType");

	internal static string Cryptography_X509_InvalidFindType => GetResourceString("Cryptography_X509_InvalidFindType");

	internal static string Cryptography_X509_InvalidFindValue => GetResourceString("Cryptography_X509_InvalidFindValue");

	internal static string Cryptography_X509_InvalidFlagCombination => GetResourceString("Cryptography_X509_InvalidFlagCombination");

	internal static string Cryptography_X509_NoOrMismatchedPemKey => GetResourceString("Cryptography_X509_NoOrMismatchedPemKey");

	internal static string Cryptography_X509_NoPemCertificate => GetResourceString("Cryptography_X509_NoPemCertificate");

	internal static string Cryptography_X509_PKCS12_LimitExceeded => GetResourceString("Cryptography_X509_PKCS12_LimitExceeded");

	internal static string Cryptography_X509_PKCS12_LimitsReadOnly => GetResourceString("Cryptography_X509_PKCS12_LimitsReadOnly");

	internal static string Cryptography_X509_SAN_UnknownIPAddressSize => GetResourceString("Cryptography_X509_SAN_UnknownIPAddressSize");

	internal static string Cryptography_X509_StoreNotOpen => GetResourceString("Cryptography_X509_StoreNotOpen");

	internal static string Cryptography_X509_TooManySANs => GetResourceString("Cryptography_X509_TooManySANs");

	internal static string CryptSetKeyParam_Failed => GetResourceString("CryptSetKeyParam_Failed");

	internal static string CspParameter_invalid => GetResourceString("CspParameter_invalid");

	internal static string HashNameMultipleSetNotSupported => GetResourceString("HashNameMultipleSetNotSupported");

	internal static string InvalidOperation_EnumNotStarted => GetResourceString("InvalidOperation_EnumNotStarted");

	internal static string InvalidOperation_IncorrectImplementation => GetResourceString("InvalidOperation_IncorrectImplementation");

	internal static string InvalidOperation_UnsupportedBlockSize => GetResourceString("InvalidOperation_UnsupportedBlockSize");

	internal static string InvalidOperation_AlreadyReading => GetResourceString("InvalidOperation_AlreadyReading");

	internal static string NotSupported_ECDsa_Csp => GetResourceString("NotSupported_ECDsa_Csp");

	internal static string NotSupported_ECDiffieHellman_Csp => GetResourceString("NotSupported_ECDiffieHellman_Csp");

	internal static string NotSupported_ImmutableX509Certificate => GetResourceString("NotSupported_ImmutableX509Certificate");

	internal static string NotSupported_KeyAlgorithm => GetResourceString("NotSupported_KeyAlgorithm");

	internal static string NotSupported_Method => GetResourceString("NotSupported_Method");

	internal static string NotSupported_SubclassOverride => GetResourceString("NotSupported_SubclassOverride");

	internal static string NotSupported_UnreadableStream => GetResourceString("NotSupported_UnreadableStream");

	internal static string NotSupported_UnseekableStream => GetResourceString("NotSupported_UnseekableStream");

	internal static string NotSupported_UnwritableStream => GetResourceString("NotSupported_UnwritableStream");

	internal static string PlatformNotSupported_CryptographyOpenSSL => GetResourceString("PlatformNotSupported_CryptographyOpenSSL");

	internal static string Unknown_Error => GetResourceString("Unknown_Error");

	internal static string Cryptography_X509_PfxWithoutPassword_MaxAllowedIterationsExceeded => GetResourceString("Cryptography_X509_PfxWithoutPassword_MaxAllowedIterationsExceeded");

	internal static bool UsingResourceKeys()
	{
		return s_usingResourceKeys;
	}

	private static string GetResourceString(string resourceKey)
	{
		if (UsingResourceKeys())
		{
			return resourceKey;
		}
		string result = null;
		try
		{
			result = ResourceManager.GetString(resourceKey);
		}
		catch (MissingManifestResourceException)
		{
		}
		return result;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray2<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1);
	}

	internal static string Format(string resourceFormat, object p1, object p2)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray3<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1, p2);
	}
}
