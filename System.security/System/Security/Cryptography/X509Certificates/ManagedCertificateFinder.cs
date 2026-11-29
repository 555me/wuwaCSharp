using System.Formats.Asn1;
using System.Numerics;
using System.Security.Cryptography.X509Certificates.Asn1;

namespace System.Security.Cryptography.X509Certificates;

internal abstract class ManagedCertificateFinder : IFindPal, IDisposable
{
	private readonly X509Certificate2Collection _findFrom;

	private readonly X509Certificate2Collection _copyTo;

	private readonly bool _validOnly;

	internal ManagedCertificateFinder(X509Certificate2Collection findFrom, X509Certificate2Collection copyTo, bool validOnly)
	{
		_findFrom = findFrom;
		_copyTo = copyTo;
		_validOnly = validOnly;
	}

	public string NormalizeOid(string maybeOid, OidGroup expectedGroup)
	{
		Oid oid = new Oid(maybeOid);
		if (!StringComparer.OrdinalIgnoreCase.Equals(oid.Value, maybeOid))
		{
			return oid.Value;
		}
		FindPal.ValidateOidValue(maybeOid);
		return maybeOid;
	}

	public void FindByThumbprint(byte[] thumbprint)
	{
		FindCore(thumbprint, FindPredicate);
		static bool FindPredicate(byte[] array, X509Certificate2 certificate)
		{
			if (array.Length != 20)
			{
				return false;
			}
			Span<byte> span = stackalloc byte[20];
			if (!certificate.TryGetCertHash(HashAlgorithmName.SHA1, span, out var bytesWritten) || bytesWritten != 20)
			{
				throw new CryptographicException();
			}
			return span.SequenceEqual(array);
		}
	}

	public void FindBySubjectName(string subjectName)
	{
		FindCore(subjectName, (string value, X509Certificate2 cert) => X500NameEncoder.X500DistinguishedNameDecode(cert.SubjectName.RawData, printOid: false, X500DistinguishedNameFlags.None).Contains(value, StringComparison.OrdinalIgnoreCase));
	}

	public void FindBySubjectDistinguishedName(string subjectDistinguishedName)
	{
		FindCore(subjectDistinguishedName, (string x, X509Certificate2 cert) => StringComparer.OrdinalIgnoreCase.Equals(x, cert.Subject));
	}

	public void FindByIssuerName(string issuerName)
	{
		FindCore(issuerName, (string value, X509Certificate2 cert) => X500NameEncoder.X500DistinguishedNameDecode(cert.IssuerName.RawData, printOid: false, X500DistinguishedNameFlags.None).Contains(value, StringComparison.OrdinalIgnoreCase));
	}

	public void FindByIssuerDistinguishedName(string issuerDistinguishedName)
	{
		FindCore(issuerDistinguishedName, (string x, X509Certificate2 cert) => StringComparer.OrdinalIgnoreCase.Equals(x, cert.Issuer));
	}

	public void FindBySerialNumber(BigInteger hexValue, BigInteger decimalValue)
	{
		FindCore((hexValue, decimalValue), ((BigInteger hexValue, BigInteger decimalValue) state, X509Certificate2 cert) =>
		{
			byte[] serialNumber = cert.GetSerialNumber();
			BigInteger other = new BigInteger(serialNumber, isUnsigned: true);
			return state.hexValue.Equals(other) || state.decimalValue.Equals(other);
		});
	}

	private static DateTime NormalizeDateTime(DateTime dateTime)
	{
		if (dateTime.Kind == DateTimeKind.Utc)
		{
			return dateTime.ToLocalTime();
		}
		return dateTime;
	}

	public void FindByTimeValid(DateTime dateTime)
	{
		DateTime state = NormalizeDateTime(dateTime);
		FindCore(state, (DateTime normalized, X509Certificate2 cert) => cert.NotBefore <= normalized && normalized <= cert.NotAfter);
	}

	public void FindByTimeNotYetValid(DateTime dateTime)
	{
		DateTime state = NormalizeDateTime(dateTime);
		FindCore(state, (DateTime normalized, X509Certificate2 cert) => cert.NotBefore > normalized);
	}

	public void FindByTimeExpired(DateTime dateTime)
	{
		DateTime state = NormalizeDateTime(dateTime);
		FindCore(state, (DateTime normalized, X509Certificate2 cert) => cert.NotAfter < normalized);
	}

