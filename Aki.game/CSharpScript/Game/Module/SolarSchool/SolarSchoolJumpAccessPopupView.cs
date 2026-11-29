using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolJumpAccessPopupView : UiViewBase
{
	private class EComponent
	{
		public const int TxtTitle = 0;

		public const int TxtTips = 1;

		public const int AccessLayout = 2;

		public const int AccessItem = 3;
	}

	private SolarSchoolJumpAccessPopupParam? Param;

	private LoopScrollView<SolarSchoolJumpAccessItem, SolarSchoolJumpAccessItemData>? AccessLayout;

	public SolarSchoolJumpAccessPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Param = OpenParam as SolarSchoolJumpAccessPopupParam;
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
		UUIItem item = GetItem(3);
		AActor owner = ((UActorComponent)item).GetOwner();
		AccessLayout = new LoopScrollView<SolarSchoolJumpAccessItem, SolarSchoolJumpAccessItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateAccessItem);
	}

	private SolarSchoolJumpAccessItem CreateAccessItem()
	{
		return new SolarSchoolJumpAccessItem
		{
			ClickCallback = OnAccessClick
		};
	}

	private void OnAccessClick(SolarSchoolJumpAccessItemData data)
	{
		data.OnJump?.Invoke();
		CloseSelf();
	}

	protected override void OnBeforeShow()
	{
		if (Param != null)
		{
			AccessLayout?.RefreshByData(Param.DataList);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Param.TitleId);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Param.TipsId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AccessLayout = null;
		SolarSchoolJumpAccessPopupParam param = Param;
		Param = null;
		if (param == null)
		{
			return;
		}
		Action closeCallback = param.CloseCallback;
		param.CloseCallback = null;
		try
		{
			closeCallback?.Invoke();
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 途径跳转弹窗关闭回调异常", new ReadOnlySpan<(string, object)>(("exception", (object)item)));
		}
	}
}
