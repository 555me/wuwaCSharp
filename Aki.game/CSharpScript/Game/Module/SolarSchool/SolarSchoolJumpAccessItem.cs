using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolJumpAccessItem : GridProxyAbstract<SolarSchoolJumpAccessItemData>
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

		public const int PnlItem = 11;
	}

	private SolarSchoolJumpAccessItemData? Data;

	public Action<SolarSchoolJumpAccessItemData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnJumpClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(SolarSchoolJumpAccessItemData data, bool isSelected, int gridIndex)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(true);
		GetItem(4).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		((UUIItem)GetText(6)).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		UUIText text = GetText(5);
		((UUIItem)text).SetUIActive(true);
		if (StringUtils.IsEmpty(data.TextParam))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TextId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(data.TextParam)));
		}
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(false);
	}

	public override void Clear()
	{
		Data = null;
	}

	public override object GetKey(SolarSchoolJumpAccessItemData data, int displayIndex)
	{
		return (int)data.Info.Access;
	}

	private void OnJumpClick()
	{
		if (Data != null)
		{
			ClickCallback?.Invoke(Data);
		}
	}
}
