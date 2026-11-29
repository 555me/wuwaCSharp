using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityGamePlay.Drinks;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksGamePlayMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewCameraBehavior
{
	private static class EDefine
	{
		public const int CaptionItem = 0;

		public const int PanelRoleState = 1;

		public const int PanelTopStep = 2;

		public const int PanelMenu = 3;

		public const int BtnPrevious = 4;

		public const int PanelTasteState = 5;

		public const int PanelQTE = 6;

		public const int PanelAddType1 = 7;

		public const int PanelAddType2 = 8;

		public const int PanelBlackScreen = 9;

		public const int ItemBubble = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksGamePlayMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksGamePlayMainView CS_0024_003C_003E8__locals37 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals37.RegisterProxy();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals37.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals37.GetItem(0));
					CS_0024_003C_003E8__locals37.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals37.OnClickCloseButton);
					CS_0024_003C_003E8__locals37.CaptionItem.SetHelpBtnActive(state: true);
					CS_0024_003C_003E8__locals37.CaptionItem.SetHelpCallBack(() =>
					{
						CS_0024_003C_003E8__locals37.StopTickOnClickClose = true;
						HelpController.Instance.OpenHelpById(494);
					});
					CS_0024_003C_003E8__locals37.RoleStatePanel = new DrinksRoleStateItem();
					list.Add(CS_0024_003C_003E8__locals37.RoleStatePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals37.TopPanel = new DrinksTopStepPanel();
					list.Add(CS_0024_003C_003E8__locals37.TopPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(2)).GetOwner()));
					CS_0024_003C_003E8__locals37.MenuPanel = new DrinksMenuPanel();
					list.Add(CS_0024_003C_003E8__locals37.MenuPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals37.CurValuePanel = new DrinksCurrentStatePanel();
					list.Add(CS_0024_003C_003E8__locals37.CurValuePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals37.QTEPanel = new DrinksQTEPanel();
					list.Add(CS_0024_003C_003E8__locals37.QTEPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(6)).GetOwner()));
					CS_0024_003C_003E8__locals37.BubblePanel = new DrinksBubblePanel();
					list.Add(CS_0024_003C_003E8__locals37.BubblePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(7)).GetOwner()));
					CS_0024_003C_003E8__locals37.BubbleFlavorPanel = new DrinksFlavorBubblePanel();
					list.Add(CS_0024_003C_003E8__locals37.BubbleFlavorPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals37.DialogBubble = new DrinksDialogBubble();
					list.Add(CS_0024_003C_003E8__locals37.DialogBubble.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(10)).GetOwner()));
					CS_0024_003C_003E8__locals37.MaskPanel = new DrinksBlackMask();
					list.Add(CS_0024_003C_003E8__locals37.MaskPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(9)).GetOwner()));
					DrinksSceneController sceneController = DrinksModel.Instance.GetSceneController();
					list.Add(sceneController.InitOnGameStart());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals37.DialogBubble.SetUiActive(visibility: false);
				CS_0024_003C_003E8__locals37.MaskPanel.SetUiActive(visibility: false);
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

	private PopupCaptionItem CaptionItem;

	protected DrinksRoleStateItem RoleStatePanel;

	protected DrinksTopStepPanel TopPanel;

	protected DrinksMenuPanel MenuPanel;

	protected DrinksCurrentStatePanel CurValuePanel;

	protected DrinksQTEPanel QTEPanel;

	protected DrinksBubblePanel BubblePanel;

	protected DrinksFlavorBubblePanel BubbleFlavorPanel;

	protected DrinksDialogBubble DialogBubble;

	protected DrinksBlackMask MaskPanel;

	public bool NeedTickQTE;

	protected bool StopTickOnClickClose;

	protected LevelSequencePlayer? QTELevelSequence;

	protected bool NeedShowPlayer;

	protected string CurCameraName = "";

	protected bool HasInitCamera;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickedBack)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseHelp));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseHelp));
	}

	protected override void OnStart()
	{
		QTELevelSequence = new LevelSequencePlayer(RootItem);
		QTELevelSequence.BindSequenceCloseEvent(OnQTESequenceEnd);
		OnGameCurrentStepStart();
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		UiCameraModel.Instance.DisablePlayerActor();
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
	}

	protected override void OnBeforeDestroy()
	{
		if (NeedShowPlayer && DrinksModel.Instance.GameplayOpenWay == EDrinksGameplayOpenWay.FromEntityNPC)
		{
			UiCameraModel.Instance.EnablePlayerActor();
		}
		DrinksModel.Instance.RegisterProxy(isCreated: false);
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("DrinksGamePlayMainView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("DrinksGamePlayMainView");
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (!HasInitCamera)
		{
			CurCameraName = viewName.ToString();
			HasInitCamera = true;
			UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId, operationType);
		}
	}

	public void PushCamera(string cameraName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (cameraName != CurCameraName && HasInitCamera)
		{
			CurCameraName = cameraName;
			Nullable uiCameraMappingConfig = UiCameraConfig.Instance.GetUiCameraMappingConfig(cameraName);
			UiCameraModel instance = UiCameraModel.Instance;
			UiCameraMapping value = uiCameraMappingConfig.Value;
			instance.PushCameraHandleByHandleName(value.DefaultUiCameraSettingsName, blend: true, playSequence: true, "1001");
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
	}

	protected override void OnTick(float delta)
	{
		if (NeedTickQTE && !StopTickOnClickClose)
		{
			QTEPanel.OnTick(delta);
		}
	}

	protected void RegisterProxy()
	{
		DrinksModel instance = DrinksModel.Instance;
		instance.RegisterProxy(isCreated: true);
		instance.GetProxy().RegisterMainView(this);
	}

	public void OnGameCurrentStepStart()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem?.SetCloseBtnActive(state: true);
		CaptionItem?.SetHelpBtnActive(state: true);
		StopTickOnClickClose = false;
		RefreshButtonState();
		QTEPanel.SetUiActive(visibility: false);
		TopPanel.UpdateStep();
		CurValuePanel.UpdateStep();
		QTELevelSequence?.PlayLevelSequenceByName("RigthUIin");
		MenuPanel.UpdateOnStepStart();
		BubblePanel.UpdateState(isEnd: false);
		BubbleFlavorPanel.RefreshOnStart();
		if (DrinksModel.Instance.GetCurStep() < EDrinksPlayStep.Ornament)
		{
			PushCamera("DrinksGameplayView");
			return;
		}
		int roleId = DrinksModel.Instance.GetRoleId();
		Nullable inviteConfigByRole = DrinksConfig.Instance.GetInviteConfigByRole(roleId);
		DrinksRoleInvite value = inviteConfigByRole.Value;
		PushCamera(value.OrnamentCamera);
	}

	public void OnGameCurrentStepEnd()
	{
		RefreshButtonState(isEnd: true);
		TopPanel.UpdateStepItem();
		BubblePanel.HideBubble();
	}

	public void OnDrinkBaseSelected(int drinkId, bool isEnd)
	{
		TopPanel?.UpdateStepItem();
		BubblePanel.UpdateState(isEnd);
		CurValuePanel?.OnDrinkSelected(drinkId);
	}

	public void OnBatchingSelected(HashSet<int> batchingSet, bool isEnd)
	{
		TopPanel?.UpdateStepItem();
		if (isEnd && batchingSet.Count > 0)
		{
			MenuPanel?.SetRaycastOnStepEnd();
		}
		BubblePanel.UpdateState(isEnd);
		CurValuePanel?.OnBatchingSelected(batchingSet);
	}

	public void OnNoBatchingConfirm()
	{
		MenuPanel?.SetRaycastOnStepEnd();
	}

	public void OnOrnamentSelected(bool isEnd)
	{
		if (isEnd)
		{
			MenuPanel?.SetRaycastOnStepEnd();
		}
		RoleStatePanel?.RefreshCurState();
		TopPanel?.UpdateStepItem();
	}

	public void OnEnterDrinkBaseQTE()
	{
		RefreshButtonState(isEnd: true);
		DialogBubble.DeactivateBubble(force: true);
		MenuPanel?.SetRaycastOnStepEnd();
		QTELevelSequence?.PlayLevelSequenceByName("RigthUIout");
		QTEPanel.StartQTE();
		BubblePanel.HideBubble();
	}

	public void UpdateRoleRequire()
	{
		RoleStatePanel?.RefreshCurState();
	}

	public void UpdateFlavorBubble()
	{
		RefreshButtonState(isEnd: true);
		DialogBubble.DeactivateBubble(force: true);
		CurValuePanel.RefreshOnEnterSeq();
		if (DrinksModel.Instance.GetCurStep() > EDrinksPlayStep.Drink2)
		{
			MenuPanel?.SetRaycastOnStepEnd();
			QTELevelSequence?.PlayLevelSequenceByName("RigthUIout");
		}
		BubblePanel.HideBubble();
		BubbleFlavorPanel.Refresh();
	}

	public void ActivateDialogBubble(string config, bool isLike)
	{
		DialogBubble.ActivateBubble(config, isLike);
	}

	public void DeactivateDialogBubble()
	{
		DialogBubble.DeactivateBubble(force: true);
	}

	public int ShowBackMask(EDrinksPlayStep curStep)
	{
		return MaskPanel.ShowBackMask(curStep);
	}

	protected void RefreshButtonState(bool isEnd = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DrinksModel.Instance.GetCurStep() != EDrinksPlayStep.Drink1;
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && !isEnd);
			}
		}
	}

	public void SetNeedTickQTE(bool value)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		NeedTickQTE = value;
		if (value)
		{
			QTELevelSequence?.PlayLevelSequenceByName("Qtein");
			return;
		}
		LevelSequencePlayer? qTELevelSequence = QTELevelSequence;
		if (qTELevelSequence != null && qTELevelSequence.IsPlayingSequence("Qtein"))
		{
			QTELevelSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			QTELevelSequence?.PlayLevelSequenceByName("Qteout");
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	public void SetShakeCamera(ACameraActor camera)
	{
		UiCameraController.Instance.DeepCopyCamera(camera);
		CameraController.Instance.SetViewTarget((AActor?)(object)UiCameraModel.Instance.UiCamera?.GetCameraActor(), "DrinksGameplayView", 0f, (EViewTargetBlendFunction)0);
	}

	public void HideCaptionClose()
	{
		CaptionItem?.SetCloseBtnActive(state: false);
		CaptionItem?.SetHelpBtnActive(state: false);
	}

	private void OnClickCloseButton()
	{
		StopTickOnClickClose = true;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DrinkCloseConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[0] = () =>
		{
			StopTickOnClickClose = false;
		};
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			NeedTickQTE = false;
			DrinksModel.Instance.RestartGame();
			EventSystem.Instance.Emit(EEventName.NotifyGuideBreakFocus);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			DrinksSceneController sceneController = DrinksModel.Instance.GetSceneController();
			if (DrinksModel.Instance.GameplayOpenWay == EDrinksGameplayOpenWay.FromEntityNPC)
			{
				sceneController.ShowNpc();
			}
			sceneController.Destroy(force: true);
			NeedShowPlayer = true;
			CloseMe();
			if (DrinksModel.Instance.GameplayIsMainQuest)
			{
				DrinksModel.Instance.HideMainQuestNpcByEntityId();
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedBack()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DrinkPrevConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			DrinksModel.Instance.BackToPrevStep();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		EventSystem.Instance.Emit(EEventName.NotifyGuideBreakFocus);
	}

	private void OnQTESequenceEnd(string seqName)
	{
		if (seqName == "RigthUIout")
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksGameplayView, show: false);
		}
		else if (seqName == "Qteout")
		{
			QTEPanel.OnFadeSequenceEnd();
		}
	}

	public void OnFinishMixing()
	{
		DeactivateDialogBubble();
		SetUiActive(visibility: false);
	}

	public void OnFinishMixingEnd()
	{
		DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
		DrinksShowInfo param = new DrinksShowInfo
		{
			Data = currentPlayData,
			RoleId = DrinksModel.Instance.GetRoleId(),
			IsGamePlay = true
		};
		UiManager.Instance.OpenView(EUiViewName.DrinksShowView, param, (bool _, int _) =>
		{
			NeedShowPlayer = false;
			CloseMe();
		});
	}

	private void OnCloseHelp(EUiViewName viewName, int viewId)
	{
		if (!(viewName.ToString() != EUiViewName.HelpView.ToString()))
		{
			StopTickOnClickClose = false;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Ornament")
		{
			int num = (int)float.Parse(configParams[1]);
			if (num == 0)
			{
				return null;
			}
			UUIItem val = MenuPanel.GuideGetOrnamentItem(num);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
