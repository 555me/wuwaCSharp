using System;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePreloadPlot.TsAnimNotifyStatePreloadPlot_C")]
public class TsAnimNotifyStatePreloadPlot : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private string? PlotListName;

	private int PlotId;

	private int StateId;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePreloadPlot.TsAnimNotifyStatePreloadPlot_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PlotName;

	private static int __PropertyOffset_跳过UI等待;

	private static int __PropertyOffset_锁定镜头状态;

	private static int __PropertyOffset_提前隐藏战斗界面;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string PlotName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlotName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlotName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 跳过UI等待
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳过UI等待);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳过UI等待) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 锁定镜头状态
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头状态);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头状态) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 提前隐藏战斗界面
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_提前隐藏战斗界面);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_提前隐藏战斗界面) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePreloadPlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (val == null)
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)val));
		if ((int)worldType == 2 || (int)worldType == 4)
		{
			return false;
		}
		if (PlotName == null || PlotName.Length == 0)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)75, "TsAnimNotifyStatePreloadPlot 剧情引用未填写", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		string[] array = PlotName.Split(',');
		if (array.Length != 3)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)75, "TsAnimNotifyStatePreloadPlot PlotArray数量不对", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		string text = array[0];
		string text2 = array[1];
		string text3 = array[2];
		bool flag = int.TryParse(text2, out var result);
		bool flag2 = int.TryParse(text3, out var result2);
		if (text.Length == 0 || text2.Length == 0 || text3.Length == 0 || !flag || !flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PlotName", PlotName);
			buffer[1] = ("PlotId", text2);
			buffer[2] = ("StateId", text3);
			instance.Error((ELogModule)112, (ELogAuthor)75, "TsAnimNotifyStatePreloadPlot 不存在的播放信息", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		PlotListName = text;
		PlotId = result;
		StateId = result2;
		Log.Instance.Info((ELogModule)112, (ELogAuthor)75, "蒙太奇触发预加载剧情", new ReadOnlySpan<(string, object)>(("PlotName", (object)PlotName)));
		Preload(text, result, result2);
		PlotModel.Instance.AnsPreloadMark = true;
		if (提前隐藏战斗界面)
		{
			EUiViewName mainViewName = UiModel.Instance.MainViewName;
			UiManager.Instance.GetViewByName(mainViewName)?.HideAsync();
		}
		PlotController.Instance.RegisterOnMontageEnd(PlotListName, PlotId, StateId, (meshComp != null) ? meshComp.GetAnimInstance() : null);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePreloadPlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "无缝进演出预准备";
	}

	private void Preload(string plotListName, int intPlotId, int intStateId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PreloadControllerNew.Instance?.PreloadPlot(plotListName, intPlotId, intStateId, 999);
		PreloadControllerNew.Instance?.PreloadPlotUi(plotListName, intPlotId, intStateId);
		if (PlotModel.Instance != null)
		{
			PlotModel.Instance.SeamlessLockState = 锁定镜头状态;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePreloadPlot.TsAnimNotifyStatePreloadPlot_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStatePreloadPlot()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStatePreloadPlot(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStatePreloadPlot(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
