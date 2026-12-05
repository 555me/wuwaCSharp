using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

public class ActivityMapExploreData : ActivityBaseData
{
	private readonly int ItemId = 3;

	public readonly List<IActivitySubMapExploreItemData> TaskList = new List<IActivitySubMapExploreItemData>();

	public override bool GetExDataRedPointShowState()
	{
		if (IsFirstUnlockState(EActivityExploreFirstUnlockState.Set))
		{
			return true;
		}
		return IsCanGetReward();
	}

	protected override bool GetExDataFinishShowState()
	{
		for (int i = 0; i < TaskList.Count; i++)
		{
			if (!TaskList[i].IsComplete)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCanGetReward()
	{
		for (int i = 0; i < TaskList.Count; i++)
		{
			if (TaskList[i].IsCanGet)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnInit(ActivityData data)
	{
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.ExploreActivityFirstUnlock, (EClientStorageSystemIdType)20);
	}

	private EActivityExploreFirstUnlockState GetFirstUnlockState()
	{
		if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)20) is ServerStorageNumber serverStorageNumber))
		{
			return EActivityExploreFirstUnlockState.None;
		}
		int? num = serverStorageNumber.Get();
		if (!num.HasValue)
		{
			return EActivityExploreFirstUnlockState.None;
		}
		return (EActivityExploreFirstUnlockState)num.Value;
	}

	public void SetFirstUnlockState(EActivityExploreFirstUnlockState value)
	{
		if (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)20) is ServerStorageNumber serverStorageNumber)
		{
			serverStorageNumber.Set((int)value);
		}
	}

	public bool IsFirstUnlockState(EActivityExploreFirstUnlockState state)
	{
		return GetFirstUnlockState() == state;
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		TaskList.Clear();
		ExploreActivityInfo exploreActivityInfo = data.ExploreActivityInfo;
		if (exploreActivityInfo == null)
		{
			return;
		}
		foreach (ExploreActivityTask exploreTask in ActivityMapExploreConfig.Instance.GetExploreTaskList(data.Id))
		{
			ExploreActivityTask current = exploreTask;
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(current.DropId);
			List<(int, int)> list = new List<(int, int)>();
			if (dropPackage.HasValue)
			{
				DropPackage value = dropPackage.Value;
				foreach (DicIntInt item in value.DropPreviewIter())
				{
					DicIntInt current2 = item;
					list.Add((current2.Key, current2.Value));
				}
			}
			TaskList.Add(new ActivitySubMapExploreItemData
			{
				TaskId = current.TaskId,
				RewardDesc = current.Desc,
				RewardItemId = ((list.Count > 0) ? list[0].Item1 : ItemId),
				RewardItemCount = ((list.Count > 0) ? list[0].Item2 : 0),
				IsComplete = false,
				IsCanGet = false,
				IsRunning = true
			});
		}
		if (IsFirstUnlockState(EActivityExploreFirstUnlockState.None) && CanPreOpen())
		{
			SetFirstUnlockState(EActivityExploreFirstUnlockState.Set);
		}
		UpdateTaskState(exploreActivityInfo.ActivityTasks);
	}

	public void UpdateTaskState(MapField<int, ActivityTaskState> stateMap)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (stateMap == null)
		{
			return;
		}
		ActivityTaskState val = default;
		foreach (IActivitySubMapExploreItemData task in TaskList)
		{
			if (stateMap.TryGetValue(task.TaskId, ref val))
			{
				task.IsComplete = (int)val == 2;
				task.IsCanGet = (int)val == 1;
				task.IsRunning = !task.IsComplete && !task.IsCanGet;
			}
		}
		SortTaskList();
		EventSystem.Instance.Emit(EEventName.ActivityMapExploreStateUpdate);
	}

	private void SortTaskList()
	{
		TaskList.Sort((IActivitySubMapExploreItemData a, IActivitySubMapExploreItemData b) =>
		{
			if (a.IsCanGet != b.IsCanGet)
			{
				if (!a.IsCanGet)
				{
					return 1;
				}
				return -1;
			}
			return (a.IsRunning != b.IsRunning) ? ((!a.IsRunning) ? 1 : (-1)) : (a.TaskId - b.TaskId);
		});
	}
}
