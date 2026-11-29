using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TermExplanationView : UiViewBase
{
	private class EComponentDefine
	{
		public const int SpriteLight = 0;

		public const int TextTitle = 1;

		public const int ScrollItemList = 2;

		public const int LayoutContent = 3;

		public const int ItemExplanation = 4;

		public const int BtnClose = 5;

		public const int ItemBtnClose = 6;

		public const int ItemTip = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TermExplanationView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TermExplanationView termExplanationView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EventSystem.Instance.Emit(EEventName.OnTermExplanationViewBeforeStart, termExplanationView.GetViewId());
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = termExplanationView.GetScrollViewWithScrollbar(2);
					termExplanationView.ScrollView = new GenericScrollViewNew<ExplanationItem, string>(scrollViewWithScrollbar, termExplanationView.GetGrid);
					TermExplanationViewParam termExplanationViewParam = termExplanationView.OpenParam as TermExplanationViewParam;
					UniTask val = termExplanationView.ScrollView.RefreshByDataAsync(termExplanationViewParam.HyperLinkList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericScrollViewNew<ExplanationItem, string>? ScrollView;

	private bool IsClosing;

	public TermExplanationView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnBtnCloseClick));
		num++;
		span2[num] = (6, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		OnTweenStart();
	}

	protected override void OnAfterShow()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		TermExplanationViewParam termExplanationViewParam = OpenParam as TermExplanationViewParam;
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		if (termExplanationViewParam != null && termExplanationViewParam.FocusedHyperLink != null)
		{
			UUIItem itemByIndex = ScrollView.GetItemByIndex(termExplanationViewParam.HyperLinkList.IndexOf(termExplanationViewParam.FocusedHyperLink));
			FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get()).RelativeLocation;
			FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
			scrollViewWithScrollbar.ScrollToTop(ref val, itemByIndex, true);
			ULTweener tweener = ((UUIScrollViewComponent)scrollViewWithScrollbar).Tweener;
			if (tweener != null)
			{
				tweener.OnStartCallBack.Bind((Action)OnTweenStart);
			}
			ULTweener tweener2 = ((UUIScrollViewComponent)scrollViewWithScrollbar).Tweener;
			if (tweener2 != null)
			{
				tweener2.OnCompleteCallBack.Bind((Action)OnTweenComplete);
			}
			if (((UUIScrollViewComponent)scrollViewWithScrollbar).Tweener == null)
			{
				OnTweenComplete();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		if (scrollViewWithScrollbar != null)
		{
			ULTweener tweener = ((UUIScrollViewComponent)scrollViewWithScrollbar).Tweener;
			if (tweener != null)
			{
				((FScriptDelegate)tweener.OnCompleteCallBack).Unbind();
			}
		}
	}

	protected override void OnAfterDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnTermExplanationViewClosed);
	}

	public UUIItem? GetTipItem()
	{
		return GetItem(7);
	}

	private ExplanationItem GetGrid()
	{
		return new ExplanationItem();
	}

	private void OnBtnCloseClick()
	{
		if (!IsClosing)
		{
			IsClosing = true;
			CloseMe();
		}
	}

	private void OnTweenStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get().SetBubbleUpToParent(false);
		((UUIScrollViewComponent)scrollViewWithScrollbar).SetRayCastTargetForScrollView(false);
	}

	private void OnTweenComplete()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TermExplanationViewParam termExplanationViewParam = OpenParam as TermExplanationViewParam;
		int gridIndex = termExplanationViewParam.HyperLinkList.IndexOf(termExplanationViewParam.FocusedHyperLink);
		ScrollView.SelectGridProxy(gridIndex);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get().SetBubbleUpToParent(true);
		((UUIScrollViewComponent)scrollViewWithScrollbar).SetRayCastTargetForScrollView(true);
	}
}
