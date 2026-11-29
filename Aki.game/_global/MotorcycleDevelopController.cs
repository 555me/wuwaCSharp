using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class MotorcycleDevelopController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenRootView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MotorcycleRootView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenRootView_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CSwitchToRootView_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UiManager.Instance.CloseAndOpenViewAsync(EUiViewName.VehicleSwitchView, EUiViewName.MotorcycleRootView, null, callJs: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchToRootView_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private bool IsInVehicle;

	private bool IsRequestDevelopInfo;

	private static MotorcycleDevelopController? _Instance;

	public static MotorcycleDevelopController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenSet);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		Net.Instance.Register((ENotifyMessageId)18779, (Action<IMessage, CallbackStatus>)OnMotorDataNotify);
		Net.Instance.Register((ENotifyMessageId)16583, (Action<IMessage, CallbackStatus>)OnMotorExpAddNotify);
		Net.Instance.Register((ENotifyMessageId)25550, (Action<IMessage, CallbackStatus>)OnMotorTaskInfoNotify);
		Net.Instance.Register((ENotifyMessageId)25100, (Action<IMessage, CallbackStatus>)OnMotorTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20170, (Action<IMessage, CallbackStatus>)OnMotorTechUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)22130, (Action<IMessage, CallbackStatus>)OnMotorTechTreeUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)26030, (Action<IMessage, CallbackStatus>)OnMotorLockedTechUpdateNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenSet));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		Net.Instance.UnRegister((ENotifyMessageId)18779);
		Net.Instance.UnRegister((ENotifyMessageId)16583);
		Net.Instance.UnRegister((ENotifyMessageId)25550);
		Net.Instance.UnRegister((ENotifyMessageId)25100);
		Net.Instance.UnRegister((ENotifyMessageId)20170);
		Net.Instance.UnRegister((ENotifyMessageId)22130);
		Net.Instance.UnRegister((ENotifyMessageId)26030);
	}

	private void OnFunctionOpenSet(EFunctionType functionType, bool isOpen)
	{
		if (isOpen && functionType == EFunctionType.MotorDevelop && !IsRequestDevelopInfo)
		{
			IsRequestDevelopInfo = true;
			RequestMotorInfo();
		}
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (isOpen && functionType == EFunctionType.MotorDevelop && !IsRequestDevelopInfo)
		{
			IsRequestDevelopInfo = true;
			RequestMotorInfo();
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool _)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (FunctionModel.Instance.IsOpen(10098) && info.IsDriver && (int)info.VehicleType == 5)
		{
			IsInVehicle = true;
		}
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool _)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (FunctionModel.Instance.IsOpen(10098) && info.IsDriver && (int)info.VehicleType == 5)
		{
			IsInVehicle = false;
		}
	}

	private static void OnMotorDataNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorDataNotify val = (MotorDataNotify)msg;
		MotorcycleDevelopModel.Instance.UpdateMotorInfo(val.Motor);
		EventSystem.Instance.Emit(EEventName.MotorDevelopInfoUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void OnMotorExpAddNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorExpAddNotify data = (MotorExpAddNotify)msg;
		MotorcycleDevelopModel.Instance.UpdateMotorExpAndLevel(data);
		MotorcycleDevelopModel.Instance.CheckMotorExpChange();
		EventSystem.Instance.Emit(EEventName.MotorDevelopInfoUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void OnMotorTaskInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorTaskInfoNotify val = (MotorTaskInfoNotify)msg;
		MotorcycleDevelopModel.Instance.UpdateAllTreeTask((IReadOnlyList<MotorTaskTreePb>)val.TaskTrees);
		EventSystem.Instance.Emit(EEventName.MotorDevelopTaskUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void OnMotorTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorTaskUpdateNotify val = (MotorTaskUpdateNotify)msg;
		MotorcycleDevelopModel.Instance.UpdateOneTreeTask((IReadOnlyList<MotorTaskPb>)val.Task);
		EventSystem.Instance.Emit(EEventName.MotorDevelopTaskUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void OnMotorTechUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorTechUnlockNotify val = (MotorTechUnlockNotify)msg;
		MotorcycleDevelopModel.Instance.UnlockTechNode((IReadOnlyList<int>)val.TechId);
		EventSystem.Instance.Emit(EEventName.MotorDevelopTechTreeUpdate, p1: true);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void OnMotorTechTreeUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorTechTreeUnlockNotify val = (MotorTechTreeUnlockNotify)msg;
		MotorcycleDevelopModel.Instance.UnlockTechTree(val.TreeId);
		MotorcycleDevelopModel.Instance.UpdateTechTreeNewUnlocked(val.TreeId, isNew: true);
		if (!Instance.IsRequestDevelopInfo)
		{
			Instance.IsRequestDevelopInfo = true;
			Instance.RequestMotorInfo();
		}
	}

	private static void OnMotorLockedTechUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MotorLockedTechUpdateNotify val = (MotorLockedTechUpdateNotify)msg;
		MotorTechPb[] array = new MotorTechPb[val.Tech.Count];
		val.Tech.CopyTo(array, 0);
		MotorcycleDevelopModel.Instance.UpdateTechNodeList(array);
	}

	public void RequestMotorInfo()
	{
		MotorInfoRequest val = MotorInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)25016, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MotorInfoResponse val2 = (MotorInfoResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27483);
			}
			else
			{
				MotorcycleDevelopModel.Instance.UpdateMotorInfo(val2.Motor);
				EventSystem.Instance.Emit(EEventName.MotorDevelopInfoUpdate);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
				IsRequestDevelopInfo = false;
			}
		}), 0);
	}

	public void RequestMotorTechLevelUp(int techId)
	{
		MotorTechLevelUpRequest val = MotorTechLevelUpRequest.Create();
		val.TechId = techId;
		Net.Instance.Call((ERequestMessageId)16662, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MotorTechLevelUpResponse val2 = (MotorTechLevelUpResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22236);
			}
			else
			{
				MotorcycleDevelopModel.Instance.UpdateOneTechTree(val2.Tree);
				ShowTechLevelUpTips(techId);
				EventSystem.Instance.Emit(EEventName.MotorDevelopTechTreeUpdate, p1: true);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			}
		}), 0);
	}

	private static void ShowTechLevelUpTips(int techId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		MotorTechTreeNode techNodeById = MotorcycleDevelopModel.Instance.GetTechNodeById(techId);
		MotorTech value = MotorConfig.Instance.GetMotorTechConfig(techId).Value;
		int id = value.TechLv()[techNodeById.NodeLevel - 1];
		Nullable motorTechLvConfig = MotorConfig.Instance.GetMotorTechLvConfig(id);
		LevelUpSuccessEffectData levelUpSuccessEffectData = new LevelUpSuccessEffectData
		{
			Title = "MotorBike_TechTree_LevelUpSuccess"
		};
		List<SingleText> list = new List<SingleText>();
		SingleText singleText = new SingleText();
		MotorTechLv value2 = motorTechLvConfig.Value;
		singleText.TextId = value2.Desc;
		singleText.Params = Array.Empty<string>();
		list.Add(singleText);
		levelUpSuccessEffectData.TextList = list;
		LevelUpSuccessEffectData data = levelUpSuccessEffectData;
		RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
	}

	public void RequestMotorTechTreeSwitch(int treeId, Action? callBack = null)
	{
		MotorTechTreeSwitchRequest val = MotorTechTreeSwitchRequest.Create();
		val.TreeId = treeId;
		Net.Instance.Call((ERequestMessageId)22573, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MotorTechTreeSwitchResponse val2 = (MotorTechTreeSwitchResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28407);
			}
			else
			{
				if (callBack != null)
				{
					callBack();
				}
				MotorcycleDevelopModel.Instance.UpdateCurTreeType(val2.TreeInUse);
				EventSystem.Instance.Emit(EEventName.MotorDevelopTechTreeUpdate, p1: false);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			}
		}), 0);
	}

	public void RequestMotorLevelOneKeyReward()
	{
		MotorLevelOneKeyRewardRequest val = MotorLevelOneKeyRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)24916, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MotorLevelOneKeyRewardResponse val2 = (MotorLevelOneKeyRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28021);
			}
			else
			{
				MotorcycleDevelopModel.Instance.UpdateMotorRewardedMaxLevel(val2);
				EventSystem.Instance.Emit(EEventName.MotorDevelopInfoUpdate);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			}
		}), 0);
	}

	public void RequestMotorTechTaskOneKeyReward(int[] taskIds)
	{
		MotorTaskOneKeyRewardRequest val = MotorTaskOneKeyRewardRequest.Create();
		val.TaskIds.Add((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)23284, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MotorTaskOneKeyRewardResponse val2 = (MotorTaskOneKeyRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20310);
			}
		}), 0);
	}

	public void OpenMotorTechTreeSwitchView()
	{
		if (IsInVehicle)
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleTechTreeSwitchView);
		}
	}

	[AsyncStateMachine(typeof(_003COpenRootView_003Ed__24))]
	public UniTask<bool> OpenRootView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRootView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRootView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchToRootView_003Ed__25))]
	public UniTask<bool> SwitchToRootView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToRootView_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToRootView_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenMotorDevelopTechTreeTabView(int treeType)
	{
		MotorDevelopRootData param = new MotorDevelopRootData
		{
			OpenTabView = EUiTabViewName.MotorcycleTechTreeTabView,
			TreeType = treeType
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleRootView, param);
	}

	public static MotorcycleDevelopController GetOrCreateInstance()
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
		_Instance = new MotorcycleDevelopController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleDevelopController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
