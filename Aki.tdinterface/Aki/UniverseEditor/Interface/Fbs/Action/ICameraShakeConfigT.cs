namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraShakeConfigT
{
	public ECameraShakeType Type { get; set; }

	public ICameraShakeConfigT()
	{
		Type = ECameraShakeType.Constant;
	}
}
