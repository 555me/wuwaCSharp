using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class GetWayItem : GridProxyAbstract<int>
{
	private int SkipEntryId;

	private EGetWayState State;

	public Action? OnTrackPositionCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClick)) };
	}

	private void OnButtonClick()
	{
		if (State == EGetWayState.Normal && SkipEntryId > 0)
		{
			SpringManorController.Instance?.ExecuteSkipEntry(SkipEntryId, OnTrackPositionCallback);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		SkipEntryId = data;
		Nullable skipEntryConfigById = SpringManorConfig.Instance.GetSkipEntryConfigById(data);
		if (skipEntryConfigById.HasValue)
		{
			UUIText? text = GetText(2);
			SpringFestivalSkipEntry value;
			if (text != null)
			{
				value = skipEntryConfigById.Value;
				text.ShowTextNew(value.Name);
			}
			if (!SpringManorModel.Instance.ActivityData.IsSkipEntryUnLock(data))
			{
				RefreshState(EGetWayState.Lock);
				return;
			}
			if (SpringManorModel.Instance.ActivityData.IsSkipEntryFinish(data))
			{
				RefreshState(EGetWayState.Finish);
				return;
			}
			value = skipEntryConfigById.Value;
			bool flag = value.JumpId > 0;
			value = skipEntryConfigById.Value;
			bool flag2 = value.TrackPositionLength > 0;
			RefreshState((!(flag | flag2)) ? EGetWayState.CantJump : EGetWayState.Normal);
		}
	}

	private void RefreshState(EGetWayState state)
	{
		State = state;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state != EGetWayState.Lock && state != EGetWayState.CantJump);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(state == EGetWayState.Normal);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(state == EGetWayState.Lock);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(state == EGetWayState.Finish);
		}
	}
}
