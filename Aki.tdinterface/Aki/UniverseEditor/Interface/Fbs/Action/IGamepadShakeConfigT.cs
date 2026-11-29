namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGamepadShakeConfigT
{
	public EGamepadShakeType Type { get; set; }

	public IGamepadShakeConfigT()
	{
		Type = EGamepadShakeType.Onetime;
	}
}
