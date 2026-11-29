using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

[UnsupportedOSPlatform("browser")]
[UnsupportedOSPlatform("ios")]
[UnsupportedOSPlatform("tvos")]
[SupportedOSPlatform("ios13.0")]
[SupportedOSPlatform("tvos13.0")]
public sealed class ChaCha20Poly1305 : IDisposable
{
	private SafeEvpCipherCtxHandle _ctxHandle;

	public static bool IsSupported { get; } = Interop.Crypto.CipherIsSupported(Interop.Crypto.EvpChaCha20Poly1305());

	public ChaCha20Poly1305(ReadOnlySpan<byte> key)
	{
		ThrowIfNotSupported();
		CheckKeySize(key.Length);
		ImportKey(key);
	}

	public ChaCha20Poly1305(byte[] key)
	{
		ArgumentNullException.ThrowIfNull(key, "key");
		ThrowIfNotSupported();
		CheckKeySize(key.Length);
		ImportKey(key);
	}

	private static void CheckKeySize(int keySizeInBytes)
	{
		if (keySizeInBytes != 32)
		{
			throw new CryptographicException(SR.Cryptography_InvalidKeySize);
		}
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

	private static void CheckParameters(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> tag)
	{
		if (plaintext.Length != ciphertext.Length)
		{
			throw new ArgumentException(SR.Cryptography_PlaintextCiphertextLengthMismatch);
		}
		if (nonce.Length != 12)
		{
			throw new ArgumentException(SR.Cryptography_InvalidNonceLength, "nonce");
		}
		if (tag.Length != 16)
		{
			throw new ArgumentException(SR.Cryptography_InvalidTagLength, "tag");
		}
	}

	private static void ThrowIfNotSupported()
	{
		if (!IsSupported)
		{
			throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_AlgorithmNotSupported, "ChaCha20Poly1305"));
		}
	}

	[MemberNotNull("_ctxHandle")]
	private void ImportKey(ReadOnlySpan<byte> key)
	{
		_ctxHandle = Interop.Crypto.EvpCipherCreatePartial(Interop.Crypto.EvpChaCha20Poly1305());
		Interop.Crypto.CheckValidOpenSslHandle(_ctxHandle);
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, key, ReadOnlySpan<byte>.Empty, Interop.Crypto.EvpCipherDirection.NoChange);
		Interop.Crypto.CipherSetNonceLength(_ctxHandle, 12);
	}

	private void EncryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
	{
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, ReadOnlySpan<byte>.Empty, nonce, Interop.Crypto.EvpCipherDirection.Encrypt);
		if (!associatedData.IsEmpty)
		{
			Interop.Crypto.CipherUpdateAAD(_ctxHandle, associatedData);
		}
		byte[] array = null;
		int num = checked(ciphertext.Length + tag.Length);
		try
		{
			Span<byte> output = stackalloc byte[128];
			if (num > 128)
			{
				array = CryptoPool.Rent(num);
				output = array;
			}
			output = output.Slice(0, num);
			if (!Interop.Crypto.EvpCipherUpdate(_ctxHandle, output, out var bytesWritten, plaintext))
			{
				throw new CryptographicException();
			}
			if (!Interop.Crypto.EvpAeadCipherFinalEx(_ctxHandle, output.Slice(bytesWritten), out var bytesWritten2, out var _))
			{
				throw new CryptographicException();
			}
			bytesWritten += bytesWritten2;
			if (bytesWritten != num)
			{
				throw new CryptographicException();
			}
			output.Slice(0, ciphertext.Length).CopyTo(ciphertext);
			output.Slice(ciphertext.Length).CopyTo(tag);
		}
		finally
		{
			if (array != null)
			{
				CryptoPool.Return(array, num);
			}
		}
	}

	private void DecryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData)
	{
		Interop.Crypto.EvpCipherSetKeyAndIV(_ctxHandle, ReadOnlySpan<byte>.Empty, nonce, Interop.Crypto.EvpCipherDirection.Decrypt);
		if (!associatedData.IsEmpty)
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

	public void Dispose()
	{
		_ctxHandle.Dispose();
	}
}
