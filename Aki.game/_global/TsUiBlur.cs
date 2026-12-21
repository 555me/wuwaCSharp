using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiComponent/Effect/TsUiBlur.TsUiBlur_C")]
public class TsUiBlur : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnableUiBlur_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiComponent/Effect/TsUiBlur.TsUiBlur_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_OverrideItem;

	private static int __PropertyOffset_EnableUiBlur;

	private static int __PropertyOffset_ApplyItem;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? OverrideItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideItem), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableUiBlur
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableUiBlur);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableUiBlur) = value;
		}
	}

	[Obsolete("已废弃，请改用OverrideItem，UUIItem可以用GetOwner()")]
	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UUIItem? ApplyItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ApplyItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ApplyItem), (IUnrealUObject)(object)value);
		}
	}

	[Obsolete]
	private UUIItem? GetUiBlurComponent()
	{
		if (OverrideItem != null)
		{
			USceneComponent rootComponent = OverrideItem.RootComponent;
			return (UUIItem?)(object)((rootComponent is UUIItem) ? rootComponent : null);
		}
		return ApplyItem;
	}

	[Obsolete]
	private void SetGlobalBlurUiItem()
	{
		if (ApplyItem != null)
		{
			UUIItem? uiBlurComponent = GetUiBlurComponent();
			UUIItem? applyItem = ApplyItem;
			ULGUIBPLibrary.SetGlobalBlurUIItem(uiBlurComponent, (applyItem != null) ? UObjectGlobals.GetWorld((UObject)(object)applyItem) : null);
		}
	}

	private void ResetGlobalBlurUiItem()
	{
		ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectGlobals.GetWorld((UObject)(object)GlobalData.GameInstance));
	}

	[Obsolete("已废弃，请改为直接赋值EnableUiBlur然后调用所属UiViewBase的RefreshUiBlurBehaviour()")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetEnableUiBlur(bool value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiBlur) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetEnableUiBlur"), StaticClass(), ref num, ref num2))
		{
			SetEnableUiBlur_Implementation(value);
			return;
		}
		__SetEnableUiBlur_FunctionParams* ptr = (__SetEnableUiBlur_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	[Obsolete]
	protected void SetEnableUiBlur_Implementation(bool value)
	{
		EnableUiBlur = value;
		if (value)
		{
			SetGlobalBlurUiItem();
		}
		else
		{
			ResetGlobalBlurUiItem();
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiComponent/Effect/TsUiBlur.TsUiBlur_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiBlur()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiBlur(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiBlur(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_SetEnableUiBlur_Implementation(__SetEnableUiBlur_FunctionParams* __Params)
	{
		SetEnableUiBlur_Implementation(__Params->value);
	}
}
