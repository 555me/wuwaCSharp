using System.ComponentModel;
using System.Formats.Asn1;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security.Cryptography.X509Certificates.Asn1;
using System.Text;
using Internal.Cryptography;

namespace System.Security.Cryptography.X509Certificates;

public class X509Certificate2 : X509Certificate
{
	private volatile Oid _lazySignatureAlgorithm;

	private volatile int _lazyVersion;

	private volatile X500DistinguishedName _lazySubjectName;

	private volatile X500DistinguishedName _lazyIssuerName;

	private volatile PublicKey _lazyPublicKey;

	private volatile AsymmetricAlgorithm _lazyPrivateKey;

	private volatile X509ExtensionCollection _lazyExtensions;

	private static readonly string[] s_EcPublicKeyPrivateKeyLabels = new string[2] { "EC PRIVATE KEY", "PRIVATE KEY" };

	private static readonly string[] s_RsaPublicKeyPrivateKeyLabels = new string[2] { "RSA PRIVATE KEY", "PRIVATE KEY" };

	private static readonly string[] s_DsaPublicKeyPrivateKeyLabels = new string[1] { "PRIVATE KEY" };

	internal new ICertificatePal Pal => (ICertificatePal)base.Pal;

	public bool Archived
	{
		get
		{
			ThrowIfInvalid();
			return Pal.Archived;
		}
		[SupportedOSPlatform("windows")]
		set
		{
			ThrowIfInvalid();
			Pal.Archived = value;
		}
	}

	public X509ExtensionCollection Extensions
	{
		get
		{
			ThrowIfInvalid();
			X509ExtensionCollection x509ExtensionCollection = _lazyExtensions;
			if (x509ExtensionCollection == null)
			{
				x509ExtensionCollection = new X509ExtensionCollection();
				foreach (X509Extension extension in Pal.Extensions)
				{
					X509Extension x509Extension = CreateCustomExtensionIfAny(extension.Oid);
					if (x509Extension == null)
					{
						x509ExtensionCollection.Add(extension);
						continue;
					}
					x509Extension.CopyFrom(extension);
					x509ExtensionCollection.Add(x509Extension);
				}
				_lazyExtensions = x509ExtensionCollection;
			}
			return x509ExtensionCollection;
		}
	}

	public string FriendlyName
	{
		get
		{
			ThrowIfInvalid();
			return Pal.FriendlyName;
		}
		[SupportedOSPlatform("windows")]
		set
		{
			ThrowIfInvalid();
			Pal.FriendlyName = value;
		}
	}

	public bool HasPrivateKey
	{
		get
		{
			ThrowIfInvalid();
			return Pal.HasPrivateKey;
		}
	}

