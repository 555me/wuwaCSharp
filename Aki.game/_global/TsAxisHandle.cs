using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Controller/TsAxisHandle.TsAxisHandle_C")]
public class TsAxisHandle : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnInputAxis_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	private Stat? OnInputStat;

	private Action<string, float>? OnInputAxisCallback;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Controller/TsAxisHandle.TsAxisHandle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PlayerController;

	private static int __PropertyOffset_AxisName;

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe TsBasePlayerController? PlayerController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBasePlayerController>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerController), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe string AxisName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AxisName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AxisName), value);
		}
	}

	public void Initialize(TsBasePlayerController playerController)
	{
		PlayerController = playerController;
		OnInputStat = Stat.Create("TsAxisHandle.OnInputAxis", "", "STATGROUP_KuroBattle");
	}

	public void Reset()
	{
		PlayerController = null;
		AxisName = string.Empty;
		OnInputAxisCallback = null;
	}

	public void AddAxisBinding(string axisName, Action<string, float>? onInputAxis)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (onInputAxis == null)
		{
			Log.Instance.Error((ELogModule)145, (ELogAuthor)10, "添加Axis输入绑定时，回调不存在", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
			return;
		}
		AxisName = axisName;
		OnInputAxisCallback = onInputAxis;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(axisName);
		if (dynamicFName.HasValue)
		{
			TsBasePlayerController? playerController = PlayerController;
			if (playerController != null)
			{
				FName value = dynamicFName.Value;
				FName val = new FName("OnInputAxis");
				((ABasePlayerController)playerController).AddAxisBinding(ref value, (UObject)(object)this, ref val);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnInputAxis(float value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAxisHandle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnInputAxis"), StaticClass(), ref num, ref num2))
		{
			OnInputAxis_Implementation(value);
			return;
		}
		__OnInputAxis_FunctionParams* ptr = (__OnInputAxis_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnInputAxis_Implementation(float value)
	{
		OnInputAxisCallback?.Invoke(AxisName, value);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Controller/TsAxisHandle.TsAxisHandle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAxisHandle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAxisHandle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAxisHandle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_OnInputAxis_Implementation(__OnInputAxis_FunctionParams* __Params)
	{
		OnInputAxis_Implementation(__Params->value);
	}
}
