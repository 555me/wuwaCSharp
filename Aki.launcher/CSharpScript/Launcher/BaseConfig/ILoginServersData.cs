using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class ILoginServersData
{
	public string name;

	public string ip;

	public string id;

	public string Region;

	public string PingUrl;

	public ITDConfig TDCfg;

	public ITDConfig KDCfg;

	public List<string> LoginUrl;
}
