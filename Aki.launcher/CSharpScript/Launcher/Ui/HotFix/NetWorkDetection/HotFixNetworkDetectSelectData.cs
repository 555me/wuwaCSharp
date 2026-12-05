using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectSelectData : IHotFixNetworkDetectSelectData, IHotFixLayoutData
{
	public int? Index { get; set; }

	public ILoginServersData LoginServersData { get; set; }
}
