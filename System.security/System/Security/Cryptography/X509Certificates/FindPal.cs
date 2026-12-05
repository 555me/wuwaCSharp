using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using Internal.Cryptography;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography.X509Certificates;

internal sealed class FindPal : IFindPal, IDisposable
{
	private static readonly Dictionary<string, X509KeyUsageFlags> s_keyUsages = new Dictionary<string, X509KeyUsageFlags>(9, StringComparer.OrdinalIgnoreCase)
	{
		{
			"DigitalSignature",
			X509KeyUsageFlags.DigitalSignature
		},
		{
			"NonRepudiation",
			X509KeyUsageFlags.NonRepudiation
		},
		{
			"KeyEncipherment",
			X509KeyUsageFlags.KeyEncipherment
		},
		{
			"DataEncipherment",
			X509KeyUsageFlags.DataEncipherment
		},
		{
			"KeyAgreement",
			X509KeyUsageFlags.KeyAgreement
		},
		{
			"KeyCertSign",
			X509KeyUsageFlags.KeyCertSign
		},
		{
			"CrlSign",
			X509KeyUsageFlags.CrlSign
		},
		{
			"EncipherOnly",
			X509KeyUsageFlags.EncipherOnly
		},
		{
			"DecipherOnly",
			X509KeyUsageFlags.DecipherOnly
		}
	};

	private readonly StorePal _storePal;

	private readonly X509Certificate2Collection _copyTo;

	private readonly bool _validOnly;

	private static IFindPal OpenPal(X509Certificate2Collection findFrom, X509Certificate2Collection copyTo, bool validOnly)
	{
		return new FindPal(findFrom, copyTo, validOnly);
	}

	public static X509Certificate2Collection FindFromCollection(X509Certificate2Collection coll, X509FindType findType, object findValue, bool validOnly)
	{
		X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
		using (IFindPal findPal = OpenPal(coll, x509Certificate2Collection, validOnly))
		{
			switch (findType)
			{
			case X509FindType.FindByThumbprint:
			{
				byte[] thumbprint = ConfirmedCast<string>(findValue).LaxDecodeHexString();
				findPal.FindByThumbprint(thumbprint);
				break;
			}
			case X509FindType.FindBySubjectName:
			{
				string subjectName = ConfirmedCast<string>(findValue);
				findPal.FindBySubjectName(subjectName);
				break;
			}
			case X509FindType.FindBySubjectDistinguishedName:
			{
				string subjectDistinguishedName = ConfirmedCast<string>(findValue);
				findPal.FindBySubjectDistinguishedName(subjectDistinguishedName);
				break;
			}
			case X509FindType.FindByIssuerName:
			{
				string issuerName = ConfirmedCast<string>(findValue);
				findPal.FindByIssuerName(issuerName);
				break;
			}
			case X509FindType.FindByIssuerDistinguishedName:
			{
				string issuerDistinguishedName = ConfirmedCast<string>(findValue);
				findPal.FindByIssuerDistinguishedName(issuerDistinguishedName);
				break;
			}
			case X509FindType.FindBySerialNumber:
			{
				string text = ConfirmedCast<string>(findValue);
				byte[] array = text.LaxDecodeHexString();
				BigInteger hexValue = new BigInteger(array, isUnsigned: true, isBigEndian: true);
				BigInteger decimalValue = LaxParseDecimalBigInteger(text);
				findPal.FindBySerialNumber(hexValue, decimalValue);
				break;
			}
			case X509FindType.FindByTimeValid:
			{
				DateTime dateTime3 = ConfirmedCast<DateTime>(findValue);
				findPal.FindByTimeValid(dateTime3);
				break;
			}
			case X509FindType.FindByTimeNotYetValid:
			{
				DateTime dateTime2 = ConfirmedCast<DateTime>(findValue);
				findPal.FindByTimeNotYetValid(dateTime2);
				break;
			}
			case X509FindType.FindByTimeExpired:
			{
				DateTime dateTime = ConfirmedCast<DateTime>(findValue);
				findPal.FindByTimeExpired(dateTime);
				break;
			}
			case X509FindType.FindByTemplateName:
			{
				string templateName = ConfirmedCast<string>(findValue);
				findPal.FindByTemplateName(templateName);
				break;
			}
			case X509FindType.FindByApplicationPolicy:
			{
				string oidValue3 = ConfirmedOidValue(findPal, findValue, OidGroup.Policy);
				findPal.FindByApplicationPolicy(oidValue3);
				break;
			}
			case X509FindType.FindByCertificatePolicy:
			{
				string oidValue2 = ConfirmedOidValue(findPal, findValue, OidGroup.Policy);
				findPal.FindByCertificatePolicy(oidValue2);
				break;
			}
			case X509FindType.FindByExtension:
			{
				string oidValue = ConfirmedOidValue(findPal, findValue, OidGroup.ExtensionOrAttribute);
				findPal.FindByExtension(oidValue);
				break;
			}
			case X509FindType.FindByKeyUsage:
			{
				X509KeyUsageFlags keyUsage = ConfirmedX509KeyUsage(findValue);
				findPal.FindByKeyUsage(keyUsage);
				break;
			}
			case X509FindType.FindBySubjectKeyIdentifier:
			{
				byte[] keyIdentifier = ConfirmedCast<string>(findValue).LaxDecodeHexString();
				findPal.FindBySubjectKeyIdentifier(keyIdentifier);
				break;
			}
			default:
				throw new CryptographicException(SR.Cryptography_X509_InvalidFindType);
			}
		}
		return x509Certificate2Collection;
	}

