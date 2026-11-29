using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Weather;

[Controller(0)]
public class WeatherController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestSwitchWeather_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int weatherSwitchConfigId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					WeatherControlRequest val = WeatherControlRequest.Create();
					val.WeatherSwitchId = weatherSwitchConfigId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)23662, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSwitchWeather_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				WeatherControlResponse val3 = (WeatherControlResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26299);
					}
					else
					{
						WeatherSwitch value = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(weatherSwitchConfigId).Value;
						string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
						if (localTextNew != null)
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_SuccessTips", localTextNew);
						}
						else
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_SuccessTips");
						}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestWeatherControlInfoAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Invalid comparison between Unknown and I4
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Invalid comparison between Unknown and I4
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					WeatherControlInfoRequest val = WeatherControlInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23759, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestWeatherControlInfoAsync_003Ed__26>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				WeatherControlInfoResponse val3 = (WeatherControlInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 3100031)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_DateOccupied");
					result = false;
				}
				else if ((int)val3.ErrorCode == 3100030)
				{
					long value = MathUtils.Instance.LongToBigInt(val3.IncId);
					BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(value);
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(QuestNewModel.Instance.GetQuest(behaviorTree.TreeConfigId).Name, (string)null);
					if (localTextNew != null)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_Occupied", localTextNew);
					}
					else
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_Occupied");
					}
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 20287, null, showToScreen: true, isShowErrorCode: false);
					result = false;
				}
				else
				{
					WeatherModel.Instance?.SetUnlockedWeatherSwitchConfigIdList((IEnumerable<int>)val3.UnlockedSwitchIds);
					result = true;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestWeatherControlInfoWithoutCheckAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					WeatherSwitchInfoRequest val = WeatherSwitchInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)29040, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestWeatherControlInfoWithoutCheckAsync_003Ed__27>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				WeatherSwitchInfoResponse val3 = (WeatherSwitchInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)165, (ELogAuthor)91, "天气控制器请求初始数据失败！！！", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					WeatherModel.Instance?.SetUnlockedWeatherSwitchConfigIdList((IEnumerable<int>)val3.UnlockedSwitchIds);
					result = true;
				}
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

	public const int CHANGE_WEATHER_SMOOTH_TIME = 10;

	public const int CHANGE_WEATHER_SMOOTH_TIME_QUICK = 1;

	public const int CHECKGAP = 300;

	private TimerHandle? CheckUiSceneTimer;

	private static WeatherController? _Instance;

	public static WeatherController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		InitTimer();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		DestroyWeatherActor();
		CancelTimer();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGame);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFuncOpenSet);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGame);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFuncOpenSet);
	}

	private void InitTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CheckUiSceneTimer = TimerSystem.Instance.Forever((TTimerAction)CheckActiveState, 300f, 1f, (Stat)null, (string)null, true);
	}

	private void CancelTimer()
	{
		if (CheckUiSceneTimer != null)
		{
			TimerSystem.Instance.Remove(CheckUiSceneTimer);
			CheckUiSceneTimer = null;
		}
	}

	private void CheckActiveState(float _)
	{
		WeatherModel.Instance.GetWorldWeatherActor().SetActorState(!GlobalData.IsUiSceneOpen);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27136, (Action<IMessage, CallbackStatus>)OnWeatherNotify);
		Net.Instance.Register((ENotifyMessageId)16069, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			WeatherControlUnlockNotify val = (WeatherControlUnlockNotify)msg;
			OnWeatherSwitchUnlock(val.WeatherSwitchId);
		}));
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27136);
		Net.Instance.UnRegister((ENotifyMessageId)16069);
	}

	private void OnEnterGame()
	{
	}

	private void OnBeforeLoadMap()
	{
		WeatherModel.Instance.GetWorldWeatherActor().Destroy();
	}

	private void OnWorldDone()
	{
		BackToWorldWeather();
		RenderDataManager.Instance.SyncForbidWeather();
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		BackToWorldWeather();
	}

	private void BackToWorldWeather()
	{
		if (!GameModeController.Instance.IsInInstance() && WeatherModel.Instance.CurrentWeatherId != 0)
		{
			WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(WeatherModel.Instance.CurrentWeatherId, 0f);
		}
	}

	private void DestroyWeatherActor()
	{
		WeatherModel.Instance.GetWorldWeatherActor().Destroy();
	}

	public void RequestChangeWeather(int weatherId, Nullable reason = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ChangeWeatherRequest val = ChangeWeatherRequest.Create();
		val.WeatherId = weatherId;
		if (reason.HasValue)
		{
			val.Reason = reason.Value;
		}
		Net.Instance.Call((ERequestMessageId)27737, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			ChangeWeatherResponse val2 = (ChangeWeatherResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				if ((int)reason.GetValueOrDefault() == 1)
				{
					Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "AN[切换天气] 触发切换天气失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.ErrorCode)));
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19337);
				}
			}
		}), 0);
	}

	public void ChangeCurrentWeather(int weatherId, float changeTime)
	{
		if (WeatherModel.Instance.CurrentWeatherId != weatherId)
		{
			WeatherModel.Instance.SetCurrentWeatherId(weatherId);
			WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(weatherId, changeTime);
		}
		EventSystem.Instance.Emit(EEventName.WeatherChange);
	}

	private void OnWeatherNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WeatherNotify val = (WeatherNotify)msg;
		Log.Instance.Info((ELogModule)165, (ELogAuthor)28, "OnWeatherNotify", new ReadOnlySpan<(string, object)>(("WeatherNotify", (object)val)));
		if (val.IsClient)
		{
			ChangeCurrentWeather(val.WeatherId, 1f);
		}
		else
		{
			ChangeCurrentWeather(val.WeatherId, 10f);
		}
	}

	public void TestChangeWeather(int weatherId)
	{
		WeatherModel.Instance.SetCurrentWeatherId(weatherId);
		WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(weatherId, 10f);
	}

	public void StopWeather()
	{
		WeatherModel.Instance.GetWorldWeatherActor().Destroy();
	}

	public void BanWeather()
	{
		WeatherModel.Instance.GetWorldWeatherActor().BanWeather();
	}

	public void TryOpenWeatherCentralMainView(int? weatherConfigId = null)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!TimeOfDayController.Instance.CanOpenView(EUiViewName.TimeOfDayView))
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(RequestWeatherControlInfoAsync(), (Action<bool>)((bool result) =>
		{
			if (result)
			{
				UiManager.Instance.OpenView(EUiViewName.WeatherCentralMainView, weatherConfigId);
			}
		})));
	}

	[AsyncStateMachine(typeof(_003CRequestWeatherControlInfoAsync_003Ed__26))]
	public UniTask<bool> RequestWeatherControlInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeatherControlInfoAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeatherControlInfoAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestWeatherControlInfoWithoutCheckAsync_003Ed__27))]
	public UniTask<bool> RequestWeatherControlInfoWithoutCheckAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeatherControlInfoWithoutCheckAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeatherControlInfoWithoutCheckAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSwitchWeather_003Ed__28))]
	public UniTask RequestSwitchWeather(int weatherSwitchConfigId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSwitchWeather_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.weatherSwitchConfigId = weatherSwitchConfigId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSwitchWeather_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnFunctionOpenUpdate(EFunctionType funcId, bool isOpen)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (isOpen && funcId == EFunctionType.WeatherCentral)
		{
			TryOpenWeatherUnlockTips();
			UniTaskExtensions.Forget<bool>(RequestWeatherControlInfoWithoutCheckAsync());
			EventSystem.Instance.Emit(EEventName.OnWeatherCentralRedDotUpdate);
		}
	}

	private void TryOpenWeatherUnlockTips()
	{
		UiManager.Instance.OpenView(EUiViewName.WeatherUnlockTips);
	}

	private void OnFuncOpenSet(EFunctionType funcType, bool isOpen)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (isOpen && funcType == EFunctionType.WeatherCentral)
		{
			UniTaskExtensions.Forget<bool>(RequestWeatherControlInfoWithoutCheckAsync());
			EventSystem.Instance.Emit(EEventName.OnWeatherCentralRedDotUpdate);
		}
	}

	private void OnWeatherSwitchUnlock(int weatherSwitchConfigId)
	{
		WeatherModel.Instance.AddUnlockedWeatherSwitchConfigId(weatherSwitchConfigId);
	}

	private void OnWorldDoneAndCloseLoading()
	{
		int? targetWeatherSwitchConfigId = WeatherModel.Instance.TargetWeatherSwitchConfigId;
		if (targetWeatherSwitchConfigId.HasValue)
		{
			TryOpenWeatherCentralMainView(targetWeatherSwitchConfigId);
		}
	}

	public static WeatherController GetOrCreateInstance()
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
		_Instance = new WeatherController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeatherController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
