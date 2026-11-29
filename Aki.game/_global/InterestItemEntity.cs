using CSharpScript.Game;

public class InterestItemEntity : InterestItemBase
{
	public int PbDataId;

	public override EInterestItemType Type => EInterestItemType.Entity;

	public override bool GetLocation(Vector outVector)
	{
		Entity? entity = GetEntity();
		BaseActorComponent baseActorComponent = ((entity != null) ? entity.GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			return false;
		}
		outVector.DeepCopy(baseActorComponent.ActorLocationProxy);
		return true;
	}

	public override string GetDebugInfo()
	{
		return PbDataId.ToString();
	}

	public Entity? GetEntity()
	{
		if (PbDataId == -1)
		{
			return Global.BaseCharacter?.GetEntityNoBlueprint();
		}
		return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(PbDataId)?.Entity;
	}
}
