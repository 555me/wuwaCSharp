using System.ComponentModel;
using System.Runtime.Versioning;

namespace System.Security.Cryptography;

[Obsolete("Derived cryptographic types are obsolete. Use the Create method on the base type instead.", DiagnosticId = "SYSLIB0021", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class RC2CryptoServiceProvider : RC2
{
	private readonly RC2 _impl;

	private static readonly KeySizes[] s_legalKeySizes = new KeySizes[1]
	{
		new KeySizes(40, 128, 8)
	};

	public override int BlockSize
	{
		get
		{
			return _impl.BlockSize;
		}
		set
		{
			_impl.BlockSize = value;
		}
	}

	public override int EffectiveKeySize
	{
		get
		{
			return _impl.EffectiveKeySize;
		}
		set
		{
			_impl.EffectiveKeySize = value;
		}
	}

	public override int FeedbackSize
	{
		get
		{
			return _impl.FeedbackSize;
		}
		set
		{
			_impl.FeedbackSize = value;
		}
	}

	public override byte[] IV
	{
		get
		{
			return _impl.IV;
		}
		set
		{
			_impl.IV = value;
		}
	}

	public override byte[] Key
	{
		get
		{
			return _impl.Key;
		}
		set
		{
			_impl.Key = value;
		}
	}

	public override int KeySize
	{
		get
		{
			return _impl.KeySize;
		}
		set
		{
			if (!value.IsLegalSize(s_legalKeySizes))
			{
				throw new CryptographicException(SR.Cryptography_InvalidKeySize);
			}
			_impl.KeySize = value;
		}
	}

	public override KeySizes[] LegalBlockSizes => _impl.LegalBlockSizes;

	public override KeySizes[] LegalKeySizes => s_legalKeySizes.CloneKeySizesArray();

	public override CipherMode Mode
	{
		get
		{
			return _impl.Mode;
		}
		set
		{
			_impl.Mode = value;
		}
	}

	public override PaddingMode Padding
	{
		get
		{
			return _impl.Padding;
		}
		set
		{
			_impl.Padding = value;
		}
	}

	public bool UseSalt
	{
		get
		{
			return false;
		}
		[SupportedOSPlatform("windows")]
		set
		{
			if (value)
			{
				throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "UseSalt"));
			}
		}
	}

	[UnsupportedOSPlatform("android")]
	[UnsupportedOSPlatform("browser")]
	public RC2CryptoServiceProvider()
	{
		_impl = RC2.Create();
		_impl.FeedbackSize = 8;
	}

	public override ICryptoTransform CreateDecryptor()
	{
		return _impl.CreateDecryptor();
	}

	public override ICryptoTransform CreateEncryptor()
	{
		return _impl.CreateEncryptor();
	}

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[]? rgbIV)
	{
		return _impl.CreateEncryptor(rgbKey, CapiHelper.TrimLargeIV(rgbIV, BlockSize));
	}

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[]? rgbIV)
	{
		return _impl.CreateDecryptor(rgbKey, CapiHelper.TrimLargeIV(rgbIV, BlockSize));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_impl.Dispose();
			base.Dispose(disposing);
		}
	}

	public override void GenerateIV()
	{
		_impl.GenerateIV();
	}

	public override void GenerateKey()
	{
		_impl.GenerateKey();
	}
}
