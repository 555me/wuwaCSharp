using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTipsPopupView : UiViewBase
{
	private class EComponent
	{
		public const int Mask = 0;

		public const int BtnBack = 1;

		public const int PnlTitle = 2;

		public const int TexIcon = 3;

		public const int TxtNum = 4;

		public const int TxtTitle = 5;

		public const int TxtDetails = 6;

		public const int PnlWay = 7;

		public const int TxtWay = 8;

		public const int BtnConfirm = 9;
	}

	public SolarSchoolTipsPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(CloseSelf));
		num++;
		span2[num] = (9, new Action(CloseSelf));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is SolarSchoolTipsPopupParam solarSchoolTipsPopupParam))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 道具提示弹窗打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(solarSchoolTipsPopupParam.ShowTitle);
		}
		UiViewSequence.StartSequenceName = (solarSchoolTipsPopupParam.ShowTitle ? "Start01" : "Start02");
		Nullable item2 = SolarSchoolConfig.Instance.GetItem(solarSchoolTipsPopupParam.ItemId);
		if (!item2.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 道具提示弹窗道具不存在", new ReadOnlySpan<(string, object)>(("itemId", (object)solarSchoolTipsPopupParam.ItemId)));
			return;
		}
		SolarSchoolItem value = item2.Value;
		SetTextureByPath(value.Icon, GetTexture(3));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		value = item2.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		value = item2.Value;
		instance2.SetLocalTextNew(text2, value.Desc);
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(solarSchoolTipsPopupParam.Count > 0);
		}
		if (solarSchoolTipsPopupParam.Count > 0)
		{
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText($"x{solarSchoolTipsPopupParam.Count}", true);
			}
		}
		value = item2.Value;
		bool flag = !string.IsNullOrEmpty(value.SourceDesc);
		UUIText? text4 = GetText(8);
		if (text4 != null)
		{
			UUIItem parentAsUIItem = ((UUIItem)text4).GetParentAsUIItem();
			if (parentAsUIItem != null)
			{
				parentAsUIItem.SetUIActive(flag);
			}
		}
		if (flag)
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text5 = GetText(8);
			value = item2.Value;
			instance3.SetLocalTextNew(text5, value.SourceDesc);
		}
		EventSystem.Instance.Emit(EEventName.SolarSchoolItemTipsRefreshed, solarSchoolTipsPopupParam.ItemId);
	}

	protected override void OnBeforeDestroy()
	{
		(OpenParam as SolarSchoolTipsPopupParam)?.CloseCallback?.Invoke();
	}
}