	private static T ConfirmedCast<T>(object findValue)
	{
		if (findValue.GetType() != typeof(T))
		{
			throw new CryptographicException(SR.Cryptography_X509_InvalidFindValue);
		}
		return (T)findValue;
	}

	private static string ConfirmedOidValue(IFindPal findPal, object findValue, OidGroup oidGroup)
	{
		string text = ConfirmedCast<string>(findValue);
		if (text.Length == 0)
		{
			throw new ArgumentException(SR.Argument_InvalidOidValue);
		}
		return findPal.NormalizeOid(text, oidGroup);
	}

	private static X509KeyUsageFlags ConfirmedX509KeyUsage(object findValue)
	{
		if (findValue is X509KeyUsageFlags)
		{
			return (X509KeyUsageFlags)findValue;
		}
		if (findValue is int)
		{
			return (X509KeyUsageFlags)(int)findValue;
		}
		if (findValue is uint)
		{
			return (X509KeyUsageFlags)(uint)findValue;
		}
		if (findValue is string key && s_keyUsages.TryGetValue(key, out var value))
		{
			return value;
		}
		throw new CryptographicException(SR.Cryptography_X509_InvalidFindValue);
	}

	internal static void ValidateOidValue(string keyValue)
	{
		ArgumentNullException.ThrowIfNull(keyValue, "keyValue");
		int length = keyValue.Length;
		if (length < 2)
		{
			throw new ArgumentException(SR.Argument_InvalidOidValue);
		}
		char c = keyValue[0];
		if (c != '0' && c != '1' && c != '2')
		{
			throw new ArgumentException(SR.Argument_InvalidOidValue);
		}
		if (keyValue[1] != '.' || keyValue[length - 1] == '.')
		{
			throw new ArgumentException(SR.Argument_InvalidOidValue);
		}
		for (int i = 1; i < length; i++)
		{
			if (!char.IsDigit(keyValue[i]) && (keyValue[i] != '.' || keyValue[i + 1] == '.'))
			{
				throw new ArgumentException(SR.Argument_InvalidOidValue);
			}
		}
	}

	private static BigInteger LaxParseDecimalBigInteger(string decimalString)
	{
		BigInteger right = new BigInteger(10);
		BigInteger bigInteger = BigInteger.Zero;
		foreach (char c in decimalString)
		{
			if (char.IsAsciiDigit(c))
			{
				bigInteger = BigInteger.Multiply(bigInteger, right);
				bigInteger = BigInteger.Add(bigInteger, c - 48);
			}
		}
		return bigInteger;
	}

	private FindPal(X509Certificate2Collection findFrom, X509Certificate2Collection copyTo, bool validOnly)
	{
		_storePal = (StorePal)StorePal.LinkFromCertificateCollection(findFrom);
		_copyTo = copyTo;
		_validOnly = validOnly;
	}

	public string NormalizeOid(string maybeOid, OidGroup expectedGroup)
	{
		string text = Interop.Crypt32.FindOidInfo(Interop.Crypt32.CryptOidInfoKeyType.CRYPT_OID_INFO_NAME_KEY, maybeOid, expectedGroup, fallBackToAllGroups: true).OID;
		if (text == null)
		{
			text = maybeOid;
			ValidateOidValue(text);
		}
		return text;
	}

