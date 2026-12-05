using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.UiNavigation.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/UiNavigation/Struct/SNavigationMode.SNavigationMode")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNavigationMode : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiNavigation/Struct/SNavigationMode.SNavigationMode";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TopMode;

	internal static int __PropertyOffset_TopActor;

	internal static int __PropertyOffset_DownMode;

	internal static int __PropertyOffset_DownActor;

	internal static int __PropertyOffset_LeftMode;

	internal static int __PropertyOffset_LeftActor;

	internal static int __PropertyOffset_RightMode;

	internal static int __PropertyOffset_RightActor;

	public unsafe EUISelectableNavigationMode TopMode
	{
		get
		{
			return (EUISelectableNavigationMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_TopMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_TopMode) = (sbyte)(int)value;
		}
	}

	public unsafe AActor? TopActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TopActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TopActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe EUISelectableNavigationMode DownMode
	{
		get
		{
			return (EUISelectableNavigationMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownMode) = (sbyte)(int)value;
		}
	}

	public unsafe AActor? DownActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DownActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DownActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe EUISelectableNavigationMode LeftMode
	{
		get
		{
			return (EUISelectableNavigationMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMode) = (sbyte)(int)value;
		}
	}

	public unsafe AActor? LeftActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe EUISelectableNavigationMode RightMode
	{
		get
		{
			return (EUISelectableNavigationMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMode) = (sbyte)(int)value;
		}
	}

	public unsafe AActor? RightActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RightActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RightActor), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiNavigation/Struct/SNavigationMode.SNavigationMode", ref _ScriptStructPtr));
	}

	public SNavigationMode()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNavigationMode(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNavigationMode(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationMode(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationMode(Pointer, MemoryOwner);
	}
}
