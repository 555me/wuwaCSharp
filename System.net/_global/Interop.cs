using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

internal static class Interop
{
	internal static class IpHlpApi
	{
		public struct FIXED_INFO
		{
			private unsafe fixed byte _hostName[132];

			private unsafe fixed byte _domainName[132];

			public nint currentDnsServer;

			public IP_ADDR_STRING DnsServerList;

			public uint nodeType;

			private unsafe fixed byte _scopeId[260];

			public uint enableRouting;

			public uint enableProxy;

			public uint enableDns;

			public unsafe string HostName => CreateString(ref _hostName[0], 132);

			public unsafe string DomainName => CreateString(ref _domainName[0], 132);

			public unsafe string ScopeId => CreateString(ref _scopeId[0], 260);

			private unsafe static string CreateString(ref byte firstByte, int maxLength)
			{
				fixed (byte* ptr = &firstByte)
				{
					int num = new ReadOnlySpan<byte>(ptr, maxLength).IndexOf((byte)0);
					return Marshal.PtrToStringAnsi((nint)ptr, (num >= 0) ? num : maxLength);
				}
			}
		}

		public struct IP_ADDR_STRING
		{
			public unsafe IP_ADDR_STRING* Next;

			public unsafe fixed byte IpAddress[16];

			public unsafe fixed byte IpMask[16];

			public uint Context;
		}

		[DllImport("iphlpapi.dll", ExactSpelling = true)]
		[LibraryImport("iphlpapi.dll")]
		internal unsafe static extern uint GetNetworkParams(nint pFixedInfo, uint* pOutBufLen);

		[LibraryImport("iphlpapi.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint if_nametoindex([MarshalAs(UnmanagedType.LPStr)] string name)
		{
			uint result = 0u;
			scoped AnsiStringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				Span<byte> buffer = stackalloc byte[AnsiStringMarshaller.ManagedToUnmanagedIn.BufferSize];
				managedToUnmanagedIn.FromManaged(name, buffer);
				byte* _name_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_name_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("iphlpapi.dll", EntryPoint = "if_nametoindex", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(byte* __name_native);
		}
	}
}
