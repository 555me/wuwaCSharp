using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.UiNavigation.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/UiNavigation/Struct/SNavigationDynamicListenerConfig.SNavigationDynamicListenerConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNavigationDynamicListenerConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiNavigation/Struct/SNavigationDynamicListenerConfig.SNavigationDynamicListenerConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Index;

	internal static int __PropertyOffset_LayoutActor;

	internal static int __PropertyOffset_ScrollActor;

	internal static int __PropertyOffset_NeedWaitRegister;

	public unsafe int Index
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Index);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Index) = value;
		}
	}

	public unsafe AActor? LayoutActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LayoutActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LayoutActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? ScrollActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool NeedWaitRegister
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedWaitRegister);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedWaitRegister) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiNavigation/Struct/SNavigationDynamicListenerConfig.SNavigationDynamicListenerConfig", ref _ScriptStructPtr));
	}

	public SNavigationDynamicListenerConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNavigationDynamicListenerConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNavigationDynamicListenerConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationDynamicListenerConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationDynamicListenerConfig(Pointer, MemoryOwner);
	}
}
