using Aki.Protocol;

public class FloroRanchActionDataBase : FloroRanchAsyncActionBase
{
	public FloroRanchUnitActionType ActionType;

	protected bool IsIgnoreCasterAnim;

	private readonly int CasterEntityId;

	public FloroRanchEntityBase? CasterEntity => FloroRanchGamePlayModel.Instance.GetEntity(CasterEntityId);

	public FloroRanchActionDataBase(FloroRanchUnitActionMsg actionData)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ActionType = actionData.UnitActionType;
		CasterEntityId = actionData.Caster;
	}

	public void SetIgnoreCasterEntityAnim(int entityId)
	{
		IsIgnoreCasterAnim = entityId == CasterEntity.EntityId;
	}
}
