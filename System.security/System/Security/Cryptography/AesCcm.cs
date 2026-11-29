using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

[UnsupportedOSPlatform("browser")]
[UnsupportedOSPlatform("ios")]
[UnsupportedOSPlatform("tvos")]
public sealed class AesCcm : IDisposable
{
	private FixedMemoryKeyBox _keyBox;

	public static KeySizes NonceByteSizes { get; } = new KeySizes(7, 13, 1);

	public static KeySizes TagByteSizes { get; } = new KeySizes(4, 16, 2);

	public static bool IsSupported => true;

	public AesCcm(ReadOnlySpan<byte> key)
	{
		ThrowIfNotSupported();
		AesAEAD.CheckKeySize(key.Length);
		ImportKey(key);
	}

	public AesCcm(byte[] key)
	{
		ThrowIfNotSupported();
		ArgumentNullException.ThrowIfNull(key, "key");
		AesAEAD.CheckKeySize(key.Length);
		ImportKey(key);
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
		if (!nonce.Length.IsLegalSize(NonceByteSizes))
		{
			throw new ArgumentException(SR.Cryptography_InvalidNonceLength, "nonce");
		}
		if (!tag.Length.IsLegalSize(TagByteSizes))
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

	[MemberNotNull("_keyBox")]
	private void ImportKey(ReadOnlySpan<byte> key)
	{
		_keyBox = new FixedMemoryKeyBox(key);
	}

	private void EncryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
	{
		bool success = false;
		try
		{
			_keyBox.DangerousAddRef(ref success);
			ReadOnlySpan<byte> dangerousKeySpan = _keyBox.DangerousKeySpan;
			using SafeEvpCipherCtxHandle safeEvpCipherCtxHandle = Interop.Crypto.EvpCipherCreatePartial(GetCipher(dangerousKeySpan.Length * 8));
			if (safeEvpCipherCtxHandle.IsInvalid)
			{
				throw new CryptographicException();
			}
			if (!Interop.Crypto.CipherSetTagLength(safeEvpCipherCtxHandle, tag.Length))
			{
				throw new CryptographicException();
			}
			Interop.Crypto.CipherSetNonceLength(safeEvpCipherCtxHandle, nonce.Length);
			Interop.Crypto.EvpCipherSetKeyAndIV(safeEvpCipherCtxHandle, dangerousKeySpan, nonce, Interop.Crypto.EvpCipherDirection.Encrypt);
			if (associatedData.Length != 0)
			{
				Interop.Crypto.CipherUpdateAAD(safeEvpCipherCtxHandle, associatedData);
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
				if (!Interop.Crypto.EvpCipherUpdate(safeEvpCipherCtxHandle, output, out var bytesWritten, plaintext))
				{
					throw new CryptographicException();
				}
				if (!Interop.Crypto.EvpAeadCipherFinalEx(safeEvpCipherCtxHandle, output.Slice(bytesWritten), out var bytesWritten2, out var _))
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
		finally
		{
			if (success)
			{
				_keyBox.DangerousRelease();
			}
		}
	}

	private void DecryptCore(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData)
	{
		bool success = false;
		try
		{
			_keyBox.DangerousAddRef(ref success);
			ReadOnlySpan<byte> dangerousKeySpan = _keyBox.DangerousKeySpan;
			using SafeEvpCipherCtxHandle safeEvpCipherCtxHandle = Interop.Crypto.EvpCipherCreatePartial(GetCipher(dangerousKeySpan.Length * 8));
			if (safeEvpCipherCtxHandle.IsInvalid)
			{
				throw new CryptographicException();
			}
			Interop.Crypto.CipherSetNonceLength(safeEvpCipherCtxHandle, nonce.Length);
			if (!Interop.Crypto.CipherSetTagLength(safeEvpCipherCtxHandle, tag.Length))
			{
				throw new CryptographicException();
			}
			Interop.Crypto.EvpCipherSetKeyAndIV(safeEvpCipherCtxHandle, dangerousKeySpan, nonce, Interop.Crypto.EvpCipherDirection.Decrypt);
			if (associatedData.Length != 0)
			{
				Interop.Crypto.CipherUpdateAAD(safeEvpCipherCtxHandle, associatedData);
			}
			if (!Interop.Crypto.EvpCipherUpdate(safeEvpCipherCtxHandle, plaintext, out var bytesWritten, ciphertext))
			{
				CryptographicOperations.ZeroMemory(plaintext);
				throw new CryptographicException();
			}
			if (!Interop.Crypto.EvpCipherUpdate(safeEvpCipherCtxHandle, plaintext.Slice(bytesWritten), out var bytesWritten2, tag))
			{
				CryptographicOperations.ZeroMemory(plaintext);
				throw new CryptographicException();
			}
			bytesWritten += bytesWritten2;
			if (!Interop.Crypto.EvpAeadCipherFinalEx(safeEvpCipherCtxHandle, plaintext.Slice(bytesWritten), out bytesWritten2, out var authTagMismatch))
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
		finally
		{
			if (success)
			{
				_keyBox.DangerousRelease();
			}
		}
	}

	private static nint GetCipher(int keySizeInBits)
	{
		return keySizeInBits switch
		{
			128 => Interop.Crypto.EvpAes128Ccm(), 
			192 => Interop.Crypto.EvpAes192Ccm(), 
			256 => Interop.Crypto.EvpAes256Ccm(), 
			_ => IntPtr.Zero, 
		};
	}

	public void Dispose()
	{
		_keyBox.Dispose();
	}
}
