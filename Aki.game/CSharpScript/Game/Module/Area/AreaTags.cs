using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Area;

public class AreaTags
{
	public void Init()
	{
		AddEventListener();
	}

	public void Destroy()
	{
		RemoveEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
	}

	private void OnWorldDone()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent))
		{
			EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent);
		}
		if (AreaModel.Instance.AreaInfo.HasValue)
		{
			Area value = AreaModel.Instance.AreaInfo.Value;
			OnChangeArea(null, value.AreaId);
		}
	}

	private void OnClearWorld()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent))
		{
			EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeAreaEvent));
		}
		if (AreaModel.Instance.AreaInfo.HasValue)
		{
			Area value = AreaModel.Instance.AreaInfo.Value;
			OnChangeArea(value.AreaId, null);
		}
	}

	private void OnChangeModeFinish()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (AreaModel.Instance.AreaInfo.HasValue)
		{
			Area value = AreaModel.Instance.AreaInfo.Value;
			OnChangeArea(null, value.AreaId);
		}
	}

	private void OnChangeAreaEvent(int? preAreaId, int curAreaId)
	{
		OnChangeArea(preAreaId, curAreaId);
	}

	private void OnChangeArea(int? preAreaId, int? curAreaId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = curAreaId.GetValueOrDefault();
		HashSet<int> hashSet = new HashSet<int>();
		Area val;
		while (num != 0)
		{
			hashSet.Add(num);
			Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(num);
			if (areaInfo.HasValue)
			{
				val = areaInfo.GetValueOrDefault();
				if (val.EnterAreaTagsLength > 0)
				{
					val = areaInfo.Value;
					foreach (DicIntInt item in val.EnterAreaTagsIter())
					{
						DicIntInt current = item;
						if (!dictionary.ContainsKey(current.Key))
						{
							dictionary.Add(current.Key, current.Value);
						}
					}
				}
			}
			int num2;
			if (!areaInfo.HasValue)
			{
				num2 = 0;
			}
			else
			{
				val = areaInfo.GetValueOrDefault();
				num2 = val.Father;
			}
			num = num2;
		}
		num = preAreaId.GetValueOrDefault();
		while (num != 0 && !hashSet.Contains(num))
		{
			Nullable areaInfo2 = AreaConfig.Instance.GetAreaInfo(num);
			if (areaInfo2.HasValue)
			{
				val = areaInfo2.GetValueOrDefault();
				if (val.LeaveAreaTagsLength > 0)
				{
					val = areaInfo2.Value;
					foreach (DicIntInt item2 in val.LeaveAreaTagsIter())
					{
						DicIntInt current2 = item2;
						if (!dictionary.ContainsKey(current2.Key))
						{
							dictionary.Add(current2.Key, current2.Value);
						}
					}
				}
			}
			int num3;
			if (!areaInfo2.HasValue)
			{
				num3 = 0;
			}
			else
			{
				val = areaInfo2.GetValueOrDefault();
				num3 = val.Father;
			}
			num = num3;
		}
		ApplyAreaTagsModifyInfo(dictionary);
	}

	private void ApplyAreaTagsModifyInfo(Dictionary<int, int> tagsToModify)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		bool flag = FormationDataController.Instance.IsPlayerExist(playerId);
		foreach (var (num3, num4) in tagsToModify)
		{
			switch (num4)
			{
			case 0:
				if (flag && FormationDataController.Instance.HasPlayerTag(playerId, num3, checkInTagContainer: true))
				{
					FormationDataController.Instance.RemovePlayerTag(playerId, num3);
				}
				break;
			case 1:
				if (flag && !FormationDataController.Instance.HasPlayerTag(playerId, num3, checkInTagContainer: true))
				{
					FormationDataController.Instance.AddPlayerTag(playerId, num3);
				}
				break;
			}
		}
	}
}
