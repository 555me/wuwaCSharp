using System.Collections.Generic;
using System.Text;

namespace CSharpScript.Core.Net;

public static class NetHostInfoExtensions
{
	public static string FormatNetHostInfo(this List<NetHostInfo>? hostInfos)
	{
		if (hostInfos == null || hostInfos.Count == 0)
		{
			return string.Empty;
		}
		if (hostInfos.Count == 1)
		{
			NetHostInfo netHostInfo = hostInfos[0];
			return netHostInfo.host + ":" + netHostInfo.port;
		}
		StringBuilder stringBuilder = new StringBuilder(hostInfos.Count * 20);
		for (int i = 0; i < hostInfos.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(hostInfos[i].host).Append(':').Append(hostInfos[i].port);
		}
		return stringBuilder.ToString();
	}
}
