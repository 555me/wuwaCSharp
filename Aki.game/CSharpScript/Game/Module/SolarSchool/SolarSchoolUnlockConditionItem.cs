using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUnlockConditionItem : GridProxyAbstract<IActivityConditionData>
{
	private class EComponent
	{
		public const int PnlDone = 0;

		public const int PnlPreQuest = 1;

		public const int PnlOther = 2;

		public const int SprFrame = 3;

		public const int TexIcon = 4;

		public const int TxtTitle = 5;

		public const int TxtContent = 6;

		public const int BtnGoto = 7;

		public const int SprDone = 8;

		public const int TxtUnDone = 9;

		public const int BtnHelp = 10;
	}

	private IActivityConditionData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnAccessClick));
		num++;
		span2[num] = (10, new Action(OnAccessClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IActivityConditionData data, bool isSelected, int gridIndex)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool isFinished = data.IsFinished;
		bool flag = data.AccessType == 7;
		bool flag2 = data.AccessType == 16;
		bool flag3 = data.AccessId == 0;
		GetItem(0).SetUIActive(isFinished);
		GetItem(1).SetUIActive(!isFinished & flag);
		GetItem(2).SetUIActive(!isFinished && !flag);
		UUIText text = GetText(6);
		if (!StringUtils.IsEmpty(data.ConditionTextId))
		{
			text.ShowTextNew(data.ConditionTextId);
		}
		else
		{
			text.SetText(string.Empty, true);
		}
		bool flag4 = isFinished;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag4, ref val);
		GetItem(8).SetUIActive(isFinished);
		GetItem(9).SetUIActive(!isFinished & flag3);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(!isFinished && !flag3 && !flag2);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive((!isFinished && !flag3) & flag2);
		RefreshExtra(data as SolarSchoolUnlockConditionData);
	}

	private void RefreshExtra(SolarSchoolUnlockConditionData? data)
	{
		if (data != null)
		{
			UUIText text = GetText(5);
			if (!StringUtils.IsEmpty(data.TitleId))
			{
				text.ShowTextNew(data.TitleId);
			}
			bool flag = !StringUtils.IsEmpty(data.IconPath);
			GetItem(4).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(data.IconPath, GetTexture(4));
			}
		}
	}

	private void OnAccessClick()
	{
		if (Data != null && Data.AccessId != 0)
		{
			SkipTaskManager.RunByConfigId(Data.AccessId);
		}
	}
}
