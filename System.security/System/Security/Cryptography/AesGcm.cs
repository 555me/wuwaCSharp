using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

[UnsupportedOSPlatform("browser")]
[UnsupportedOSPlatform("ios")]
[UnsupportedOSPlatform("tvos")]
[SupportedOSPlatform("ios13.0")]
[SupportedOSPlatform("tvos13.0")]
public sealed class AesGcm : IDisposable
{
	private SafeEvpCipherCtxHandle _ctxHandle;

	public static KeySizes NonceByteSizes { get; } = new KeySizes(12, 12, 1);

	public int? TagSizeInBytes { get; }

	public static bool IsSupported => true;

	public static KeySizes TagByteSizes { get; } = new KeySizes(12, 16, 1);

	[Obsolete("AesGcm should indicate the required tag size for encryption and decryption. Use a constructor that accepts the tag size.", DiagnosticId = "SYSLIB0053", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public AesGcm(ReadOnlySpan<byte> key)
	{
		ThrowIfNotSupported();
		AesAEAD.CheckKeySize(key.Length);
		ImportKey(key);
	}

	[Obsolete("AesGcm should indicate the required tag size for encryption and decryption. Use a constructor that accepts the tag size.", DiagnosticId = "SYSLIB0053", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public AesGcm(byte[] key)
		: this(new ReadOnlySpan<byte>(key ?? throw new ArgumentNullException("key")))
	{
	}

	public AesGcm(ReadOnlySpan<byte> key, int tagSizeInBytes)
	{
		ThrowIfNotSupported();
		AesAEAD.CheckKeySize(key.Length);
		if (!tagSizeInBytes.IsLegalSize(TagByteSizes))
		{
			throw new ArgumentException(SR.Cryptography_InvalidTagLength, "tagSizeInBytes");
		}
		TagSizeInBytes = tagSizeInBytes;
		ImportKey(key);
	}

	public AesGcm(byte[] key, int tagSizeInBytes)
		: this(new ReadOnlySpan<byte>(key ?? throw new ArgumentNullException("key")), tagSizeInBytes)
	{
	}

	public void Encrypt(byte[] nonce, byte[] plaintext, byte[] ciphertext, byte[] tag, byte[]? associatedData = null)
	{
		ArgumentNullException.ThrowIfNull(nonce, "nonce");
		ArgumentNullException.ThrowIfNull(plaintext, "plaintext");
		ArgumentNullException.ThrowIfNull(ciphertext, "ciphertext");
		ArgumentNullException.ThrowIfNull(tag, "tag");
		Encrypt((ReadOnlySpan<byte>)nonce, (ReadOnlySpan<byte>)plaintext, (Span<byte>)ciphertext, (Span<byte>)tag, (ReadOnlySpan<byte>)associatedData);
	}

	public void Encrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
	{
		CheckParameters(plaintext, ciphertext, nonce, tag);
		EncryptCore(nonce, plaintext, ciphertext, tag, associatedData);
	}

	public void Decrypt(byte[] nonce, byte[] ciphertext, byte[] tag, byte[] plaintext, byte[]? associatedData = null)
	{
		ArgumentNullException.ThrowIfNull(nonce, "nonce");
		ArgumentNullException.ThrowIfNull(ciphertext, "ciphertext");
		ArgumentNullException.ThrowIfNull(tag, "tag");
		ArgumentNullException.ThrowIfNull(plaintext, "plaintext");
		Decrypt((ReadOnlySpan<byte>)nonce, (ReadOnlySpan<byte>)ciphertext, (ReadOnlySpan<byte>)tag, (Span<byte>)plaintext, (ReadOnlySpan<byte>)associatedData);
	}

	public void Decrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
	{
		CheckParameters(plaintext, ciphertext, nonce, tag);
		DecryptCore(nonce, ciphertext, tag, plaintext, associatedData);
	}

	private void CheckParameters(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> tag)
	{
		if (plaintext.Length != ciphertext.Length)
		{
			throw new ArgumentException(SR.Cryptography_PlaintextCiphertextLengthMismatch);
		}
		if (!nonce.Length.IsLegalSize(NonceByteSizes))
		{
			throw new ArgumentException(SR.Cryptography_InvalidNonceLength, "nonce");
		}
		int? tagSizeInBytes = TagSizeInBytes;
		if (tagSizeInBytes.HasValue)
		{
			int valueOrDefault = tagSizeInBytes.GetValueOrDefault();
			if (tag.Length != valueOrDefault)
			{
				throw new ArgumentException(SR.Format(SR.Cryptography_IncorrectTagLength, valueOrDefault), "tag");
			}
		}
		else if (!tag.Length.IsLegalSize(TagByteSizes))
		{
			throw new ArgumentException(SR.Cryptography_InvalidTagLength, "tag");
		}
	}

	private static void ThrowIfNotSupported()
	{
		if (true)
		{
		}
	}

	[MemberNotNull("_ctxHandle")]
	private void ImportKey(ReadOnlySpan<byte> key)
	{
		_ctxHandle = Interop.Crypto.EvpCipherCreatePartial(GetCipher(key.Length * 8));
		Interop.Crypto.CheckValidOpenSslHandle(_ctxHandle);
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, key, ReadOnlySpan<byte>.Empty, Interop.Crypto.EvpCipherDirection.NoChange);
		Interop.Crypto.CipherSetNonceLength(_ctxHandle, 12);
	}

	private void EncryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
	{
		if (!Interop.Crypto.CipherSetTagLength(_ctxHandle, tag.Length))
		{
			throw new CryptographicException();
		}
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, ReadOnlySpan<byte>.Empty, nonce, Interop.Crypto.EvpCipherDirection.Encrypt);
		if (associatedData.Length != 0)
		{
			Interop.Crypto.CipherUpdateAAD(_ctxHandle, associatedData);
		}
		byte[] array = null;
		try
		{
			scoped Span<byte> output;
			if (checked(ciphertext.Length + tag.Length) <= 128)
			{
				output = stackalloc byte[ciphertext.Length + tag.Length];
			}
			else
			{
				array = CryptoPool.Rent(ciphertext.Length + tag.Length);
				output = new Span<byte>(array, 0, ciphertext.Length + tag.Length);
			}
			if (!Interop.Crypto.EvpCipherUpdate(_ctxHandle, output, out var bytesWritten, plaintext))
			{
				throw new CryptographicException();
			}
			if (!Interop.Crypto.EvpAeadCipherFinalEx(_ctxHandle, output.Slice(bytesWritten), out var bytesWritten2, out var _))
			{
				throw new CryptographicException();
			}
			bytesWritten += bytesWritten2;
			if (bytesWritten != output.Length)
			{
				throw new CryptographicException();
			}
			output.Slice(0, ciphertext.Length).CopyTo(ciphertext);
			int length = ciphertext.Length;
			output.Slice(length, output.Length - length).CopyTo(tag);
		}
		finally
		{
			if (array != null)
			{
				CryptoPool.Return(array, ciphertext.Length + tag.Length);
			}
		}
	}

	private void DecryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData)
	{
		if (!Interop.Crypto.CipherSetTagLength(_ctxHandle, tag.Length))
		{
			throw new CryptographicException();
		}
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, ReadOnlySpan<byte>.Empty, nonce, Interop.Crypto.EvpCipherDirection.Decrypt);
		if (associatedData.Length != 0)
		{
			Interop.Crypto.CipherUpdateAAD(_ctxHandle, associatedData);
		}
		if (!Interop.Crypto.EvpCipherUpdate(_ctxHandle, plaintext, out var bytesWritten, ciphertext))
		{
			CryptographicOperations.ZeroMemory(plaintext);
			throw new CryptographicException();
		}
		if (!Interop.Crypto.EvpCipherUpdate(_ctxHandle, plaintext.Slice(bytesWritten), out var bytesWritten2, tag))
		{
			CryptographicOperations.ZeroMemory(plaintext);
			throw new CryptographicException();
		}
		bytesWritten += bytesWritten2;
		if (!Interop.Crypto.EvpAeadCipherFinalEx(_ctxHandle, plaintext.Slice(bytesWritten), out bytesWritten2, out var authTagMismatch))
		{
			CryptographicOperations.ZeroMemory(plaintext);
			if (authTagMismatch)
			{
				throw new AuthenticationTagMismatchException();
			}
			throw new CryptographicException(SR.Arg_CryptographyException);
		}
		bytesWritten += bytesWritten2;
		if (bytesWritten != plaintext.Length)
		{
			throw new CryptographicException();
		}
	}

	private static nint GetCipher(int keySizeInBits)
	{
		return keySizeInBits switch
		{
			128 => Interop.Crypto.EvpAes128Gcm(), 
			192 => Interop.Crypto.EvpAes192Gcm(), 
			256 => Interop.Crypto.EvpAes256Gcm(), 
			_ => IntPtr.Zero, 
		};
	}

	public void Dispose()
	{
		_ctxHandle.Dispose();
	}
}
