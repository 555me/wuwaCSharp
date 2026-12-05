using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CBuildComponentAndOpen_003Eb__13_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EyeProtectViewModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EyeProtectViewModel viewModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = EyeProtectController.Instance.BuildViewModelAndOpen(viewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CBuildComponentAndOpen_003Eb__13_0_003Ed>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBuildComponentAndOpen_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EyeProtectViewModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EyeProtectViewModel CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals4.FilterCameraComponent == null)
					{
						CS_0024_003C_003E8__locals4.FilterCameraComponent = new FilterCameraComponent([AsyncStateMachine(typeof(_003C_003CBuildComponentAndOpen_003Eb__13_0_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CBuildComponentAndOpen_003Eb__13_0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003CBuildComponentAndOpen_003Eb__13_0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}, EUiViewName.EyeProtectView);
					}
					val = CS_0024_003C_003E8__locals4.FilterCameraComponent.TryOpenPhotograph().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBuildComponentAndOpen_003Ed__13>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitParam_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EyeProtectViewModel _003C_003E4__this;

		private Awaiter<(UKuroScreenBlueLightFilterParameter, UKuroScreenBlueLightFilterParameter)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EyeProtectViewModel eyeProtectViewModel = _003C_003E4__this;
			try
			{
				Awaiter<(UKuroScreenBlueLightFilterParameter, UKuroScreenBlueLightFilterParameter)> val;
				if (num != 0)
				{
					eyeProtectViewModel.SliderDataListMap.Clear();
					LoadAsyncPromise<UKuroScreenBlueLightFilterParameter> loadAsyncPromise = new LoadAsyncPromise<UKuroScreenBlueLightFilterParameter>("/Game/Aki/Render/Data/BlueLightFilter/DA/DA_BlueLightFilter_ParameterA.DA_BlueLightFilter_ParameterA", (EResourceLoadPriority)100);
					LoadAsyncPromise<UKuroScreenBlueLightFilterParameter> loadAsyncPromise2 = new LoadAsyncPromise<UKuroScreenBlueLightFilterParameter>("/Game/Aki/Render/Data/BlueLightFilter/DA/DA_BlueLightFilter_ParameterB.DA_BlueLightFilter_ParameterB", (EResourceLoadPriority)100);
					val = UniTask.WhenAll<UKuroScreenBlueLightFilterParameter, UKuroScreenBlueLightFilterParameter>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UKuroScreenBlueLightFilterParameter, UKuroScreenBlueLightFilterParameter)>, _003CInitParam_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(UKuroScreenBlueLightFilterParameter, UKuroScreenBlueLightFilterParameter) result = val.GetResult();
				if (result.Item1 != null)
				{
					(eyeProtectViewModel.ParamStrong, _) = result;
				}
				if (result.Item2 != null)
				{
					eyeProtectViewModel.ParamWeak = result.Item2;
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

	protected MenuData? MenuMetaData;

	protected MenuData? ModeMetaData;

	public int? ModeCurValue;

	public FilterCameraComponent? FilterCameraComponent;

	public bool IsModeDirty;

	public bool IsSliderDirty;

	protected readonly Dictionary<EModeValue, List<EyeProtectSliderData>> SliderDataListMap = new Dictionary<EModeValue, List<EyeProtectSliderData>>();

	public UKuroScreenBlueLightFilterParameter? ParamStrong;

	public UKuroScreenBlueLightFilterParameter? ParamWeak;

	private readonly EFunction[] SliderDataFunctionList = new EFunction[4]
	{
		EFunction.EyeProtectionTemp,
		EFunction.EyeProtectionStrength,
		EFunction.EyeProtectionBrightness,
		EFunction.EyeProtectionTexture
	};

	public Action? OnSliderValueChange;

	public bool IsDirty
	{
		get
		{
			if (ModeCurValue != 2)
			{
				return IsModeDirty;
			}
			if (!IsModeDirty)
			{
				return IsSliderDirty;
			}
			return true;
		}
	}

	public EyeProtectViewModel()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		MenuMetaData = MenuModel.Instance.GetMenuDataByFunctionId(20210);
		if (GameSettingsManager.Instance.ValidApplyConfigMap.TryGetValue(EFunction.EyeProtectionMode, out var value))
		{
			ModeMetaData = new MenuData(value);
			ModeCurValue = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode);
		}
	}

	[AsyncStateMachine(typeof(_003CBuildComponentAndOpen_003Ed__13))]
	public UniTask<bool> BuildComponentAndOpen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBuildComponentAndOpen_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuildComponentAndOpen_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnModeValueChange(int value)
	{
		ModeCurValue = value;
		GameSettingsUtils.ApplyEyeProtectionMode(value);
		if (value == 2)
		{
			List<EyeProtectSliderData> sliderDataList = GetSliderDataList(EModeValue.Custom);
			if (sliderDataList != null)
			{
				foreach (EyeProtectSliderData item in sliderDataList)
				{
					item.OnSetValue();
				}
			}
		}
		IsModeDirty = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode) != value;
	}

	public void OnModeValueApply()
	{
		if (IsModeDirty)
		{
			if (ModeCurValue.HasValue)
			{
				GameSettingsManager.Instance.HandleValueChange(EFunction.EyeProtectionMode, ModeCurValue.Value, EGameSettingsApplyReason.WhenUi);
			}
			IsModeDirty = false;
		}
	}

	public string GetTitle()
	{
		return MenuMetaData.FunctionName;
	}

	public MenuData GetModeMetaData()
	{
		return ModeMetaData;
	}

	public List<EyeProtectItemData> GetModeDataList()
	{
		List<EyeProtectItemData> list = new List<EyeProtectItemData>();
		if (ModeMetaData == null)
		{
			return list;
		}
		IReadOnlyList<int> optionsValueList = ModeMetaData.OptionsValueList;
		IReadOnlyList<string> optionsNameList = ModeMetaData.OptionsNameList;
		for (int i = 0; i < optionsValueList.Count; i++)
		{
			list.Add(new EyeProtectItemData(optionsValueList[i], optionsNameList[i], this));
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CInitParam_003Ed__20))]
	public UniTask InitParam()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitParam_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitParam_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitSliderDataList(EModeValue modeValue)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		List<EyeProtectSliderData> list = new List<EyeProtectSliderData>();
		EFunction[] sliderDataFunctionList = SliderDataFunctionList;
		foreach (EFunction key in sliderDataFunctionList)
		{
			if (GameSettingsManager.Instance.ValidApplyConfigMap.TryGetValue(key, out var value))
			{
				EyeProtectSliderData item = new EyeProtectSliderData(new MenuData(value), this, modeValue);
				list.Add(item);
			}
		}
		SliderDataListMap[modeValue] = list;
	}

	public List<EyeProtectSliderData>? GetSliderDataList(EModeValue modeValue)
	{
		if (SliderDataListMap.TryGetValue(modeValue, out List<EyeProtectSliderData> value))
		{
			return value;
		}
		return null;
	}

	public void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		if (eventData != null)
		{
			FilterCameraComponent?.OnDragMoved(eventData);
		}
	}

	public void OnDragBegin()
	{
		FilterCameraComponent?.OnDragBegin();
	}

	public void OnDragEnded()
	{
		FilterCameraComponent?.OnDragEnded();
	}

	public void OnInputUiLookUp(string axisName, float value)
	{
		FilterCameraComponent?.OnInputUiLookUp(axisName, value);
	}

	public void OnInputUiTurn(string axisName, float value)
	{
		FilterCameraComponent?.OnInputUiTurn(axisName, value);
	}
}
