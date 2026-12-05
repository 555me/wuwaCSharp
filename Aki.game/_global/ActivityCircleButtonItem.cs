using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityCircleButtonItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int BtnCircle = 0;

		public const int TextSub = 1;

		public const int ItemRedDot = 2;
	}

	private Action OnClickInternal = () =>
	{
	};

	private ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void SetOnClick(Action onClick)
	{
		OnClickInternal = onClick;
	}

	public void SetSubText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetRedDotVisible(bool value)
	{
		GetItem(2).SetUIActive(value);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			UnBindRedDot();
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void BindGivenUid(ERedDotName redDotName, int uId)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void UnBindGivenUid(int uId)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2), uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	private void OnClick()
	{
		OnClickInternal();
	}
}
