using System.Collections.Generic;
using Aki.Protocol;

public class RoleAttributeComponent : CharacterAttributeComponent
{
	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override void CollectBoundsLockers(EAttributeType attrId, List<IBoundsLocker> output)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		base.CollectBoundsLockers(attrId, output);
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerAttributeComponent>() : null)?.CollectBoundsLockers(attrId, output);
	}

	public override void CollectModifiers(EAttributeType attrId, List<CharacterAttributeTypes.IModifier> output)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		base.CollectModifiers(attrId, output);
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerAttributeComponent>() : null)?.CollectModifiers(attrId, output);
	}
}
