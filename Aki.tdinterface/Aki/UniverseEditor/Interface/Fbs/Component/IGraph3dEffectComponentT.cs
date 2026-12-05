namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dEffectComponentT
{
	public bool Disabled { get; set; }

	public int Graph3dEntityId { get; set; }

	public IFireBoxFishEffectT EffectType { get; set; }

	public byte NullMask { get; set; }

	public IGraph3dEffectComponentT()
	{
		Disabled = false;
		Graph3dEntityId = 0;
		EffectType = null;
		NullMask = 0;
	}
}
