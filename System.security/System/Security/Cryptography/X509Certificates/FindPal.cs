using System.Collections.Generic;
using System.Numerics;
using Internal.Cryptography;

namespace System.Security.Cryptography.X509Certificates;

internal sealed class FindPal
{
	private sealed class AndroidCertificateFinder : ManagedCertificateFinder
	{
		public AndroidCertificateFinder(X509Certificate2Collection findFrom, X509Certificate2Collection copyTo, bool validOnly)
			: base(findFrom, copyTo, validOnly)
		{
		}

		protected override byte[] GetSubjectPublicKeyInfo(X509Certificate2 cert)
		{
			return ((AndroidCertificatePal)cert.Pal).SubjectPublicKeyInfo;
		}

		protected override X509Certificate2 CloneCertificate(X509Certificate2 cert)
		{
			return new X509Certificate2(AndroidCertificatePal.FromOtherCert(cert));
		}
	}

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

	private static IFindPal OpenPal(X509Certificate2Collection findFrom, X509Certificate2Collection copyTo, bool validOnly)
	{
		return new AndroidCertificateFinder(findFrom, copyTo, validOnly);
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
}
