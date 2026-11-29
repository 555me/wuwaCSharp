namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGamepadShakeInTalkT
{
	public float DelayTime { get; set; }

	public IGamepadShakeOptionsT Options { get; set; }

	public IGamepadShakeInTalkT()
	{
		DelayTime = 0f;
		Options = null;
	}
}