	public void FindByTemplateName(string templateName)
	{
		FindCore(templateName, (string x, X509Certificate2 cert) =>
		{
			X509Extension x509Extension = FindExtension(cert, "1.3.6.1.4.1.311.20.2");
			if (x509Extension != null)
			{
				string y;
				try
				{
					AsnReader asnReader = new AsnReader(x509Extension.RawData, AsnEncodingRules.DER);
					y = asnReader.ReadAnyAsnString();
					asnReader.ThrowIfNotEmpty();
				}
				catch (AsnContentException inner)
				{
					throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(x, y))
				{
					return true;
				}
			}
			x509Extension = FindExtension(cert, "1.3.6.1.4.1.311.21.7");
			if (x509Extension != null)
			{
				CertificateTemplateAsn certificateTemplateAsn = CertificateTemplateAsn.Decode(x509Extension.RawData, AsnEncodingRules.DER);
				if (StringComparer.Ordinal.Equals(x, certificateTemplateAsn.TemplateID))
				{
					return true;
				}
			}
			return false;
		});
	}

	public void FindByApplicationPolicy(string oidValue)
	{
		FindCore(oidValue, (string x, X509Certificate2 cert) =>
		{
			X509Extension x509Extension = FindExtension(cert, "2.5.29.37");
			if (x509Extension == null)
			{
				return true;
			}
			foreach (Oid enhancedKeyUsage in ((X509EnhancedKeyUsageExtension)x509Extension).EnhancedKeyUsages)
			{
				if (StringComparer.Ordinal.Equals(x, enhancedKeyUsage.Value))
				{
					return true;
				}
			}
			return false;
		});
	}

	public void FindByCertificatePolicy(string oidValue)
	{
		FindCore(oidValue, (string item, X509Certificate2 cert) =>
		{
			X509Extension x509Extension = FindExtension(cert, "2.5.29.32");
			return x509Extension != null && CertificatePolicyChain.ReadCertPolicyExtension(x509Extension.RawData).Contains(item);
		});
	}

	public void FindByExtension(string oidValue)
	{
		FindCore(oidValue, (string extensionOid, X509Certificate2 cert) => FindExtension(cert, extensionOid) != null);
	}

	public void FindByKeyUsage(X509KeyUsageFlags keyUsage)
	{
		FindCore(keyUsage, (X509KeyUsageFlags x509KeyUsageFlags, X509Certificate2 cert) =>
		{
			X509Extension x509Extension = FindExtension(cert, "2.5.29.15");
			return x509Extension == null || (((X509KeyUsageExtension)x509Extension).KeyUsages & x509KeyUsageFlags) == x509KeyUsageFlags;
		});
	}

	protected abstract byte[] GetSubjectPublicKeyInfo(X509Certificate2 cert);

	public void FindBySubjectKeyIdentifier(byte[] keyIdentifier)
	{
		FindCore(keyIdentifier, (byte[] array, X509Certificate2 cert) =>
		{
			X509Extension x509Extension = FindExtension(cert, "2.5.29.14");
			scoped Span<byte> span;
			if (x509Extension != null)
			{
				span = X509SubjectKeyIdentifierExtension.DecodeX509SubjectKeyIdentifierExtension(x509Extension.RawData);
			}
			else
			{
				span = stackalloc byte[20];
				SHA1.HashData(GetSubjectPublicKeyInfo(cert), span);
			}
			return span.SequenceEqual(array);
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private static X509Extension FindExtension(X509Certificate2 cert, string extensionOid)
	{
		if (cert.Extensions == null || cert.Extensions.Count == 0)
		{
			return null;
		}
		foreach (X509Extension extension in cert.Extensions)
		{
			if (extension != null && extension.Oid != null && StringComparer.Ordinal.Equals(extensionOid, extension.Oid.Value))
			{
				return extension;
			}
		}
		return null;
	}

	protected abstract X509Certificate2 CloneCertificate(X509Certificate2 cert);

	private void FindCore<TState>(TState state, Func<TState, X509Certificate2, bool> predicate)
	{
		X509Certificate2Collection findFrom = _findFrom;
		int count = findFrom.Count;
		for (int i = 0; i < count; i++)
		{
			X509Certificate2 x509Certificate = findFrom[i];
			if (predicate(state, x509Certificate) && (!_validOnly || IsCertValid(x509Certificate)))
			{
				X509Certificate2 certificate = CloneCertificate(x509Certificate);
				_copyTo.Add(certificate);
			}
		}
	}

	private static bool IsCertValid(X509Certificate2 cert)
	{
		try
		{
			using X509Chain x509Chain = new X509Chain
			{
				ChainPolicy = 
				{
					RevocationMode = X509RevocationMode.NoCheck,
					RevocationFlag = X509RevocationFlag.ExcludeRoot
				}
			};
			bool result = x509Chain.Build(cert);
			int count = x509Chain.ChainElements.Count;
			for (int i = 0; i < count; i++)
			{
				x509Chain.ChainElements[i].Certificate.Dispose();
			}
			return result;
		}
		catch (CryptographicException)
		{
			return false;
		}
	}
}
