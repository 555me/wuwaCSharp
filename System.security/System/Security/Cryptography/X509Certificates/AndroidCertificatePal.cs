using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Formats.Asn1;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates.Asn1;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography.X509Certificates;

internal sealed class AndroidCertificatePal : ICertificatePal, ICertificatePalCore, IDisposable
{
	private SafeX509Handle _cert;

	private SafeKeyHandle _privateKey;

	private Interop.JObjectLifetime.SafeJObjectHandle _keyStorePrivateKeyEntry;

	private CertificateData _certData;

	public bool HasPrivateKey
	{
		get
		{
			if (_privateKey == null)
			{
				return _keyStorePrivateKeyEntry != null;
			}
			return true;
		}
	}

	public nint Handle => _keyStorePrivateKeyEntry?.DangerousGetHandle() ?? _cert?.DangerousGetHandle() ?? IntPtr.Zero;

	internal SafeX509Handle SafeHandle => _cert;

	public string Issuer
	{
		get
		{
			EnsureCertificateData();
			return _certData.IssuerName;
		}
	}

	public string Subject
	{
		get
		{
			EnsureCertificateData();
			return _certData.SubjectName;
		}
	}

	public string LegacyIssuer => IssuerName.Decode(X500DistinguishedNameFlags.None);

	public string LegacySubject => SubjectName.Decode(X500DistinguishedNameFlags.None);

	public byte[] Thumbprint
	{
		get
		{
			EnsureCertificateData();
			return SHA1.HashData(_certData.RawData);
		}
	}

	public string KeyAlgorithm
	{
		get
		{
			EnsureCertificateData();
			return _certData.PublicKeyAlgorithm.AlgorithmId;
		}
	}

	public byte[] KeyAlgorithmParameters
	{
		get
		{
			EnsureCertificateData();
			return _certData.PublicKeyAlgorithm.Parameters;
		}
	}

	public byte[] PublicKeyValue
	{
		get
		{
			EnsureCertificateData();
			return _certData.PublicKey;
		}
	}

	public byte[] SubjectPublicKeyInfo
	{
		get
		{
			EnsureCertificateData();
			return _certData.SubjectPublicKeyInfo;
		}
	}

	public byte[] SerialNumber
	{
		get
		{
			EnsureCertificateData();
			return _certData.SerialNumber;
		}
	}

	public string SignatureAlgorithm
	{
		get
		{
			EnsureCertificateData();
			return _certData.SignatureAlgorithm.AlgorithmId;
		}
	}

	public DateTime NotAfter
	{
		get
		{
			EnsureCertificateData();
			return _certData.NotAfter.ToLocalTime();
		}
	}

	public DateTime NotBefore
	{
		get
		{
			EnsureCertificateData();
			return _certData.NotBefore.ToLocalTime();
		}
	}

	public byte[] RawData => Interop.AndroidCrypto.X509Encode(_cert);

	public int Version
	{
		get
		{
			EnsureCertificateData();
			return _certData.Version + 1;
		}
	}

