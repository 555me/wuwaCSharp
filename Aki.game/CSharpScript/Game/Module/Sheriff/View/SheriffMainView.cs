using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Sheriff.View.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EDefine
	{
		public const int Caption = 0;

		public const int Content = 1;

		public const int BtnTips = 2;

		public const int DialogItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMainView sheriffMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AUIBaseActor? rootActor = sheriffMainView.RootActor;
					TsUiBlur uiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
					sheriffMainView.DialogPanel = new SheriffMainDialogPanel(uiBlur);
					UniTask val = sheriffMainView.DialogPanel.CreateByActorAsync(((UActorComponent)sheriffMainView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	protected SheriffMainDialogPanel DialogPanel;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	protected PopupCaptionItem CaptionItem;

	protected SheriffMainProxy Proxy;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnTips));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		int gameplayId = (int)OpenParam;
		Proxy = new SheriffMainProxy(gameplayId);
		Proxy.InitData();
		Proxy.InitGameDataOnBegin();
		Proxy.OnClueRecordsCallback = OnClueRecordsCallback;
		Proxy.OnAnalysisClueEndCallback = OnAnalysisClueEndCallback;
		Proxy.OnBackFromDetailClueCallback = OnBackFromDetailClueCallback;
		Proxy.OnCheckClueDetailCallback = OnCheckClueDetailCallback;
		Proxy.OnConclusionInfoCallback = OnConclusionInfoCallback;
		Proxy.OnGameplayAllEndCallback = OnGameplayAllEndCallback;
		Proxy.OnClickedReplayDialog = OnClickedReplayDialog;
		Proxy.OnRefreshHintButton = OnRefreshHintButton;
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		CaptionItem.SetHelpBtnActive(state: false);
		TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SheriffMainView);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RefreshDialogBeforeSelectClue();
		TabViewComponent?.ToggleCallBack(TabDataList[0], EUiTabViewName.SheriffMainSelectCluePanel, null, Proxy);
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
	}

	protected void RefreshDialogBeforeSelectClue()
	{
		List<string> beforeDialogStateId = Proxy.GetBeforeDialogStateId();
		DialogPanel.SetUiActive(beforeDialogStateId.Count > 0);
		DialogPanel.Refresh(beforeDialogStateId);
	}

	protected void RefreshHintButton(bool isCurIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Proxy.CheckNeedHintButton();
		bool flag2 = isCurIndex & flag;
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(flag2);
		if (flag2)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("ClueNotice");
		}
	}

	private void OnClueRecordsCallback()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetUiActive(visibility: false);
		TabViewComponent?.ToggleCallBack(TabDataList[1], EUiTabViewName.SheriffMainAnalysisCluePanel, null, Proxy);
	}

	private void OnAnalysisClueEndCallback(bool isSuccess)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetUiActive(visibility: true);
		RefreshHintButton(isCurIndex: true);
		if (isSuccess)
		{
			RefreshDialogBeforeSelectClue();
		}
		TabViewComponent?.ToggleCallBack(TabDataList[0], EUiTabViewName.SheriffMainSelectCluePanel, null, Proxy);
	}

	private void OnBackFromDetailClueCallback()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetUiActive(visibility: true);
		TabViewComponent?.ToggleCallBack(TabDataList[0], EUiTabViewName.SheriffMainSelectCluePanel, null, Proxy);
	}

	private void OnCheckClueDetailCallback()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetUiActive(visibility: false);
		TabViewComponent?.ToggleCallBack(TabDataList[2], EUiTabViewName.SheriffMainClueDetailPanel, null, Proxy);
	}

	private void OnConclusionInfoCallback()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetUiActive(visibility: false);
		TabViewComponent?.ToggleCallBack(TabDataList[3], EUiTabViewName.SheriffMainConclusionPanel, null, Proxy);
	}

	private void OnGameplayAllEndCallback()
	{
		CloseMe();
	}

	private void OnClickedReplayDialog()
	{
		RefreshDialogBeforeSelectClue();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return TabViewComponent?.GetCurrentTabView()?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void OnClickBtnTips()
	{
		Proxy.SetNeedHintToggle(needHintToggle: true);
		Proxy.RefreshHintToggleState();
	}

	private void OnClickedClose()
	{
		if (Proxy.GetCurQuestionIndex() == 0)
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SheriffCloseConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseMe();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnRefreshHintButton(bool isCurIndex)
	{
		RefreshHintButton(isCurIndex);
	}
}
