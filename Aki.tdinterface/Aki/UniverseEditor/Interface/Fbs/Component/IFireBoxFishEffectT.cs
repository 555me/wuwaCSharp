namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFireBoxFishEffectT
{
	public EGraph3dEffectType Type { get; set; }

	public string Effect { get; set; }

	public IFireBoxFishEffectT()
	{
		Type = EGraph3dEffectType.FireBoxFish;
		Effect = null;
	}
}
