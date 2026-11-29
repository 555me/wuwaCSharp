using System.Diagnostics.CodeAnalysis;
using System.IO;
using Internal.Cryptography;

namespace System.Security.Cryptography;

internal static class DSAImplementation
{
	public sealed class DSAAndroid : DSA
	{
		private Lazy<SafeDsaHandle> _key;

		private static readonly KeySizes[] s_legalKeySizes = new KeySizes[1]
		{
			new KeySizes(1024, 3072, 1024)
		};

		public override int KeySize
		{
			set
			{
				if (KeySize != value)
				{
					ThrowIfDisposed();
					base.KeySize = value;
					FreeKey();
					_key = new Lazy<SafeDsaHandle>(GenerateKey);
				}
			}
		}

		public override KeySizes[] LegalKeySizes => base.LegalKeySizes;

		public DSAAndroid()
			: this(2048)
		{
		}

		public DSAAndroid(int keySize)
		{
			LegalKeySizesValue = s_legalKeySizes;
			base.KeySize = keySize;
			_key = new Lazy<SafeDsaHandle>(GenerateKey);
		}

		internal DSAAndroid(SafeDsaHandle key)
		{
			SetKey(key.DuplicateHandle());
		}

		private void ForceSetKeySize(int newKeySize)
		{
			KeySizeValue = newKeySize;
		}

		public override DSAParameters ExportParameters(bool includePrivateParameters)
		{
			DSAParameters result = Interop.AndroidCrypto.ExportDsaParameters(GetKey(), includePrivateParameters);
			if (result.X != null != includePrivateParameters)
			{
				throw new CryptographicException(SR.Cryptography_CSP_NoPrivateKey);
			}
			return result;
		}

		public override void ImportParameters(DSAParameters parameters)
		{
			if (parameters.P == null || parameters.Q == null || parameters.G == null || parameters.Y == null)
			{
				throw new ArgumentException(SR.Cryptography_InvalidDsaParameters_MissingFields);
			}
			if (parameters.J != null && parameters.J.Length >= parameters.P.Length)
			{
				throw new ArgumentException(SR.Cryptography_InvalidDsaParameters_MismatchedPJ);
			}
			bool flag = parameters.X != null;
			int num = parameters.P.Length;
			if (parameters.G.Length != num || parameters.Y.Length != num)
			{
				throw new ArgumentException(SR.Cryptography_InvalidDsaParameters_MismatchedPGY);
			}
			if (flag && parameters.X.Length != parameters.Q.Length)
			{
				throw new ArgumentException(SR.Cryptography_InvalidDsaParameters_MismatchedQX);
			}
			ThrowIfDisposed();
			if (!Interop.AndroidCrypto.DsaKeyCreateByExplicitParameters(out var dsa, parameters.P, parameters.P.Length, parameters.Q, parameters.Q.Length, parameters.G, parameters.G.Length, parameters.Y, parameters.Y.Length, parameters.X, (parameters.X != null) ? parameters.X.Length : 0))
			{
				throw new CryptographicException();
			}
			SetKey(dsa);
		}

		public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, ReadOnlySpan<byte> source, out int bytesRead)
		{
			ThrowIfDisposed();
			base.ImportEncryptedPkcs8PrivateKey(passwordBytes, source, out bytesRead);
		}