	public unsafe void FindByThumbprint(byte[] thumbPrint)
	{
		fixed (byte* value = thumbPrint)
		{
			Interop.Crypt32.DATA_BLOB dATA_BLOB = new Interop.Crypt32.DATA_BLOB(new IntPtr(value), (uint)thumbPrint.Length);
			FindCore<object>(Interop.Crypt32.CertFindType.CERT_FIND_HASH, &dATA_BLOB);
		}
	}

	public unsafe void FindBySubjectName(string subjectName)
	{
		fixed (char* pvFindPara = subjectName)
		{
			FindCore<object>(Interop.Crypt32.CertFindType.CERT_FIND_SUBJECT_STR, pvFindPara);
		}
	}

	public void FindBySubjectDistinguishedName(string subjectDistinguishedName)
	{
		FindCore(subjectDistinguishedName, (string text, SafeCertContextHandle pCertContext) =>
		{
			string certNameInfo = GetCertNameInfo(pCertContext, Interop.Crypt32.CertNameType.CERT_NAME_RDN_TYPE, Interop.Crypt32.CertNameFlags.None);
			return text.Equals(certNameInfo, StringComparison.OrdinalIgnoreCase);
		});
	}

	public unsafe void FindByIssuerName(string issuerName)
	{
		fixed (char* pvFindPara = issuerName)
		{
			FindCore<object>(Interop.Crypt32.CertFindType.CERT_FIND_ISSUER_STR, pvFindPara);
		}
	}

	public void FindByIssuerDistinguishedName(string issuerDistinguishedName)
	{
		FindCore(issuerDistinguishedName, (string text, SafeCertContextHandle pCertContext) =>
		{
			string certNameInfo = GetCertNameInfo(pCertContext, Interop.Crypt32.CertNameType.CERT_NAME_RDN_TYPE, Interop.Crypt32.CertNameFlags.CERT_NAME_ISSUER_FLAG);
			return text.Equals(certNameInfo, StringComparison.OrdinalIgnoreCase);
		});
	}

	public unsafe void FindBySerialNumber(BigInteger hexValue, BigInteger decimalValue)
	{
		FindCore((hexValue, decimalValue), ((BigInteger hexValue, BigInteger decimalValue) state, SafeCertContextHandle pCertContext) =>
		{
			ReadOnlySpan<byte> value = pCertContext.DangerousCertContext->pCertInfo->SerialNumber.DangerousAsSpan();
			BigInteger other = new BigInteger(value, isUnsigned: true);
			GC.KeepAlive(pCertContext);
			return state.hexValue.Equals(other) || state.decimalValue.Equals(other);
		});
	}

	public void FindByTimeValid(DateTime dateTime)
	{
		FindByTime(dateTime, 0);
	}

	public void FindByTimeNotYetValid(DateTime dateTime)
	{
		FindByTime(dateTime, -1);
	}

	public void FindByTimeExpired(DateTime dateTime)
	{
		FindByTime(dateTime, 1);
	}

	private unsafe void FindByTime(DateTime dateTime, int compareResult)
	{
		Interop.Crypt32.FILETIME item = Interop.Crypt32.FILETIME.FromDateTime(dateTime);
		FindCore((item, compareResult), ((Interop.Crypt32.FILETIME fileTime, int compareResult) state, SafeCertContextHandle pCertContext) =>
		{
			int num = Interop.Crypt32.CertVerifyTimeValidity(ref state.fileTime, pCertContext.DangerousCertContext->pCertInfo);
			GC.KeepAlive(pCertContext);
			return num == state.compareResult;
		});
	}

