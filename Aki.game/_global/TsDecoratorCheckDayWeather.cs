using System;
using AkiClient.Game.Aki.Data.Common.Enum;
using AkiClient.Game.Aki.Data.Condition.Enum;
using CSharpScript.Game.Module.Weather;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckDayWeather.TsDecoratorCheckDayWeather_C")]
public class TsDecoratorCheckDayWeather : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const int DAY_MINITE_START = 360;

	private const int DAY_MINITE_END = 1080;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckDayWeather.TsDecoratorCheckDayWeather_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CheckDayState;

	private static int __PropertyOffset_CheckWeatherState;

	private static int __PropertyOffset_ConditionType;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EDayState CheckDayState
	{
		get
		{
			return *(EDayState*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDayState);
		}
		set
		{
			*(EDayState*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDayState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EWeatherState CheckWeatherState
	{
		get
		{
			return *(EWeatherState*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckWeatherState);
		}
		set
		{
			*(EWeatherState*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckWeatherState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe SConditionGroupType ConditionType
	{
		get
		{
			return *(SConditionGroupType*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType);
		}
		set
		{
			*(SConditionGroupType*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool PerformConditionCheckAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckDayWeather) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
		{
			return PerformConditionCheckAI_Implementation(ownerController, controlledPawn);
		}
		__PerformConditionCheckAI_FunctionParams* ptr = (__PerformConditionCheckAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__PerformConditionCheckAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__PerformConditionCheckAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__PerformConditionCheckAI_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		WeatherDefines.EWeatherType currentWeatherType = WeatherModel.Instance.GetCurrentWeatherType();
		bool flag = false;
		flag = ((CheckDayState != EDayState.白天) ? (!TimeOfDayController.Instance.CheckInMinuteSpan(360, 1080)) : TimeOfDayController.Instance.CheckInMinuteSpan(360, 1080));
		bool flag2 = false;
		switch (currentWeatherType)
		{
		case WeatherDefines.EWeatherType.Sunny:
			flag2 = CheckWeatherState == EWeatherState.晴天;
			break;
		case WeatherDefines.EWeatherType.Cloudy:
			flag2 = CheckWeatherState == EWeatherState.多云;
			break;
		case WeatherDefines.EWeatherType.Rainy:
			flag2 = CheckWeatherState == EWeatherState.下雨;
			break;
		case WeatherDefines.EWeatherType.ThunderRain:
			flag2 = CheckWeatherState == EWeatherState.打雷;
			break;
		case WeatherDefines.EWeatherType.Snowy:
			flag2 = CheckWeatherState == EWeatherState.下雪;
			break;
		}
		if (ConditionType != SConditionGroupType.AND)
		{
			return flag | flag2;
		}
		return flag & flag2;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckDayWeather.TsDecoratorCheckDayWeather_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorCheckDayWeather()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorCheckDayWeather(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorCheckDayWeather(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_PerformConditionCheckAI_Implementation(__PerformConditionCheckAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__PerformConditionCheckAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__PerformConditionCheckAI_FunctionParams)__Params).ControlledPawn);
		((__PerformConditionCheckAI_FunctionParams)__Params).__Result = PerformConditionCheckAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
