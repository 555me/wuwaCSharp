namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IConstantCameraShakeT
{
	public ECameraShakeType Type { get; set; }

	public IConstantCameraShakeT()
	{
		Type = ECameraShakeType.Constant;
	}
}
