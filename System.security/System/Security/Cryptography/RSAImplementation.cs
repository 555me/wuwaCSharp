using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Formats.Asn1;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Asn1;

namespace System.Security.Cryptography;

internal static class RSAImplementation
{
	public sealed class RSAAndroid : RSA, IRuntimeAlgorithm
	{
		private Lazy<SafeRsaHandle> _key;

		public override int KeySize
		{
			set
			{
				if (KeySize != value)
				{
					base.KeySize = value;
					ThrowIfDisposed();
					FreeKey();
					_key = new Lazy<SafeRsaHandle>(GenerateKey);
				}
			}
		}

		public override KeySizes[] LegalKeySizes => new KeySizes[1]
		{
			new KeySizes(512, 16384, 8)
		};

		public RSAAndroid()
			: this(2048)
		{
		}

		public RSAAndroid(int keySize)
		{
			base.KeySize = keySize;
			_key = new Lazy<SafeRsaHandle>(GenerateKey);
		}

		internal RSAAndroid(SafeRsaHandle key)
		{
			_key = new Lazy<SafeRsaHandle>(key.DuplicateHandle());
			SetKeySizeFromHandle(key);
		}

		private void SetKeySizeFromHandle(SafeRsaHandle key)
		{
			int keySizeValue = 8 * Interop.AndroidCrypto.RsaSize(key);
			KeySizeValue = keySizeValue;
		}

		public override byte[] Decrypt(byte[] data, RSAEncryptionPadding padding)
		{
			ArgumentNullException.ThrowIfNull(data, "data");
			ArgumentNullException.ThrowIfNull(padding, "padding");
			Interop.AndroidCrypto.RsaPadding interopPadding = GetInteropPadding(padding);
			SafeRsaHandle key = GetKey();
			int num = Interop.AndroidCrypto.RsaSize(key);
			Span<byte> span = default;
			byte[] array = CryptoPool.Rent(num);
			try
			{
				span = new Span<byte>(array, 0, num);
				if (!TryDecrypt(key, data, span, interopPadding, out var bytesWritten))
				{
					throw new CryptographicException();
				}
				return span.Slice(0, bytesWritten).ToArray();
			}
			finally
			{
				CryptographicOperations.ZeroMemory(span);
				CryptoPool.Return(array, 0);
			}
		}

		public override bool TryDecrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten)
		{
			ArgumentNullException.ThrowIfNull(padding, "padding");
			Interop.AndroidCrypto.RsaPadding interopPadding = GetInteropPadding(padding);
			SafeRsaHandle key = GetKey();
			int num = Interop.AndroidCrypto.RsaSize(key);
			if (destination.Length < num)
			{
				byte[] array = null;
				scoped Span<byte> span;
				if (num <= 512)
				{
					span = stackalloc byte[num];
				}
				else
				{
					array = ArrayPool<byte>.Shared.Rent(num);
					span = array;
				}
				bool flag = TryDecrypt(key, data, span, interopPadding, out bytesWritten);
				if (flag)
				{
					span = span.Slice(0, bytesWritten);
					if (bytesWritten > destination.Length)
					{
						flag = false;
						bytesWritten = 0;
					}
					else
					{
						span.CopyTo(destination);
					}
					CryptographicOperations.ZeroMemory(span);
				}
				if (array != null)
				{
					ArrayPool<byte>.Shared.Return(array);
				}
				return flag;
			}
			return TryDecrypt(key, data, destination, interopPadding, out bytesWritten);
		}

		private static bool TryDecrypt(SafeRsaHandle key, ReadOnlySpan<byte> data, Span<byte> destination, Interop.AndroidCrypto.RsaPadding rsaPadding, out int bytesWritten)
		{
			int num = Interop.AndroidCrypto.RsaSize(key);
			if (data.Length != num)
			{
				throw new CryptographicException(SR.Cryptography_RSA_DecryptWrongSize);
			}
			if (destination.Length < num)
			{
				bytesWritten = 0;
				return false;
			}
			int num2 = Interop.AndroidCrypto.RsaPrivateDecrypt(data.Length, data, destination, key, rsaPadding);
			CheckReturn(num2);
			bytesWritten = num2;
			return true;
		}

