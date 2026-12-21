using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreDetailLockItem : UiPanelBase
{
	private enum ELockComponent
	{
		LockSprite,
		LockDescriptionText,
		FunctionButton
	}

	private int MarkIdInner;

	public Func<bool>? InterceptJump;

	public int MarkId => MarkIdInner;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickFunctionButton));
		BtnBindInfo = list2;
	}

	public void RefreshExternalByData(int markId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		MarkIdInner = markId;
		RootItem.SetUIActive(true);
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkIdInner);
		UUIText text = GetText(1);
		object obj;
		MapMark val;
		if (!configMark.HasValue)
		{
			obj = null;
		}
		else
		{
			val = configMark.GetValueOrDefault();
			obj = val.GameplayLockText;
		}
		if (obj != null)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil instance = LguiUtil.Instance;
			val = configMark.Value;
			instance.SetLocalTextNew(text, val.GameplayLockText);
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void Reset(int? markId = null)
	{
		MarkIdInner = markId.GetValueOrDefault();
		RootItem.SetUIActive(false);
	}

	private void OnClickFunctionButton()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkIdInner);
		if (!configMark.HasValue)
		{
			return;
		}
		MapMark val = configMark.GetValueOrDefault();
		if (val.GameplayLockJumpId > 0)
		{
			Func<bool>? interceptJump = InterceptJump;
			if (interceptJump == null || !interceptJump())
			{
				val = configMark.Value;
				SkipTaskManager.RunByConfigId(val.GameplayLockJumpId);
			}
		}
	}
}
