using System;
using System.Collections;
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

public class HelpGuideView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HelpGuideView _003C_003E4__this;

		private bool _003CisMultiplePage_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HelpGuideView helpGuideView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018d;
					}
					helpGuideView.HelpGroupId = ((helpGuideView.OpenParam is int num2) ? num2 : 0);
					helpGuideView.PageArray = HelpConfig.Instance.GetHelpContentInfoByGroupId(helpGuideView.HelpGroupId);
					_003CisMultiplePage_003E5__2 = helpGuideView.PageArray.Count > 1;
					helpGuideView.CurrentShowPanel = new HelpGuidePage();
					val2 = helpGuideView.CurrentShowPanel.CreateByActorAsync(((UActorComponent)helpGuideView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				helpGuideView.AddChild(helpGuideView.CurrentShowPanel);
				if (_003CisMultiplePage_003E5__2)
				{
					UUIItem val3 = LguiUtil.Instance.CopyItem(helpGuideView.GetItem(3), (USceneComponent?)(object)helpGuideView.GetItem(12));
					helpGuideView.LastShowPanel = new HelpGuidePage();
					val2 = helpGuideView.LastShowPanel.CreateByActorAsync(((UActorComponent)val3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_018d;
				}
				goto IL_01a0;
				IL_01a0:
				helpGuideView.PageDotLayout = new GenericLayoutNew<TutorialPageItem>((UUILayoutBase)(object)helpGuideView.GetHorizontalLayout(5), helpGuideView.InitDetail, helpGuideView.GetItem(6));
				if (_003CisMultiplePage_003E5__2)
				{
					helpGuideView.PageDotLayout.RebuildLayoutByDataNew((IList)helpGuideView.PageArray);
				}
				((ULGUIBehaviour)helpGuideView.GetButton(7)).RootUIComp.Get().SetUIActive(_003CisMultiplePage_003E5__2);
				((ULGUIBehaviour)helpGuideView.GetButton(8)).RootUIComp.Get().SetUIActive(_003CisMultiplePage_003E5__2);
				helpGuideView.GetItem(4).SetUIActive(_003CisMultiplePage_003E5__2);
				goto end_IL_000e;
				IL_018d:
				val.GetResult();
				helpGuideView.LastShowPanel.SetUiActive(visibility: false);
				goto IL_01a0;
				end_IL_000e:;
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

	protected int HelpGroupId;

	private IReadOnlyList<HelpText> PageArray = new List<HelpText>();

	private int NowPage;

	private GenericLayoutNew<TutorialPageItem>? PageDotLayout;

	private HelpGuidePage? CurrentShowPanel;

	private HelpGuidePage? LastShowPanel;

	private ULTweener? MoveTween;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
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
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnCloseClick)),
			(13, new Action(OnCloseClick)),
			(7, new Action(PrePage)),
			(8, new Action(NextPage))
		};
	}

	private void OnCloseClick()
	{
		CloseMe();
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
			SwitchPanelAnim();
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
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (MoveTween == null && NowPage < PageArray.Count - 1)
		{
			UUIItem rootItem = CurrentShowPanel.GetRootItem();
			FVector relativeLocation = ((USceneComponent)rootItem).RelativeLocation;
			UUIItem item = GetItem(12);
			item.SetUIRelativeLocation(new FVector(item.Width, ((USceneComponent)item).RelativeLocation.Y, ((USceneComponent)item).RelativeLocation.Z));
			SwitchPanelAnim();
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
		if (MoveTween != null)
		{
			MoveTween.Kill(false);
			MoveTween = null;
		}
	}

	private ILayoutItem<TutorialPageItem> InitDetail(object data, UUIItem uiItem, int index)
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

	private void SwitchPanelAnim()
	{
		LastShowPanel.SetUiActive(visibility: true);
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		RefreshView(0);
		GetItem(14).SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence.PlaySequence("StartAtOnce");
		GetItem(10).SetUIActive(true);
		GetItem(11).SetUIActive(true);
		GetItem(9).SetUIActive(false);
	}

	private void RefreshView(int index)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (PageArray.Count > 1)
		{
			PageDotLayout.GetLayoutItemByIndex(NowPage).UpdateShow(isShow: false);
			PageDotLayout.GetLayoutItemByIndex(index).UpdateShow(isShow: true);
			((UUISelectableComponent)GetButton(7)).SetSelfInteractive(index > 0);
			((UUISelectableComponent)GetButton(8)).SetSelfInteractive(index < PageArray.Count - 1);
			if (LastShowPanel != null)
			{
				HelpText value = PageArray[NowPage];
				LastShowPanel.RefreshPage(value);
			}
		}
		NowPage = index;
		HelpText value2 = PageArray[NowPage];
		CurrentShowPanel.RefreshPage(value2);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value2.Title);
	}
}
