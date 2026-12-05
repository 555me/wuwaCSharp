using System;

namespace CSharpScript.Game.LevelGamePlay;

public class DynamicInteractContext : GeneralContext
{
	public int? EntityId = 0;

	public GeneralContext? FinalContext;

	public DynamicInteractContext()
	{
		Type = EGeneralContextType.DynamicInteract;
	}

	public override void Reset()
	{
		EntityId = 0;
	}

	public static DynamicInteractContext Create(int entityId = 0, GeneralContext? finalContexrpb = null, Nullable subType = null)
	{
		DynamicInteractContext obj = GeneralContext.GetObj(EGeneralContextType.DynamicInteract, subType, () => new DynamicInteractContext()) as DynamicInteractContext;
		obj.EntityId = entityId;
		obj.FinalContext = finalContexrpb;
		return obj;
	}
}