	public bool Archived
	{
		get
		{
			return false;
		}
		set
		{
			throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_Unix_X509_PropertyNotSettable, "Archived"));
		}
	}

	public string FriendlyName
	{
		get
		{
			return "";
		}
		set
		{
			throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_Unix_X509_PropertyNotSettable, "FriendlyName"));
		}
	}

	public X500DistinguishedName SubjectName
	{
		get
		{
			EnsureCertificateData();
			return _certData.Subject;
		}
	}

	public X500DistinguishedName IssuerName
	{
		get
		{
			EnsureCertificateData();
			return _certData.Issuer;
		}
	}

	public IEnumerable<X509Extension> Extensions
	{
		get
		{
			EnsureCertificateData();
			return _certData.Extensions;
		}
	}

	internal SafeKeyHandle PrivateKeyHandle => _privateKey;

	public static ICertificatePal FromHandle(nint handle)
	{
		if (handle == IntPtr.Zero)
		{
			throw new ArgumentException(SR.Arg_InvalidHandle, "handle");
		}
		if (Interop.AndroidCrypto.IsKeyStorePrivateKeyEntry(handle))
		{
			return new AndroidCertificatePal(Interop.JObjectLifetime.SafeJObjectHandle.CreateGlobalReferenceFromHandle(handle));
		}
		SafeX509Handle safeX509Handle = new SafeX509Handle();
		Marshal.InitHandle(safeX509Handle, Interop.JObjectLifetime.NewGlobalReference(handle));
		return new AndroidCertificatePal(safeX509Handle);
	}

	public static ICertificatePal FromOtherCert(X509Certificate cert)
	{
		AndroidCertificatePal androidCertificatePal = (AndroidCertificatePal)cert.Pal;
		Interop.JObjectLifetime.SafeJObjectHandle keyStorePrivateKeyEntry = androidCertificatePal._keyStorePrivateKeyEntry;
		if (keyStorePrivateKeyEntry != null)
		{
			bool success = false;
			try
			{
				keyStorePrivateKeyEntry.DangerousAddRef(ref success);
				return new AndroidCertificatePal(Interop.JObjectLifetime.SafeJObjectHandle.CreateGlobalReferenceFromHandle(keyStorePrivateKeyEntry.DangerousGetHandle()));
			}
			finally
			{
				if (success)
				{
					keyStorePrivateKeyEntry.DangerousRelease();
				}
			}
		}
		if (androidCertificatePal.PrivateKeyHandle != null)
		{
			return androidCertificatePal.CopyWithPrivateKeyHandle(androidCertificatePal.PrivateKeyHandle.DuplicateHandle());
		}
		SafeX509Handle safeX509Handle = new SafeX509Handle();
		Marshal.InitHandle(safeX509Handle, Interop.JObjectLifetime.NewGlobalReference(androidCertificatePal.Handle));
		return new AndroidCertificatePal(safeX509Handle);
	}

	private static ICertificatePal FromBlob(ReadOnlySpan<byte> rawData, SafePasswordHandle password, bool readingFromFile, X509KeyStorageFlags keyStorageFlags)
	{
		switch (X509Certificate2.GetCertContentType(rawData))
		{
		case X509ContentType.Pkcs7:
			throw new CryptographicException(SR.Cryptography_X509_PKCS7_NoSigner);
		case X509ContentType.Pfx:
			try
			{
				return X509CertificateLoader.LoadPkcs12Pal(rawData, password.DangerousGetSpan(), keyStorageFlags, X509Certificate.GetPkcs12Limits(readingFromFile, password));
			}
			catch (Pkcs12LoadLimitExceededException inner)
			{
				throw new CryptographicException(SR.Cryptography_X509_PfxWithoutPassword_MaxAllowedIterationsExceeded, inner);
			}
		default:
		{
			if (TryReadX509(rawData, out var handle))
			{
				return handle;
			}
			throw new CryptographicException();
		}
		}
	}

	public static ICertificatePal FromBlob(ReadOnlySpan<byte> rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
	{
		return FromBlob(rawData, password, readingFromFile: false, keyStorageFlags);
	}

	public static ICertificatePal FromFile(string fileName, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
	{
		return FromBlob(File.ReadAllBytes(fileName), password, readingFromFile: true, keyStorageFlags);
	}

	internal unsafe static bool TryReadX509(ReadOnlySpan<byte> rawData, [NotNullWhen(true)] out ICertificatePal handle)
	{
		if (rawData.IsEmpty)
		{
			throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding);
		}
		if (rawData[0] == 48)
		{
			fixed (byte* pointer = rawData)
			{
				using PointerMemoryManager<byte> pointerMemoryManager = new PointerMemoryManager<byte>(pointer, rawData.Length);
				AsnValueReader reader = new AsnValueReader(rawData, AsnEncodingRules.DER);
				CertificateAsn.Decode(ref reader, pointerMemoryManager.Memory, out var _);
			}
		}
		handle = null;
		SafeX509Handle safeX509Handle = Interop.AndroidCrypto.X509Decode(ref MemoryMarshal.GetReference(rawData), rawData.Length);
		if (safeX509Handle.IsInvalid)
		{
			safeX509Handle.Dispose();
			return false;
		}
		handle = new AndroidCertificatePal(safeX509Handle);
		return true;
	}

	internal AndroidCertificatePal(Interop.JObjectLifetime.SafeJObjectHandle handle)
	{
		_cert = Interop.AndroidCrypto.GetPrivateKeyEntryCertificate(handle);
		_keyStorePrivateKeyEntry = handle;
	}

	internal AndroidCertificatePal(SafeX509Handle handle)
	{
		_cert = handle;
	}

	internal AndroidCertificatePal(SafeX509Handle handle, SafeKeyHandle privateKey)
	{
		_cert = handle;
		_privateKey = privateKey;
	}

	public PolicyData GetPolicyData()
	{
		EnsureCertificateData();
		PolicyData result = default;
		foreach (X509Extension extension in _certData.Extensions)
		{
			switch (extension.Oid.Value)
			{
			case "1.3.6.1.4.1.311.21.10":
				result.ApplicationCertPolicies = extension.RawData;
				break;
			case "2.5.29.32":
				result.CertPolicies = extension.RawData;
				break;
			case "2.5.29.33":
				result.CertPolicyMappings = extension.RawData;
				break;
			case "2.5.29.36":
				result.CertPolicyConstraints = extension.RawData;
				break;
			case "2.5.29.37":
				result.EnhancedKeyUsage = extension.RawData;
				break;
			case "2.5.29.54":
				result.InhibitAnyPolicyExtension = extension.RawData;
				break;
			}
		}
		return result;
	}

	internal void SetPrivateKey(SafeKeyHandle privateKey)
	{
		_privateKey = privateKey;
	}

	public RSA GetRSAPrivateKey()
	{
		if (_privateKey == null || _privateKey.IsInvalid)
		{
			return null;
		}
		return new RSAImplementation.RSAAndroid((_privateKey as SafeRsaHandle) ?? throw new CryptographicException());
	}

	public DSA GetDSAPrivateKey()
	{
		if (_privateKey == null || _privateKey.IsInvalid)
		{
			return null;
		}
		return new DSAImplementation.DSAAndroid((_privateKey as SafeDsaHandle) ?? throw new CryptographicException());
	}

	public ECDsa GetECDsaPrivateKey()
	{
		if (_privateKey == null || _privateKey.IsInvalid)
		{
			return null;
		}
		return new ECDsaImplementation.ECDsaAndroid((_privateKey as SafeEcKeyHandle) ?? throw new CryptographicException());
	}

	public ECDiffieHellman GetECDiffieHellmanPrivateKey()
	{
		if (_privateKey == null || _privateKey.IsInvalid)
		{
			return null;
		}
		return new ECDiffieHellmanImplementation.ECDiffieHellmanAndroid((_privateKey as SafeEcKeyHandle) ?? throw new CryptographicException());
	}

	public ICertificatePal CopyWithPrivateKey(DSA privateKey)
	{
		if (privateKey is DSAImplementation.DSAAndroid dSAAndroid)
		{
			return CopyWithPrivateKeyHandle(dSAAndroid.DuplicateKeyHandle());
		}
		DSAParameters parameters = privateKey.ExportParameters(includePrivateParameters: true);
		using (PinAndClear.Track(parameters.X))
		{
			DSAImplementation.DSAAndroid dSAAndroid2;
			using (dSAAndroid2 = new DSAImplementation.DSAAndroid())
			{
				dSAAndroid2.ImportParameters(parameters);
				return CopyWithPrivateKeyHandle(dSAAndroid2.DuplicateKeyHandle());
			}
		}
	}

	public ICertificatePal CopyWithPrivateKey(ECDsa privateKey)
	{
		if (privateKey is ECDsaImplementation.ECDsaAndroid eCDsaAndroid)
		{
			return CopyWithPrivateKeyHandle(eCDsaAndroid.DuplicateKeyHandle());
		}
		ECParameters parameters = privateKey.ExportParameters(includePrivateParameters: true);
		using (PinAndClear.Track(parameters.D))
		{
			ECDsaImplementation.ECDsaAndroid eCDsaAndroid2;
			using (eCDsaAndroid2 = new ECDsaImplementation.ECDsaAndroid())
			{
				eCDsaAndroid2.ImportParameters(parameters);
				return CopyWithPrivateKeyHandle(eCDsaAndroid2.DuplicateKeyHandle());
			}
		}
	}

	public ICertificatePal CopyWithPrivateKey(ECDiffieHellman privateKey)
	{
		if (privateKey is ECDiffieHellmanImplementation.ECDiffieHellmanAndroid eCDiffieHellmanAndroid)
		{
			return CopyWithPrivateKeyHandle(eCDiffieHellmanAndroid.DuplicateKeyHandle());
		}
		ECParameters parameters = privateKey.ExportParameters(includePrivateParameters: true);
		using (PinAndClear.Track(parameters.D))
		{
			ECDiffieHellmanImplementation.ECDiffieHellmanAndroid eCDiffieHellmanAndroid2;
			using (eCDiffieHellmanAndroid2 = new ECDiffieHellmanImplementation.ECDiffieHellmanAndroid())
			{
				eCDiffieHellmanAndroid2.ImportParameters(parameters);
				return CopyWithPrivateKeyHandle(eCDiffieHellmanAndroid2.DuplicateKeyHandle());
			}
		}
	}

	public ICertificatePal CopyWithPrivateKey(RSA privateKey)
	{
		if (privateKey is RSAImplementation.RSAAndroid rSAAndroid)
		{
			return CopyWithPrivateKeyHandle(rSAAndroid.DuplicateKeyHandle());
		}
		RSAParameters parameters = privateKey.ExportParameters(includePrivateParameters: true);
		using (PinAndClear.Track(parameters.D))
		{
			using (PinAndClear.Track(parameters.P))
			{
				using (PinAndClear.Track(parameters.Q))
				{
					using (PinAndClear.Track(parameters.DP))
					{
						using (PinAndClear.Track(parameters.DQ))
						{
							using (PinAndClear.Track(parameters.InverseQ))
							{
								RSAImplementation.RSAAndroid rSAAndroid2;
								using (rSAAndroid2 = new RSAImplementation.RSAAndroid())
								{
									rSAAndroid2.ImportParameters(parameters);
									return CopyWithPrivateKeyHandle(rSAAndroid2.DuplicateKeyHandle());
								}
							}
						}
					}
				}
			}
		}
	}

	public string GetNameInfo(X509NameType nameType, bool forIssuer)
	{
		EnsureCertificateData();
		return _certData.GetNameInfo(nameType, forIssuer);
	}

	public void AppendPrivateKeyInfo(StringBuilder sb)
	{
		if (HasPrivateKey)
		{
			sb.AppendLine();
			sb.AppendLine();
			sb.AppendLine("[Private Key]");
		}
	}

	public void Dispose()
	{
		if (_privateKey != null)
		{
			_privateKey.Dispose();
			_privateKey = null;
		}
		if (_cert != null)
		{
			_cert.Dispose();
			_cert = null;
		}
	}

	public byte[] Export(X509ContentType contentType, SafePasswordHandle password)
	{
		using IExportPal exportPal = StorePal.FromCertificate(this);
		return exportPal.Export(contentType, password);
	}

	private void EnsureCertificateData()
	{
		if (_certData.Equals(default(CertificateData)))
		{
			_certData = new CertificateData(RawData);
		}
	}

	private AndroidCertificatePal CopyWithPrivateKeyHandle(SafeKeyHandle privateKey)
	{
		SafeX509Handle safeX509Handle = new SafeX509Handle();
		Marshal.InitHandle(safeX509Handle, Interop.JObjectLifetime.NewGlobalReference(Handle));
		return new AndroidCertificatePal(safeX509Handle, privateKey);
	}
}
