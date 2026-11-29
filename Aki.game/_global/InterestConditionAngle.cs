public class InterestConditionAngle : InterestConditionBase
{
	public float MaxAngle;

	public override EInterestConditionType Type => EInterestConditionType.Angle;

	public override bool CheckCondition(Entity entity, InterestItemBase item)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return false;
		}
		Vector location = GetLocation(item);
		if (location == null)
		{
			return false;
		}
		location.Subtraction(component.ActorLocationProxy, InterestConditionBase.TmpVector1);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(component, InterestConditionBase.TmpVector1);
		InterestConditionBase.TmpVector1.Normalize(9.99999993922529E-09);
		return MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(InterestConditionBase.TmpVector1), Vector.op_Implicit(component.ActorForwardProxy)) < (double)MaxAngle;
	}

	private Vector? GetLocation(InterestItemBase item)
	{
		switch (item.Type)
		{
		case EInterestItemType.Position:
			return ((InterestItemPosition)item).Position;
		case EInterestItemType.Entity:
		{
			Entity? entity = ((InterestItemEntity)item).GetEntity();
			return ((entity != null) ? entity.GetComponent<BaseActorComponent>() : null)?.ActorLocationProxy;
		}
		default:
			return null;
		}
	}
}
