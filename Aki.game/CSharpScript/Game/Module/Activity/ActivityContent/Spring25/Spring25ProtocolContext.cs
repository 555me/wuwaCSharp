using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25ProtocolContext : ActivityBaseData
{
	private readonly Spring25Model AttachedModel;

	public bool IsSkinRewarded;

	public bool CanInvite;

	private readonly Dictionary<int, ActivityTask> TaskCacheInternal = new Dictionary<int, ActivityTask>();

	private readonly HashSet<int> InvitedRoleSetInternal = new HashSet<int>();

	public int SignCountRemain => CanInvite ? 1 : 0;

	public int FinishTaskCount
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			int num = 0;
			foreach (ActivityTask value in TaskCacheInternal.Values)
			{
				if ((int)value.Status > 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int InvitedCount => InvitedRoleSetInternal.Count;

	public Dictionary<int, ActivityTask> TaskCache => TaskCacheInternal;

	public HashSet<int> InvitedRoleSet => InvitedRoleSetInternal;

	public bool HasAnyReward
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			foreach (ActivityTask value in TaskCacheInternal.Values)
			{
				if ((int)value.Status == 1)
				{
					return true;
				}
			}
			if (AttachedModel.IsAllInvited)
			{
				return !IsSkinRewarded;
			}
			return false;
		}
	}

	public bool IsInviteAvailable => CanInvite;

	public Spring25ProtocolContext(Spring25Model model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
		CanInvite = false;
		TaskCacheInternal.Clear();
		InvitedRoleSetInternal.Clear();
	}

	protected override void PhraseEx(ActivityData data)
	{
		SpringSignInfo springSignInfo = data.SpringSignInfo;
		if (springSignInfo != null)
		{
			ParseActivityInfo(springSignInfo);
			if (!UiManager.Instance.IsViewShow(EUiViewName.Spring25DialogueView) && !UiManager.Instance.IsViewShow(EUiViewName.Spring25EnvelopeView))
			{
				AttachedModel.ResetCurrentSignId();
			}
			EventSystem.Instance.Emit(EEventName.Spring25ActivityParseDone);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return AttachedModel.HasRedDot;
	}

	public int GetTaskCurrentByTaskId(int id)
	{
		if (!TaskCacheInternal.TryGetValue(id, out ActivityTask value))
		{
			return 0;
		}
		return value.Current;
	}

	public int GetTaskTargetByTaskId(int id)
	{
		if (!TaskCacheInternal.TryGetValue(id, out ActivityTask value))
		{
			return 0;
		}
		return value.Target;
	}

	public ActivityTaskState GetTaskStateByTaskId(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!TaskCacheInternal.TryGetValue(id, out ActivityTask value))
		{
			return (ActivityTaskState)0;
		}
		return value.Status;
	}

	public List<TItem> GetTaskRewardPreviewByTaskId(int id)
	{
		List<TItem> list = new List<TItem>();
		if (!TaskCacheInternal.TryGetValue(id, out ActivityTask value))
		{
			return list;
		}
		MapField<int, int> preItemMap = value.PreItemMap;
		if (preItemMap == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, int> item2 in preItemMap)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
			TItem item = new TItem(itemData, item2.Value);
			list.Add(item);
		}
		return list;
	}

	public bool IsRoleInvitedById(int id)
	{
		return InvitedRoleSetInternal.Contains(id);
	}

	private void ParseActivityInfo(SpringSignInfo data)
	{
		CanInvite = data.CanInvite;
		TaskCacheInternal.Clear();
		foreach (ActivityTask springSignActivityTask in data.SpringSignActivityTasks)
		{
			TaskCacheInternal[springSignActivityTask.Id] = springSignActivityTask;
		}
		InvitedRoleSetInternal.Clear();
		foreach (int drawRole in data.DrawRoles)
		{
			InvitedRoleSetInternal.Add(drawRole);
		}
		IsSkinRewarded = data.SkinReward;
	}

	public void SyncTaskStateByTaskId(int id)
	{
		if (TaskCache.TryGetValue(id, out ActivityTask value))
		{
			ActivityTask val = value;
			int current = val.Current;
			val.Current = current + 1;
			value.Status = (ActivityTaskState)2;
		}
	}

	public void SyncSkinReward()
	{
		IsSkinRewarded = true;
	}
}
