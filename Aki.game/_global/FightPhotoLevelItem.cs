using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoLevelItem : GridProxyAbstract<FightPhotoLevelData>
{
	private enum EComponents
	{
		ToggleRoot,
		ItemLock,
		ItemFinished,
		TextName,
		ItemRedDot
	}

	private FightPhotoLevelData? Data;

	public Action<FightPhotoLevelData>? OnToggleCallBack;

	public Func<bool>? CheckToggleCanClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CheckCanClick);
		}
	}

	public override void Refresh(FightPhotoLevelData data, bool isSelected, int gridIndex)
	{
		Data = data;
		string textStringId = (Data.IsDifficulty ? "FightPhotoDifficulty" : "FightPhotoEasy");
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		GetItem(1).SetUIActive(!Data.IsUnLock);
		GetItem(2).SetUIActive(Data.IsFinished);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(Data.HasRedDot);
		}
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		OnToggleCallBack?.Invoke(Data);
	}

	private bool CheckCanClick()
	{
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick();
		}
		return true;
	}

	public override object GetKey(FightPhotoLevelData data, int displayIndex)
	{
		return data;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		if (Data.HasRedDot)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			Data.ReadRedDot();
			EventSystem.Instance.Emit(EEventName.OnRefreshFightPhotoLevelRedDot);
			FightPhotoActivityData activityData = FightPhotoController.Instance.GetActivityData();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}
}
