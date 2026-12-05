using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class MotorcycleUiComponent : EntityComponent
{
	private VehicleTagComponent? TagComp;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<VehicleTagComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.能够跳跃上轨"], OnJumpTagChange);
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中"], OnAirTagChange);
	}

	protected override bool OnEnd()
	{
		ClearAllTagTask();
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		return true;
	}

	private void ListenForTagAddOrRemove(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		if (TagComp != null)
		{
			ITagTask item = TagComp.ListenForTagAddOrRemove(tagId, onTagChange);
			TagTaskList.Add(item);
			if (TagComp.HasTag(tagId))
			{
				onTagChange(tagId, tagExist: true);
			}
		}
	}

	private void ClearAllTagTask()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	private void OnJumpTagChange(int tagId, bool tagExist)
	{
		SetPlayerTagEnable(GameplayTagDefine.EGameplayTagId["UI.摩托.键鼠显示子弹跳按键"], tagExist);
	}

	private void OnAirTagChange(int tagId, bool tagExist)
	{
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["UI.摩托.可抬升"], tagExist);
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["UI.摩托.可压低"], tagExist);
	}

	private void SetPlayerTagEnable(int tagId, bool enable)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId))
		{
			bool flag = FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true);
			if (enable && !flag)
			{
				FormationDataController.Instance.AddPlayerTag(playerId, tagId);
			}
			else if (!enable & flag)
			{
				FormationDataController.Instance.RemovePlayerTag(playerId, tagId);
			}
		}
	}

	private void SetSelfTagEnable(int tagId, bool enable)
	{
		if (TagComp != null)
		{
			bool flag = TagComp.HasTag(tagId);
			if (enable && !flag)
			{
				TagComp.AddTag(tagId);
			}
			else if (!enable & flag)
			{
				TagComp.RemoveTag(tagId);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleUiComponent motorcycleUiComponent = (MotorcycleUiComponent)(object)componentTemplate;
		if (motorcycleUiComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleUiComponent.TagTaskList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTaskList), "TagTaskList"))
		{
			return false;
		}
		return true;
	}
}