	[Obsolete("X509Certificate2.PrivateKey is obsolete. Use the appropriate method to get the private key, such as GetRSAPrivateKey, or use the CopyWithPrivateKey method to create a new instance with a private key.", DiagnosticId = "SYSLIB0028", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public AsymmetricAlgorithm? PrivateKey
	{
		get
		{
			ThrowIfInvalid();
			if (!HasPrivateKey)
			{
				return null;
			}
			if (_lazyPrivateKey == null)
			{
				string keyAlgorithm = GetKeyAlgorithm();
				AsymmetricAlgorithm lazyPrivateKey;
				if (!(keyAlgorithm == "1.2.840.113549.1.1.1"))
				{
					if (!(keyAlgorithm == "1.2.840.10040.4.1"))
					{
						throw new NotSupportedException(SR.NotSupported_KeyAlgorithm);
					}
					lazyPrivateKey = Pal.GetDSAPrivateKey();
				}
				else
				{
					lazyPrivateKey = Pal.GetRSAPrivateKey();
				}
				_lazyPrivateKey = lazyPrivateKey;
			}
			return _lazyPrivateKey;
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public X500DistinguishedName IssuerName
	{
		get
		{
			ThrowIfInvalid();
			return _lazyIssuerName ?? (_lazyIssuerName = Pal.IssuerName);
		}
	}

	public DateTime NotAfter => GetNotAfter();

	public DateTime NotBefore => GetNotBefore();

	public PublicKey PublicKey
	{
		get
		{
			ThrowIfInvalid();
			PublicKey publicKey = _lazyPublicKey;
			if (publicKey == null)
			{
				string keyAlgorithm = GetKeyAlgorithm();
				byte[] keyAlgorithmParameters = Pal.KeyAlgorithmParameters;
				byte[] publicKeyValue = Pal.PublicKeyValue;
				Oid oid = new Oid(keyAlgorithm);
				publicKey = (_lazyPublicKey = new PublicKey(oid, new AsnEncodedData(oid, keyAlgorithmParameters), new AsnEncodedData(oid, publicKeyValue), skipCopy: true));
			}
			return publicKey;
		}
	}

	public byte[] RawData => RawDataMemory.ToArray();

	public ReadOnlyMemory<byte> RawDataMemory => PalRawDataMemory;

	public string SerialNumber => GetSerialNumberString();

	public Oid SignatureAlgorithm
	{
		get
		{
			ThrowIfInvalid();
			return _lazySignatureAlgorithm ?? (_lazySignatureAlgorithm = new Oid(Pal.SignatureAlgorithm, null));
		}
	}

	public X500DistinguishedName SubjectName
	{
		get
		{
			ThrowIfInvalid();
			return _lazySubjectName ?? (_lazySubjectName = Pal.SubjectName);
		}
	}

	public string Thumbprint => GetCertHashString();

	public int Version
	{
		get
		{
			ThrowIfInvalid();
			int num = _lazyVersion;
			if (num == 0)
			{
				num = (_lazyVersion = Pal.Version);
			}
			return num;
		}
	}

	public override void Reset()
	{
		_lazySignatureAlgorithm = null;
		_lazyVersion = 0;
		_lazySubjectName = null;
		_lazyIssuerName = null;
		_lazyPublicKey = null;
		_lazyPrivateKey = null;
		_lazyExtensions = null;
		base.Reset();
	}

	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[UnsupportedOSPlatform("browser")]
	public X509Certificate2()
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(byte[] rawData)
		: base(rawData)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(byte[] rawData, string? password)
		: base(rawData, password)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[CLSCompliant(false)]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(byte[] rawData, SecureString? password)
		: base(rawData, password)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(byte[] rawData, string? password, X509KeyStorageFlags keyStorageFlags)
		: base(rawData, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[CLSCompliant(false)]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(byte[] rawData, SecureString? password, X509KeyStorageFlags keyStorageFlags)
		: base(rawData, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(ReadOnlySpan<byte> rawData)
		: base(rawData)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(ReadOnlySpan<byte> rawData, ReadOnlySpan<char> password, X509KeyStorageFlags keyStorageFlags = X509KeyStorageFlags.DefaultKeySet)
		: base(rawData, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	public X509Certificate2(nint handle)
		: base(handle)
	{
	}

	internal X509Certificate2(ICertificatePal pal)
		: base(pal)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName)
		: base(fileName)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName, string? password)
		: base(fileName, password)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[CLSCompliant(false)]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName, SecureString? password)
		: base(fileName, password)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName, string? password, X509KeyStorageFlags keyStorageFlags)
		: base(fileName, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[CLSCompliant(false)]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName, SecureString? password, X509KeyStorageFlags keyStorageFlags)
		: base(fileName, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	[Obsolete("Loading certificate data through the constructor or Import is obsolete. Use X509CertificateLoader instead to load certificates.", DiagnosticId = "SYSLIB0057", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public X509Certificate2(string fileName, ReadOnlySpan<char> password, X509KeyStorageFlags keyStorageFlags = X509KeyStorageFlags.DefaultKeySet)
		: base(fileName, password, keyStorageFlags)
	{
	}

	[UnsupportedOSPlatform("browser")]
	public X509Certificate2(X509Certificate certificate)
		: base(certificate)
	{
	}

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	protected X509Certificate2(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		throw new PlatformNotSupportedException();
	}

	[UnsupportedOSPlatform("browser")]
	public static X509ContentType GetCertContentType(byte[] rawData)
	{
		if (rawData == null || rawData.Length == 0)
		{
			throw new ArgumentException(SR.Arg_EmptyOrNullArray, "rawData");
		}
		return X509Pal.Instance.GetCertContentType(rawData);
	}

	[UnsupportedOSPlatform("browser")]
	public static X509ContentType GetCertContentType(ReadOnlySpan<byte> rawData)
	{
		if (rawData.Length == 0)
		{
			throw new ArgumentException(SR.Arg_EmptyOrNullArray, "rawData");
		}
		return X509Pal.Instance.GetCertContentType(rawData);
	}

	[UnsupportedOSPlatform("browser")]
	public static X509ContentType GetCertContentType(string fileName)
	{
		ArgumentNullException.ThrowIfNull(fileName, "fileName");
		Path.GetFullPath(fileName);
		return X509Pal.Instance.GetCertContentType(fileName);
	}

	public string GetNameInfo(X509NameType nameType, bool forIssuer)
	{
		return Pal.GetNameInfo(nameType, forIssuer);
	}

	public override string ToString()
	{
		return base.ToString(fVerbose: true);
	}

	public override string ToString(bool verbose)
	{
		if (!verbose || Pal == null)
		{
			return ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[Version]");
		stringBuilder.Append("  V");
		stringBuilder.Append(Version);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Subject]");
		stringBuilder.Append("  ");
		stringBuilder.Append(SubjectName.Name);
		string nameInfo = GetNameInfo(X509NameType.SimpleName, forIssuer: false);
		if (nameInfo.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Simple Name: ");
			stringBuilder.Append(nameInfo);
		}
		string nameInfo2 = GetNameInfo(X509NameType.EmailName, forIssuer: false);
		if (nameInfo2.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Email Name: ");
			stringBuilder.Append(nameInfo2);
		}
		string nameInfo3 = GetNameInfo(X509NameType.UpnName, forIssuer: false);
		if (nameInfo3.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("UPN Name: ");
			stringBuilder.Append(nameInfo3);
		}
		string nameInfo4 = GetNameInfo(X509NameType.DnsName, forIssuer: false);
		if (nameInfo4.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("DNS Name: ");
			stringBuilder.Append(nameInfo4);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Issuer]");
		stringBuilder.Append("  ");
		stringBuilder.Append(IssuerName.Name);
		nameInfo = GetNameInfo(X509NameType.SimpleName, forIssuer: true);
		if (nameInfo.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Simple Name: ");
			stringBuilder.Append(nameInfo);
		}
		nameInfo2 = GetNameInfo(X509NameType.EmailName, forIssuer: true);
		if (nameInfo2.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Email Name: ");
			stringBuilder.Append(nameInfo2);
		}
		nameInfo3 = GetNameInfo(X509NameType.UpnName, forIssuer: true);
		if (nameInfo3.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("UPN Name: ");
			stringBuilder.Append(nameInfo3);
		}
		nameInfo4 = GetNameInfo(X509NameType.DnsName, forIssuer: true);
		if (nameInfo4.Length > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("DNS Name: ");
			stringBuilder.Append(nameInfo4);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Serial Number]");
		stringBuilder.Append("  ");
		stringBuilder.AppendLine(SerialNumber);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Not Before]");
		stringBuilder.Append("  ");
		stringBuilder.AppendLine(X509Certificate.FormatDate(NotBefore));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Not After]");
		stringBuilder.Append("  ");
		stringBuilder.AppendLine(X509Certificate.FormatDate(NotAfter));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Thumbprint]");
		stringBuilder.Append("  ");
		stringBuilder.AppendLine(Thumbprint);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[Signature Algorithm]");
		stringBuilder.Append("  ");
		stringBuilder.Append(SignatureAlgorithm.FriendlyName);
		stringBuilder.Append('(');
		stringBuilder.Append(SignatureAlgorithm.Value);
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine();
		stringBuilder.Append("[Public Key]");
		try
		{
			PublicKey publicKey = PublicKey;
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Algorithm: ");
			stringBuilder.Append(publicKey.Oid.FriendlyName);
			try
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("  ");
				stringBuilder.Append("Length: ");
				using RSA rSA = this.GetRSAPublicKey();
				if (rSA != null)
				{
					stringBuilder.Append(rSA.KeySize);
				}
			}
			catch (NotSupportedException)
			{
			}
			stringBuilder.AppendLine();
			stringBuilder.Append("  ");
			stringBuilder.Append("Key Blob: ");
			stringBuilder.AppendLine(publicKey.EncodedKeyValue.Format(multiLine: true));
			stringBuilder.Append("  ");
			stringBuilder.Append("Parameters: ");
			stringBuilder.Append(publicKey.EncodedParameters.Format(multiLine: true));
		}
		catch (CryptographicException)
		{
		}
		Pal.AppendPrivateKeyInfo(stringBuilder);
		X509ExtensionCollection extensions = Extensions;
		if (extensions.Count > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("[Extensions]");
			foreach (X509Extension item in extensions)
			{
				try
				{
					stringBuilder.AppendLine();
					stringBuilder.Append("* ");
					stringBuilder.Append(item.Oid.FriendlyName);
					stringBuilder.Append('(');
					stringBuilder.Append(item.Oid.Value);
					stringBuilder.Append("):");
					stringBuilder.AppendLine();
					stringBuilder.Append("  ");
					stringBuilder.Append(item.Format(multiLine: true));
				}
				catch (CryptographicException)
				{
				}
			}
		}
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}

	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(byte[] rawData)
	{
		base.Import(rawData);
	}

	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(byte[] rawData, string? password, X509KeyStorageFlags keyStorageFlags)
	{
		base.Import(rawData, password, keyStorageFlags);
	}

	[CLSCompliant(false)]
	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(byte[] rawData, SecureString? password, X509KeyStorageFlags keyStorageFlags)
	{
		base.Import(rawData, password, keyStorageFlags);
	}

	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(string fileName)
	{
		base.Import(fileName);
	}

	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(string fileName, string? password, X509KeyStorageFlags keyStorageFlags)
	{
		base.Import(fileName, password, keyStorageFlags);
	}

	[CLSCompliant(false)]
	[Obsolete("X509Certificate and X509Certificate2 are immutable. Use X509CertificateLoader to create a new certificate.", DiagnosticId = "SYSLIB0026", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public override void Import(string fileName, SecureString? password, X509KeyStorageFlags keyStorageFlags)
	{
		base.Import(fileName, password, keyStorageFlags);
	}

	public bool Verify()
	{
		ThrowIfInvalid();
		using X509Chain x509Chain = new X509Chain();
		bool result = x509Chain.Build(this, throwOnException: false);
		for (int i = 0; i < x509Chain.ChainElements.Count; i++)
		{
			x509Chain.ChainElements[i].Certificate.Dispose();
		}
		return result;
	}

	public ECDiffieHellman? GetECDiffieHellmanPublicKey()
	{
		return this.GetPublicKey<ECDiffieHellman>(HasECDiffieHellmanKeyUsage);
	}

	public ECDiffieHellman? GetECDiffieHellmanPrivateKey()
	{
		return this.GetPrivateKey<ECDiffieHellman>(HasECDiffieHellmanKeyUsage);
	}

	public X509Certificate2 CopyWithPrivateKey(ECDiffieHellman privateKey)
	{
		ArgumentNullException.ThrowIfNull(privateKey, "privateKey");
		if (HasPrivateKey)
		{
			throw new InvalidOperationException(SR.Cryptography_Cert_AlreadyHasPrivateKey);
		}
		using (ECDiffieHellman eCDiffieHellman = GetECDiffieHellmanPublicKey())
		{
			if (eCDiffieHellman == null)
			{
				throw new ArgumentException(SR.Cryptography_PrivateKey_WrongAlgorithm);
			}
			if (!Helpers.AreSamePublicECParameters(eCDiffieHellman.ExportParameters(includePrivateParameters: false), privateKey.ExportParameters(includePrivateParameters: false)))
			{
				throw new ArgumentException(SR.Cryptography_PrivateKey_DoesNotMatch, "privateKey");
			}
		}
		return new X509Certificate2(Pal.CopyWithPrivateKey(privateKey));
	}

	[UnsupportedOSPlatform("browser")]
	public static X509Certificate2 CreateFromPemFile(string certPemFilePath, string? keyPemFilePath = null)
	{
		ArgumentNullException.ThrowIfNull(certPemFilePath, "certPemFilePath");
		ReadOnlySpan<char> readOnlySpan = File.ReadAllText(certPemFilePath);
		ReadOnlySpan<char> keyPem = ((keyPemFilePath == null) ? readOnlySpan : ((ReadOnlySpan<char>)File.ReadAllText(keyPemFilePath)));
		return CreateFromPem(readOnlySpan, keyPem);
	}

	[UnsupportedOSPlatform("browser")]
	public static X509Certificate2 CreateFromEncryptedPemFile(string certPemFilePath, ReadOnlySpan<char> password, string? keyPemFilePath = null)
	{
		ArgumentNullException.ThrowIfNull(certPemFilePath, "certPemFilePath");
		ReadOnlySpan<char> readOnlySpan = File.ReadAllText(certPemFilePath);
		ReadOnlySpan<char> keyPem = ((keyPemFilePath == null) ? readOnlySpan : ((ReadOnlySpan<char>)File.ReadAllText(keyPemFilePath)));
		return CreateFromEncryptedPem(readOnlySpan, keyPem, password);
	}

	[UnsupportedOSPlatform("browser")]
	public static X509Certificate2 CreateFromPem(ReadOnlySpan<char> certPem, ReadOnlySpan<char> keyPem)
	{
		using X509Certificate2 x509Certificate = CreateFromPem(certPem);
		string keyAlgorithm = x509Certificate.GetKeyAlgorithm();
		switch (keyAlgorithm)
		{
		case "1.2.840.113549.1.1.1":
			return ExtractKeyFromPem(keyPem, s_RsaPublicKeyPrivateKeyLabels, RSA.Create, x509Certificate.CopyWithPrivateKey);
		case "1.2.840.10040.4.1":
			if (Helpers.IsDSASupported)
			{
				return ExtractKeyFromPem(keyPem, s_DsaPublicKeyPrivateKeyLabels, DSA.Create, x509Certificate.CopyWithPrivateKey);
			}
			break;
		case "1.2.840.10045.2.1":
			if (IsECDsa(x509Certificate))
			{
				return ExtractKeyFromPem(keyPem, s_EcPublicKeyPrivateKeyLabels, ECDsa.Create, x509Certificate.CopyWithPrivateKey);
			}
			if (IsECDiffieHellman(x509Certificate))
			{
				return ExtractKeyFromPem(keyPem, s_EcPublicKeyPrivateKeyLabels, ECDiffieHellman.Create, x509Certificate.CopyWithPrivateKey);
			}
			break;
		}
		throw new CryptographicException(SR.Format(SR.Cryptography_UnknownKeyAlgorithm, keyAlgorithm));
	}

	[UnsupportedOSPlatform("browser")]
	public static X509Certificate2 CreateFromEncryptedPem(ReadOnlySpan<char> certPem, ReadOnlySpan<char> keyPem, ReadOnlySpan<char> password)
	{
		using X509Certificate2 x509Certificate = CreateFromPem(certPem);
		string keyAlgorithm = x509Certificate.GetKeyAlgorithm();
		switch (keyAlgorithm)
		{
		case "1.2.840.113549.1.1.1":
			return ExtractKeyFromEncryptedPem(keyPem, password, RSA.Create, x509Certificate.CopyWithPrivateKey);
		case "1.2.840.10040.4.1":
			if (Helpers.IsDSASupported)
			{
				return ExtractKeyFromEncryptedPem(keyPem, password, DSA.Create, x509Certificate.CopyWithPrivateKey);
			}
			break;
		case "1.2.840.10045.2.1":
			if (IsECDsa(x509Certificate))
			{
				return ExtractKeyFromEncryptedPem(keyPem, password, ECDsa.Create, x509Certificate.CopyWithPrivateKey);
			}
			if (IsECDiffieHellman(x509Certificate))
			{
				return ExtractKeyFromEncryptedPem(keyPem, password, ECDiffieHellman.Create, x509Certificate.CopyWithPrivateKey);
			}
			break;
		}
		throw new CryptographicException(SR.Format(SR.Cryptography_UnknownKeyAlgorithm, keyAlgorithm));
	}

	private static bool IsECDsa(X509Certificate2 certificate)
	{
		using ECDsa eCDsa = certificate.GetECDsaPublicKey();
		return eCDsa != null;
	}

	private static bool IsECDiffieHellman(X509Certificate2 certificate)
	{
		using ECDiffieHellman eCDiffieHellman = certificate.GetECDiffieHellmanPublicKey();
		return eCDiffieHellman != null;
	}

	[UnsupportedOSPlatform("browser")]
	public static X509Certificate2 CreateFromPem(ReadOnlySpan<char> certPem)
	{
		PemEnumerator.Enumerator enumerator = new PemEnumerator(certPem).GetEnumerator();
		while (enumerator.MoveNext())
		{
			var (readOnlySpan2, pemFields2) = enumerator.Current;
			Range label = pemFields2.Label;
			if (readOnlySpan2[label.Start..label.End].SequenceEqual("CERTIFICATE"))
			{
				byte[] array = CryptoPool.Rent(pemFields2.DecodedDataLength);
				label = pemFields2.Base64Data;
				if (!Convert.TryFromBase64Chars(readOnlySpan2[label.Start..label.End], array, out var bytesWritten) || bytesWritten != pemFields2.DecodedDataLength)
				{
					throw new CryptographicException(SR.Cryptography_X509_NoPemCertificate);
				}
				ReadOnlyMemory<byte> encoded = new ReadOnlyMemory<byte>(array, 0, bytesWritten);
				try
				{
					CertificateAsn.Decode(encoded, AsnEncodingRules.DER);
				}
				catch (CryptographicException)
				{
					throw new CryptographicException(SR.Cryptography_X509_NoPemCertificate);
				}
				X509Certificate2 result = X509CertificateLoader.LoadCertificate(encoded.Span);
				CryptoPool.Return(array, 0);
				return result;
			}
		}
		throw new CryptographicException(SR.Cryptography_X509_NoPemCertificate);
	}

	public string ExportCertificatePem()
	{
		return PemEncoding.WriteString("CERTIFICATE", RawDataMemory.Span);
	}

	public bool TryExportCertificatePem(Span<char> destination, out int charsWritten)
	{
		return PemEncoding.TryWrite("CERTIFICATE", RawDataMemory.Span, destination, out charsWritten);
	}

	public bool MatchesHostname(string hostname, bool allowWildcards = true, bool allowCommonName = true)
	{
		ArgumentNullException.ThrowIfNull(hostname, "hostname");
		if (!IPAddress.TryParse(hostname, out IPAddress address) && Uri.CheckHostName(hostname) != UriHostNameType.Dns)
		{
			throw new ArgumentException(SR.Argument_InvalidHostnameOrIPAddress, "hostname");
		}
		X509Extension x509Extension = null;
		foreach (X509Extension extension in Pal.Extensions)
		{
			if (extension.Oid.Value == "2.5.29.17")
			{
				if (x509Extension != null)
				{
					throw new CryptographicException(SR.Cryptography_X509_TooManySANs);
				}
				x509Extension = extension;
			}
		}
		if (x509Extension != null)
		{
			X509SubjectAlternativeNameExtension x509SubjectAlternativeNameExtension = new X509SubjectAlternativeNameExtension();
			x509SubjectAlternativeNameExtension.CopyFrom(x509Extension);
			bool flag = false;
			if (address != null)
			{
				foreach (IPAddress item in x509SubjectAlternativeNameExtension.EnumerateIPAddresses())
				{
					if (item.Equals(address))
					{
						return true;
					}
					flag = true;
				}
			}
			else
			{
				ReadOnlySpan<char> readOnlySpan = hostname;
				if (hostname.EndsWith('.'))
				{
					readOnlySpan = readOnlySpan.Slice(0, readOnlySpan.Length - 1);
					if (readOnlySpan.IsEmpty)
					{
						return false;
					}
				}
				ReadOnlySpan<char> other = default;
				int num = readOnlySpan.IndexOf('.');
				if (num > 0)
				{
					other = readOnlySpan.Slice(num + 1);
				}
				foreach (string item2 in x509SubjectAlternativeNameExtension.EnumerateDnsNames())
				{
					flag = true;
					if (item2.Length == 0)
					{
						continue;
					}
					ReadOnlySpan<char> span = item2;
					if (item2.EndsWith('.'))
					{
						span = span.Slice(0, span.Length - 1);
					}
					if (allowWildcards && span.StartsWith("*.") && span.Length > 2)
					{
						if (span.Slice(2).Equals(other, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
					else if (span.Equals(readOnlySpan, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			if (flag)
			{
				return false;
			}
		}
		if (allowCommonName)
		{
			X500RelativeDistinguishedName x500RelativeDistinguishedName = null;
			foreach (X500RelativeDistinguishedName item3 in SubjectName.EnumerateRelativeDistinguishedNames())
			{
				if (item3.HasMultipleElements)
				{
					AsnValueReader asnValueReader = new AsnValueReader(item3.RawData.Span, AsnEncodingRules.DER);
					AsnValueReader asnValueReader2 = asnValueReader.ReadSetOf(null, skipSortOrderValidation: true);
					while (asnValueReader2.HasData)
					{
						AsnValueReader asnValueReader3 = asnValueReader2.ReadSequence();
						Oid sharedOrNullOid = Oids.GetSharedOrNullOid(ref asnValueReader3);
						if (Oids.CommonNameOid.ValueEquals(sharedOrNullOid))
						{
							return false;
						}
					}
				}
				else if (Oids.CommonNameOid.ValueEquals(item3.GetSingleElementType()))
				{
					if (x500RelativeDistinguishedName != null)
					{
						return false;
					}
					x500RelativeDistinguishedName = item3;
				}
			}
			if (x500RelativeDistinguishedName != null)
			{
				return hostname.Equals(x500RelativeDistinguishedName.GetSingleElementValue(), StringComparison.OrdinalIgnoreCase);
			}
		}
		return false;
	}

	private static X509Certificate2 ExtractKeyFromPem<TAlg>(ReadOnlySpan<char> keyPem, string[] labels, Func<TAlg> factory, Func<TAlg, X509Certificate2> import) where TAlg : AsymmetricAlgorithm
	{
		PemEnumerator.Enumerator enumerator = new PemEnumerator(keyPem).GetEnumerator();
		while (enumerator.MoveNext())
		{
			var (readOnlySpan2, pemFields2) = enumerator.Current;
			Range label = pemFields2.Label;
			ReadOnlySpan<char> span = readOnlySpan2[label.Start..label.End];
			foreach (string text in labels)
			{
				if (!span.SequenceEqual(text))
				{
					continue;
				}
				using TAlg val = factory();
				label = pemFields2.Location;
				val.ImportFromPem(readOnlySpan2[label.Start..label.End]);
				try
				{
					return import(val);
				}
				catch (ArgumentException inner)
				{
					throw new CryptographicException(SR.Cryptography_X509_NoOrMismatchedPemKey, inner);
				}
			}
		}
		throw new CryptographicException(SR.Cryptography_X509_NoOrMismatchedPemKey);
	}

	private static X509Certificate2 ExtractKeyFromEncryptedPem<TAlg>(ReadOnlySpan<char> keyPem, ReadOnlySpan<char> password, Func<TAlg> factory, Func<TAlg, X509Certificate2> import) where TAlg : AsymmetricAlgorithm
	{
		PemEnumerator.Enumerator enumerator = new PemEnumerator(keyPem).GetEnumerator();
		while (enumerator.MoveNext())
		{
			var (readOnlySpan2, pemFields2) = enumerator.Current;
			Range label = pemFields2.Label;
			if (readOnlySpan2[label.Start..label.End].SequenceEqual("ENCRYPTED PRIVATE KEY"))
			{
				TAlg val = factory();
				label = pemFields2.Location;
				val.ImportFromEncryptedPem(readOnlySpan2[label.Start..label.End], password);
				try
				{
					return import(val);
				}
				catch (ArgumentException inner)
				{
					throw new CryptographicException(SR.Cryptography_X509_NoOrMismatchedPemKey, inner);
				}
			}
		}
		throw new CryptographicException(SR.Cryptography_X509_NoOrMismatchedPemKey);
	}

	private static X509Extension CreateCustomExtensionIfAny(Oid oid)
	{
		return CreateCustomExtensionIfAny(oid.Value);
	}

	internal static X509Extension CreateCustomExtensionIfAny(string oidValue)
	{
		return oidValue switch
		{
			"2.5.29.10" => (X509Extension)(X509Pal.Instance.SupportsLegacyBasicConstraintsExtension ? new X509BasicConstraintsExtension() : null), 
			"2.5.29.19" => new X509BasicConstraintsExtension(), 
			"2.5.29.15" => new X509KeyUsageExtension(), 
			"2.5.29.37" => new X509EnhancedKeyUsageExtension(), 
			"2.5.29.14" => new X509SubjectKeyIdentifierExtension(), 
			"2.5.29.35" => new X509AuthorityKeyIdentifierExtension(), 
			"1.3.6.1.5.5.7.1.1" => new X509AuthorityInformationAccessExtension(), 
			"2.5.29.17" => new X509SubjectAlternativeNameExtension(), 
			_ => null, 
		};
	}

	private static bool HasECDiffieHellmanKeyUsage(X509Certificate2 certificate)
	{
		foreach (X509Extension extension in certificate.Extensions)
		{
			if (extension.Oid?.Value == "2.5.29.15" && extension is X509KeyUsageExtension x509KeyUsageExtension)
			{
				return (x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.KeyAgreement) != 0;
			}
		}
		return true;
	}
}
