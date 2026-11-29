using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class UnlockItem : GridProxyAbstract<int>
{
	private const float ARROW_DISABLE_ALPHA = 0.3f;

	private int SkipEntryId;

	public Action? OnTrackPositionCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClick)) };
	}

	private void OnButtonClick()
	{
		if (SkipEntryId > 0)
		{
			SpringManorController.Instance?.ExecuteSkipEntry(SkipEntryId, OnTrackPositionCallback);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		SkipEntryId = data;
		Nullable skipEntryConfigById = SpringManorConfig.Instance.GetSkipEntryConfigById(data);
		if (!skipEntryConfigById.HasValue)
		{
			return;
		}
		UUIText? text = GetText(2);
		SpringFestivalSkipEntry value;
		if (text != null)
		{
			value = skipEntryConfigById.Value;
			text.ShowTextNew(value.Name);
		}
		bool flag = SpringManorModel.Instance.ActivityData.IsSkipEntryUnLock(data);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (!flag)
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			return;
		}
		value = skipEntryConfigById.Value;
		bool flag2 = value.JumpId > 0;
		value = skipEntryConfigById.Value;
		bool flag3 = value.TrackPositionLength > 0;
		bool flag4 = flag2 | flag3;
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(flag4);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetAlpha(flag4 ? 1f : 0.3f);
		}
	}
}
