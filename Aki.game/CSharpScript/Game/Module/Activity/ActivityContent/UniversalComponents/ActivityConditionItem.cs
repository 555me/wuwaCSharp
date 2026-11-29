using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

internal class ActivityConditionItem : SyncGridProxyAbstract<IActivityConditionData>
{
	internal class EItemComponents
	{
		public const int PanelDone = 0;

		public const int PanelType1 = 1;

		public const int PanelType2 = 2;

		public const int SpriteGoing = 3;

		public const int Txt = 4;

		public const int ButtonType1 = 5;

		public const int SpriteDone = 6;

		public const int TxtGoing = 7;

		public const int ButtonType2 = 8;
	}

	public const int TemplateParent = 0;

	public const int TemplateChild = 1;

	private IActivityConditionData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(ButtonJumpClick));
		num++;
		span2[num] = (8, new Action(ButtonJumpClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IActivityConditionData data)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool isFinished = data.IsFinished;
		bool flag = data.OnJump != null || data.AccessId != 0;
		bool flag2 = data.AccessType == 7 || data.OnJump != null;
		bool flag3 = data.AccessType == 16;
		UUIText text = GetText(4);
		if (StringUtils.IsEmpty(data.ConditionTextId))
		{
			text.SetText(string.Empty, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.ConditionTextId, data.TextParam ?? Array.Empty<object>());
		}
		bool flag4 = isFinished;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag4, ref val);
		GetItem(0).SetUIActive(isFinished);
		GetItem(1).SetUIActive(!isFinished && !flag2);
		GetItem(2).SetUIActive(!isFinished & flag2);
		GetItem(3).SetUIActive(!isFinished & flag);
		GetItem(6).SetUIActive(isFinished);
		GetItem(7).SetUIActive(!isFinished && !flag);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive((!isFinished & flag) && !flag3);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(!isFinished & flag & flag3);
	}

	private void ButtonJumpClick()
	{
		if (Data?.OnJump != null)
		{
			Data.OnJump();
			return;
		}
		int? num = Data?.AccessId;
		if (num.HasValue && num.GetValueOrDefault() != 0)
		{
			SkipTaskManager.RunByConfigId(Data.AccessId);
		}
	}
}
