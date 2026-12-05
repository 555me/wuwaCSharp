using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLetterView(UiViewInfo viewInfo) : SolarSchoolHideHudViewBase(viewInfo)
{
	private class EComponents
	{
		public const int TxtLetterContent = 0;

		public const int TxtNum = 1;

		public const int BtnSolarSchoolContiune = 2;

		public const int Content = 3;

		public const int PnlLetterCover = 4;

		public const int PnlLetterContent = 5;

		public const int BtnSkip = 6;

		public const int SvInfo = 7;
	}

	private enum ESkipButtonMode
	{
		None,
		Open,
		Skip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLetterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolLetterView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals7.GetButton(2)).GetOwner();
					CS_0024_003C_003E8__locals7.ContinueButton = new SolarSchoolContinueButtonItem();
					UniTask val = CS_0024_003C_003E8__locals7.ContinueButton.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val2, ref this);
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
				UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals7.GetVerticalLayout(3);
				Func<SolarSchoolLetterParagraphItem> gridProxyCreateFunction = () => new SolarSchoolLetterParagraphItem(CS_0024_003C_003E8__locals7.AppendNextParagraph);
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals7.GetText(0)).GetOwner();
				CS_0024_003C_003E8__locals7.ParagraphLayout = new GenericLayout<SolarSchoolLetterParagraphItem, SolarSchoolLetterParagraphData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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

	private GenericLayout<SolarSchoolLetterParagraphItem, SolarSchoolLetterParagraphData>? ParagraphLayout;

	private SolarSchoolContinueButtonItem? ContinueButton;

	private ISolarSchoolLetterViewHandler? Handler;

	private readonly List<SolarSchoolLetterParagraphData> DisplayedParagraphs = new List<SolarSchoolLetterParagraphData>();

	private IReadOnlyList<string> PageParagraphIds = Array.Empty<string>();

	private int CurrentPageNumber;

	private bool IsLastPage;

	private ELetterAnimType AnimType = ELetterAnimType.ReOpen;

	private ESkipButtonMode SkipButtonMode;

	private bool ContinueInteractable;

	private bool HasShownPage;

	private bool PendingScrollToEnd;

	private int FocusParagraphIndex = -1;

	private bool IsFocusLayoutReady;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnSolarSchoolContiuneClick));
		num++;
		span2[num] = (6, new Action(OnBtnSkipClick));
		BtnBindInfo = list2;
	}

	public void ShowPage(int pageNumber, int totalPageCount, bool isLastPage, IReadOnlyList<string> paragraphIds)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SolarSchool_ShuXinnum", new int[2] { pageNumber, totalPageCount });
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (HasShownPage)
		{
			PlaySequence("Switch");
		}
		HasShownPage = true;
		CurrentPageNumber = pageNumber;
		IsLastPage = isLastPage;
		PageParagraphIds = paragraphIds;
		SetContinueButtonVisible(visible: false);
		SetSkipButtonMode(ESkipButtonMode.Skip);
		SetScrollLocked(locked: true);
		PendingScrollToEnd = false;
		FocusParagraphIndex = -1;
		DisplayedParagraphs.Clear();
		AppendNextParagraph();
	}

	private void PlayOpening(ELetterAnimType animType)
	{
		AnimType = animType;
		ShowContent(animType != ELetterAnimType.NewOpen);
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (AnimType == ELetterAnimType.NewOpen)
		{
			SetSkipButtonMode(ESkipButtonMode.Open);
		}
		else
		{
			Handler?.OnOpeningFinished();
		}
	}

	private void PlayOpenLetter()
	{
		SetSkipButtonMode(ESkipButtonMode.None);
		PlaySequence("Open", () =>
		{
			Handler?.OnOpeningFinished();
		}, blockClick: true);
	}

	private void ShowContent(bool showContent)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!showContent);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(showContent);
		}
	}

	private void AppendNextParagraph()
	{
		if (DisplayedParagraphs.Count >= PageParagraphIds.Count)
		{
			if (DisplayedParagraphs.Count == 0)
			{
				ParagraphLayout?.RefreshByData(DisplayedParagraphs, () =>
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
					if (scrollViewWithScrollbar != null)
					{
						((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
					}
				});
			}
			OnPageTypingFinished();
		}
		else
		{
			int paragraphIndex = DisplayedParagraphs.Count;
			DisplayedParagraphs.Add(new SolarSchoolLetterParagraphData
			{
				PageNumber = CurrentPageNumber,
				ParagraphIndex = paragraphIndex,
				TextId = PageParagraphIds[paragraphIndex]
			});
			ParagraphLayout?.RefreshByData(DisplayedParagraphs, () =>
			{
				OnParagraphRefreshed(paragraphIndex);
			});
		}
	}

	private void OnParagraphRefreshed(int paragraphIndex)
	{
		if (paragraphIndex == DisplayedParagraphs.Count - 1)
		{
			FocusParagraphIndex = paragraphIndex;
			IsFocusLayoutReady = false;
		}
	}

	private void OnPageTypingFinished()
	{
		PendingScrollToEnd = true;
		ContinueButton?.SetDone(IsLastPage);
		SetSkipButtonMode(ESkipButtonMode.None);
		SetContinueButtonVisible(visible: true);
		Handler?.OnPageTypingFinished();
	}

	private void SetContinueButtonVisible(bool visible)
	{
		ContinueInteractable = visible;
		if (visible)
		{
			ContinueButton?.PlayShow(blockClick: true);
		}
		else
		{
			ContinueButton?.PlayHide(blockClick: true);
		}
	}

	private void SetSkipButtonMode(ESkipButtonMode mode)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SkipButtonMode = mode;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(mode != ESkipButtonMode.None);
			}
		}
	}

	private void SetScrollLocked(bool locked)
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		if (scrollViewWithScrollbar != null)
		{
			if (locked)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).StopMovement();
			}
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(!locked);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetRayCastTargetForScrollView(!locked);
		}
	}

	private void OnScrollLateUpdate(float _)
	{
		if (PendingScrollToEnd)
		{
			PendingScrollToEnd = false;
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollToEnd();
			}
			SetScrollLocked(locked: false);
		}
		else if (FocusParagraphIndex >= 0)
		{
			FocusParagraphAndPlay();
		}
	}

	private void FocusParagraphAndPlay()
	{
		if (!IsFocusLayoutReady)
		{
			IsFocusLayoutReady = true;
			return;
		}
		int focusParagraphIndex = FocusParagraphIndex;
		FocusParagraphIndex = -1;
		UUIItem val = ((focusParagraphIndex <= 0) ? null : ParagraphLayout?.GetItemByIndex(focusParagraphIndex));
		if (val != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollTo(val, true);
			}
		}
		ParagraphLayout?.GetLayoutItemByIndex(focusParagraphIndex)?.Play();
	}

	private void OnBtnSolarSchoolContiuneClick()
	{
		if (ContinueInteractable)
		{
			SetContinueButtonVisible(visible: false);
			Handler?.OnContinueClicked();
		}
	}

	private void OnBtnSkipClick()
	{
		switch (SkipButtonMode)
		{
		case ESkipButtonMode.Open:
			PlayOpenLetter();
			break;
		case ESkipButtonMode.Skip:
			ParagraphLayout?.GetLayoutItemByIndex(DisplayedParagraphs.Count - 1)?.SkipToEnd();
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetSkipButtonMode(ESkipButtonMode.None);
		SetScrollLocked(locked: true);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate.Bind((Action<float>)OnScrollLateUpdate);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (!(OpenParam is ISolarSchoolLetterViewHandler solarSchoolLetterViewHandler))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Letter] 书信界面打开参数缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Handler = solarSchoolLetterViewHandler;
		Handler.OnViewReady(this);
		PlayOpening(solarSchoolLetterViewHandler.StartAnimType);
	}

	protected override void OnBeforeDestroy()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate).Unbind();
		}
		PendingScrollToEnd = false;
		FocusParagraphIndex = -1;
		DisplayedParagraphs.Clear();
		ContinueButton = null;
		Handler?.OnViewClosed();
		Handler = null;
	}
}
