using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SReadEntityInfo.SReadEntityInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReadEntityInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SReadEntityInfo.SReadEntityInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EntityType;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_EntityLogic;

	internal static int __PropertyOffset_ModelId;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_MainType;

	internal static int __PropertyOffset_SubType;

	internal static int __PropertyOffset_Tags;

	internal static int __PropertyOffset_TrackHeight;

	public unsafe string EntityType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType), value);
		}
	}

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe string EntityLogic
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityLogic));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityLogic), value);
		}
	}

	public unsafe int ModelId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelId) = value;
		}
	}

	public unsafe int HalfHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HalfHeight) = value;
		}
	}

	public unsafe string MainType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainType), value);
		}
	}

	public unsafe string SubType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubType), value);
		}
	}

	public unsafe string Tags
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tags));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tags), value);
		}
	}

	public unsafe int TrackHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackHeight) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SReadEntityInfo.SReadEntityInfo", ref _ScriptStructPtr));
	}

	public SReadEntityInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReadEntityInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReadEntityInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReadEntityInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReadEntityInfo(Pointer, MemoryOwner);
	}
}
