namespace System.Security.Cryptography.X509Certificates;

public sealed class X509EnhancedKeyUsageExtension : X509Extension
{
	private OidCollection _enhancedKeyUsages;

	private bool _decoded;

	public OidCollection EnhancedKeyUsages
	{
		get
		{
			if (!_decoded)
			{
				X509Pal.Instance.DecodeX509EnhancedKeyUsageExtension(RawData, out _enhancedKeyUsages);
				_decoded = true;
			}
			OidCollection oidCollection = new OidCollection(_enhancedKeyUsages.Count);
			foreach (Oid enhancedKeyUsage in _enhancedKeyUsages)
			{
				oidCollection.Add(enhancedKeyUsage);
			}
			return oidCollection;
		}
	}

	public X509EnhancedKeyUsageExtension()
		: base(Oids.EnhancedKeyUsageOid)
	{
		_enhancedKeyUsages = new OidCollection();
		_decoded = true;
	}

	public X509EnhancedKeyUsageExtension(AsnEncodedData encodedEnhancedKeyUsages, bool critical)
		: base(Oids.EnhancedKeyUsageOid, encodedEnhancedKeyUsages.RawData, critical)
	{
	}

	public X509EnhancedKeyUsageExtension(OidCollection enhancedKeyUsages, bool critical)
		: base(Oids.EnhancedKeyUsageOid, EncodeExtension(enhancedKeyUsages), critical, skipCopy: true)
	{
	}

	public override void CopyFrom(AsnEncodedData asnEncodedData)
	{
		base.CopyFrom(asnEncodedData);
		_decoded = false;
	}

	private static byte[] EncodeExtension(OidCollection enhancedKeyUsages)
	{
		ArgumentNullException.ThrowIfNull(enhancedKeyUsages, "enhancedKeyUsages");
		return X509Pal.Instance.EncodeX509EnhancedKeyUsageExtension(enhancedKeyUsages);
	}
}
