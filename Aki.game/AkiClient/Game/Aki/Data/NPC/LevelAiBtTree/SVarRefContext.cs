using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.NPC.LevelAiBtTree;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/NPC/LevelAiBtTree/SVarRefContext.SVarRefContext")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SVarRefContext : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/NPC/LevelAiBtTree/SVarRefContext.SVarRefContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_VarRefSource;

	internal static int __PropertyOffset_VarRefType;

	internal static int __PropertyOffset_RefId;

	internal static int __PropertyOffset_Key;

	internal static int __PropertyOffset_StringValue;

	internal static int __PropertyOffset_BoolValue;

	internal static int __PropertyOffset_FloatValue;

	internal static int __PropertyOffset_IntValue;

	internal static int __PropertyOffset_IsClientVariable;

	public unsafe string Type
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public unsafe string VarRefSource
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VarRefSource));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VarRefSource), value);
		}
	}

	public unsafe string VarRefType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VarRefType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VarRefType), value);
		}
	}

	public unsafe int RefId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefId) = value;
		}
	}

	public unsafe string Key
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Key));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Key), value);
		}
	}

	public unsafe string StringValue
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StringValue));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StringValue), value);
		}
	}

	public unsafe bool BoolValue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoolValue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoolValue) = value;
		}
	}

	public unsafe float FloatValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatValue) = value;
		}
	}

	public unsafe int IntValue
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IntValue);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IntValue) = value;
		}
	}

	public unsafe bool IsClientVariable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsClientVariable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsClientVariable) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/NPC/LevelAiBtTree/SVarRefContext.SVarRefContext", ref _ScriptStructPtr));
	}

	public SVarRefContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SVarRefContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SVarRefContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SVarRefContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SVarRefContext(Pointer, MemoryOwner);
	}
}