		public override byte[] Encrypt(byte[] data, RSAEncryptionPadding padding)
		{
			ArgumentNullException.ThrowIfNull(data, "data");
			ArgumentNullException.ThrowIfNull(padding, "padding");
			Interop.AndroidCrypto.RsaPadding interopPadding = GetInteropPadding(padding);
			SafeRsaHandle key = GetKey();
			byte[] array = new byte[Interop.AndroidCrypto.RsaSize(key)];
			if (!TryEncrypt(key, data, array, interopPadding, out var bytesWritten) || bytesWritten != array.Length)
			{
				throw new CryptographicException();
			}
			return array;
		}

		public override bool TryEncrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten)
		{
			ArgumentNullException.ThrowIfNull(padding, "padding");
			Interop.AndroidCrypto.RsaPadding interopPadding = GetInteropPadding(padding);
			return TryEncrypt(GetKey(), data, destination, interopPadding, out bytesWritten);
		}

		private static bool TryEncrypt(SafeRsaHandle key, ReadOnlySpan<byte> data, Span<byte> destination, Interop.AndroidCrypto.RsaPadding rsaPadding, out int bytesWritten)
		{
			int num = Interop.AndroidCrypto.RsaSize(key);
			if (destination.Length < num)
			{
				bytesWritten = 0;
				return false;
			}
			int num2 = Interop.AndroidCrypto.RsaPublicEncrypt(data.Length, data, destination, key, rsaPadding);
			CheckReturn(num2);
			bytesWritten = num2;
			return true;
		}

		private static Interop.AndroidCrypto.RsaPadding GetInteropPadding(RSAEncryptionPadding padding)
		{
			if (padding == RSAEncryptionPadding.Pkcs1)
			{
				return Interop.AndroidCrypto.RsaPadding.Pkcs1;
			}
			if (padding == RSAEncryptionPadding.OaepSHA1)
			{
				return Interop.AndroidCrypto.RsaPadding.OaepSHA1;
			}
			if (padding == RSAEncryptionPadding.OaepSHA256)
			{
				return Interop.AndroidCrypto.RsaPadding.OaepSHA256;
			}
			if (padding == RSAEncryptionPadding.OaepSHA384)
			{
				return Interop.AndroidCrypto.RsaPadding.OaepSHA384;
			}
			if (padding == RSAEncryptionPadding.OaepSHA512)
			{
				return Interop.AndroidCrypto.RsaPadding.OaepSHA512;
			}
			throw PaddingModeNotSupported();
		}

		public override RSAParameters ExportParameters(bool includePrivateParameters)
		{
			RSAParameters parameters = Interop.AndroidCrypto.ExportRsaParameters(GetKey(), includePrivateParameters);
			if (parameters.D != null != includePrivateParameters || !HasConsistentPrivateKey(ref parameters))
			{
				throw new CryptographicException(SR.Cryptography_CSP_NoPrivateKey);
			}
			return parameters;
		}

		public override void ImportParameters(RSAParameters parameters)
		{
			ValidateParameters(ref parameters);
			ThrowIfDisposed();
			if (parameters.Exponent == null || !parameters.Modulus.AsSpan().ContainsAnyExcept<byte>(0))
			{
				throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
			}
			if (parameters.D == null)
			{
				if (parameters.P != null || parameters.DP != null || parameters.Q != null || parameters.DQ != null || parameters.InverseQ != null)
				{
					throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
				}
			}
			else
			{
				if (parameters.P == null || parameters.DP == null || parameters.Q == null || parameters.DQ == null || parameters.InverseQ == null)
				{
					throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
				}
				int num = (parameters.Modulus.Length + 1) / 2;
				if (parameters.D.Length != parameters.Modulus.Length || parameters.P.Length != num || parameters.Q.Length != num || parameters.DP.Length != num || parameters.DQ.Length != num || parameters.InverseQ.Length != num)
				{
					throw new CryptographicException(SR.Cryptography_InvalidRsaParameters);
				}
			}
			SafeRsaHandle safeRsaHandle = Interop.AndroidCrypto.RsaCreate();
			bool flag = false;
			if (safeRsaHandle == null || safeRsaHandle.IsInvalid)
			{
				safeRsaHandle?.Dispose();
				throw new CryptographicException();
			}
			try
			{
				if (!Interop.AndroidCrypto.SetRsaParameters(safeRsaHandle, parameters.Modulus, (parameters.Modulus != null) ? parameters.Modulus.Length : 0, parameters.Exponent, (parameters.Exponent != null) ? parameters.Exponent.Length : 0, parameters.D, (parameters.D != null) ? parameters.D.Length : 0, parameters.P, (parameters.P != null) ? parameters.P.Length : 0, parameters.DP, (parameters.DP != null) ? parameters.DP.Length : 0, parameters.Q, (parameters.Q != null) ? parameters.Q.Length : 0, parameters.DQ, (parameters.DQ != null) ? parameters.DQ.Length : 0, parameters.InverseQ, (parameters.InverseQ != null) ? parameters.InverseQ.Length : 0))
				{
					throw new CryptographicException();
				}
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					safeRsaHandle.Dispose();
				}
			}
			FreeKey();
			_key = new Lazy<SafeRsaHandle>(safeRsaHandle);
			SetKeySizeFromHandle(safeRsaHandle);
		}

		public unsafe override void ImportRSAPublicKey(ReadOnlySpan<byte> source, out int bytesRead)
		{
			ThrowIfDisposed();
			fixed (byte* reference = &MemoryMarshal.GetReference(source))
			{
				using MemoryManager<byte> memoryManager = new PointerMemoryManager<byte>(reference, source.Length);
				ReadOnlyMemory<byte> subjectPublicKey;
				try
				{
					subjectPublicKey = new AsnReader(memoryManager.Memory, AsnEncodingRules.BER).PeekEncodedValue();
				}
				catch (AsnContentException inner)
				{
					throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
				}
				SubjectPublicKeyInfoAsn subjectPublicKeyInfoAsn = new SubjectPublicKeyInfoAsn
				{
					Algorithm = new AlgorithmIdentifierAsn
					{
						Algorithm = "1.2.840.113549.1.1.1",
						Parameters = AlgorithmIdentifierAsn.ExplicitDerNull
					},
					SubjectPublicKey = subjectPublicKey
				};
				AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
				subjectPublicKeyInfoAsn.Encode(asnWriter);
				SafeRsaHandle safeRsaHandle = Interop.AndroidCrypto.DecodeRsaSubjectPublicKeyInfo(asnWriter.Encode());
				if (safeRsaHandle == null || safeRsaHandle.IsInvalid)
				{
					safeRsaHandle?.Dispose();
					throw new CryptographicException();
				}
				FreeKey();
				_key = new Lazy<SafeRsaHandle>(safeRsaHandle);
				SetKeySizeFromHandle(safeRsaHandle);
				bytesRead = subjectPublicKey.Length;
			}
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

		private static void ValidateParameters(ref RSAParameters parameters)
		{
			if (parameters.Modulus == null || parameters.Exponent == null)
			{
				throw new CryptographicException(SR.Argument_InvalidValue);
			}
			if (!HasConsistentPrivateKey(ref parameters))
			{
				throw new CryptographicException(SR.Argument_InvalidValue);
			}
		}

		private static bool HasConsistentPrivateKey(ref RSAParameters parameters)
		{
			if (parameters.D == null)
			{
				if (parameters.P != null || parameters.DP != null || parameters.Q != null || parameters.DQ != null || parameters.InverseQ != null)
				{
					return false;
				}
			}
			else if (parameters.P == null || parameters.DP == null || parameters.Q == null || parameters.DQ == null || parameters.InverseQ == null)
			{
				return false;
			}
			return true;
		}

		[MemberNotNull("_key")]
		private void ThrowIfDisposed()
		{
			ObjectDisposedException.ThrowIf(_key == null, this);
		}

		private SafeRsaHandle GetKey()
		{
			ThrowIfDisposed();
			SafeRsaHandle value = _key.Value;
			if (value == null || value.IsInvalid)
			{
				throw new CryptographicException(SR.Cryptography_OpenInvalidHandle);
			}
			return value;
		}

		private static void CheckReturn(int returnValue)
		{
			if (returnValue == -1)
			{
				throw new CryptographicException();
			}
		}

		private static void CheckBoolReturn(int returnValue)
		{
			if (returnValue != 1)
			{
				throw new CryptographicException();
			}
		}

		private SafeRsaHandle GenerateKey()
		{
			SafeRsaHandle safeRsaHandle = Interop.AndroidCrypto.RsaCreate();
			bool flag = false;
			if (safeRsaHandle == null || safeRsaHandle.IsInvalid)
			{
				safeRsaHandle?.Dispose();
				throw new CryptographicException();
			}
			try
			{
				CheckBoolReturn(Interop.AndroidCrypto.RsaGenerateKeyEx(safeRsaHandle, KeySize));
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					safeRsaHandle.Dispose();
				}
			}
			return safeRsaHandle;
		}

		public override byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
		{
			ArgumentNullException.ThrowIfNull(hash, "hash");
			ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm.Name, "hashAlgorithm");
			ArgumentNullException.ThrowIfNull(padding, "padding");
			if (!TrySignHash(hash, Span<byte>.Empty, hashAlgorithm, padding, allocateSignature: true, out var _, out var signature))
			{
				throw new CryptographicException();
			}
			return signature;
		}

		public override bool TrySignHash(ReadOnlySpan<byte> hash, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, out int bytesWritten)
		{
			ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm.Name, "hashAlgorithm");
			ArgumentNullException.ThrowIfNull(padding, "padding");
			byte[] signature;
			return TrySignHash(hash, destination, hashAlgorithm, padding, allocateSignature: false, out bytesWritten, out signature);
		}

		private bool TrySignHash(ReadOnlySpan<byte> hash, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, bool allocateSignature, out int bytesWritten, out byte[] signature)
		{
			signature = null;
			if (padding != RSASignaturePadding.Pkcs1 && padding != RSASignaturePadding.Pss)
			{
				throw PaddingModeNotSupported();
			}
			SafeRsaHandle key = GetKey();
			int num = Interop.AndroidCrypto.RsaSize(key);
			if (allocateSignature)
			{
				signature = new byte[num];
				destination = signature;
			}
			if (destination.Length < num)
			{
				bytesWritten = 0;
				return false;
			}
			byte[] array = CryptoPool.Rent(num);
			Span<byte> span = new Span<byte>(array, 0, num);
			if (padding.Mode == RSASignaturePaddingMode.Pkcs1)
			{
				RsaPaddingProcessor.PadPkcs1Signature(hashAlgorithm, hash, span);
			}
			else
			{
				if (padding.Mode != RSASignaturePaddingMode.Pss)
				{
					throw PaddingModeNotSupported();
				}
				RsaPaddingProcessor.EncodePss(hashAlgorithm, hash, span, KeySize);
			}
			int num2 = Interop.AndroidCrypto.RsaSignPrimitive(span, destination, key);
			CryptoPool.Return(array, num);
			CheckReturn(num2);
			bytesWritten = num2;
			return true;
		}

		public override bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
		{
			ArgumentNullException.ThrowIfNull(hash, "hash");
			ArgumentNullException.ThrowIfNull(signature, "signature");
			return VerifyHash(new ReadOnlySpan<byte>(hash), new ReadOnlySpan<byte>(signature), hashAlgorithm, padding);
		}

		public override bool VerifyHash(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
		{
			ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm.Name, "hashAlgorithm");
			ArgumentNullException.ThrowIfNull(padding, "padding");
			if (padding != RSASignaturePadding.Pkcs1 && padding != RSASignaturePadding.Pss)
			{
				throw PaddingModeNotSupported();
			}
			SafeRsaHandle key = GetKey();
			int num = Interop.AndroidCrypto.RsaSize(key);
			if (signature.Length != num)
			{
				return false;
			}
			if (hash.Length != RsaPaddingProcessor.HashLength(hashAlgorithm))
			{
				return false;
			}
			byte[] array = CryptoPool.Rent(num);
			Span<byte> span = new Span<byte>(array, 0, num);
			try
			{
				int num2 = Interop.AndroidCrypto.RsaVerificationPrimitive(signature, span, key);
				CheckReturn(num2);
				if (num2 == 0)
				{
					return false;
				}
				if (padding == RSASignaturePadding.Pkcs1)
				{
					byte[] array2 = CryptoPool.Rent(span.Length);
					Span<byte> span2 = array2.AsSpan(0, num);
					RsaPaddingProcessor.PadPkcs1Signature(hashAlgorithm, hash, span2);
					bool result = CryptographicOperations.FixedTimeEquals(span2, span);
					CryptoPool.Return(array2, num);
					return result;
				}
				if (padding == RSASignaturePadding.Pss)
				{
					return RsaPaddingProcessor.VerifyPss(hashAlgorithm, hash, span, KeySize);
				}
				throw PaddingModeNotSupported();
			}
			finally
			{
				CryptoPool.Return(array, num);
			}
		}

		internal SafeRsaHandle DuplicateKeyHandle()
		{
			ThrowIfDisposed();
			return _key.Value.DuplicateHandle();
		}

		private static CryptographicException PaddingModeNotSupported()
		{
			return new CryptographicException(SR.Cryptography_InvalidPaddingMode);
		}
	}
}
