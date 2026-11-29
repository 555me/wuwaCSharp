using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISettingSpringDirT
{
	public bool IsSettingDir { get; set; }

	public bool IsRotator { get; set; }

	public IVectorInfoT SpringDir { get; set; }

	public ISettingSpringDirT()
	{
		IsSettingDir = false;
		IsRotator = false;
		SpringDir = null;
	}
}
