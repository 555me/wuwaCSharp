using System.Diagnostics.CodeAnalysis;

namespace System.Security.Cryptography;

internal static class ECDiffieHellmanImplementation
{
	public sealed class ECDiffieHellmanAndroid : ECDiffieHellman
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

		public override ECDiffieHellmanPublicKey PublicKey
		{
			get
			{
				ThrowIfDisposed();
				return new ECDiffieHellmanAndroidPublicKey(GetKey());
			}
		}

		public ECDiffieHellmanAndroid(ECCurve curve)
		{
			_key = new ECAndroid(curve);
			KeySizeValue = _key.KeySize;
		}

		public ECDiffieHellmanAndroid()
			: this(521)
		{
		}

		public ECDiffieHellmanAndroid(int keySize)
		{
			base.KeySize = keySize;
			_key = new ECAndroid(this);
		}

		internal ECDiffieHellmanAndroid(SafeEcKeyHandle ecKeyHandle)
		{
			_key = new ECAndroid(ecKeyHandle.DuplicateHandle());
			KeySizeValue = _key.KeySize;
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
			KeySizeValue = _key.GenerateKey(curve);
		}

		public override void ImportParameters(ECParameters parameters)
		{
			ThrowIfDisposed();
			KeySizeValue = _key.ImportParameters(parameters);
		}

		public override ECParameters ExportExplicitParameters(bool includePrivateParameters)
		{
			return ECAndroid.ExportExplicitParameters(GetKey(), includePrivateParameters);
		}

		public override ECParameters ExportParameters(bool includePrivateParameters)
		{
			return ECAndroid.ExportParameters(GetKey(), includePrivateParameters);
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

		private SafeEcKeyHandle GetKey()
		{
			ThrowIfDisposed();
			return _key.Value;
		}

		public override byte[] DeriveKeyMaterial(ECDiffieHellmanPublicKey otherPartyPublicKey)
		{
			return DeriveKeyFromHash(otherPartyPublicKey, HashAlgorithmName.SHA256, null, null);
		}

		public override byte[] DeriveKeyFromHash(ECDiffieHellmanPublicKey otherPartyPublicKey, HashAlgorithmName hashAlgorithm, byte[] secretPrepend, byte[] secretAppend)
		{
			ArgumentNullException.ThrowIfNull(otherPartyPublicKey, "otherPartyPublicKey");
			ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm.Name, "hashAlgorithm");
			ThrowIfDisposed();
			return ECDiffieHellmanDerivation.DeriveKeyFromHash(otherPartyPublicKey, hashAlgorithm, secretPrepend, secretAppend, DeriveSecretAgreement);
		}

