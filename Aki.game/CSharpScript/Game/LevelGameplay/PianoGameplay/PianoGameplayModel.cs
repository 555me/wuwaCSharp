using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.PianoGameplay;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

[Model(0)]
public class PianoGameplayModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSplitScreenMaterial_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PianoGameplayModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PianoGameplayModel pianoGameplayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				}
				PianoGameplayModel pianoGameplayModel2 = _003C_003E4__this;
				if (pianoGameplayModel.SplitScreenMaterialInternal == null && pianoGameplayModel.PianoGameplaySettingInternal != null)
				{
					UniTask promise;
					if (pianoGameplayModel.SplitScreenMaterialLoadPromise != null)
					{
						promise = pianoGameplayModel.SplitScreenMaterialLoadPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenMaterial_003Ed__47>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
					CustomPromise promise2 = new CustomPromise();
					pianoGameplayModel.SplitScreenMaterialLoadPromise = promise2;
					int generation = pianoGameplayModel.SplitScreenLoadGeneration;
					bool hasCallback = false;
					int num2 = ResourceSystem.Instance.LoadAsync<UMaterial>(((FSoftObjectPtr)pianoGameplayModel.PianoGameplaySettingInternal.SplitScreenUIMaterial).ToAssetPathName(), (Action<UMaterial, string>)((UMaterial? material, string _) =>
					{
						hasCallback = true;
						if (generation == pianoGameplayModel2.SplitScreenLoadGeneration)
						{
							pianoGameplayModel2.SplitScreenMaterialLoadHandle = -1;
							pianoGameplayModel2.SplitScreenMaterialLoadPromise = null;
							pianoGameplayModel2.SplitScreenMaterialInternal = material;
						}
						promise2.SetResult();
					}), 100, "js_undefined");
					if (!hasCallback && num2 != -1)
					{
						pianoGameplayModel.SplitScreenMaterialLoadHandle = num2;
					}
					promise = promise2.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenMaterial_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_017b;
				}
				goto end_IL_000e;
				IL_017b:
				val.GetResult();
				goto end_IL_000e;
				IL_00a7:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSplitScreenSource_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PianoGameplayModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PianoGameplayModel pianoGameplayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				}
				PianoGameplayModel pianoGameplayModel2 = _003C_003E4__this;
				if (pianoGameplayModel.SplitScreenBpClassInternal == null && pianoGameplayModel.PianoGameplaySettingInternal != null)
				{
					UniTask promise;
					if (pianoGameplayModel.SplitScreenBpClassLoadPromise != null)
					{
						promise = pianoGameplayModel.SplitScreenBpClassLoadPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenSource_003Ed__46>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
					CustomPromise promise2 = new CustomPromise();
					pianoGameplayModel.SplitScreenBpClassLoadPromise = promise2;
					int generation = pianoGameplayModel.SplitScreenLoadGeneration;
					bool hasCallback = false;
					int num2 = ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)pianoGameplayModel.PianoGameplaySettingInternal.SplitScreenView).ToAssetPathName(), (Action<UClass, string>)((UClass? splitScreen, string _) =>
					{
						hasCallback = true;
						if (generation == pianoGameplayModel2.SplitScreenLoadGeneration)
						{
							pianoGameplayModel2.SplitScreenBpClassLoadHandle = -1;
							pianoGameplayModel2.SplitScreenBpClassLoadPromise = null;
							pianoGameplayModel2.SplitScreenBpClassInternal = splitScreen;
						}
						promise2.SetResult();
					}), 100, "js_undefined");
					if (!hasCallback && num2 != -1)
					{
						pianoGameplayModel.SplitScreenBpClassLoadHandle = num2;
					}
					promise = promise2.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenSource_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_017b;
				}
				goto end_IL_000e;
				IL_017b:
				val.GetResult();
				goto end_IL_000e;
				IL_00a7:
				val.GetResult();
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

	private BP_PianoGameplaySetting_C? PianoGameplaySettingInternal;

	private UCurveFloat? PianoGameplayAlphaPositionCurveInternal;

	private UClass? SplitScreenBpClassInternal;

	private UMaterial? SplitScreenMaterialInternal;

	private int PianoGameplaySettingLoadHandle = -1;

	private int SplitScreenBpClassLoadHandle = -1;

	private int SplitScreenMaterialLoadHandle = -1;

	private int PianoGameplaySettingLoadGeneration;

	private int SplitScreenLoadGeneration;

	private bool IsPianoGameplaySettingLoading;

	private CustomPromise? SplitScreenBpClassLoadPromise;

	private CustomPromise? SplitScreenMaterialLoadPromise;

	private USplineComponent? SplineComponentInternal;

	private float? SplineLengthInternal;

	private int? SplineIdInternal;

	private int? GameplayEntityIdInternal;

	private bool IsInPianoGameplayInternal;

	public readonly List<PianoQteBtnItem> BtnPianoItemList = new List<PianoQteBtnItem>();

	private EPianoGameplayStage GameplayStageInternal;

	private bool UiTextDebugEnableInternal;

	private float? UiTextDebugFixedDurationInternal;

	private bool UiTextDebugShowWidthHeightRatioInternal;

	private static PianoGameplayModel? _Instance;

	public BP_PianoGameplaySetting_C? PianoGameplaySetting => PianoGameplaySettingInternal;

	public UClass? SplitScreenBpClass => SplitScreenBpClassInternal;

	public UMaterial? SplitScreenMaterial => SplitScreenMaterialInternal;

	public USplineComponent? SplineComponent => SplineComponentInternal;

	public float? SplineLength => SplineLengthInternal;

	public UCurveFloat? PianoGameplayAlphaPositionCurve => PianoGameplayAlphaPositionCurveInternal;

	public float? UiTextDebugFixedDuration => UiTextDebugFixedDurationInternal;

	public bool UiTextDebugEnable => UiTextDebugEnableInternal;

	public bool UiTextDebugShowWidthHeightRatio => UiTextDebugShowWidthHeightRatioInternal;

	public EPianoGameplayStage GameplayStage
	{
		get
		{
			return GameplayStageInternal;
		}
		set
		{
			GameplayStageInternal = value;
			EventSystem.Instance.Emit(EEventName.OnPianoGameplayStageChanged, value);
		}
	}

	public bool IsInPianoGameplay => IsInPianoGameplayInternal;

	public static PianoGameplayModel Instance => _Instance;

	public void LoadPianoGameplaySetting()
	{
		if (PianoGameplaySettingInternal != null || IsPianoGameplaySettingLoading)
		{
			return;
		}
		IsPianoGameplaySettingLoading = true;
		int generation = PianoGameplaySettingLoadGeneration;
		ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)29), (Action)(() =>
		{
			if (generation == PianoGameplaySettingLoadGeneration)
			{
				bool hasCallback = false;
				int num = ResourceSystem.Instance.LoadAsync<BP_PianoGameplaySetting_C>("/Game/Aki/Data/Gameplay/PianoGameplay/DA_PianoGameplaySetting.DA_PianoGameplaySetting", (Action<BP_PianoGameplaySetting_C, string>)((BP_PianoGameplaySetting_C? setting, string _) =>
				{
					hasCallback = true;
					if (generation == PianoGameplaySettingLoadGeneration)
					{
						PianoGameplaySettingLoadHandle = -1;
						IsPianoGameplaySettingLoading = false;
						PianoGameplaySettingInternal = setting;
						PianoGameplayAlphaPositionCurveInternal = PianoGameplaySetting?.FlowMaskAlphaPositionCurve;
					}
				}), 100, "js_undefined");
				if (!hasCallback && num != -1)
				{
					PianoGameplaySettingLoadHandle = num;
				}
			}
		}), "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CLoadSplitScreenSource_003Ed__46))]
	private UniTask LoadSplitScreenSource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSplitScreenSource_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSplitScreenSource_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSplitScreenMaterial_003Ed__47))]
	private UniTask LoadSplitScreenMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSplitScreenMaterial_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSplitScreenMaterial_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask[] EnterGameplay()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UniTask[] result = new UniTask[2]
		{
			LoadSplitScreenSource(),
			LoadSplitScreenMaterial()
		};
		IsInPianoGameplayInternal = true;
		return result;
	}

	public void ExitGameplay()
	{
		SplitScreenLoadGeneration++;
		if (SplitScreenBpClassLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SplitScreenBpClassLoadHandle);
			SplitScreenBpClassLoadHandle = -1;
		}
		if (SplitScreenMaterialLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SplitScreenMaterialLoadHandle);
			SplitScreenMaterialLoadHandle = -1;
		}
		CustomPromise? splitScreenBpClassLoadPromise = SplitScreenBpClassLoadPromise;
		if (splitScreenBpClassLoadPromise != null)
		{
			splitScreenBpClassLoadPromise.SetResult();
		}
		CustomPromise? splitScreenMaterialLoadPromise = SplitScreenMaterialLoadPromise;
		if (splitScreenMaterialLoadPromise != null)
		{
			splitScreenMaterialLoadPromise.SetResult();
		}
		SplitScreenBpClassLoadPromise = null;
		SplitScreenMaterialLoadPromise = null;
		SplitScreenBpClassInternal = null;
		SplitScreenMaterialInternal = null;
		if (SplineIdInternal.HasValue)
		{
			GameSplineModel.Instance.ReleaseSpline(SplineIdInternal.Value, GameplayEntityIdInternal.Value);
		}
		SplineIdInternal = null;
		GameplayEntityIdInternal = null;
		SplineComponentInternal = null;
		SplineLengthInternal = 0f;
		IsInPianoGameplayInternal = false;
	}

	public void AddPianoQteBtnItem(PianoQteBtnItem item)
	{
		BtnPianoItemList.Add(item);
	}

	public void ClearPianoQteBtnItemList()
	{
		if (BtnPianoItemList.Count > 0)
		{
			BtnPianoItemList.RemoveRange(0, BtnPianoItemList.Count);
		}
	}

	protected override bool OnClear()
	{
		PianoGameplaySettingLoadGeneration++;
		if (PianoGameplaySettingLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(PianoGameplaySettingLoadHandle);
			PianoGameplaySettingLoadHandle = -1;
		}
		IsPianoGameplaySettingLoading = false;
		ExitGameplay();
		PianoGameplaySettingInternal = null;
		if (SplineIdInternal.HasValue)
		{
			GameSplineModel.Instance.ReleaseSpline(SplineIdInternal.Value, GameplayEntityIdInternal.Value);
		}
		SplineIdInternal = null;
		GameplayEntityIdInternal = null;
		SplineComponentInternal = null;
		SplineLengthInternal = 0f;
		UiTextDebugShowWidthHeightRatioInternal = false;
		return true;
	}

	public void SetSplineComponent(int splineId, int id)
	{
		USplineComponent val = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, id);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("splineId", splineId);
			buffer[1] = ("Id", id);
			instance.Error((ELogModule)46, (ELogAuthor)94, "[SetSplineComponent] 获取样条组件失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SplineComponentInternal = val;
			SplineIdInternal = splineId;
			GameplayEntityIdInternal = id;
			SplineLengthInternal = val.GetSplineLength();
		}
	}

	public void SetUiTextDebugEnable(bool enable, float duration)
	{
		UiTextDebugEnableInternal = enable;
		UiTextDebugFixedDurationInternal = duration * 1000f;
		EventSystem.Instance.Emit(EEventName.OnUiTextEnableUseDebugFixedDuration, enable, UiTextDebugFixedDurationInternal.Value);
	}

	public void SetUiTextDebugShowWidthHeightRatio(bool enable)
	{
		UiTextDebugShowWidthHeightRatioInternal = enable;
	}

	public static PianoGameplayModel GetOrCreateInstance()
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
		_Instance = new PianoGameplayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PianoGameplayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
