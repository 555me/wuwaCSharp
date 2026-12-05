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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorDecalLinkRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorDecalLinkRewardView CS_0024_003C_003E8__locals39 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals39.ViewModel = CS_0024_003C_003E8__locals39.OpenParam as MotorDecalLinkMainViewModel;
					CS_0024_003C_003E8__locals39.ActivityId = ((CS_0024_003C_003E8__locals39.ViewModel != null) ? CS_0024_003C_003E8__locals39.ViewModel.ActivityId : 0);
					CS_0024_003C_003E8__locals39.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals39.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals39.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals39.OnClickClose);
				CS_0024_003C_003E8__locals39.CaptionItem.SetHelpBtnActive(state: true);
				CS_0024_003C_003E8__locals39.CaptionItem.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById((CS_0024_003C_003E8__locals39.ViewModel != null) ? CS_0024_003C_003E8__locals39.ViewModel.HelpId : 0);
				});
				string textId = ((CS_0024_003C_003E8__locals39.ViewModel != null) ? CS_0024_003C_003E8__locals39.ViewModel.CaptionTitle : "");
				CS_0024_003C_003E8__locals39.CaptionItem.SetTitleByTextIdAndArgNew(textId);
				UUIHorizontalLayout horizontalLayout = CS_0024_003C_003E8__locals39.GetHorizontalLayout(10);
				if (horizontalLayout != null)
				{
					CS_0024_003C_003E8__locals39.DotLayout = new GenericLayout<MotorDecalLinkRewardViewDotItem, bool>((UUILayoutBase)(object)horizontalLayout, CS_0024_003C_003E8__locals39.CreateDotItem);
				}
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = CS_0024_003C_003E8__locals39.GetScrollViewWithScrollbar(3);
				if (scrollViewWithScrollbar != null)
				{
					CS_0024_003C_003E8__locals39.QuestScrollView = new GenericScrollViewNew<MotorDecalLinkQuestItem, MotorDecalLinkQuestViewModel>(scrollViewWithScrollbar, CS_0024_003C_003E8__locals39.QuestItemProxyCreate);
				}
				CS_0024_003C_003E8__locals39.StickerRootSeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals39.GetItem(13));
				CS_0024_003C_003E8__locals39.ViewRootSeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals39.RootItem);
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)CS_0024_003C_003E8__locals39.GetScrollViewWithScrollbar(3)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				CS_0024_003C_003E8__locals39.QuestAnimController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				AUIBaseActor? rootActor = CS_0024_003C_003E8__locals39.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals39.OnSequencePlayEvent);
				}
				CS_0024_003C_003E8__locals39.DecalToggleList = new List<UUIExtendToggle>
				{
					CS_0024_003C_003E8__locals39.GetExtendToggle(6),
					CS_0024_003C_003E8__locals39.GetExtendToggle(8)
				};
				if (CS_0024_003C_003E8__locals39.ViewModel != null)
				{
					CS_0024_003C_003E8__locals39.Refresh(CS_0024_003C_003E8__locals39.ViewModel, isFastMode: true);
					MotorDecalLinkIpViewModel currentIpViewModel = CS_0024_003C_003E8__locals39.ViewModel.GetCurrentIpViewModel();
					if (currentIpViewModel != null)
					{
						CS_0024_003C_003E8__locals39.RefreshStickerPreview(currentIpViewModel);
					}
				}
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MotorDecalLinkRewardViewDotItem, bool>? DotLayout;

	private MotorDecalLinkMainViewModel? ViewModel;

	private List<bool> DotDataList = new List<bool>();

	private GenericScrollViewNew<MotorDecalLinkQuestItem, MotorDecalLinkQuestViewModel>? QuestScrollView;

	private int ActivityId;

	private int? CurrentIpId = 0;

	private List<UUIExtendToggle?> DecalToggleList = new List<UUIExtendToggle>();

	private int SelectedDecalIndex;

	private LevelSequencePlayer? StickerRootSeqPlayer;

	private LevelSequencePlayer? ViewRootSeqPlayer;

	private UUIInturnAnimController? QuestAnimController;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIExtendToggle)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, (Action)(() =>
			{
				OnClickMoveBtn(-1);
			})),
			(2, (Action)(() =>
			{
				OnClickMoveBtn(1);
			})),
			(6, (Action<EToggleState>)((EToggleState _) =>
			{
				OnDecalToggleStateChanged(0);
			})),
			(8, (Action<EToggleState>)((EToggleState _) =>
			{
				OnDecalToggleStateChanged(1);
			}))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if ((sequenceName == "Sle" && eventName == "On") || (sequenceName == "Change" && eventName == "On"))
		{
			MotorDecalLinkIpViewModel motorDecalLinkIpViewModel = ViewModel?.GetCurrentIpViewModel();
			if (motorDecalLinkIpViewModel != null)
			{
				RefreshStickerPreview(motorDecalLinkIpViewModel);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityViewRefreshCurrent, OnActivityRefresh);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActivityViewRefreshCurrent, (Delegate)new Action<int>(OnActivityRefresh));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnActivityRefresh));
	}

	private void OnActivityRefresh(int eventActivityId)
	{
		if (eventActivityId == ActivityId && ViewModel != null)
		{
			Refresh(ViewModel, isFastMode: true);
		}
	}

	private MotorDecalLinkQuestItem QuestItemProxyCreate()
	{
		return new MotorDecalLinkQuestItem();
	}

	private MotorDecalLinkRewardViewDotItem CreateDotItem()
	{
		return new MotorDecalLinkRewardViewDotItem();
	}

	private void OnDecalToggleStateChanged(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SelectedDecalIndex = index;
		for (int i = 0; i < DecalToggleList.Count; i++)
		{
			if (i != index)
			{
				UUIExtendToggle? val = DecalToggleList[i];
				if (val != null)
				{
					val.SetToggleState((EToggleState)0, false, false, false);
				}
			}
		}
		ViewRootSeqPlayer?.PlayLevelSequenceByName("Sle");
	}

	public void Refresh(MotorDecalLinkMainViewModel viewModel, bool isFastMode)
	{
		RefreshDotItem(viewModel);
		MotorDecalLinkIpViewModel currentIpViewModel = viewModel.GetCurrentIpViewModel();
		if (currentIpViewModel == null)
		{
			return;
		}
		UUITexture texture = GetTexture(5);
		string nameLogoPath = currentIpViewModel.GetNameLogoPath();
		SetTextureByPath(nameLogoPath, texture);
		MotorDecalLinkUtil.Debug("Reward Logo", ("nameLogoPath", (object)nameLogoPath));
		RefreshDecal(currentIpViewModel, isFastMode);
		List<MotorDecalLinkQuestViewModel> questViewModelList = currentIpViewModel.QuestViewModelList;
		QuestScrollView?.RefreshByData(questViewModelList, () =>
		{
			UUIInturnAnimController? questAnimController = QuestAnimController;
			if (questAnimController != null)
			{
				questAnimController.Play("", -1, false);
			}
		});
	}

	private void RefreshDecal(MotorDecalLinkIpViewModel ip, bool isFastMode)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		if (ip.IpId == CurrentIpId)
		{
			return;
		}
		CurrentIpId = ip.IpId;
		List<string> decalTexturePaths = ip.DecalTexturePaths;
		bool flag = decalTexturePaths.Count >= 1;
		bool flag2 = decalTexturePaths.Count >= 2;
		string text = ((decalTexturePaths.Count > 0) ? (decalTexturePaths[0] ?? "") : "");
		string path = ((decalTexturePaths.Count >= 2) ? (decalTexturePaths[1] ?? "") : "");
		UUIExtendToggle? val = DecalToggleList[0];
		if (val != null)
		{
			((ULGUIBehaviour)val).RootUIComp.Get().SetUIActive(flag);
		}
		if (flag && !string.IsNullOrEmpty(text))
		{
			UUITexture? texture = GetTexture(7);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			SetTextureByPath(text, GetTexture(7));
		}
		else
		{
			UUITexture? texture2 = GetTexture(7);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
		UUIExtendToggle? val2 = DecalToggleList[1];
		if (val2 != null)
		{
			((ULGUIBehaviour)val2).RootUIComp.Get().SetUIActive(flag2);
		}
		if (flag2)
		{
			UUITexture? texture3 = GetTexture(9);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(true);
			}
			SetTextureByPath(path, GetTexture(9));
		}
		else
		{
			UUITexture? texture4 = GetTexture(9);
			if (texture4 != null)
			{
				((UUIItem)texture4).SetUIActive(false);
			}
		}
		if (decalTexturePaths.Count >= 1)
		{
			UUIExtendToggle? val3 = DecalToggleList[0];
			if (val3 != null)
			{
				val3.SetToggleState((EToggleState)1, false, false, false);
			}
			UUIExtendToggle? val4 = DecalToggleList[1];
			if (val4 != null)
			{
				val4.SetToggleState((EToggleState)0, false, false, false);
			}
			SelectedDecalIndex = 0;
		}
		if (!isFastMode)
		{
			StickerRootSeqPlayer?.PlayLevelSequenceByName("Sle");
			ViewRootSeqPlayer?.PlayLevelSequenceByName("Change");
		}
	}

	private void RefreshStickerPreview(MotorDecalLinkIpViewModel ip)
	{
		string text = ((SelectedDecalIndex >= 0 && SelectedDecalIndex < ip.DecalPreviewPaths.Count) ? ip.DecalPreviewPaths[SelectedDecalIndex] : "");
		UUITexture texture = GetTexture(12);
		MotorDecalLinkUtil.Debug("Reward 贴纸预览", ("path", (object)text));
		if (!string.IsNullOrEmpty(text) && texture != null)
		{
			SetTextureByPath(text, texture);
		}
	}

	private void RefreshDotItem(MotorDecalLinkMainViewModel viewModel)
	{
		if (DotLayout == null)
		{
			return;
		}
		int count = viewModel.IpList.Count;
		if (DotDataList.Count != count)
		{
			DotDataList.Clear();
			for (int i = 0; i < count; i++)
			{
				DotDataList.Add(item: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			DotDataList[j] = j == viewModel.CurrentIpIndex;
		}
		DotLayout.RefreshByData(DotDataList);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickMoveBtn(int delta)
	{
		if (ViewModel != null)
		{
			ViewModel.MoveSelectIpIndex(delta);
			Refresh(ViewModel, isFastMode: false);
		}
	}
}
