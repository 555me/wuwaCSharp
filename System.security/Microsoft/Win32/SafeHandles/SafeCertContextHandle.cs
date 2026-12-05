using System;

namespace Microsoft.Win32.SafeHandles;

internal class SafeCertContextHandle : SafeCrypt32Handle<SafeCertContextHandle>
{
	private SafeCertContextHandle _parent;

	public unsafe Interop.Crypt32.CERT_CONTEXT* DangerousCertContext => (Interop.Crypt32.CERT_CONTEXT*)handle;

	public bool HasPersistedPrivateKey => CertHasProperty(Interop.Crypt32.CertContextPropId.CERT_KEY_PROV_INFO_PROP_ID);

	public bool HasEphemeralPrivateKey => CertHasProperty(Interop.Crypt32.CertContextPropId.CERT_KEY_CONTEXT_PROP_ID);

	public bool ContainsPrivateKey
	{
		get
		{
			if (!HasPersistedPrivateKey)
			{
				return HasEphemeralPrivateKey;
			}
			return true;
		}
	}

	public SafeCertContextHandle()
	{
	}

	public SafeCertContextHandle(SafeCertContextHandle parent)
	{
		ArgumentNullException.ThrowIfNull(parent, "parent");
		bool success = false;
		parent.DangerousAddRef(ref success);
		_parent = parent;
		SetHandle(_parent.handle);
	}

	protected override bool ReleaseHandle()
	{
		if (_parent != null)
		{
			_parent.DangerousRelease();
			_parent = null;
		}
		else
		{
			Interop.Crypt32.CertFreeCertificateContext(handle);
		}
		SetHandle(IntPtr.Zero);
		return true;
	}

	public unsafe Interop.Crypt32.CERT_CONTEXT* Disconnect()
	{
		Interop.Crypt32.CERT_CONTEXT* result = (Interop.Crypt32.CERT_CONTEXT*)handle;
		SetHandle(IntPtr.Zero);
		return result;
	}

	public SafeCertContextHandle Duplicate()
	{
		return Interop.Crypt32.CertDuplicateCertificateContext(handle);
	}

	private bool CertHasProperty(Interop.Crypt32.CertContextPropId propertyId)
	{
		int pcbData = 0;
		return Interop.Crypt32.CertGetCertificateContextProperty(this, propertyId, null, ref pcbData);
	}
}
