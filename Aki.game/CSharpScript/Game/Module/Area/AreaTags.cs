using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Area;

public class AreaTags
{
	private readonly List<int> LastExpandedAreaOrder = new List<int>();

	private readonly HashSet<int> LastExpandedAreaSet = new HashSet<int>();

	private readonly Dictionary<int, int> LastDesiredTagStates = new Dictionary<int, int>();

	private readonly List<int> TempExpandedAreaIds = new List<int>();

	private bool IsWorldActive;

	private bool HasPendingApply;

	public void Init()
	{
		AddEventListener();
	}

	public void Destroy()
	{
		RemoveEventListener();
		IsWorldActive = false;
		HasPendingApply = false;
		LastExpandedAreaOrder.Clear();
		LastExpandedAreaSet.Clear();
		LastDesiredTagStates.Clear();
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
		if (EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent))
		{
			EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeAreaEvent));
		}
	}

	private void OnWorldDone()
	{
		IsWorldActive = true;
		if (!EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent))
		{
			EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent);
		}
		RefreshActiveAreas(forceReapply: true);
	}

	private void OnClearWorld()
	{
		if (EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent))
		{
			EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeAreaEvent));
		}
		if (IsWorldActive)
		{
			SyncActiveAreas(Array.Empty<int>(), forceReapply: false);
		}
		IsWorldActive = false;
		HasPendingApply = false;
		LastExpandedAreaOrder.Clear();
		LastExpandedAreaSet.Clear();
		LastDesiredTagStates.Clear();
	}

	private void OnChangeModeFinish()
	{
		if (IsWorldActive)
		{
			RefreshActiveAreas(forceReapply: true);
		}
	}

	private void OnChangeAreaEvent(int? preAreaId, int curAreaId)
	{
		RefreshActiveAreas();
	}

	public void RefreshActiveAreas(bool forceReapply = false)
	{
		if (IsWorldActive && AreaModel.Instance != null)
		{
			AreaModel.Instance.GetExpandedActiveAreaIds(TempExpandedAreaIds);
			SyncActiveAreas(TempExpandedAreaIds, forceReapply || HasPendingApply);
		}
	}

	private void SyncActiveAreas(IReadOnlyList<int> curExpandedAreaIds, bool forceReapply)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		AreaConfig instance = AreaConfig.Instance;
		if (instance == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(curExpandedAreaIds.Count);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Area val;
		for (int i = 0; i < curExpandedAreaIds.Count; i++)
		{
			int num = curExpandedAreaIds[i];
			if (!hashSet.Add(num))
			{
				continue;
			}
			Nullable areaInfo = instance.GetAreaInfo(num);
			if (!areaInfo.HasValue)
			{
				continue;
			}
			val = areaInfo.GetValueOrDefault();
			if (val.EnterAreaTagsLength <= 0)
			{
				continue;
			}
			val = areaInfo.Value;
			foreach (DicIntInt item2 in val.EnterAreaTagsIter())
			{
				DicIntInt current = item2;
				if (!dictionary.ContainsKey(current.Key))
				{
					dictionary.Add(current.Key, current.Value);
				}
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (var (key, num4) in dictionary)
		{
			if (forceReapply || !LastDesiredTagStates.TryGetValue(key, out var value) || value != num4)
			{
				dictionary2[key] = num4;
			}
		}
		for (int num5 = LastExpandedAreaOrder.Count - 1; num5 >= 0; num5--)
		{
			int num6 = LastExpandedAreaOrder[num5];
			if (!hashSet.Contains(num6))
			{
				Nullable areaInfo2 = instance.GetAreaInfo(num6);
				if (areaInfo2.HasValue)
				{
					val = areaInfo2.GetValueOrDefault();
					if (val.LeaveAreaTagsLength > 0)
					{
						val = areaInfo2.Value;
						foreach (DicIntInt item3 in val.LeaveAreaTagsIter())
						{
							DicIntInt current2 = item3;
							if (!dictionary.ContainsKey(current2.Key) && !dictionary2.ContainsKey(current2.Key))
							{
								dictionary2.Add(current2.Key, current2.Value);
							}
						}
					}
				}
			}
		}
		if (ApplyAreaTagsModifyInfo(dictionary2, curExpandedAreaIds) || curExpandedAreaIds.Count == 0)
		{
			HasPendingApply = false;
			LastExpandedAreaOrder.Clear();
			LastExpandedAreaSet.Clear();
			for (int j = 0; j < curExpandedAreaIds.Count; j++)
			{
				int item = curExpandedAreaIds[j];
				if (LastExpandedAreaSet.Add(item))
				{
					LastExpandedAreaOrder.Add(item);
				}
			}
			LastDesiredTagStates.Clear();
			{
				foreach (KeyValuePair<int, int> item4 in dictionary)
				{
					LastDesiredTagStates[item4.Key] = item4.Value;
				}
				return;
			}
		}
		if (dictionary2.Count > 0)
		{
			HasPendingApply = true;
		}
	}

	private bool ApplyAreaTagsModifyInfo(Dictionary<int, int> tagsToModify, IReadOnlyList<int> curExpandedAreaIds)
	{
		if (tagsToModify.Count == 0)
		{
			return true;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		int value;
		int key;
		foreach (KeyValuePair<int, int> item in tagsToModify)
		{
			item.Deconstruct(out value, out key);
			int value2 = value;
			int value3 = key;
			if (!flag)
			{
				stringBuilder.Append(',');
			}
			flag = false;
			stringBuilder.Append(value2);
			stringBuilder.Append(':');
			stringBuilder.Append(value3);
		}
		foreach (KeyValuePair<int, int> item2 in tagsToModify)
		{
			item2.Deconstruct(out key, out value);
			int num = key;
			switch (value)
			{
			case 0:
				if (FormationDataController.Instance.HasPlayerTag(playerId, num, checkInTagContainer: true))
				{
					FormationDataController.Instance.RemovePlayerTag(playerId, num);
				}
				break;
			case 1:
				if (!FormationDataController.Instance.HasPlayerTag(playerId, num, checkInTagContainer: true))
				{
					FormationDataController.Instance.AddPlayerTag(playerId, num);
				}
				break;
			}
		}
		return true;
	}
}