	public unsafe void FindByTemplateName(string templateName)
	{
		FindCore(templateName, (string state, SafeCertContextHandle pCertContext) =>
		{
			bool result = false;
			Interop.Crypt32.CERT_INFO* pCertInfo = pCertContext.DangerousCertContext->pCertInfo;
			Interop.Crypt32.CERT_EXTENSION* ptr = Interop.Crypt32.CertFindExtension("1.3.6.1.4.1.311.20.2", pCertInfo->cExtension, pCertInfo->rgExtension);
			if (ptr != null && !ptr->Value.DangerousAsSpan().DecodeObjectNoThrow(CryptDecodeObjectStructType.X509_UNICODE_ANY_STRING, state, DecodeV1TemplateCallback, out result))
			{
				return false;
			}
			if (!result)
			{
				Interop.Crypt32.CERT_EXTENSION* ptr2 = Interop.Crypt32.CertFindExtension("1.3.6.1.4.1.311.21.7", pCertInfo->cExtension, pCertInfo->rgExtension);
				if (ptr2 != null && !ptr2->Value.DangerousAsSpan().DecodeObjectNoThrow(CryptDecodeObjectStructType.X509_CERTIFICATE_TEMPLATE, state, DecodeV2TemplateCallback, out result))
				{
					return false;
				}
			}
			GC.KeepAlive(pCertContext);
			return result;
		});
		unsafe static bool DecodeV1TemplateCallback(void* pvDecoded, int cbDecoded, string text)
		{
			return MemoryExtensions.Equals(MemoryMarshal.CreateReadOnlySpanFromNullTerminated((char*)((CERT_NAME_VALUE*)pvDecoded)->Value.pbData), text, StringComparison.OrdinalIgnoreCase);
		}
		unsafe static bool DecodeV2TemplateCallback(void* pvDecoded, int cbDecoded, string text)
		{
			string value = Marshal.PtrToStringAnsi(((CERT_TEMPLATE_EXT*)pvDecoded)->pszObjId);
			return (Interop.Crypt32.FindOidInfo(Interop.Crypt32.CryptOidInfoKeyType.CRYPT_OID_INFO_NAME_KEY, text, OidGroup.Template, fallBackToAllGroups: true).OID ?? text).Equals(value, StringComparison.OrdinalIgnoreCase);
		}
	}

