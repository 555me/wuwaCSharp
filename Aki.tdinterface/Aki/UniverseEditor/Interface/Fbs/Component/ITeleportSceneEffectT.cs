namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleportSceneEffectT
{
	public string WorldEffectPath { get; set; }

	public string ScreenEffectPath { get; set; }

	public ITeleportSceneEffectT()
	{
		WorldEffectPath = null;
		ScreenEffectPath = null;
	}
}
