using System.Diagnostics.CodeAnalysis;
using Internal.Cryptography;

namespace System.Security.Cryptography;

internal static class ECDsaImplementation
{
	public sealed class ECDsaAndroid : ECDsa, IRuntimeAlgorithm
	{
		private ECAndroid _key;

		public override KeySizes[] LegalKeySizes => ECAlgorithm.s_defaultKeySizes.CloneKeySizesArray();

		public override int KeySize
		{
			get
			{
				return base.KeySize;
			}
			set
			{
				if (KeySize != value)
				{
					base.KeySize = value;
					ThrowIfDisposed();
					_key.Dispose();
					_key = new ECAndroid(this);
				}
			}
		}

		public ECDsaAndroid(ECCurve curve)
		{
			_key = new ECAndroid(curve);
			ForceSetKeySize(_key.KeySize);
		}

		public ECDsaAndroid()
			: this(521)
		{
		}

		public ECDsaAndroid(int keySize)
		{
			base.KeySize = keySize;
			_key = new ECAndroid(this);
		}

		internal ECDsaAndroid(SafeEcKeyHandle ecKeyHandle)
		{
			_key = new ECAndroid(ecKeyHandle.DuplicateHandle());
			ForceSetKeySize(_key.KeySize);
		}

		private void ForceSetKeySize(int newKeySize)
		{
			KeySizeValue = newKeySize;
		}

		public override byte[] SignHash(byte[] hash)
		{
			ArgumentNullException.ThrowIfNull(hash, "hash");
			ThrowIfDisposed();
			SafeEcKeyHandle value = _key.Value;
			int signatureLength = Interop.AndroidCrypto.EcDsaSize(value);
			Span<byte> destination = stackalloc byte[256];
			return AsymmetricAlgorithmHelpers.ConvertDerToIeee1363(SignHash(hash, destination, signatureLength, value), KeySize);
		}

		public override bool TrySignHash(ReadOnlySpan<byte> hash, Span<byte> destination, out int bytesWritten)
		{
			return TrySignHashCore(hash, destination, DSASignatureFormat.IeeeP1363FixedFieldConcatenation, out bytesWritten);
		}

		protected override bool TrySignHashCore(ReadOnlySpan<byte> hash, Span<byte> destination, DSASignatureFormat signatureFormat, out int bytesWritten)
		{
			ThrowIfDisposed();
			SafeEcKeyHandle value = _key.Value;
			int num = Interop.AndroidCrypto.EcDsaSize(value);
			Span<byte> span = stackalloc byte[256];
			switch (signatureFormat)
			{
			case DSASignatureFormat.IeeeP1363FixedFieldConcatenation:
			{
				int num2 = 2 * AsymmetricAlgorithmHelpers.BitsToBytes(KeySize);
				if (destination.Length < num2)
				{
					bytesWritten = 0;
					return false;
				}
				ReadOnlySpan<byte> input = SignHash(hash, span, num, value);
				bytesWritten = AsymmetricAlgorithmHelpers.ConvertDerToIeee1363(input, KeySize, destination);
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
				ReadOnlySpan<byte> source = SignHash(hash, span, num, value);
				if (destination == span)
				{
					bytesWritten = source.Length;
					return true;
				}
				return source.TryCopyToDestination(destination, out bytesWritten);
			}
			default:
				throw new ArgumentOutOfRangeException("signatureFormat");
			}
		}

		private static ReadOnlySpan<byte> SignHash(ReadOnlySpan<byte> hash, Span<byte> destination, int signatureLength, SafeEcKeyHandle key)
		{
			if (signatureLength > destination.Length)
			{
				destination = new byte[signatureLength];
			}
			if (!Interop.AndroidCrypto.EcDsaSign(hash, destination, out var siglen, key))
			{
				throw new CryptographicException();
			}
			return destination.Slice(0, siglen);
		}

		public override bool VerifyHash(byte[] hash, byte[] signature)
		{
			ArgumentNullException.ThrowIfNull(hash, "hash");
			ArgumentNullException.ThrowIfNull(signature, "signature");
			return VerifyHash((ReadOnlySpan<byte>)hash, (ReadOnlySpan<byte>)signature);
		}

		public override bool VerifyHash(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature)
		{
			return VerifyHashCore(hash, signature, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
		}

		protected override bool VerifyHashCore(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, DSASignatureFormat signatureFormat)
		{
			ThrowIfDisposed();
			Span<byte> span = stackalloc byte[256];
			scoped ReadOnlySpan<byte> readOnlySpan = span;
			switch (signatureFormat)
			{
			case DSASignatureFormat.IeeeP1363FixedFieldConcatenation:
			{
				int num = 2 * AsymmetricAlgorithmHelpers.BitsToBytes(KeySize);
				if (signature.Length != num)
				{
					return false;
				}
				readOnlySpan = ((!AsymmetricAlgorithmHelpers.TryConvertIeee1363ToDer(signature, span, out var bytesWritten)) ? ((ReadOnlySpan<byte>)AsymmetricAlgorithmHelpers.ConvertIeee1363ToDer(signature)) : ((ReadOnlySpan<byte>)span.Slice(0, bytesWritten)));
				break;
			}
			case DSASignatureFormat.Rfc3279DerSequence:
				readOnlySpan = signature;
				break;
			default:
				throw new CryptographicException(SR.Cryptography_UnknownSignatureFormat, signatureFormat.ToString());
			}
			SafeEcKeyHandle value = _key.Value;
			return Interop.AndroidCrypto.EcDsaVerify(hash, readOnlySpan, value) == 1;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_key?.Dispose();
				_key = null;
			}
			base.Dispose(disposing);
		}

		public override void GenerateKey(ECCurve curve)
		{
			ThrowIfDisposed();
			_key.GenerateKey(curve);
			ForceSetKeySize(_key.KeySize);
		}

		public override void ImportParameters(ECParameters parameters)
		{
			ThrowIfDisposed();
			_key.ImportParameters(parameters);
			ForceSetKeySize(_key.KeySize);
		}

		public override ECParameters ExportExplicitParameters(bool includePrivateParameters)
		{
			ThrowIfDisposed();
			return ECAndroid.ExportExplicitParameters(_key.Value, includePrivateParameters);
		}

		public override ECParameters ExportParameters(bool includePrivateParameters)
		{
			ThrowIfDisposed();
			return ECAndroid.ExportParameters(_key.Value, includePrivateParameters);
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

		internal SafeEcKeyHandle DuplicateKeyHandle()
		{
			ThrowIfDisposed();
			return _key.UpRefKeyHandle();
		}

		[MemberNotNull("_key")]
		private void ThrowIfDisposed()
		{
			ObjectDisposedException.ThrowIf(_key == null, this);
		}
	}
}
