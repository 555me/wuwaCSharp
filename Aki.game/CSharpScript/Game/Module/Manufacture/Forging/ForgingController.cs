using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging;

public class ForgingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendForgeInfoRequestAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ForgingController forgingController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ForgeInfoRequest val = ForgeInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)24509, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendForgeInfoRequestAsync_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ForgeInfoResponse val3 = (ForgeInfoResponse)val2.GetResult();
				if ((int)val3.Code == 0)
				{
					ForgingModel.Instance.SaveLimitRefreshTime(val3.LimitRefreshTime);
					forgingController.UpdateForgingDataCore(val3);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 16936, null, showToScreen: true, isShowErrorCode: false);
					if (UiManager.Instance.IsViewShow(EUiViewName.ForgingRootView))
					{
						UiManager.Instance.CloseView(EUiViewName.ForgingRootView);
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

	public const string ENTER_AUDIO_ID = "play_ui_fx_spl_gen_page_open";

	public const string LEAVE_AUDIO_ID = "play_ui_fx_spl_gen_page_close";

	public const string SUCCESS_AUDIO_ID = "play_ui_fx_spl_gen_robot_success_vo";

	private TimerHandle? ForgingDisplayTimerId;

	private Action? OnWorkingDisplayFinished;

	private Action? OnFailDisplayFinished;

	private int? CurrentInteractionEntityId = 0;

	private bool SendForgeInfoRequestFlag;

	private static ForgingController? _Instance;

	public int ForgingCostId => ConfigCommonParamById.GetIntConfig("ForgingCost") ?? (-1);

	public static ForgingController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearCurrentInteractionEntityDisplay();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearCurrentInteractionEntityDisplay();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, UpdateHelpRoleItemDataList);
		EventSystem.Instance.Add(EEventName.SwitchViewType, (Delegate)new Action<CSharpScript.Game.Module.Manufacture.Common.EViewType>(SwitchViewType));
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveRole, (Delegate)new Action<int>(UpdateHelpRoleItemDataList));
		EventSystem.Instance.Remove(EEventName.SwitchViewType, (Delegate)new Action<CSharpScript.Game.Module.Manufacture.Common.EViewType>(SwitchViewType));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
	}

	private void LoadNewList()
	{
		ForgingModel.Instance.CreateForgingDataList();
		SendForgeInfoRequest();
	}

	private void SwitchViewType(CSharpScript.Game.Module.Manufacture.Common.EViewType viewType)
	{
		if (CommonManager.Instance.GetCurrentSystem() == ESystemType.ForgingSystem)
		{
			switch (viewType)
			{
			case CSharpScript.Game.Module.Manufacture.Common.EViewType.RoleViewType:
				ForgingModel.Instance.CurrentForgingViewType = EForgingViewType.ForgingRoleType;
				break;
			case CSharpScript.Game.Module.Manufacture.Common.EViewType.ManufactureViewType:
				ForgingModel.Instance.CurrentForgingViewType = EForgingViewType.ForgingType;
				break;
			}
		}
	}

	private static void UpdateHelpRoleItemDataList(int i)
	{
		ForgingModel.Instance.UpdateHelpRoleItemDataList();
	}

	public void RegisterCurrentInteractionEntity()
	{
		CurrentInteractionEntityId = InteractionModel.Instance.CurrentInteractEntityId;
	}

	public void ClearCurrentInteractionEntityDisplay()
	{
		if (CurrentInteractionEntityId.HasValue)
		{
			ClearForgingDisplay();
			CurrentInteractionEntityId = null;
		}
	}

	private void UpdateForgingDataCore(ForgeInfoResponse? response)
	{
		ForgingModel.Instance.UpdateForgingDataList((IList<OneForgeInfo>)response.ForgeInfoList);
		ForgingModel.Instance.UpdateForgingByServerConfig((IList<OneForgeInfo>)response.ForgeInfoList);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28473, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			ForgeItemInfoUpdateNotify val = (ForgeItemInfoUpdateNotify)msg;
			ForgingModel instance = ForgingModel.Instance;
			bool flag = false;
			foreach (OneForgeInfo forgeInfo in val.ForgeInfoList)
			{
				int id = forgeInfo.Id;
				IWeaponForgingData forgingDataById = instance.GetForgingDataById(id);
				if (forgingDataById != null && forgingDataById.IsUnlock <= 0)
				{
					forgingDataById.IsNew = true;
					forgingDataById.IsUnlock = 1;
					NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.ForgingLevelKey, id);
					flag = true;
				}
			}
			if (flag)
			{
				GenericPromptController.Instance.ShowPromptByCode("FormulaLearned");
			}
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28473);
	}

	public void SendForgeInfoRequest()
	{
		if (SendForgeInfoRequestFlag)
		{
			return;
		}
		SendForgeInfoRequestFlag = true;
		ForgeInfoRequest val = ForgeInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)24509, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			ForgeInfoResponse val2 = (ForgeInfoResponse)msg;
			SendForgeInfoRequestFlag = false;
			if ((int)val2.Code == 0)
			{
				ForgingModel.Instance.SaveLimitRefreshTime(val2.LimitRefreshTime);
				UpdateForgingDataCore(val2);
				EventSystem.Instance.Emit(EEventName.GetForgingData);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 16936, null, showToScreen: true, isShowErrorCode: false);
				if (UiManager.Instance.IsViewShow(EUiViewName.ForgingRootView))
				{
					UiManager.Instance.CloseView(EUiViewName.ForgingRootView);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendForgeInfoRequestAsync_003Ed__23))]
	public UniTask SendForgeInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendForgeInfoRequestAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendForgeInfoRequestAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendForgeItemRequest(int id, int roleId, int forgingCount)
	{
		ForgeItemRequest val = ForgeItemRequest.Create();
		val.Id = id;
		val.RoleId = roleId;
		val.Count = forgingCount;
		val.InteractEntityId = ForgingModel.Instance.CurrentInteractCreatureDataLongId.Value;
		Net.Instance.Call((ERequestMessageId)29192, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			ForgeItemResponse val2 = (ForgeItemResponse)msg;
			if ((int)val2.Code == 0)
			{
				IWeaponForgingData forgingDataById = ForgingModel.Instance.GetForgingDataById(val2.Id);
				if (forgingDataById != null)
				{
					forgingDataById.LastRoleId = val2.RoleId;
				}
				RepeatedField<SingleItemInfo> itemInfos = val2.ItemInfos;
				if (val2.ExtraItemInfos.Count != 0)
				{
					itemInfos.AddRange((IEnumerable<SingleItemInfo>)val2.ExtraItemInfos);
				}
				List<RewardItemData> list = new List<RewardItemData>();
				foreach (SingleItemInfo item2 in itemInfos)
				{
					int itemId = item2.ItemId;
					int count = 1;
					for (int i = 0; i < item2.ItemNum; i++)
					{
						RewardItemData item = new RewardItemData(itemId, count);
						list.Add(item);
					}
				}
				PlayForgingAudio("play_ui_fx_spl_gen_robot_success_vo");
				ItemRewardController.Instance.OpenCompositeRewardView(2003, isSuccess: true, list);
				ForgingModel.Instance.UpdateForgingItemList((IList<SingleItemInfo>)itemInfos);
				EventSystem.Instance.Emit(EEventName.ForgingSuccess);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.ForgingFail);
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 28144);
			}
		}), 0);
	}

	public void SendForgeFormulaUnlockRequest(int formulaId)
	{
		ForgeFormulaUnlockRequest val = ForgeFormulaUnlockRequest.Create();
		val.Id = formulaId;
		Net.Instance.Call((ERequestMessageId)27010, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			ForgeFormulaUnlockResponse val2 = (ForgeFormulaUnlockResponse)msg;
			if ((int)val2.Code == 0)
			{
				Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(formulaId);
				ForgingConfig instance = ForgingConfig.Instance;
				ForgeFormula value = forgeFormulaById.Value;
				string localText = instance.GetLocalText(value.Name);
				GenericPromptController.Instance.ShowPromptByCode("ComposeStudy", localText);
				EventSystem.Instance.Emit(EEventName.UpdateForgingFormula);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 25426);
			}
		}), 0);
	}

	public bool CheckIsBuff(int roleId, int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(id).Value;
		return Array.IndexOf(value.RoleList(), roleId) >= 0;
	}

	public bool CheckIsBuffEx(int roleId, int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(itemId).Value;
		int[] array = value.RoleList();
		if (Array.IndexOf(array, roleId) >= 0)
		{
			return false;
		}
		foreach (int roleId2 in RoleModel.Instance.GetRoleIdList())
		{
			if (Array.IndexOf(array, roleId2) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxCreateCount(int itemId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(itemId);
		ForgeFormula value = forgeFormulaById.Value;
		return DoGetMaxCreateCount(value.ConsumeItems(), ConfigCommonParamById.GetIntConfig("MaxForgingCount").Value);
	}

	private int DoGetMaxCreateCount(IList<OneItemConfig> itemMap, int limitCount)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int num = limitCount;
		foreach (OneItemConfig item in itemMap)
		{
			OneItemConfig current = item;
			int count = current.Count;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(current.ItemId);
			if (count > itemCountByConfigId)
			{
				return 0;
			}
			int num2 = itemCountByConfigId / count;
			num = ((num < num2) ? num : num2);
		}
		return num;
	}

	public string GetForgingInfoText(int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		RoleInfo value = roleConfig.Value;
		IReadOnlyList<Skill>? skillList = instance.GetSkillList(value.SkillId);
		string result = "";
		foreach (Skill item in skillList)
		{
			Skill current = item;
			if (current.LeftSkillEffect != 0)
			{
				result = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(current.SkillDescribe, (string)null), current.SkillDetailNum());
			}
		}
		return result;
	}

	public bool CheckCanForging(int id)
	{
		return ForgingModel.Instance.CheckCanForging(id);
	}

	public bool CheckCanUnlock(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(id);
		InventoryModel instance = InventoryModel.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		return instance.GetItemCountByConfigId(value.FormulaItemId) != 0;
	}

	public bool CheckCanForgingOrCanUnlock(int id)
	{
		if (ForgingModel.Instance.GetForgingDataById(id).IsUnlock > 0)
		{
			return CheckCanForging(id);
		}
		return CheckCanUnlock(id);
	}

	public string GetForgingText(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(id);
		ForgingConfig instance = ForgingConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		return instance.GetLocalText(value.Name);
	}

	public int GetForgingId(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(id).Value;
		return value.ItemId;
	}

	public List<ISingleItemInfo> GetForgingMaterialList(int itemId)
	{
		return ForgingModel.Instance.GetForgingMaterialList(itemId);
	}

	public List<ICommonRoleItemData> GetHelpRoleItemDataList(int itemId)
	{
		return ForgingModel.Instance.GetHelpRoleItemDataList(itemId);
	}

	public bool CheckShowRoleView()
	{
		return true;
	}

	public int GetCurrentRoleId()
	{
		return ForgingModel.Instance.CurrentForgingRoleId;
	}

	public void SetCurrentRoleId(int roleId)
	{
		ForgingModel.Instance.CurrentForgingRoleId = roleId;
	}

	public void SendManufacture(int itemId, int count)
	{
		if (!CheckCanForging(itemId))
		{
			PlayForgingFailDisplay(PlayForgingLoopDisplay);
		}
		else
		{
			SendForgeItemRequest(itemId, GetCurrentRoleId(), count);
		}
	}

	public int GetForgingRoleId(int itemId)
	{
		return ForgingModel.Instance.GetForgingRoleId(itemId);
	}

	public List<ICommonPopItemData>? GetForgingItemList()
	{
		return ForgingModel.Instance.GetForgingItemList();
	}

	public void PlayForgingEnterDisplay(Action? onFinished = null)
	{
		ClearForgingDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent != null)
		{
			PlayForgingAudio("play_ui_fx_spl_gen_page_open");
			int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.进入"];
			currentEntityTagComponent.AddTag(value);
		}
	}

	public void PlayForgingLoopDisplay()
	{
		ClearForgingDisplay();
		GetCurrentEntityTagComponent()?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.循环"]);
	}

	public bool PlayForgingWorkingDisplay(Action? onFinished = null)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		ClearForgingDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OnBeginPlayForgingWorkingDisplay);
		int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.工作中"];
		currentEntityTagComponent.AddTag(value);
		OnWorkingDisplayFinished = onFinished;
		ForgingDisplayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EventSystem.Instance.Emit(EEventName.OnPlayForgingWorkingDisplayFinished);
			if (OnWorkingDisplayFinished != null)
			{
				OnWorkingDisplayFinished();
			}
		}), 2000f, (Stat)null, (string)null, true, 1f);
		return true;
	}

	public void PlayForgingFlow(PlayFlow? playFlow, EPlotLowLevelPosition position = EPlotLowLevelPosition.Center)
	{
		if (playFlow != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", playFlow.FlowListName);
			buffer[1] = ("StateId", playFlow.StateId);
			buffer[2] = ("FlowId", playFlow.FlowId);
			instance.Info((ELogModule)86, (ELogAuthor)65, "[PlayForgingFlow]播放D级剧情", (ReadOnlySpan<(string, object)>)buffer);
			UiParam uiParam = new UiParam
			{
				ViewName = EUiViewName.ForgingRootView,
				Position = position,
				TextWidth = EPlotTextWidthType.Short
			};
			FlowController.Instance.StartFlowForView(playFlow.FlowListName, playFlow.StateId, playFlow.FlowId, uiParam);
		}
	}

	private void PlayForgingAudio(string audioId, PlayResult? result = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable audioPath = AudioConfig.Instance.GetAudioPath(audioId);
		if (audioPath.HasValue)
		{
			AudioController instance = AudioController.Instance;
			Audio value = audioPath.Value;
			instance.PostEventByUi(value.Path, result, (int?)null, (FOnAkPostEventCallback)null);
		}
	}

	public void PlayLeaveForgingAudio()
	{
		PlayForgingAudio("play_ui_fx_spl_gen_page_close");
	}

	public void PlayForgingFailDisplay(Action? onFinished = null)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		ClearForgingDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return;
		}
		PlayFlow composeFailFlow = ComposeModel.Instance.ComposeFailFlow;
		PlayForgingFlow(composeFailFlow);
		int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"];
		currentEntityTagComponent.AddTag(value);
		OnFailDisplayFinished = onFinished;
		ForgingDisplayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (OnFailDisplayFinished != null)
			{
				OnFailDisplayFinished();
			}
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	public void ClearForgingDisplay()
	{
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent != null)
		{
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.工作中"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.循环"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.进入"]);
		}
		if (ForgingDisplayTimerId != null && TimerSystem.Instance.Has(ForgingDisplayTimerId))
		{
			TimerSystem.Instance.Remove(ForgingDisplayTimerId);
			ForgingDisplayTimerId = null;
		}
	}

	private LevelTagComponent? GetCurrentEntityTagComponent()
	{
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		if (!currentInteractEntityId.HasValue)
		{
			return null;
		}
		Entity val = EntitySystem.Instance.Get(currentInteractEntityId.Value);
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<LevelTagComponent>();
	}

	public static ForgingController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ForgingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ForgingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
