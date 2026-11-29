using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextComponentT
{
	public bool Disabled { get; set; }

	public string DisplayState { get; set; }

	public IPosAndRotT RelativeTransform { get; set; }

	public TSceneTextUnion TextConfig { get; set; }

	public byte NullMask { get; set; }

	public ISceneTextComponentT()
	{
		Disabled = false;
		DisplayState = null;
		RelativeTransform = null;
		TextConfig = null;
		NullMask = 0;
	}
}
