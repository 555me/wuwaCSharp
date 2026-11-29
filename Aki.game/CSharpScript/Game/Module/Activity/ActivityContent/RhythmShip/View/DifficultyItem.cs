using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class DifficultyItem : UiPanelBase
{
	public int SubLevelId;

	public bool IsUnLock;

	public bool HaveRedDotItem;

	public Action<int, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClickToggle);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	public void RefreshPanel(int subLevelId)
	{
		if (subLevelId <= 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		SubLevelId = subLevelId;
		Dictionary<int, RhythmSubLevelPb>? subLevelInfoMapBySubLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapBySubLevelId(subLevelId);
		RhythmSubLevelPb value = null;
		subLevelInfoMapBySubLevelId?.TryGetValue(subLevelId, out value);
		bool uIActive = value != null && value.Cleared;
		GetItem(3).SetUIActive(uIActive);
		IsUnLock = RhythmShipModel.Instance.GetSubLevelIsUnlock(subLevelId);
		GetItem(2).SetUIActive(!IsUnLock);
		HaveRedDotItem = RhythmShipModel.Instance.GetSubLevelRedDotActive(subLevelId);
		GetItem(1).SetUIActive(HaveRedDotItem);
		GetExtendToggle(0).SetToggleStateForce((EToggleState)((!IsUnLock) ? 2 : 0), false, false, false);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnLock)
		{
			Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(SubLevelId);
			ScrollingTipsController instance = ScrollingTipsController.Instance;
			object obj;
			if (!rhythmShipSubLevelById.HasValue)
			{
				obj = null;
			}
			else
			{
				RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
				obj = valueOrDefault.LockTips;
			}
			if (obj == null)
			{
				obj = "RhythmShipLevelLockTips";
			}
			instance.ShowTipsByTextId((string)obj);
		}
		OnClickToggleCallBack?.Invoke(SubLevelId, GetExtendToggle(0));
	}

	private void OnUndeterminedClickToggle()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(SubLevelId);
		ScrollingTipsController instance = ScrollingTipsController.Instance;
		object obj;
		if (!rhythmShipSubLevelById.HasValue)
		{
			obj = null;
		}
		else
		{
			RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
			obj = valueOrDefault.LockTips;
		}
		if (obj == null)
		{
			obj = "RhythmShipLevelLockTips";
		}
		instance.ShowTipsByTextId((string)obj);
	}

	public void SelectToggle()
	{
		if (IsUnLock)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)1, true, false, false);
		}
	}

	private void OnRhythmShipRedDotRefresh(List<int>? planet, List<int>? subLevel, List<int>? role)
	{
		if (subLevel != null && subLevel.Contains(SubLevelId))
		{
			HaveRedDotItem = false;
			GetItem(1).SetUIActive(false);
		}
	}
}
