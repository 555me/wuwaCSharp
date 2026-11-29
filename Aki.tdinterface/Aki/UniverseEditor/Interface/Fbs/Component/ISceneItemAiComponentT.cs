namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiComponentT
{
	public bool Disabled { get; set; }

	public ISceneItemPatrolT AiConfig { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemAiComponentT()
	{
		Disabled = false;
		AiConfig = null;
		NullMask = 0;
	}
}
