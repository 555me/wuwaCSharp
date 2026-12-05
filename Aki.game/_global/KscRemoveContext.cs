using System;
using System.Collections.Generic;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class KscRemoveContext
{
	public long CreatureDataId;

	public long KillerId;

	public Nullable KillerType;

	public bool IsPreview;

	public Vector Location = Vector.Create();

	public FName ReasonName;

	public bool ClearCell;

	public int EffectRange;

	public int FireNum;

	public TMap<EKSC_AttrType, int>? Params;

	public void InitFromRemoveContext(FKSC_RemoveContext context, Dictionary<int, KscEntityHandle> entities)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataId = (entities.TryGetValue(context.EntityId, out KscEntityHandle value) ? value.CreatureDataId : 0);
		KillerId = (entities.TryGetValue(context.EntityIdKillBy, out KscEntityHandle value2) ? value2.CreatureDataId : 0);
		KillerType = FNameUtil.GetDynamicFName(((object)context.EntityTypeKillBy/*cast due to constrained. prefix*/).ToString());
		IsPreview = context.IsPreview;
		Vector location = Location;
		FVectorDouble location2 = context.Location;
		location.DeepCopy(ref location2);
		ReasonName = FNameUtil.GetDynamicFName(((object)context.ReasonName/*cast due to constrained. prefix*/).ToString()).Value;
		ClearCell = false;
		EffectRange = 0;
		FireNum = 0;
		Params = null;
	}

	public void InitFromLandFireContext(FKSC_LandFireContext context, Dictionary<int, KscEntityHandle> entities)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataId = (entities.TryGetValue(context.SpawnerEntityId, out KscEntityHandle value) ? value.CreatureDataId : 0);
		KillerId = CreatureDataId;
		KillerType = null;
		IsPreview = false;
		Location.Set(0.0, 0.0, 0.0);
		ReasonName = KscData.landFireRemoveReason;
		ClearCell = context.ClearCell;
		EffectRange = context.EffectRange;
		FireNum = context.FireNum;
		Params = context.Params;
	}
}
