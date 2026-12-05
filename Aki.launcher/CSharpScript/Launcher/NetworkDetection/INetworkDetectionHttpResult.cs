using System.Collections.Generic;

namespace CSharpScript.Launcher.NetworkDetection;

public class INetworkDetectionHttpResult : INetworkDetectionResult
{
	public List<IHttpPostResult> Results = new List<IHttpPostResult>();
}