		public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> source, out int bytesRead)
		{
			ThrowIfDisposed();
			base.ImportEncryptedPkcs8PrivateKey(password, source, out bytesRead);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				FreeKey();
				_key = null;
			}
			base.Dispose(disposing);
		}

		private void FreeKey()
		{
			if (_key != null && _key.IsValueCreated)
			{
				_key.Value?.Dispose();
			}
		}

		private static void CheckInvalidKey([NotNull] SafeDsaHandle key)
		{
			if (key == null || key.IsInvalid)
			{
				throw new CryptographicException(SR.Cryptography_OpenInvalidHandle);
			}
		}

		private SafeDsaHandle GenerateKey()
		{
			if (!Interop.AndroidCrypto.DsaGenerateKey(out var dsa, KeySize))
			{
				throw new CryptographicException();
			}
			return dsa;
		}

		protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm)
		{
			return CryptographicOperations.HashData(hashAlgorithm, new ReadOnlySpan<byte>(data, offset, count));
		}

		protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm)
		{
			return CryptographicOperations.HashData(hashAlgorithm, data);
		}

		protected override bool TryHashData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten)
		{
			return CryptographicOperations.TryHashData(hashAlgorithm, data, destination, out bytesWritten);
		}

		public override byte[] CreateSignature(byte[] rgbHash)
		{
			ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
			SafeDsaHandle key = GetKey();
			int signatureLength = Interop.AndroidCrypto.DsaEncodedSignatureSize(key);
			int fieldSizeBits = Interop.AndroidCrypto.DsaSignatureFieldSize(key) * 8;
			Span<byte> destination = stackalloc byte[72];
			return AsymmetricAlgorithmHelpers.ConvertDerToIeee1363(SignHash(rgbHash, destination, signatureLength, key), fieldSizeBits);
		}

		public override bool TryCreateSignature(ReadOnlySpan<byte> hash, Span<byte> destination, out int bytesWritten)
		{
			return TryCreateSignatureCore(hash, destination, DSASignatureFormat.IeeeP1363FixedFieldConcatenation, out bytesWritten);
		}

		protected override bool TryCreateSignatureCore(ReadOnlySpan<byte> hash, Span<byte> destination, DSASignatureFormat signatureFormat, out int bytesWritten)
		{
			SafeDsaHandle key = GetKey();
			int num = Interop.AndroidCrypto.DsaEncodedSignatureSize(key);
			Span<byte> span = stackalloc byte[72];
			switch (signatureFormat)
			{
			case DSASignatureFormat.IeeeP1363FixedFieldConcatenation:
			{
				int num2 = Interop.AndroidCrypto.DsaSignatureFieldSize(key);
				int num3 = 2 * num2;
				if (destination.Length < num3)
				{
					bytesWritten = 0;
					return false;
				}
				int fieldSizeBits = num2 * 8;
				ReadOnlySpan<byte> input = SignHash(hash, span, num, key);
				bytesWritten = AsymmetricAlgorithmHelpers.ConvertDerToIeee1363(input, fieldSizeBits, destination);
				return true;
			}
			case DSASignatureFormat.Rfc3279DerSequence:
			{
				if (destination.Length >= num)
				{
					span = destination;
				}
				else if (num > span.Length)
				{
					bytesWritten = 0;
					return false;
				}
				ReadOnlySpan<byte> source = SignHash(hash, span, num, key);
				if (destination == span)
				{
					bytesWritten = source.Length;
					return true;
				}
				return source.TryCopyToDestination(destination, out bytesWritten);
			}
			default:
				throw new CryptographicException(SR.Cryptography_UnknownSignatureFormat, signatureFormat.ToString());
			}
		}

		private static ReadOnlySpan<byte> SignHash(ReadOnlySpan<byte> hash, Span<byte> destination, int signatureLength, SafeDsaHandle key)
		{
			if (signatureLength > destination.Length)
			{
				destination = new byte[signatureLength];
			}
			if (!Interop.AndroidCrypto.DsaSign(key, hash, destination, out var outSignatureLength))
			{
				throw new CryptographicException();
			}
			return destination.Slice(0, outSignatureLength);
		}

		public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
		{
			ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
			ArgumentNullException.ThrowIfNull(rgbSignature, "rgbSignature");
			return VerifySignature((ReadOnlySpan<byte>)rgbHash, (ReadOnlySpan<byte>)rgbSignature);
		}

		public override bool VerifySignature(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature)
		{
			return VerifySignatureCore(hash, signature, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
		}

		protected override bool VerifySignatureCore(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, DSASignatureFormat signatureFormat)
		{
			SafeDsaHandle key = GetKey();
			switch (signatureFormat)
			{
			case DSASignatureFormat.IeeeP1363FixedFieldConcatenation:
			{
				int num = Interop.AndroidCrypto.DsaSignatureFieldSize(key) * 2;
				if (signature.Length != num)
				{
					return false;
				}
				signature = AsymmetricAlgorithmHelpers.ConvertIeee1363ToDer(signature);
				break;
			}
			default:
				throw new CryptographicException(SR.Cryptography_UnknownSignatureFormat, signatureFormat.ToString());
			case DSASignatureFormat.Rfc3279DerSequence:
				break;
			}
			return Interop.AndroidCrypto.DsaVerify(key, hash, signature);
		}

		[MemberNotNull("_key")]
		private void ThrowIfDisposed()
		{
			ObjectDisposedException.ThrowIf(_key == null, this);
		}

		private SafeDsaHandle GetKey()
		{
			ThrowIfDisposed();
			SafeDsaHandle value = _key.Value;
			CheckInvalidKey(value);
			return value;
		}

		[MemberNotNull("_key")]
		private void SetKey(SafeDsaHandle newKey)
		{
			ForceSetKeySize(8 * Interop.AndroidCrypto.DsaKeySize(newKey));
			FreeKey();
			_key = new Lazy<SafeDsaHandle>(newKey);
		}

		internal SafeDsaHandle DuplicateKeyHandle()
		{
			return GetKey().DuplicateHandle();
		}
	}
}
