using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolForumView : SolarSchoolHideHudViewBase
{
	private class EComponents
	{
		public const int BtnBack = 0;

		public const int TxtTitle = 1;

		public const int SvInfo = 2;

		public const int PnlItem = 3;

		public const int TogLike = 4;
	}

	private GenericScrollViewNew<SolarSchoolForumPostItem, int>? PostScroll;

	private ISolarSchoolForumViewHandler? Handler;

	private bool LikeSelected;

	public SolarSchoolForumView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnBackClick));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnTogLikeStateChanged));
		BtnBindInfo = list2;
	}

	public void ShowForum(string titleId, IReadOnlyList<int> postIds)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), titleId);
		PostScroll.RefreshByData(postIds, null, playGridAnim: true);
		LikeSelected = false;
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnBtnBackClick()
	{
		Handler?.OnContinueClicked();
	}

	private bool OnCanLikeChange()
	{
		return !LikeSelected;
	}

	private void OnTogLikeStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && !LikeSelected)
		{
			LikeSelected = true;
			Handler?.OnLikeSelected();
		}
	}

	private SolarSchoolForumPostItem CreateForumPostItem()
	{
		return new SolarSchoolForumPostItem();
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		Func<SolarSchoolForumPostItem> gridProxyCreateFunction = CreateForumPostItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		PostScroll = new GenericScrollViewNew<SolarSchoolForumPostItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		GetExtendToggle(4).CanExecuteChange.Bind((Func<bool>)OnCanLikeChange);
		if (!(OpenParam is ISolarSchoolForumViewHandler handler))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Forum] 论坛界面打开参数缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Handler = handler;
		Handler.OnViewReady(this);
	}

	protected override void OnBeforeDestroy()
	{
		PostScroll = null;
		Handler?.OnViewClosed();
		Handler = null;
	}
}
