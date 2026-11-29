using System;

public class PlayerTagComponent : BaseTagComponent
{
	public int PlayerId;

	[StaticVariableRuleIgnore]
	private static readonly Stat OnAnyExactTagChangedStat = Stat.Create("PlayerTagComponent.OnAnyExactTagChanged", "", "");

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		TagContainer.AddAnyExactTagListener(OnAnyExactTagChanged);
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		return true;
	}

	protected override bool OnClear()
	{
		Log.Instance.Info((ELogModule)29, (ELogAuthor)20, "清理编队tag", new ReadOnlySpan<(string, object)>(("PlayerId", (object)PlayerId)));
		foreach (int allExactTag in TagContainer.GetAllExactTags())
		{
			foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(PlayerId))
			{
				EntityHandle? entityHandle = item.EntityHandle;
				if (entityHandle != null)
				{
					WorldEntity? entity = entityHandle.Entity;
					if (entity != null)
					{
						((Entity)entity).GetComponent<BaseTagComponent>()?.TagContainer.RemoveExactTag(ETagChannel.Player, allExactTag);
					}
				}
			}
		}
		return true;
	}

	public Entity? GetEntity()
	{
		return (Entity?)(object)SceneTeamModel.Instance.GetTeamItem(PlayerId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.PlayerId,
			IsControl = true
		})?.EntityHandle?.Entity;
	}

	public BaseTagComponent? GetCurrentTagComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<BaseTagComponent>();
	}

	public bool TagContainerHasTag(int tagId)
	{
		return base.HasTag(tagId);
	}

	public override bool HasTag(int tagId)
	{
		return GetCurrentTagComponent()?.HasTag(tagId) ?? false;
	}

	protected void OnAnyExactTagChanged(int tagId, int newCount, int oldCount, int exactTagId)
	{
		if (tagId == 0 || oldCount == newCount)
		{
			return;
		}
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(PlayerId))
		{
			EntityHandle? entityHandle = item.EntityHandle;
			if (entityHandle != null)
			{
				WorldEntity? entity = entityHandle.Entity;
				if (entity != null)
				{
					((Entity)entity).GetComponent<BaseTagComponent>()?.TagContainer.UpdateExactTag(ETagChannel.Player, tagId, newCount - oldCount);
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
		PlayerTagComponent playerTagComponent = (PlayerTagComponent)(object)componentTemplate;
		PlayerId = playerTagComponent.PlayerId;
		return true;
	}
}
