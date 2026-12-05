using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeCertContextHandleWithKeyContainerDeletion : SafeCertContextHandle
{
	protected sealed override bool ReleaseHandle()
	{
		using (SafeCertContextHandle pCertContext = Interop.Crypt32.CertDuplicateCertificateContext(handle))
		{
			DeleteKeyContainer(pCertContext);
		}
		base.ReleaseHandle();
		return true;
	}

	internal unsafe static void DeleteKeyContainer(SafeCertContextHandle pCertContext)
	{
		if (pCertContext.IsInvalid)
		{
			return;
		}
		int pcbData = 0;
		if (!Interop.Crypt32.CertGetCertificateContextProperty(pCertContext, Interop.Crypt32.CertContextPropId.CERT_KEY_PROV_INFO_PROP_ID, null, ref pcbData))
		{
			return;
		}
		byte[] array = new byte[pcbData];
		if (!Interop.Crypt32.CertGetCertificateContextProperty(pCertContext, Interop.Crypt32.CertContextPropId.CERT_KEY_PROV_INFO_PROP_ID, array, ref pcbData))
		{
			return;
		}
		fixed (byte* ptr = array)
		{
			Interop.Crypt32.CRYPT_KEY_PROV_INFO* ptr2 = (Interop.Crypt32.CRYPT_KEY_PROV_INFO*)ptr;
			if (ptr2->dwProvType == 0)
			{
				string provider = Marshal.PtrToStringUni((nint)ptr2->pwszProvName);
				string keyName = Marshal.PtrToStringUni((nint)ptr2->pwszContainerName);
				CngKeyOpenOptions openOptions = CngKeyOpenOptions.None;
				if ((ptr2->dwFlags & Interop.Crypt32.CryptAcquireContextFlags.CRYPT_MACHINE_KEYSET) != 0)
				{
					openOptions = CngKeyOpenOptions.MachineKey;
				}
				try
				{
					using CngKey cngKey = CngKey.Open(keyName, new CngProvider(provider), openOptions);
					cngKey.Delete();
				}
				catch (CryptographicException)
				{
				}
			}
			else
			{
				Interop.Crypt32.CryptAcquireContextFlags dwFlags = (ptr2->dwFlags & Interop.Crypt32.CryptAcquireContextFlags.CRYPT_MACHINE_KEYSET) | Interop.Crypt32.CryptAcquireContextFlags.CRYPT_DELETEKEYSET;
				Interop.Advapi32.CryptAcquireContext(out var _, ptr2->pwszContainerName, ptr2->pwszProvName, ptr2->dwProvType, dwFlags);
			}
		}
	}
}
