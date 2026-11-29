using Internal.Cryptography;

namespace System.Security.Cryptography;

internal sealed class AesImplementation : Aes
{
	public sealed override ICryptoTransform CreateDecryptor()
	{
		return CreateTransform(Key, IV, encrypting: false);
	}

	public sealed override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return CreateTransform(rgbKey, rgbIV.CloneByteArray(), encrypting: false);
	}

	public sealed override ICryptoTransform CreateEncryptor()
	{
		return CreateTransform(Key, IV, encrypting: true);
	}

	public sealed override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return CreateTransform(rgbKey, rgbIV.CloneByteArray(), encrypting: true);
	}

	public sealed override void GenerateIV()
	{
		IV = RandomNumberGenerator.GetBytes(BlockSize / 8);
	}

	public sealed override void GenerateKey()
	{
		Key = RandomNumberGenerator.GetBytes(KeySize / 8);
	}

	protected sealed override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	protected override bool TryDecryptEcbCore(ReadOnlySpan<byte> ciphertext, Span<byte> destination, PaddingMode paddingMode, out int bytesWritten)
	{
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.ECB, Key, default, BlockSize / 8, BlockSize / 8, 0, encrypting: false);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotDecrypt(liteSymmetricCipher, paddingMode, ciphertext, destination, out bytesWritten);
		}
	}

	protected override bool TryEncryptEcbCore(ReadOnlySpan<byte> plaintext, Span<byte> destination, PaddingMode paddingMode, out int bytesWritten)
	{
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.ECB, Key, default, BlockSize / 8, BlockSize / 8, 0, encrypting: true);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotEncrypt(liteSymmetricCipher, paddingMode, plaintext, destination, out bytesWritten);
		}
	}

	protected override bool TryEncryptCbcCore(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> iv, Span<byte> destination, PaddingMode paddingMode, out int bytesWritten)
	{
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.CBC, Key, iv, BlockSize / 8, BlockSize / 8, 0, encrypting: true);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotEncrypt(liteSymmetricCipher, paddingMode, plaintext, destination, out bytesWritten);
		}
	}

	protected override bool TryDecryptCbcCore(ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> iv, Span<byte> destination, PaddingMode paddingMode, out int bytesWritten)
	{
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.CBC, Key, iv, BlockSize / 8, BlockSize / 8, 0, encrypting: false);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotDecrypt(liteSymmetricCipher, paddingMode, ciphertext, destination, out bytesWritten);
		}
	}

	protected override bool TryDecryptCfbCore(ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> iv, Span<byte> destination, PaddingMode paddingMode, int feedbackSizeInBits, out int bytesWritten)
	{
		ValidateCFBFeedbackSize(feedbackSizeInBits);
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.CFB, Key, iv, BlockSize / 8, feedbackSizeInBits / 8, feedbackSizeInBits / 8, encrypting: false);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotDecrypt(liteSymmetricCipher, paddingMode, ciphertext, destination, out bytesWritten);
		}
	}

	protected override bool TryEncryptCfbCore(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> iv, Span<byte> destination, PaddingMode paddingMode, int feedbackSizeInBits, out int bytesWritten)
	{
		ValidateCFBFeedbackSize(feedbackSizeInBits);
		ILiteSymmetricCipher liteSymmetricCipher = CreateLiteCipher(CipherMode.CFB, Key, iv, BlockSize / 8, feedbackSizeInBits / 8, feedbackSizeInBits / 8, encrypting: true);
		using (liteSymmetricCipher)
		{
			return UniversalCryptoOneShot.OneShotEncrypt(liteSymmetricCipher, paddingMode, plaintext, destination, out bytesWritten);
		}
	}

	private UniversalCryptoTransform CreateTransform(byte[] rgbKey, byte[] rgbIV, bool encrypting)
	{
		ArgumentNullException.ThrowIfNull(rgbKey, "rgbKey");
		long num = (long)rgbKey.Length * 8L;
		if (num > int.MaxValue || !((int)num).IsLegalSize(LegalKeySizes))
		{
			throw new ArgumentException(SR.Cryptography_InvalidKeySize, "rgbKey");
		}
		if (rgbIV != null && (long)rgbIV.Length * 8L != BlockSize)
		{
			throw new ArgumentException(SR.Cryptography_InvalidIVSize, "rgbIV");
		}
		if (Mode == CipherMode.CFB)
		{
			ValidateCFBFeedbackSize(FeedbackSize);
		}
		return CreateTransformCore(Mode, Padding, rgbKey, rgbIV, BlockSize / 8, this.GetPaddingSize(Mode, FeedbackSize), FeedbackSize / 8, encrypting);
	}

	private static void ValidateCFBFeedbackSize(int feedback)
	{
		if (feedback != 8 && feedback != 128)
		{
			throw new CryptographicException(SR.Format(SR.Cryptography_CipherModeFeedbackNotSupported, feedback, CipherMode.CFB));
		}
	}

	private static UniversalCryptoTransform CreateTransformCore(CipherMode cipherMode, PaddingMode paddingMode, byte[] key, byte[] iv, int blockSize, int paddingSize, int feedback, bool encrypting)
	{
		BasicSymmetricCipher cipher = new OpenSslCipher(GetAlgorithm(key.Length * 8, feedback * 8, cipherMode), cipherMode, blockSize, paddingSize, key, iv, encrypting);
		return UniversalCryptoTransform.Create(paddingMode, cipher, encrypting);
	}

	private static OpenSslCipherLite CreateLiteCipher(CipherMode cipherMode, ReadOnlySpan<byte> key, ReadOnlySpan<byte> iv, int blockSize, int paddingSize, int feedback, bool encrypting)
	{
		return new OpenSslCipherLite(GetAlgorithm(key.Length * 8, feedback * 8, cipherMode), blockSize, paddingSize, key, iv, encrypting);
	}

	private static nint GetAlgorithm(int keySize, int feedback, CipherMode cipherMode)
	{
		switch (keySize)
		{
		case 128:
			switch (cipherMode)
			{
			case CipherMode.CBC:
				return Interop.Crypto.EvpAes128Cbc();
			case CipherMode.ECB:
				return Interop.Crypto.EvpAes128Ecb();
			case CipherMode.CFB:
				switch (feedback)
				{
				case 8:
					return Interop.Crypto.EvpAes128Cfb8();
				case 128:
					return Interop.Crypto.EvpAes128Cfb128();
				}
				break;
			}
			break;
		case 192:
			switch (cipherMode)
			{
			case CipherMode.CBC:
				return Interop.Crypto.EvpAes192Cbc();
			case CipherMode.ECB:
				return Interop.Crypto.EvpAes192Ecb();
			case CipherMode.CFB:
				switch (feedback)
				{
				case 8:
					return Interop.Crypto.EvpAes192Cfb8();
				case 128:
					return Interop.Crypto.EvpAes192Cfb128();
				}
				break;
			}
			break;
		case 256:
			switch (cipherMode)
			{
			case CipherMode.CBC:
				return Interop.Crypto.EvpAes256Cbc();
			case CipherMode.ECB:
				return Interop.Crypto.EvpAes256Ecb();
			case CipherMode.CFB:
				switch (feedback)
				{
				case 8:
					return Interop.Crypto.EvpAes256Cfb8();
				case 128:
					return Interop.Crypto.EvpAes256Cfb128();
				}
				break;
			}
			break;
		}
		throw (keySize == 128 || keySize == 192 || keySize == 256) ? ((SystemException)new NotSupportedException()) : ((SystemException)new CryptographicException(SR.Cryptography_InvalidKeySize));
	}
}