		public override byte[] DeriveKeyFromHmac(ECDiffieHellmanPublicKey otherPartyPublicKey, HashAlgorithmName hashAlgorithm, byte[] hmacKey, byte[] secretPrepend, byte[] secretAppend)
		{
			ArgumentNullException.ThrowIfNull(otherPartyPublicKey, "otherPartyPublicKey");
			ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm.Name, "hashAlgorithm");
			ThrowIfDisposed();
			return ECDiffieHellmanDerivation.DeriveKeyFromHmac(otherPartyPublicKey, hashAlgorithm, hmacKey, secretPrepend, secretAppend, DeriveSecretAgreement);
		}

		public override byte[] DeriveKeyTls(ECDiffieHellmanPublicKey otherPartyPublicKey, byte[] prfLabel, byte[] prfSeed)
		{
			ArgumentNullException.ThrowIfNull(otherPartyPublicKey, "otherPartyPublicKey");
			ArgumentNullException.ThrowIfNull(prfLabel, "prfLabel");
			ArgumentNullException.ThrowIfNull(prfSeed, "prfSeed");
			ThrowIfDisposed();
			return ECDiffieHellmanDerivation.DeriveKeyTls(otherPartyPublicKey, prfLabel, prfSeed, DeriveSecretAgreement);
		}

		public override byte[] DeriveRawSecretAgreement(ECDiffieHellmanPublicKey otherPartyPublicKey)
		{
			ArgumentNullException.ThrowIfNull(otherPartyPublicKey, "otherPartyPublicKey");
			ThrowIfDisposed();
			return DeriveSecretAgreement(otherPartyPublicKey, null);
		}

		private byte[] DeriveSecretAgreement(ECDiffieHellmanPublicKey otherPartyPublicKey, IncrementalHash hasher)
		{
			ECParameters ecParameters = ExportExplicitParameters(includePrivateParameters: true);
			bool flag = Interop.AndroidCrypto.EcKeyHasCurveName(_key.Value);
			ECDiffieHellmanAndroidPublicKey eCDiffieHellmanAndroidPublicKey = otherPartyPublicKey as ECDiffieHellmanAndroidPublicKey;
			bool flag2 = false;
			if (eCDiffieHellmanAndroidPublicKey == null)
			{
				flag2 = true;
				eCDiffieHellmanAndroidPublicKey = new ECDiffieHellmanAndroidPublicKey(flag ? otherPartyPublicKey.ExportParameters() : otherPartyPublicKey.ExportExplicitParameters());
			}
			bool hasCurveName = eCDiffieHellmanAndroidPublicKey.HasCurveName;
			SafeEcKeyHandle safeEcKeyHandle = null;
			SafeEcKeyHandle safeEcKeyHandle2 = null;
			byte[] array = null;
			int num = AsymmetricAlgorithmHelpers.BitsToBytes(KeySize);
			try
			{
				if (eCDiffieHellmanAndroidPublicKey.KeySize != KeySize)
				{
					throw new ArgumentException(SR.Cryptography_ArgECDHKeySizeMismatch, "otherPartyPublicKey");
				}
				if (hasCurveName == flag)
				{
					safeEcKeyHandle = _key.UpRefKeyHandle();
					safeEcKeyHandle2 = eCDiffieHellmanAndroidPublicKey.DuplicateKeyHandle();
				}
				else if (hasCurveName)
				{
					safeEcKeyHandle = _key.UpRefKeyHandle();
					using ECAndroid eCAndroid = new ECAndroid(eCDiffieHellmanAndroidPublicKey.ExportExplicitParameters());
					safeEcKeyHandle2 = eCAndroid.UpRefKeyHandle();
				}
				else
				{
					using (ECAndroid eCAndroid2 = new ECAndroid(ecParameters))
					{
						safeEcKeyHandle = eCAndroid2.UpRefKeyHandle();
					}
					safeEcKeyHandle2 = eCDiffieHellmanAndroidPublicKey.DuplicateKeyHandle();
				}
				scoped Span<byte> span;
				if (num > 66)
				{
					array = CryptoPool.Rent(num);
					span = new Span<byte>(array, 0, num);
				}
				else
				{
					span = stackalloc byte[num];
				}
				if (!Interop.AndroidCrypto.EcdhDeriveKey(safeEcKeyHandle, safeEcKeyHandle2, span, out var _))
				{
					throw new CryptographicException();
				}
				if (hasher == null)
				{
					return span.ToArray();
				}
				hasher.AppendData(span);
				return null;
			}
			finally
			{
				safeEcKeyHandle2?.Dispose();
				safeEcKeyHandle?.Dispose();
				if (flag2)
				{
					eCDiffieHellmanAndroidPublicKey.Dispose();
				}
				if (array != null)
				{
					CryptoPool.Return(array, num);
				}
			}
		}
	}

	internal sealed class ECDiffieHellmanAndroidPublicKey : ECDiffieHellmanPublicKey
	{
		private ECAndroid _key;

		internal bool HasCurveName => Interop.AndroidCrypto.EcKeyHasCurveName(GetKey());

		internal int KeySize
		{
			get
			{
				ThrowIfDisposed();
				return _key.KeySize;
			}
		}

		internal ECDiffieHellmanAndroidPublicKey(SafeEcKeyHandle ecKeyHandle)
		{
			ArgumentNullException.ThrowIfNull(ecKeyHandle, "ecKeyHandle");
			if (ecKeyHandle.IsInvalid)
			{
				throw new ArgumentException(SR.Cryptography_OpenInvalidHandle, "ecKeyHandle");
			}
			_key = new ECAndroid(ecKeyHandle.DuplicateHandle());
		}

		internal ECDiffieHellmanAndroidPublicKey(ECParameters parameters)
		{
			_key = new ECAndroid(parameters);
		}

		public override string ToXmlString()
		{
			throw new PlatformNotSupportedException();
		}

		public override byte[] ToByteArray()
		{
			throw new PlatformNotSupportedException();
		}

		public override ECParameters ExportExplicitParameters()
		{
			return ECAndroid.ExportExplicitParameters(GetKey(), includePrivateParameters: false);
		}

		public override ECParameters ExportParameters()
		{
			return ECAndroid.ExportParameters(GetKey(), includePrivateParameters: false);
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

		internal SafeEcKeyHandle DuplicateKeyHandle()
		{
			return GetKey().DuplicateHandle();
		}

		[MemberNotNull("_key")]
		private void ThrowIfDisposed()
		{
			ObjectDisposedException.ThrowIf(_key == null, this);
		}

		private SafeEcKeyHandle GetKey()
		{
			ThrowIfDisposed();
			return _key.Value;
		}
	}
}
