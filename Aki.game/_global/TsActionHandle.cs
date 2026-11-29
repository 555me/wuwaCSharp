using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Controller/TsActionHandle.TsActionHandle_C")]
public class TsActionHandle : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnPressAction_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnReleaseAction_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	private Action<string, bool, FKey>? OnInputActionCallback;

	private Stat? OnPressStat;

	private Stat? OnReleaseStat;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Controller/TsActionHandle.TsActionHandle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PlayerController;

	private static int __PropertyOffset_ActionName;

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
	private unsafe string ActionName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName), value);
		}
	}

	public void Initialize(TsBasePlayerController playerController)
	{
		PlayerController = playerController;
		OnPressStat = Stat.Create("TsActionHandle.OnPressAction", "", "STATGROUP_KuroBattle");
		OnReleaseStat = Stat.Create("TsActionHandle.OnReleaseAction", "", "STATGROUP_KuroBattle");
	}

	public void Reset()
	{
		PlayerController = null;
		ActionName = string.Empty;
		OnInputActionCallback = null;
	}

	public void AddActionBinding(string actionName, Action<string, bool, FKey>? onInputAction)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (onInputAction == null)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)10, "添加Action输入绑定时，回调不存在", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return;
		}
		ActionName = actionName;
		OnInputActionCallback = onInputAction;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(actionName);
		if (dynamicFName.HasValue)
		{
			TsBasePlayerController? playerController = PlayerController;
			if (playerController != null)
			{
				FName value = dynamicFName.Value;
				FName val = new FName("OnPressAction");
				((ABasePlayerController)playerController).AddActionBinding(ref value, (EInputEvent)0, (UObject)(object)this, ref val);
			}
			TsBasePlayerController? playerController2 = PlayerController;
			if (playerController2 != null)
			{
				FName value = dynamicFName.Value;
				FName val = new FName("OnReleaseAction");
				((ABasePlayerController)playerController2).AddActionBinding(ref value, (EInputEvent)1, (UObject)(object)this, ref val);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnPressAction(FKey key)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsActionHandle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPressAction"), StaticClass(), ref num, ref num2))
		{
			OnPressAction_Implementation(key);
			return;
		}
		__OnPressAction_FunctionParams* ptr = (__OnPressAction_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), (key != null) ? ((UnrealObject)key).NativePtr : 0, 1, false);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnPressAction_Implementation(FKey key)
	{
		OnInputActionCallback?.Invoke(ActionName, arg2: true, key);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnReleaseAction(FKey key)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsActionHandle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnReleaseAction"), StaticClass(), ref num, ref num2))
		{
			OnReleaseAction_Implementation(key);
			return;
		}
		__OnReleaseAction_FunctionParams* ptr = (__OnReleaseAction_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), (key != null) ? ((UnrealObject)key).NativePtr : 0, 1, false);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnReleaseAction_Implementation(FKey key)
	{
		OnInputActionCallback?.Invoke(ActionName, arg2: false, key);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Controller/TsActionHandle.TsActionHandle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsActionHandle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsActionHandle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsActionHandle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_OnPressAction_Implementation(__OnPressAction_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnPressAction_Implementation(key);
	}

	protected unsafe virtual void __CPPCALL_OnReleaseAction_Implementation(__OnReleaseAction_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnReleaseAction_Implementation(key);
	}
}
