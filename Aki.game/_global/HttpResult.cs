using System.Collections.Generic;
using CSharpScript.Core.Net;

public class HttpResult
{
	public int code;

	public string token = string.Empty;

	public List<NetHostInfo> udpHosts = new List<NetHostInfo>();

	public List<NetHostInfo> tcpHosts = new List<NetHostInfo>();

	public int tcpRatio;

	public GatewayLatencyConfigVo? gatewayLatencyConfig;

	public int userData;

	public string errMessage = string.Empty;

	public int? sex;

	public long banTimeStamp;

	public int banReason;

	public int clientWaitingMode;

	public int clientWaitingTime;

	public int clientAutoInInterval;
}
