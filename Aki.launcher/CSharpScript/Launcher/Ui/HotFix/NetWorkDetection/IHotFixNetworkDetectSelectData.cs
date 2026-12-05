using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public interface IHotFixNetworkDetectSelectData : IHotFixLayoutData
{
	ILoginServersData LoginServersData { get; set; }
}
