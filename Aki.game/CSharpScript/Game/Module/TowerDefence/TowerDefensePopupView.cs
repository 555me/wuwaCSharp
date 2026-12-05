using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePopupView : UiViewBase, IExtraUiPopFrameType
{
	private class EComponent
	{
		public const int TextTips = 0;

		public const int TextContent = 1;

		public const int BtnCancel = 2;

		public const int BtnConfirm = 3;

		public const int WaitingItem = 4;

		public const int TextTitle = 5;
	}

	public TowerDefensePopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnCancel));
		num++;
		span2[num] = (3, new Action(OnClickBtnConfirm));
		BtnBindInfo = list2;
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param = null)
	{
		return EUiBehaviourPopType.TowerDefense;
	}

	protected override void OnStart()
	{
		ITowerDefensePopupViewArgs towerDefensePopupViewArgs = OpenParam as ITowerDefensePopupViewArgs;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), towerDefensePopupViewArgs?.TextTitle ?? "");
		LguiUtil.Instance.SetLocalTextNew(GetText(0), towerDefensePopupViewArgs?.TextTips ?? "", towerDefensePopupViewArgs?.TextTipsArgs ?? new List<object>());
		LguiUtil.Instance.SetLocalTextNew(GetText(1), towerDefensePopupViewArgs?.TextContent ?? "");
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnClickBtnCancel()
	{
		(OpenParam as ITowerDefensePopupViewArgs)?.CancelBack?.Invoke();
		CloseMe();
	}

	private void OnClickBtnConfirm()
	{
		(OpenParam as ITowerDefensePopupViewArgs)?.ConfirmBack?.Invoke();
		CloseMe();
	}
}
