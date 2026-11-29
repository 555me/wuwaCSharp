using Aki.Protocol;

public class PlayerAttributeComponent : BaseAttributeComponent
{
	private int PlayerId;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		return true;
	}

	public override void UpdateCurrentValue(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		base.UpdateCurrentValue(attrId);
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(PlayerId))
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(item.GetCreatureDataId());
			if (entity != null)
			{
				WorldEntity? entity2 = entity.Entity;
				if (entity2 != null)
				{
					((Entity)entity2).GetComponent<BaseAttributeComponent>()?.UpdateCurrentValue(attrId);
				}
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerAttributeComponent playerAttributeComponent = (PlayerAttributeComponent)(object)componentTemplate;
		PlayerId = playerAttributeComponent.PlayerId;
		return true;
	}
}
