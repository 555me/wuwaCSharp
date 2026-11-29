using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Guide.GroupInfo;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuideTutorialView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ETutorialsPopupComponents
	{
		SprIcon,
		TxtTitle,
		BtnBack,
		PnlMid,
		PnlBottom,
		PnlPages,
		UiItemPagesDot,
		BtnArrowL,
		BtnArrowR,
		UiItemTutorialsTps,
		UiItemLayerBg,
		UiItemLayerUi,
		PageParent,
		BtnBg,
		TipReadAll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideTutorialView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideTutorialView guideTutorialView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					guideTutorialView.CurrentShowPanel = new GuideTutorialPagePanel();
					UniTask val = guideTutorialView.CurrentShowPanel.CreateThenShowByActorAsync(((UActorComponent)guideTutorialView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val2, ref this);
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

	private const float TWEEN_TIME = 0.3f;

	public TutorialListInfo? TutorialInfo;

	public bool IsPopView = true;

	private int[]? PageArray;

	private int NowPage;

	private bool HasReadToEnd;

	private bool RequireReadAll;

	private GenericLayoutNew<TutorialPageItem>? PageDotLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	private GuideTutorialPagePanel? CurrentShowPanel;

	private GuideTutorialPagePanel? LastShowPanel;

	private ULTweener? MoveTween;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnCloseClick));
		num++;
		span2[num] = (13, new Action(OnCloseClick));
		num++;
		span2[num] = (7, new Action(PrePage));
		num++;
		span2[num] = (8, new Action(NextPage));
		BtnBindInfo = list2;
	}

	private void PrePage()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (MoveTween == null && NowPage > 0)
		{
			UUIItem rootItem = CurrentShowPanel.GetRootItem();
			FVector relativeLocation = ((USceneComponent)rootItem).RelativeLocation;
			UUIItem item = GetItem(12);
			item.SetUIRelativeLocation(new FVector(0f - item.Width, ((USceneComponent)item).RelativeLocation.Y, ((USceneComponent)item).RelativeLocation.Z));
			InitLastPanel();
			LastShowPanel.GetRootItem().SetUIRelativeLocation(new FVector(rootItem.Width, relativeLocation.Y, relativeLocation.Z));
			RefreshView(NowPage - 1);
			MoveTween = ULTweenBPLibrary.LocalPositionXTo((USceneComponent)(object)item, 0f, 0.3f, 0f, (LTweenEase)6);
			MoveTween.OnCompleteCallBack.Bind((Action)(() =>
			{
				MoveTween = null;
			}));
		}
	}

	private void NextPage()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (MoveTween == null && NowPage < PageArray.Length - 1)
		{
			UUIItem rootItem = CurrentShowPanel.GetRootItem();
			FVector relativeLocation = ((USceneComponent)rootItem).RelativeLocation;
			UUIItem item = GetItem(12);
			item.SetUIRelativeLocation(new FVector(item.Width, ((USceneComponent)item).RelativeLocation.Y, ((USceneComponent)item).RelativeLocation.Z));
			InitLastPanel();
			LastShowPanel.GetRootItem().SetUIRelativeLocation(new FVector(0f - rootItem.Width, relativeLocation.Y, relativeLocation.Z));
			RefreshView(NowPage + 1);
			MoveTween = ULTweenBPLibrary.LocalPositionXTo((USceneComponent)(object)item, 0f, 0.3f, 0f, (LTweenEase)6);
			MoveTween.OnCompleteCallBack.Bind((Action)(() =>
			{
				MoveTween = null;
			}));
		}
	}

	protected override void OnBeforeHide()
	{
		TutorialListInfo? tutorialInfo = TutorialInfo;
		if (tutorialInfo == null)
		{
			return;
		}
		GuideStepInfo? ownerStep = tutorialInfo.OwnerStep;
		if (ownerStep == null)
		{
			return;
		}
		GuideGroupInfo? ownerGroup = ownerStep.OwnerGroup;
		if (ownerGroup != null)
		{
			CustomPromise? finishPromise = ownerGroup.FinishPromise;
			if (finishPromise != null)
			{
				finishPromise.SetResult();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		PageDotLayout?.ClearChildren();
		PageDotLayout = null;
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		if (TutorialInfo != null)
		{
			GuideModel.Instance.ClipTipState();
			GuideModel.Instance.RemoveCurrentTutorialInfo();
			GuideModel.Instance.TryShowTutorial();
		}
		TutorialController.Instance.TryOpenAwardUiViewPending();
		CurrentShowPanel?.Destroy();
		CurrentShowPanel = null;
		LastShowPanel?.Destroy();
		LastShowPanel = null;
		ULTweener? moveTween = MoveTween;
		if (moveTween != null)
		{
			moveTween.Kill(false);
		}
		MoveTween = null;
	}

	private ILayoutItem<TutorialPageItem> InitDetail(object tempData, UUIItem uiItem, int index)
	{
		_ = (int)tempData;
		TutorialPageItem tutorialPageItem = null;
		tutorialPageItem = new TutorialPageItem(uiItem);
		tutorialPageItem.Init();
		tutorialPageItem.UpdateShow(isShow: false);
		return new LayoutItem<TutorialPageItem>
		{
			Key = index,
			Value = tutorialPageItem
		};
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Start".ToString())
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
		else if (sequenceName == "Close".ToString())
		{
			PlayAtOnce();
		}
	}

	private void PlayTip()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start", blockClick: true);
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(9).SetUIActive(true);
	}

	private void PlayAtOnce()
	{
		UiViewSequence.PlaySequence("StartAtOnce", blockClick: true);
		GetItem(10).SetUIActive(true);
		GetItem(11).SetUIActive(true);
		GetItem(9).SetUIActive(false);
	}

	private void InitLastPanel()
	{
		if (LastShowPanel == null)
		{
			UUIItem uiItem = LguiUtil.Instance.CopyItem(GetItem(3), (USceneComponent?)(object)GetItem(12));
			LastShowPanel = new GuideTutorialPagePanel();
			LastShowPanel.Init(uiItem);
		}
		CurrentShowPanel.PlayAnime(isShow: true);
		LastShowPanel.PlayAnime(isShow: false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		TutorialInfo = OpenParam as TutorialListInfo;
		PageDotLayout = new GenericLayoutNew<TutorialPageItem>((UUILayoutBase)(object)GetHorizontalLayout(5), InitDetail, GetItem(6));
		LevelSequencePlayer = new LevelSequencePlayer(GetItem(9));
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		PageArray = GuideConfig.Instance.GetGuideTutorialPageIds(TutorialInfo.GuideId);
		TryRemoveTutorialRedDot();
		if (PageArray.Length <= 1)
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			GetItem(4).SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(true);
			GetItem(4).SetUIActive(true);
			PageDotLayout.RebuildLayoutByDataNew(PageArray);
		}
		RequireReadAll = true;
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
		GetItem(14).SetUIActive(true);
		RefreshView(0);
	}

	protected override void OnBeforeShow()
	{
		if (TutorialInfo.TutorialTip)
		{
			PlayAtOnce();
		}
		else
		{
			PlayTip();
		}
	}

	private void RefreshView(int index)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (PageArray.Length > 1)
		{
			PageDotLayout.GetLayoutItemByIndex(NowPage).UpdateShow(isShow: false);
			PageDotLayout.GetLayoutItemByIndex(index).UpdateShow(isShow: true);
			((UUISelectableComponent)GetButton(7)).SetSelfInteractive(index > 0);
			((UUISelectableComponent)GetButton(8)).SetSelfInteractive(index < PageArray.Length - 1);
			if (LastShowPanel != null)
			{
				Nullable guideTutorialPage = GuideConfig.Instance.GetGuideTutorialPage(PageArray[NowPage]);
				LastShowPanel.RefreshPage(guideTutorialPage);
			}
		}
		NowPage = index;
		if (NowPage == PageArray.Length - 1)
		{
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(true);
			HasReadToEnd = true;
		}
		GetItem(14).SetUIActive(!HasReadToEnd && RequireReadAll);
		Nullable guideTutorialPage2 = GuideConfig.Instance.GetGuideTutorialPage(PageArray[NowPage]);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		GuideTutorialPage value = guideTutorialPage2.Value;
		instance.SetLocalTextNew(text, value.Title);
		CurrentShowPanel.RefreshPage(guideTutorialPage2);
	}

	private void TryRemoveTutorialRedDot()
	{
		TutorialSaveData savedDataById = TutorialModel.Instance.GetSavedDataById(TutorialInfo.GuideId);
		if (savedDataById != null && savedDataById.HasRedDot)
		{
			TutorialController.Instance.RemoveRedDotTutorialId(savedDataById.TutorialId);
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
