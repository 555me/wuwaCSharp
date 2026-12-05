using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl;

public class SignalDeviceGuideView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SignalDeviceGuideView _003C_003E4__this;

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
			SignalDeviceGuideView signalDeviceGuideView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					signalDeviceGuideView.CurrentShowPanel = new GuideTutorialPagePanel();
					UniTask val = signalDeviceGuideView.CurrentShowPanel.CreateThenShowByActorAsync(((UActorComponent)signalDeviceGuideView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	public const float TWEEN_TIME = 0.3f;

	public const int GUIDE_ID = 34033;

	public bool IsPopView = true;

	private int[]? PageArray;

	private int NowPage;

	private GenericLayoutNew<TutorialPageItem>? PageDotLayout;

	private GuideTutorialPagePanel? CurrentShowPanel;

	private GuideTutorialPagePanel? LastShowPanel;

	private ULTweener? MoveTween;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(14, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnCloseClick)),
			(7, new Action(PrePage)),
			(8, new Action(NextPage))
		};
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

	protected override void OnBeforeDestroy()
	{
		if (PageDotLayout != null)
		{
			PageDotLayout.ClearChildren();
			PageDotLayout = null;
		}
		CurrentShowPanel.Destroy();
		CurrentShowPanel = null;
		if (LastShowPanel != null)
		{
			LastShowPanel.Destroy();
			LastShowPanel = null;
		}
		if (MoveTween != null)
		{
			MoveTween.Kill(false);
			MoveTween = null;
		}
	}

	private ILayoutItem<TutorialPageItem> InitDetail(object p, UUIItem uiItem, int index)
	{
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

	private void PlayAtOnce()
	{
		UiViewSequence.PlaySequence("StartAtOnce");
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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		PageDotLayout = new GenericLayoutNew<TutorialPageItem>((UUILayoutBase)(object)GetHorizontalLayout(5), InitDetail, GetItem(6));
		PageArray = GuideConfig.Instance.GetGuideTutorialPageIds(34033);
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
		((UUIItem)GetText(14)).SetUIActive(false);
		RefreshView(0);
	}

	protected override void OnBeforeShow()
	{
		PlayAtOnce();
	}

	private void RefreshView(int index)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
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
		Nullable guideTutorialPage2 = GuideConfig.Instance.GetGuideTutorialPage(PageArray[NowPage]);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		GuideTutorialPage value = guideTutorialPage2.Value;
		instance.SetLocalTextNew(text, value.Title);
		CurrentShowPanel.RefreshPage(guideTutorialPage2);
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