	public unsafe void FindByApplicationPolicy(string oidValue)
	{
		FindCore(oidValue, (string text, SafeCertContextHandle pCertContext) =>
		{
			int pcbOIDs = 0;
			if (!Interop.Crypt32.CertGetValidUsages(1, ref pCertContext, out var cNumOIDs, null, ref pcbOIDs))
			{
				return false;
			}
			if (cNumOIDs == -1)
			{
				return true;
			}
			fixed (byte* ptr = new byte[pcbOIDs])
			{
				if (!Interop.Crypt32.CertGetValidUsages(1, ref pCertContext, out cNumOIDs, ptr, ref pcbOIDs))
				{
					return false;
				}
				nint* ptr2 = (nint*)ptr;
				for (int i = 0; i < cNumOIDs; i++)
				{
					string value = Marshal.PtrToStringAnsi(ptr2[i]);
					if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
		});
	}

	public unsafe void FindByCertificatePolicy(string oidValue)
	{
		FindCore(oidValue, (string state, SafeCertContextHandle pCertContext) =>
		{
			Interop.Crypt32.CERT_INFO* pCertInfo = pCertContext.DangerousCertContext->pCertInfo;
			Interop.Crypt32.CERT_EXTENSION* ptr = Interop.Crypt32.CertFindExtension("2.5.29.32", pCertInfo->cExtension, pCertInfo->rgExtension);
			if (ptr == null)
			{
				return false;
			}
			bool result = false;
			if (!ptr->Value.DangerousAsSpan().DecodeObjectNoThrow(CryptDecodeObjectStructType.X509_CERT_POLICIES, state, DecodeObjectCallback, out result))
			{
				return false;
			}
			GC.KeepAlive(pCertContext);
			return result;
		});
		unsafe static bool DecodeObjectCallback(void* pvDecoded, int cbDecoded, string text)
		{
			for (int i = 0; i < ((CERT_POLICIES_INFO*)pvDecoded)->cPolicyInfo; i++)
			{
				string value = Marshal.PtrToStringAnsi(((CERT_POLICIES_INFO*)pvDecoded)->rgPolicyInfo[i].pszPolicyIdentifier);
				if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
	}

	public unsafe void FindByExtension(string oidValue)
	{
		FindCore(oidValue, (string pszObjId, SafeCertContextHandle pCertContext) =>
		{
			Interop.Crypt32.CERT_INFO* pCertInfo = pCertContext.DangerousCertContext->pCertInfo;
			Interop.Crypt32.CERT_EXTENSION* ptr = Interop.Crypt32.CertFindExtension(pszObjId, pCertInfo->cExtension, pCertInfo->rgExtension);
			GC.KeepAlive(pCertContext);
			return ptr != null;
		});
	}

	public unsafe void FindByKeyUsage(X509KeyUsageFlags keyUsage)
	{
		FindCore(keyUsage, (X509KeyUsageFlags x509KeyUsageFlags, SafeCertContextHandle pCertContext) =>
		{
			Interop.Crypt32.CERT_INFO* pCertInfo = pCertContext.DangerousCertContext->pCertInfo;
			if (!Interop.crypt32.CertGetIntendedKeyUsage(Interop.Crypt32.CertEncodingType.All, pCertInfo, out var pbKeyUsage, 4))
			{
				return true;
			}
			GC.KeepAlive(pCertContext);
			return (pbKeyUsage & x509KeyUsageFlags) == x509KeyUsageFlags;
		});
	}

	public unsafe void FindBySubjectKeyIdentifier(byte[] keyIdentifier)
	{
		FindCore(keyIdentifier, (byte[] array, SafeCertContextHandle pCertContext) =>
		{
			int pcbData = 0;
			if (!Interop.Crypt32.CertGetCertificateContextPropertyPtr(pCertContext, Interop.Crypt32.CertContextPropId.CERT_KEY_IDENTIFIER_PROP_ID, null, ref pcbData))
			{
				return false;
			}
			Span<byte> span = stackalloc byte[128];
			if ((uint)pcbData > 128u)
			{
				span = new byte[pcbData];
			}
			fixed (byte* pvData = span)
			{
				if (!Interop.Crypt32.CertGetCertificateContextPropertyPtr(pCertContext, Interop.Crypt32.CertContextPropId.CERT_KEY_IDENTIFIER_PROP_ID, pvData, ref pcbData))
				{
					return false;
				}
			}
			return span.Slice(0, pcbData).SequenceEqual(array);
		});
	}

	public void Dispose()
	{
		_storePal.Dispose();
	}

	private unsafe void FindCore<TState>(TState state, Func<TState, SafeCertContextHandle, bool> filter)
	{
		FindCore(Interop.Crypt32.CertFindType.CERT_FIND_ANY, null, state, filter);
	}

	private unsafe void FindCore<TState>(Interop.Crypt32.CertFindType dwFindType, void* pvFindPara, TState state = default(TState), Func<TState, SafeCertContextHandle, bool> filter = null)
	{
		SafeCertStoreHandle safeCertStoreHandle = Interop.crypt32.CertOpenStore(CertStoreProvider.CERT_STORE_PROV_MEMORY, Interop.Crypt32.CertEncodingType.All, IntPtr.Zero, Interop.Crypt32.CertStoreFlags.CERT_STORE_ENUM_ARCHIVED_FLAG | Interop.Crypt32.CertStoreFlags.CERT_STORE_CREATE_NEW_FLAG, null);
		if (safeCertStoreHandle.IsInvalid)
		{
			CryptographicException ex = Marshal.GetHRForLastWin32Error().ToCryptographicException();
			safeCertStoreHandle.Dispose();
			throw ex;
		}
		SafeCertContextHandle pCertContext = null;
		while (Interop.crypt32.CertFindCertificateInStore(_storePal.SafeCertStoreHandle, dwFindType, pvFindPara, ref pCertContext))
		{
			if ((filter == null || filter(state, pCertContext)) && (!_validOnly || VerifyCertificateIgnoringErrors(pCertContext)) && !Interop.Crypt32.CertAddCertificateLinkToStore(safeCertStoreHandle, pCertContext, Interop.Crypt32.CertStoreAddDisposition.CERT_STORE_ADD_ALWAYS, IntPtr.Zero))
			{
				throw Marshal.GetLastPInvokeError().ToCryptographicException();
			}
		}
		using StorePal storePal = new StorePal(safeCertStoreHandle);
		storePal.CopyTo(_copyTo);
	}

	private static bool VerifyCertificateIgnoringErrors(SafeCertContextHandle pCertContext)
	{
		ChainPal chainPal = (ChainPal)ChainPal.BuildChain(useMachineContext: false, CertificatePal.FromHandle(pCertContext.DangerousGetHandle()), null, null, null, X509RevocationMode.NoCheck, X509RevocationFlag.ExcludeRoot, null, X509ChainTrustMode.System, DateTime.Now, new TimeSpan(0, 0, 0), disableAia: false);
		if (chainPal == null)
		{
			return false;
		}
		using (chainPal)
		{
			if (chainPal.Verify(X509VerificationFlags.NoFlag, out var _) != true)
			{
				return false;
			}
		}
		return true;
	}

	private static string GetCertNameInfo(SafeCertContextHandle pCertContext, Interop.Crypt32.CertNameType dwNameType, Interop.Crypt32.CertNameFlags dwNameFlags)
	{
		return Interop.crypt32.CertGetNameString(pCertContext, dwNameType, dwNameFlags, (Interop.Crypt32.CertNameStringType)33554435);
	}
}
