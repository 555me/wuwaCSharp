using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.TipsTalk;

public class PlotBattleTopRightTipsView : PlotTipsViewBase
{
	private static class EChildCom
	{
		public const int Icon = 0;

		public const int Text = 1;

		public const int TweenIn = 2;

		public const int TweenOut = 3;
	}

	private ULGUIPlayTweenComponent? TweenInComp;

	private ULGUIPlayTweenComponent? TweenOutComp;

	private FLGUIPlayTweenCompleteDynamicDelegate? TweenOutEndDelegate;

	private FLGUIDelegateHandleWrapper? TweenOutEndDelegateWrapper;

	private CustomPromise<bool>? TweenOutPromise;

	public PlotBattleTopRightTipsView()
	{
		ResourceId = "UiItem_MainTalk";
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInit()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		IconItem = GetTexture(0);
		SubtitleItem = GetText(1);
		((UUIItem)IconItem).GetParentAsUIItem().SetUIItemAlpha(0f);
		((UUIItem)SubtitleItem).GetParentAsUIItem().SetUIItemAlpha(0f);
		UActorComponent componentByClass = ((UActorComponent)GetItem(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TweenInComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		if (TweenInComp != null)
		{
			TweenInComp.Stop();
		}
		UActorComponent componentByClass2 = ((UActorComponent)GetItem(3)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TweenOutComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		if (TweenOutComp != null)
		{
			TweenOutComp.Stop();
			TweenOutEndDelegate = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnTweenOutEndDelegate));
			TweenOutEndDelegateWrapper = TweenOutComp.GetPlayTween().RegisterOnComplete(ref TweenOutEndDelegate);
		}
	}

	protected override void OnAfterShow()
	{
		bool isHang = IsHang;
		base.OnAfterShow();
		if (TweenInComp != null && !isHang)
		{
			TweenInComp.Play();
		}
	}

	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (TweenOutComp != null && !IsHang)
		{
			TweenOutPromise = new CustomPromise<bool>();
			TweenOutComp.Play();
			return TweenOutPromise.Promise.AsUniTask();
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		if (TweenOutEndDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenOutEndDelegate));
			TweenOutEndDelegate = null;
		}
		if ((UnrealScriptStructProxy)(object)TweenOutEndDelegateWrapper != (UnrealScriptStructProxy)null)
		{
			TweenOutComp.GetPlayTween().UnregisterOnComplete(ref TweenOutEndDelegateWrapper);
			TweenOutEndDelegateWrapper = null;
		}
	}

	private void OnTweenOutEndDelegate()
	{
		TweenOutPromise.SetResult(true);
		TweenOutPromise = null;
	}

	protected override UUIItem? GetParentItem()
	{
		EUiViewName? viewName = GetViewName();
		if (viewName.HasValue)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(viewName.Value);
			if (viewByName != null)
			{
				return viewByName.GetRootItem();
			}
		}
		return base.GetParentItem();
	}
}
