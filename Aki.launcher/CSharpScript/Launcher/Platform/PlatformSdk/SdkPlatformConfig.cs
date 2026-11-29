using System.Collections.Generic;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class SdkPlatformConfig
{
	public string PrivacyPolicy;

	public string TermsOfService;

	public string ChildProtocol;

	public List<string> ServerUrl;

	public List<string> PayUrl;

	public string client_id;

	public string client_secret;

	public string platform_pkg;

	public string platform_client_id;

	public string platform_client_secret;

	public string UserCenterUrl;

	public string CustomServiceUrl;

	public string DataReportUrl;

	public string DataReportId;

	public string kuro_DataReportUrl;

	public Dictionary<string, CsLinkEntry> cs_links;
}
