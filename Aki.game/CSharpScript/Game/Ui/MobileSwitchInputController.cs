using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class MobileSwitchInputController : Singleton
{
	private interface ICacheData
	{
		EUiViewName UiViewName { get; set; }

		object? Param { get; set; }
	}

	private class CacheData : ICacheData
	{
		public EUiViewName UiViewName { get; set; }

		public object? Param { get; set; }
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearAllView_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private EUiViewName _003CmainViewName_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<(bool, bool)> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(bool, bool)> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0122;
					}
					_003CmainViewName_003E5__2 = UiModel.Instance.MainViewName;
					UniTask val2 = UiManager.Instance.NormalResetToViewAsync(_003CmainViewName_003E5__2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearAllView_003Ed__9>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "重置回主界面成功", default(ReadOnlySpan<(string, object)>));
				val = UniTask.WhenAll<bool, bool>(UiManager.Instance.CloseViewAsync(EUiViewName.PingView), UiManager.Instance.CloseViewAsync(_003CmainViewName_003E5__2)).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003CClearAllView_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0122;
				IL_0122:
				val.GetResult();
				Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "关闭主界面成功", default(ReadOnlySpan<(string, object)>));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmainViewName_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmainViewName_003E5__2 = default;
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

	private bool NeedSwitch;

	private bool IsInSwitching;

	private Nullable CacheInputControllerType;

	private readonly Dictionary<EUiViewName, ICacheData> CacheOpenViewMap = new Dictionary<EUiViewName, ICacheData>();

	private static MobileSwitchInputController? _instance;

	public static MobileSwitchInputController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MobileSwitchInputController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void ResetState()
	{
		IsInSwitching = false;
	}

	private void ChooseSwitch()
	{
		if (GameSettingsManager.Instance.GetCurrentValue(EFunction.MobileGamepadMode) != 1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Controler_Notconnect_tips");
		}
		else
		{
			NeedSwitch = true;
		}
	}

	private void ShowMobileSwitchInputView()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable inputControllerType = CacheInputControllerType;
		CacheInputControllerType = null;
		IsInSwitching = false;
		if (NeedSwitch)
		{
			NeedSwitch = false;
			UniTaskExtensions.ContinueWith(ClearAllView(), (Action)(() =>
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				OpenMobileSwitchInputView(isSwitchToGamepad: true);
				Info.Instance.SwitchInputControllerType(inputControllerType.Value, "MobileSwitch");
			}));
		}
	}

	[AsyncStateMachine(typeof(_003CClearAllView_003Ed__9))]
	private UniTask ClearAllView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CClearAllView_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearAllView_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckOpenViewInMobileSwitch(EUiViewName viewName, object? param)
	{
		if (viewName == EUiViewName.MobileSwitchInputView)
		{
			return true;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo != null && (uiViewInfo.Type & (ELayerType.NetWork | ELayerType.CG)) > (ELayerType)0)
		{
			return true;
		}
		CacheOpenViewMap[viewName] = new CacheData
		{
			UiViewName = viewName,
			Param = param
		};
		Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "缓存切换期间打开的界面数据", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
		return false;
	}

	private void ReOpenCacheView()
	{
		foreach (ICacheData value in CacheOpenViewMap.Values)
		{
			UiManager.Instance.OpenView(value.UiViewName, value.Param);
			Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "重新打开切换期间打开的界面数据", new ReadOnlySpan<(string, object)>(("viewName", (object)value.UiViewName)));
		}
		CacheOpenViewMap.Clear();
	}

	private void OpenMobileSwitchInputView(bool isSwitchToGamepad)
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.All, CheckOpenViewInMobileSwitch, "MobileSwitchInput");
		UiManager.Instance.OpenView(EUiViewName.MobileSwitchInputView, isSwitchToGamepad);
	}

	private bool CanMobileSwitchInputCondition()
	{
		if (!Info.Instance.IsMobileInputModel())
		{
			return false;
		}
		if (!UiModel.Instance.IsInMainView)
		{
			return false;
		}
		BattleUiModel instance = BattleUiModel.Instance;
		if (instance == null || !instance.IsEnableChangeInputControllerOnMobile())
		{
			return false;
		}
		if (!InputDistributeModel.Instance.IsTagMatchAnyCurrentInputTag("FightInputRoot"))
		{
			return false;
		}
		return true;
	}

	public void ReOpenBattleView(bool _)
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.All, CheckOpenViewInMobileSwitch);
		BattleUiControl.Instance.OpenMainView();
		if (!CloudGameManager.Instance.IsCloudGame)
		{
			UiManager.Instance.OpenView(EUiViewName.PingView);
		}
		ReOpenCacheView();
	}

	public void SwitchToGamepadByMenuSetting()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsMobileInputModel() && !Info.Instance.IsInGamepad())
		{
			Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "[MenuSetting]触屏切换手柄", default(ReadOnlySpan<(string, object)>));
			EInputControllerType inputControllerType = PlatformModel.Instance.GetCurrentDeviceInputController();
			UniTaskExtensions.ContinueWith(ClearAllView(), (Action)(() =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				OpenMobileSwitchInputView(isSwitchToGamepad: true);
				Info.Instance.SwitchInputControllerType(inputControllerType, "MenuSetting");
			}));
		}
	}

	public void SwitchToGamepad(Nullable inputType, string reason)
	{
		if (!inputType.HasValue)
		{
			Log.Instance.Error((ELogModule)251, (ELogAuthor)10, "触屏切换手柄异常,传入无效的输入设备类型", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		}
		else if (CanMobileSwitchInputCondition())
		{
			CacheInputControllerType = inputType;
			if (!Info.Instance.IsInGamepad() && !IsInSwitching)
			{
				Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "触屏切换手柄", default(ReadOnlySpan<(string, object)>));
				IsInSwitching = true;
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MobileInputSwitch);
				confirmBoxDataNew.FunctionMap[1] = ResetState;
				confirmBoxDataNew.FunctionMap[2] = ChooseSwitch;
				confirmBoxDataNew.SetCloseFunction(ShowMobileSwitchInputView);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
		}
	}

	public void SwitchToTouch()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsMobileInputModel() && !Info.Instance.IsInTouch())
		{
			Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "手柄切换触屏", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.ContinueWith(ClearAllView(), (Action)(() =>
			{
				EventSystem.Instance.Emit(EEventName.MobileGamepadDisconnect);
				OpenMobileSwitchInputView(isSwitchToGamepad: false);
				Info.Instance.SwitchInputControllerType((EInputControllerType)5, "MobileSwitch");
			}));
		}
	}

	public bool SwitchToTouchByDisconnectGamepad()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!CanMobileSwitchInputCondition())
		{
			return false;
		}
		if (Info.Instance.IsInTouch())
		{
			return false;
		}
		Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "手柄切换触屏DisconnectGamepad", default(ReadOnlySpan<(string, object)>));
		UniTaskExtensions.ContinueWith(ClearAllView(), (Action)(() =>
		{
			EventSystem.Instance.Emit(EEventName.MobileGamepadDisconnect);
			OpenMobileSwitchInputView(isSwitchToGamepad: false);
			Info.Instance.SwitchInputControllerType((EInputControllerType)5, "MobileSwitch");
		}));
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MobileSwitchInputController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MobileSwitchInputController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
