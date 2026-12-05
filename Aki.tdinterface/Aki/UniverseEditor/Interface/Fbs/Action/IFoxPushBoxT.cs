namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoxPushBoxT
{
	public ELeisureInteract Type { get; set; }

	public int EntityId { get; set; }

	public int CollisionRadius { get; set; }

	public int SplineEntityId { get; set; }

	public string SendEntityEventOnSplineFinish { get; set; }

	public IFoxPushBoxT()
	{
		Type = ELeisureInteract.CustomSkill;
		EntityId = 0;
		CollisionRadius = 0;
		SplineEntityId = 0;
		SendEntityEventOnSplineFinish = null;
	}
}
