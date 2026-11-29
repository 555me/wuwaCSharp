using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.FishingQte;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

[Controller(0)]
public class FishingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenDockyardCageView_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int configId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					DockyardCageViewModel param = new DockyardCageViewModel
					{
						ConfigId = configId
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DockyardCageView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenDockyardCageView_003Ed__4>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestFishingPointInfo_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public int sceneId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					FishingPointInfoRequest val = FishingPointInfoRequest.Create();
					val.Id = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29338, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestFishingPointInfo_003Ed__41>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FishingPointInfoResponse val3 = (FishingPointInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15931);
					}
					else if (val3.FishPointInfo != null)
					{
						FishingModel.Instance.RefreshFishingPointData(sceneId, val3.FishPointInfo);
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

	private const int FISHING_SHIP_DEAD_TIME = 1300;

	private string RoleTechAudioHandle = "";

	private static FishingController? _Instance;

	public static FishingController Instance => _Instance;

	public void OpenDockyardView()
	{
		DockyardViewModel param = new DockyardViewModel();
		UiManager.Instance.OpenView(EUiViewName.DockyardView, param);
	}

	public void OpenDockyardWareHouseView(bool inGameplayFlow = false)
	{
		DockyardWareHouseViewModel dockyardWareHouseViewModel = new DockyardWareHouseViewModel();
		dockyardWareHouseViewModel.InGameplayFlow = inGameplayFlow;
		UiManager.Instance.OpenView(EUiViewName.DockyardWareHouseView, dockyardWareHouseViewModel);
	}

	[AsyncStateMachine(typeof(_003COpenDockyardCageView_003Ed__4))]
	public UniTask OpenDockyardCageView(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDockyardCageView_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDockyardCageView_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenDockyardInteractView(int configId, int actionIncId)
	{
		DockyardInteractViewModel dockyardInteractViewModel = new DockyardInteractViewModel();
		dockyardInteractViewModel.ConfigId = configId;
		dockyardInteractViewModel.ActionIncId = actionIncId;
		UiManager.Instance.OpenView(EUiViewName.DockyardInteractView, dockyardInteractViewModel);
	}

	public void OpenDockyardShopView(EDockyardShopTabType? tabType = null)
	{
		if (!FunctionModel.Instance.IsOpen(10077))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NotOpenFunction");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.DockyardShopMainView, tabType);
		}
	}

	public void OpenFishingTechRootView()
	{
		UiManager.Instance.OpenView(EUiViewName.FishingTechRootView);
	}

	public void OpenFishingHandBookView()
	{
		UiManager.Instance.OpenView(EUiViewName.FishingHandBookView);
	}

	public void OpenFishingQuestView()
	{
		UiManager.Instance.OpenView(EUiViewName.FishingQuestView);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.FishingQuestView, CanOpenQuestView, "FishingController.CanOpenFishingQuestView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.FishingHandBookView, CanOpenHandBookView, "FishingController.CanOpenHandBookView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.FishingTechRootView, CanOpenTechRootView, "FishingController.CanOpenTechRootView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.DockyardShopMainView, CanOpenDockyardShopView, "FishingController.CanOpenDockyardShopView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.FishingQuestView, CanOpenQuestView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.FishingHandBookView, CanOpenHandBookView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.FishingTechRootView, CanOpenTechRootView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.DockyardShopMainView, CanOpenDockyardShopView);
	}

	private bool CanOpenQuestView(EUiViewName viewName, object param)
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.FishingEntrust);
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NotOpenFunction");
		}
		return flag;
	}

	private bool CanOpenHandBookView(EUiViewName viewName, object param)
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.FishingHandBook);
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NotOpenFunction");
		}
		return flag;
	}

	private bool CanOpenTechRootView(EUiViewName viewName, object param)
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.FishingTech);
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NotOpenFunction");
		}
		return flag;
	}

	private bool CanOpenDockyardShopView(EUiViewName viewName, object param)
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.FishingItemDelete);
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NotOpenFunction");
		}
		return flag;
	}

	public void FishingInputHandler(string actionName)
	{
		switch (actionName)
		{
		case "切换角色1":
			OpenDockyardView();
			break;
		case "切换角色2":
			OpenFishingQuestView();
			break;
		case "切换角色3":
			OpenFishingTechRootView();
			break;
		case "切换角色4":
			OpenFishingHandBookView();
			break;
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, RequestFishingInfo);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, RequestFishingInfo);
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, ShowFishingLevelUp);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseViewFinish);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(RequestFishingInfo));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(RequestFishingInfo));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountRefresh, (Delegate)new Action<IProto_NormalItem, int, int>(ShowFishingLevelUp));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseViewFinish));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25690, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}));
		Net.Instance.Register((ENotifyMessageId)16813, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			FishingShipInfo shipInfo = ((FishingShipInfoUpdateNotify)msg).ShipInfo;
			if (shipInfo != null)
			{
				DockyardModel.Instance.UpdateDockyardData(shipInfo.CabinInfo);
				FishingModel.Instance.GetShipData().RefreshData(shipInfo);
				if (shipInfo.EntityId == 0L)
				{
					MapModel.Instance.RemoveFishingShipMarkAndCache();
				}
			}
		}));
		Net.Instance.Register((ENotifyMessageId)20407, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingNetCabinUpdateNotify val = (FishingNetCabinUpdateNotify)msg;
			DockyardModel.Instance.SetTrawlDataListFromServer((IEnumerable<FishingItemInfo>)val.NetCabinItems);
		}));
		Net.Instance.Register((ENotifyMessageId)21365, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingTechInfoUpdateNotify val = (FishingTechInfoUpdateNotify)msg;
			FishingModel.Instance.UpdateFishingTechData(val.TechInfo);
		}));
		Net.Instance.Register((ENotifyMessageId)19834, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingIllustratedInfoUpdateNotify val = (FishingIllustratedInfoUpdateNotify)msg;
			FishingModel.Instance.RefreshHandBookData(val.IllustratedInfo);
			FishingModel.Instance.FishingItemHandBookUnlockTraceList.AddRange((IEnumerable<int>)val.UnlockDetections);
		}));
		Net.Instance.Register((ENotifyMessageId)20821, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingIllustratedRewardInfoUpdateNotify val = (FishingIllustratedRewardInfoUpdateNotify)msg;
			FishingModel.Instance.RefreshHandBookDataReward(val.RewardInfo);
		}));
		Net.Instance.Register((ENotifyMessageId)17082, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingSceneFishCageInfoUpdateNotify val = (FishingSceneFishCageInfoUpdateNotify)msg;
			FishingModel.Instance.AddCageDataFromServer(val.SceneConfigId, val.Cage);
		}));
		Net.Instance.Register((ENotifyMessageId)29504, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SceneFishPointInfoUpdateNotify val = (SceneFishPointInfoUpdateNotify)msg;
			if (val.FishPoint != null)
			{
				if (val.IsRemove)
				{
					FishingModel.Instance.RemoveOneFishingPointData(val.SceneConfigId, val.FishPoint);
				}
				else
				{
					FishingModel.Instance.RefreshFishingPointData(val.SceneConfigId, val.FishPoint);
				}
			}
		}));
		Net.Instance.Register((ENotifyMessageId)20305, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SceneTempFishPointInfoUpdateNotify val = (SceneTempFishPointInfoUpdateNotify)msg;
			if (val.FishPoint != null)
			{
				if (val.IsRemove)
				{
					FishingModel.Instance.RemoveTempFishingPointData(val.FishPoint);
				}
				else
				{
					FishingModel.Instance.SetTempFishingPointData(val.SceneConfigId, val.FishPoint);
				}
				EventSystem.Instance.Emit(EEventName.OnRefreshTempFishingPointNum);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)16054, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}));
		Net.Instance.Register((ENotifyMessageId)26488, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingItemAddNotify val = (FishingItemAddNotify)msg;
			foreach (FishingItemInfo item in val.NetCabinItem)
			{
				DockyardModel.Instance.SetTrawlData(item);
			}
			foreach (FishingItemInfo item2 in val.TempCabinItem)
			{
				DockyardModel.Instance.SetWareHouseData(item2);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)16456, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingNoticeUpdateNotify val = (FishingNoticeUpdateNotify)msg;
			FishingModel.Instance.RoleTalkIds = new List<int>((IEnumerable<int>)val.NoticeIds);
		}));
		Net.Instance.Register((ENotifyMessageId)19574, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			HandInInfoUpdateNotify val = (HandInInfoUpdateNotify)msg;
			FishingModel.Instance.UpdateInteractData(val.HandInInfo);
		}));
		Net.Instance.Register((ENotifyMessageId)23147, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingEntrustUpdateNotify val = (FishingEntrustUpdateNotify)msg;
			if (FishingQuestModel.Instance.CurrentTraceEntrust != val.TraceEntrusts)
			{
				FishingQuestModel.Instance.CurrentTraceEntrust = val.TraceEntrusts;
				FishingQuestModel.Instance.TraceEntrust();
			}
			FishingQuestModel.Instance.EntrustRefreshCostRatio = val.EntrustRefreshRatio;
			FishingQuestModel.Instance.UpdateEntrusts(new Dictionary<int, FishingEntrustStatus>((IDictionary<int, FishingEntrustStatus>)val.Entrusts));
		}));
		Net.Instance.Register((ENotifyMessageId)28885, (Action<IMessage, CallbackStatus>)FishingBoatDieNotify);
		Net.Instance.Register((ENotifyMessageId)23114, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingPortUnlockNotify val = (FishingPortUnlockNotify)msg;
			FishingModel.Instance.UnlockPort.AddRange((IEnumerable<int>)val.UnlockPortId);
		}));
		Net.Instance.Register((ENotifyMessageId)17480, (Action<IMessage, CallbackStatus>)FishingGhostStateNotify);
		Net.Instance.Register((ENotifyMessageId)18812, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingSkinUnlockNotify val = (FishingSkinUnlockNotify)msg;
			FishingModel.Instance.UnlockShipSkin.AddRange((IEnumerable<int>)val.UnlockSkins);
		}));
		Net.Instance.Register((ENotifyMessageId)24474, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingPortUpdateNotify val = (FishingPortUpdateNotify)msg;
			FishingShipData shipData = FishingModel.Instance.GetShipData();
			shipData.SetLastPortId(val.LastPortId);
			shipData.SetIsInPortInternal(val.IsInPort);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25690);
		Net.Instance.UnRegister((ENotifyMessageId)16813);
		Net.Instance.UnRegister((ENotifyMessageId)20407);
		Net.Instance.UnRegister((ENotifyMessageId)21365);
		Net.Instance.UnRegister((ENotifyMessageId)19834);
		Net.Instance.UnRegister((ENotifyMessageId)20821);
		Net.Instance.UnRegister((ENotifyMessageId)17082);
		Net.Instance.UnRegister((ENotifyMessageId)29504);
		Net.Instance.UnRegister((ENotifyMessageId)16054);
		Net.Instance.UnRegister((ENotifyMessageId)26488);
		Net.Instance.UnRegister((ENotifyMessageId)16456);
		Net.Instance.UnRegister((ENotifyMessageId)19574);
		Net.Instance.UnRegister((ENotifyMessageId)23147);
		Net.Instance.UnRegister((ENotifyMessageId)28885);
		Net.Instance.UnRegister((ENotifyMessageId)23114);
		Net.Instance.UnRegister((ENotifyMessageId)17480);
		Net.Instance.UnRegister((ENotifyMessageId)18812);
	}

	private void FishingGhostStateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FishingGhostStateNotify val = (FishingGhostStateNotify)msg;
		Log.Instance.Info((ELogModule)262, (ELogAuthor)10, "幽灵船玩法状态通知", new ReadOnlySpan<(string, object)>(("是否开启", (object)val.Open)));
		if (val.Open)
		{
			UiManager.Instance.OpenView(EUiViewName.FishingWarningTips);
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.FishingWarningTips);
		}
	}

	private void FishingBoatDieNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		FishingBoatDieNotify data = (FishingBoatDieNotify)msg;
		FishingBoatDieNotify val = data;
		Vector position = ((val != null) ? val.Pos : null);
		if (position == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)49, "捕鱼船死亡时目标位置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num3) =>
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			FishingShipData shipData = FishingModel.Instance.GetShipData();
			EntityHandle? entityHandle = shipData.GetEntityHandle();
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<FishingBoatDeathComponent>() : null);
			}
			((FishingBoatDeathComponent)obj)?.ExecuteRevive();
			bool flag = shipData.IsShipDriving();
			FVectorDouble targetPosition = new FVectorDouble((double)position.X, (double)position.Y, (double)position.Z);
			Rotator rot = data.Rot;
			float num = ((rot != null) ? rot.Pitch : 0f);
			Rotator rot2 = data.Rot;
			float num2 = ((rot2 != null) ? rot2.Yaw : 0f);
			Rotator rot3 = data.Rot;
			Rotator targetRotation = Rotator.Create(num, num2, (rot3 != null) ? rot3.Roll : 0f);
			TransitionOptionPb val2 = TransitionOptionPb.Create();
			val2.TransitionType = (TransitionType)3;
			TransitionFlowPb val3 = TransitionFlowPb.Create();
			val3.FlowListName = "剧情_V2.1航海活动主线";
			val3.FlowId = 20;
			val3.StateId = 1;
			val2.TransitionFlow = val3;
			if (flag)
			{
				TeleportController.Instance.TeleportPlayerInVehicle(new ITeleportContextParam
				{
					ClientReason = "FishingBoatDie",
					TargetPosition = targetPosition,
					TargetRotation = (IRotator?)(object)targetRotation,
					ServerReason = (TeleportReason)10,
					Option = val2
				});
			}
			else
			{
				TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
				{
					ClientReason = "FishingBoatDie",
					TargetPosition = targetPosition,
					TargetRotation = (IRotator?)(object)targetRotation,
					ServerReason = (TeleportReason)10,
					Option = val2
				});
			}
		}), 1300f, (Stat)null, (string)null, true, 1f);
	}

	private void RequestFishingInfo(EFunctionType id, bool isOpen)
	{
		if (id != EFunctionType.Fishing || !isOpen)
		{
			return;
		}
		FishingInfoRequest val = FishingInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)21431, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FishingInfoResponse val2 = (FishingInfoResponse)msg;
			if (val2 != null)
			{
				DockyardModel.Instance.SetFishingShipData(val2.FishingInfo.ShipInfo);
				FishingQuestModel.Instance.CurrentTraceEntrust = val2.FishingInfo.TraceEntrusts;
				FishingQuestModel.Instance.TraceEntrust();
				FishingModel.Instance.RoleTalkIds = new List<int>((IEnumerable<int>)val2.FishingInfo.NoticeIds);
				FishingModel.Instance.UnlockPort = new List<int>((IEnumerable<int>)val2.FishingInfo.UnlockPortId);
				FishingModel.Instance.CurrentShipSkin = val2.FishingInfo.ShipInfo.SkinId;
				FishingModel.Instance.UnlockShipSkin = new List<int>((IEnumerable<int>)val2.FishingInfo.UnlockSkins);
				FishingQuestModel.Instance.UpdateEntrusts(new Dictionary<int, FishingEntrustStatus>((IDictionary<int, FishingEntrustStatus>)val2.FishingInfo.Entrusts));
				FishingModel.Instance.GetShipData().RefreshData(val2.FishingInfo.ShipInfo);
				FishingModel.Instance.SetFishingTechData((IEnumerable<FishingTechInfo>)val2.FishingInfo.FishingTech);
				FishingModel.Instance.SetCageDataMapFromServer(new Dictionary<int, SceneFishCageInfo>((IDictionary<int, SceneFishCageInfo>)val2.FishingInfo.SceneCages));
				FishingModel.Instance.SetInteractData((IEnumerable<HandInInfo>)val2.FishingInfo.HandInInfo);
				FishingModel.Instance.SetAllFishingPointData(new Dictionary<int, SceneFishPointInfo>((IDictionary<int, SceneFishPointInfo>)val2.FishingInfo.SceneFishPoints));
				FishingModel.Instance.SetHandBookData(val2.FishingInfo.IllustratedInfo);
				FishingQuestModel.Instance.EntrustRefreshCostRatio = val2.FishingInfo.EntrustRefreshRatio;
				EventSystem.Instance.Emit(EEventName.OnRefreshTempFishingPointNum);
			}
		}), 0);
	}

	private void ShowFishingLevelUp(IProto_NormalItem normalItem, int count, int lastCount)
	{
		if (normalItem.Id == FishingModel.Instance.FishingReputationItemId)
		{
			FishingLevelUpData fishingLevelUpData = new FishingLevelUpData(lastCount, count);
			FishingModel.Instance.SetFishingLevelUpInfo(fishingLevelUpData);
			UiManager.Instance.OpenView(EUiViewName.FishingLevelUpTips, fishingLevelUpData);
		}
	}

	private void OnCloseViewFinish(EUiViewName viewName, int i)
	{
		if (!(viewName != EUiViewName.DockyardWareHouseView) || !(viewName != EUiViewName.CommonRewardView))
		{
			FishingLevelUpData fishingLevelUpInfo = FishingModel.Instance.GetFishingLevelUpInfo();
			if (fishingLevelUpInfo != null && fishingLevelUpInfo.IsLevelUp())
			{
				TryOpenFishingLevelUpView();
			}
		}
	}

	private void TryOpenFishingLevelUpView()
	{
		if (CanOpenFishingLevelUpView())
		{
			FishingLevelUpData fishingLevelUpInfo = FishingModel.Instance.GetFishingLevelUpInfo();
			FishingModel.Instance.ClearLastFishingExp();
			UiManager.Instance.OpenView(EUiViewName.FishingLevelUpView, fishingLevelUpInfo);
		}
	}

	private bool CanOpenFishingLevelUpView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.BattleView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.FishingQuestView))
		{
			return FishingModel.Instance.IsInDock;
		}
		return false;
	}

	public void RequestMultiFishingIllustratedRewardRequest(int[] rewardIds)
	{
		MulFishingIllustratedRewardRequest val = MulFishingIllustratedRewardRequest.Create();
		val.RewardId.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)18171, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulFishingIllustratedRewardResponse val2 = (MulFishingIllustratedRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27658);
			}
		}), 0);
	}

	private void PrintRequestRightFishingDataListLog(List<FishingItemInfo> dataList, CabinType type)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (!DockyardModel.Instance.IsPrintLog)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (FishingItemInfo data in dataList)
		{
			stringBuilder.Append("\n");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(53, 5, stringBuilder2);
			handler.AppendLiteral("IcId: ");
			handler.AppendFormatted(data.IncrId);
			handler.AppendLiteral(", ItemId: ");
			handler.AppendFormatted(data.ItemId);
			handler.AppendLiteral(", RowIndex: ");
			handler.AppendFormatted(data.Pos.Y);
			handler.AppendLiteral(", ColumnIndex: ");
			handler.AppendFormatted(data.Pos.X);
			handler.AppendLiteral(", Rotate: ");
			handler.AppendFormatted<FishingItemRotate>(data.Rotate);
			stringBuilder2.Append(ref handler);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("请求类型", type);
		buffer[1] = ("背包道具信息", stringBuilder.ToString());
		instance.Info((ELogModule)256, (ELogAuthor)10, "输出请求前的背包数据信息", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RequestFishingCabinPut(IRequestCabinPut requestData)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		FishingCabinPutRequest val = FishingCabinPutRequest.Create();
		val.CabinType = requestData.Type;
		val.Id = requestData.RequestId.GetValueOrDefault();
		val.LeftFishingItems.AddRange((IEnumerable<FishingItemInfo>)requestData.LeftDataList);
		val.RightFishingItems.AddRange((IEnumerable<FishingItemInfo>)requestData.RightDataList);
		val.RemoveIncrId = requestData.RemoveIncId.GetValueOrDefault();
		PrintRequestRightFishingDataListLog(requestData.RightDataList, requestData.Type);
		Net.Instance.Call((ERequestMessageId)24502, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			FishingCabinPutResponse val2 = (FishingCabinPutResponse)msg;
			if (val2 != null)
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (!flag)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25042);
				}
				requestData.Callback?.Invoke(flag);
			}
		}), 0);
	}

	public void RequestFishingQuickSell(Action<bool> callback)
	{
		FishingQuickSellRequest val = FishingQuickSellRequest.Create();
		Net.Instance.Call((ERequestMessageId)27316, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			FishingQuickSellResponse val2 = (FishingQuickSellResponse)msg;
			if (val2 != null)
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (!flag)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17887);
				}
				callback(flag);
			}
		}), 0);
	}

	public void TryRequestFishingSell(List<int> incIdList, List<int> itemIdList, bool banSkip, Action<bool> callback)
	{
		if (!FishingQuestModel.Instance.OnFishingItemSell(itemIdList, banSkip, () =>
		{
			RequestFishingSell(incIdList, callback);
		}))
		{
			RequestFishingSell(incIdList, callback);
		}
	}

	public void RequestFishingSell(List<int> incIdList, Action<bool> callback)
	{
		FishingSellRequest val = FishingSellRequest.Create();
		val.IncrIds.AddRange((IEnumerable<int>)incIdList);
		Net.Instance.Call((ERequestMessageId)28742, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			FishingSellResponse val2 = (FishingSellResponse)msg;
			if (val2 != null)
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (!flag)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29053);
				}
				callback(flag);
			}
		}), 0);
	}

	public void RequestFishingSailingRequest(bool fix, int portId, int time)
	{
		FishingSailingRequest val = FishingSailingRequest.Create();
		val.Fix = fix;
		val.PortId = portId;
		Net.Instance.Call((ERequestMessageId)16476, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingSailingResponse val2 = (FishingSailingResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22038);
				}
				else
				{
					UiManager.Instance.CloseView(EUiViewName.SailingView);
					UiManager.Instance.CloseView(EUiViewName.FishingDockView);
					FishingModel.Instance.SaveLocalSailingIsFix(fix);
					if (time == 1)
					{
						TimeOfDayController.Instance.AdjustTime(18000.0, (SceneDateUpdateReason)1);
					}
					else if (time == 2)
					{
						TimeOfDayController.Instance.AdjustTime(68400.0, (SceneDateUpdateReason)1);
					}
					EventSystem.Instance.Emit(EEventName.OnFishingSailing, FishingQuestModel.Instance.CurrentTraceEntrust);
				}
			}
		}), 0);
	}

	public void RequestFishingShipFixRequest()
	{
		FishingShipFixRequest val = FishingShipFixRequest.Create();
		Net.Instance.Call((ERequestMessageId)22315, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingShipFixResponse val2 = (FishingShipFixResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22930);
			}
		}), 0);
	}

	public void RequestFishingEntrustHandInRequest(int entrustId, IReadOnlyList<FishingHandInItem> itemList)
	{
		FishingEntrustHandInRequest val = FishingEntrustHandInRequest.Create();
		val.EntrustId = entrustId;
		val.HandInItem.AddRange((IEnumerable<FishingHandInItem>)itemList);
		Net.Instance.Call((ERequestMessageId)15448, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingEntrustHandInResponse val2 = (FishingEntrustHandInResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20251);
				}
				else
				{
					EventSystem.Instance.Emit<bool, int?>(EEventName.FishingRefreshQuestView, p1: false, null);
					FishingQuestModel.Instance.AutoTraceEntrust();
				}
			}
		}), 0);
	}

	public void RequestFishingEntrustTrace(int entrustId)
	{
		FishingEntrustTraceRequest val = FishingEntrustTraceRequest.Create();
		val.EntrustId = entrustId;
		Net.Instance.Call((ERequestMessageId)27919, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingEntrustTraceResponse val2 = (FishingEntrustTraceResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17853);
					FishingQuestModel.Instance.TraceFormClick = false;
				}
				else
				{
					EventSystem.Instance.Emit<bool, int?>(EEventName.FishingRefreshQuestView, p1: true, null);
				}
			}
		}), 0);
	}

	public void RequestFishingEntrustRefresh(int entrustId)
	{
		FishingEntrustRefreshRequest val = FishingEntrustRefreshRequest.Create();
		val.EntrustId = entrustId;
		Net.Instance.Call((ERequestMessageId)24047, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingEntrustRefreshResponse val2 = (FishingEntrustRefreshResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22874);
				}
				else
				{
					int entrustId2 = val2.EntrustId;
					EventSystem.Instance.Emit(EEventName.FishingRefreshQuestView, false, (int?)entrustId2);
				}
			}
		}), 0);
	}

	public void RequestFishingEntrustAccept(int entrustId, bool isAccept, Action func = null)
	{
		FishingEntrustAcceptRequest val = FishingEntrustAcceptRequest.Create();
		val.EntrustId = entrustId;
		val.Accept = isAccept;
		Net.Instance.Call((ERequestMessageId)25143, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingEntrustAcceptResponse val2 = (FishingEntrustAcceptResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17170);
				}
				else
				{
					EventSystem.Instance.Emit<bool, int?>(EEventName.FishingRefreshQuestView, p1: true, null);
					func?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestFishingTechLevelUp(int nodeId)
	{
		FishingTechLevelUpRequest val = FishingTechLevelUpRequest.Create();
		val.NodeId = nodeId;
		Net.Instance.Call((ERequestMessageId)17030, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			FishingTechLevelUpResponse val2 = (FishingTechLevelUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26445);
				}
				else
				{
					FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
					int techNodeCurrentLevel = FishingModel.Instance.GetTechNodeCurrentLevel(nodeId);
					if (techNodeCurrentLevel != 0)
					{
						FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(fishingTechById.Effect(techNodeCurrentLevel - 1));
						LevelUpSuccessEffectData param = new LevelUpSuccessEffectData
						{
							Title = "FishingTechLevelUpSuccessTitle",
							TextList = new List<SingleText>
							{
								new SingleText
								{
									TextId = fishingTechEffectById.Desc,
									Params = fishingTechEffectById.ShowParams()
								}
							}
						};
						UiManager.Instance.OpenView(EUiViewName.FishingTechLevelUpSuccessView, param);
						PlayRoleTechAudio((EFishingTechNodeType)fishingTechById.Type);
					}
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestFishingPointInfo_003Ed__41))]
	public UniTask RequestFishingPointInfo(int sceneId, int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFishingPointInfo_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.sceneId = sceneId;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFishingPointInfo_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestFishingShipSkinChange(int skinId)
	{
		FishingShipSkinChangeRequest val = FishingShipSkinChangeRequest.Create();
		val.SkinId = skinId;
		val.PortId = FishingModel.Instance.DockId;
		Net.Instance.Call((ERequestMessageId)18613, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingShipSkinChangeResponse val2 = (FishingShipSkinChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16361);
				}
				else
				{
					FishingModel.Instance.CurrentShipSkin = skinId;
					EventSystem.Instance.Emit(EEventName.FishingShipSkinChangeSuccess);
				}
			}
		}), 0);
	}

	private void RecordNeedShowExitConfirmBox(bool isSelectOn)
	{
		DockyardModel.Instance.IsNeedShowExitConfirmBox = !isSelectOn;
	}

	public void ShowExitFishingViewConfirm(Action closeFunc)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DockyardExitFishing);
		confirmBoxDataNew.FunctionMap[2] = closeFunc;
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Fishing_LoginRepeat", (string)null);
		confirmBoxDataNew.SetToggleFunction(RecordNeedShowExitConfirmBox);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void ShowConfirmBoxAndRequestFishingExit(Action<bool>? callback = null)
	{
		bool flag = DockyardModel.Instance.GetWareHouseDataSize() > 0;
		Action action = () =>
		{
			Instance.RequestFishingExit((bool success) =>
			{
				FishingQteModel.Instance.GameInfo?.SetGameStage(EFishingQteStage.Destroy);
				callback?.Invoke(success);
			});
		};
		if (flag && DockyardModel.Instance.IsNeedShowExitConfirmBox)
		{
			Instance.ShowExitFishingViewConfirm(action);
		}
		else
		{
			action();
		}
	}

	public void RequestFishingExit(Action<bool>? callback = null)
	{
		FishingExitRequest val = FishingExitRequest.Create();
		Net.Instance.Call((ERequestMessageId)25608, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(FishingExitResponse)msg == 0)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public bool IsInFishingShip()
	{
		return FishingModel.Instance.GetShipData().IsShipDriving();
	}

	public void ConfirmToTeleportToPort(Action closeFunc)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ConfirmToTeleportToPort);
		confirmBoxDataNew.FunctionMap[2] = closeFunc;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void TeleportToPortPosition(int portId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(portId);
		FishingPosition fishingPortPosition = FishingConfig.Instance.GetFishingPortPosition(fishingPortConfig.AshorePoint);
		EntityHandle? entityHandle = FishingModel.Instance.GetShipData().GetEntityHandle();
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseVehiclePerformComponent>() : null);
		}
		((BaseVehiclePerformComponent)obj)?.TryLeave(((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity, ELeaveVehicleType.StandUp);
		int[] array = fishingPortPosition.Position();
		Vector val = Vector.Create((double)array[0], (double)array[1], (double)array[2]);
		int[] array2 = fishingPortPosition.Rotation();
		Rotator val2 = Rotator.Create((float)array2[1], (float)array2[2], (float)array2[0]);
		ITeleportContextParam param = new ITeleportContextParam
		{
			ClientReason = "FishingController",
			TargetPosition = val.ToUeVector(false),
			TargetRotation = (IRotator?)(object)val2.ToUeRotator()
		};
		TeleportController.Instance.TeleportPlayer(param);
	}

	public void RequestFishingHandIn(IRequestHandleIn requestData)
	{
		FishingHandInRequest val = FishingHandInRequest.Create();
		val.Id = requestData.InteractId;
		val.LeftFishingItems.AddRange((IEnumerable<FishingItemInfo>)requestData.LeftDataList);
		val.RightFishingItems.AddRange((IEnumerable<FishingItemInfo>)requestData.RightDataList);
		val.RemoveIncrId = requestData.RemoveIncId.GetValueOrDefault();
		val.ActionIncrId = requestData.ActionIncId;
		Net.Instance.Call((ERequestMessageId)16881, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			FishingHandInResponse val2 = (FishingHandInResponse)msg;
			if (val2 != null)
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (!flag)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22880);
				}
				requestData.Callback?.Invoke(flag, val2.HandInComplete);
			}
		}), 0);
	}

	public EFishingSkillCheckResult CheckFishingSkillCanBegin(EFishingSkillType type)
	{
		switch (type)
		{
		case EFishingSkillType.炸鱼:
			if (!CheckFishingSkillCostEnough())
			{
				return EFishingSkillCheckResult.ItemNotEnough;
			}
			return EFishingSkillCheckResult.Usable;
		case EFishingSkillType.鱼饵:
			if (!CheckFishingSkillCostEnough())
			{
				return EFishingSkillCheckResult.ItemNotEnough;
			}
			if (FishingModel.Instance.GetTempFishingPointNum() >= FishingModel.Instance.GetTempFishingPointLimit())
			{
				return EFishingSkillCheckResult.TempFishingPointLimit;
			}
			return EFishingSkillCheckResult.Usable;
		default:
			return EFishingSkillCheckResult.Usable;
		}
	}

	public void ShowFishingSkillTips(EFishingSkillType type, EFishingSkillCheckResult result)
	{
		switch (result)
		{
		case EFishingSkillCheckResult.SkillInCd:
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip2");
			break;
		case EFishingSkillCheckResult.ItemNotEnough:
			switch (type)
			{
			case EFishingSkillType.炸鱼:
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip1");
				break;
			case EFishingSkillType.鱼饵:
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip3");
				break;
			}
			break;
		case EFishingSkillCheckResult.TempFishingPointLimit:
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip6");
			break;
		}
	}

	public void BeginFishingSkill(EFishingSkillType type)
	{
		switch (type)
		{
		case EFishingSkillType.传送:
			Instance.RequestFishingSkillTeleport();
			break;
		case EFishingSkillType.炸鱼:
			Instance.RequestFishingSkillBomb();
			break;
		case EFishingSkillType.鱼饵:
			Instance.RequestFishingSkillBait();
			break;
		}
	}

	private void RequestFishingSkillTeleport()
	{
		FishingSkillTeleportRequest val = FishingSkillTeleportRequest.Create();
		Net.Instance.Call((ERequestMessageId)18251, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void RequestFishingSkillBomb()
	{
		int fishingSkillCostId = GetFishingSkillCostId();
		if (fishingSkillCostId <= 0)
		{
			return;
		}
		FishingSkillBombRequest val = FishingSkillBombRequest.Create();
		val.ItemId = fishingSkillCostId;
		Net.Instance.Call((ERequestMessageId)25355, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			FishingSkillBombResponse val2 = (FishingSkillBombResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip5");
				List<DockyardItemBlockOriginalData> list = new List<DockyardItemBlockOriginalData>();
				foreach (FishingItemInfo item2 in val2.Items)
				{
					DockyardItemBlockOriginalData item = new DockyardItemBlockOriginalData(item2);
					list.Add(item);
				}
				FishingQteController.Instance.OpenFishingSuccessView(list);
			}
		}), 0);
	}

	private void RequestFishingSkillBait()
	{
		int fishingSkillCostId = GetFishingSkillCostId();
		if (fishingSkillCostId <= 0)
		{
			return;
		}
		FishingSkillBaitRequest val = FishingSkillBaitRequest.Create();
		val.ItemId = fishingSkillCostId;
		Net.Instance.Call((ERequestMessageId)15781, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			FishingSkillBaitResponse val2 = (FishingSkillBaitResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillTip4");
			}
		}), 0);
	}

	private bool CheckFishingSkillCostEnough()
	{
		int fishingSkillCostId = GetFishingSkillCostId();
		if (fishingSkillCostId <= 0)
		{
			return false;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(fishingSkillCostId) > 0;
	}

	public int GetFishingSkillCostId()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		Nullable val = (RouletteModel.Instance.UnlockExploreSkillDataMap.TryGetValue(currentExploreSkillId, out var value) ? new Nullable(value) : ((Nullable)null));
		if (!val.HasValue)
		{
			return 0;
		}
		ExploreTools value2 = val.Value;
		Dictionary<int, int> dictionary = value2.Cost();
		if (dictionary.Count <= 0)
		{
			return 0;
		}
		int result = 0;
		using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				result = enumerator.Current;
			}
		}
		return result;
	}

	public void FishingTeleportToBoat()
	{
		if (!TeleportModel.Instance.AllowTeleportByUi)
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleTransmitLimit");
		}
		else if (!TeleportMisc.ShowTeleportConfirmBox(RequestFishingTeleportToBoat))
		{
			RequestFishingTeleportToBoat();
		}
	}

	private void RequestFishingTeleportToBoat()
	{
		GameModeModel.Instance.IsTeleport = true;
		FishingTeleportToBoatRequest val = FishingTeleportToBoatRequest.Create();
		Net.Instance.Call((ERequestMessageId)19821, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			FishingTeleportToBoatResponse val2 = (FishingTeleportToBoatResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24541);
			}
			GameModeModel.Instance.IsTeleport = false;
		}), 0);
	}

	public void PlayRoleTechAudio(EFishingTechNodeType type)
	{
		StopRoleTechAudio();
		double num = Math.Ceiling(new Random().NextDouble() * 3.0);
		string text = "";
		switch (type)
		{
		case EFishingTechNodeType.MainRole:
			text = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "play_vo_nvzhu_sys_fishing_techupgrade0" : "play_vo_nanzhu_sys_fishing_techupgrade0");
			break;
		case EFishingTechNodeType.Phoebe:
			text = "play_vo_feibi_sys_fishing_techupgrade0";
			break;
		}
		if (!(text == ""))
		{
			text = (RoleTechAudioHandle = text + num);
			AudioSystem.Instance.PostEvent(text);
		}
	}

	public void StopRoleTechAudio()
	{
		if (!StringUtils.IsEmpty(RoleTechAudioHandle))
		{
			AudioSystem.Instance.ExecuteAction(RoleTechAudioHandle, (EAudioActionType)0, (Nullable)null);
			RoleTechAudioHandle = "";
		}
	}

	public void HideEffectInWorld()
	{
		foreach (int fishingEffect in FishingDefine.fishingEffectList)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(fishingEffect);
			if (entityByPbDataId != null)
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				if (entity != null)
				{
					((Entity)entity).DisableByKey((EEntityDisableKey)4, true);
				}
			}
		}
	}

	public void ShowEffectInWorld()
	{
		foreach (int fishingEffect in FishingDefine.fishingEffectList)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(fishingEffect);
			if (entityByPbDataId != null)
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				if (entity != null)
				{
					((Entity)entity).EnableByKey((EEntityDisableKey)4, true);
				}
			}
		}
	}

	public static FishingController GetOrCreateInstance()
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
		_Instance = new FishingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FishingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
