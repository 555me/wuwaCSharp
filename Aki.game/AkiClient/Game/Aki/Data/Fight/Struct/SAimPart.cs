using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SAimPart.SAimPart")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAimPart : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SAimPart.SAimPart";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BoneName;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_RadiusIn;

	internal static int __PropertyOffset_RadiusOut;

	internal static int __PropertyOffset_RadiusOutOnStart;

	internal static int __PropertyOffset_MobileCorrect;

	internal static int __PropertyOffset_GamePadCorrect;

	internal static int __PropertyOffset_忽略的骨骼碰撞;

	public unsafe string BoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName), value);
		}
	}

	public unsafe FVector Offset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset), value);
		}
	}

	public unsafe float RadiusIn
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusIn);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusIn) = value;
		}
	}

	public unsafe float RadiusOut
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusOut);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusOut) = value;
		}
	}

	public unsafe float RadiusOutOnStart
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusOutOnStart);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusOutOnStart) = value;
		}
	}

	public unsafe float MobileCorrect
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileCorrect);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileCorrect) = value;
		}
	}

	public unsafe float GamePadCorrect
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamePadCorrect);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamePadCorrect) = value;
		}
	}

	public unsafe string 忽略的骨骼碰撞
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略的骨骼碰撞));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略的骨骼碰撞), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SAimPart.SAimPart", ref _ScriptStructPtr));
	}

	public SAimPart()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAimPart(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAimPart(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAimPart(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAimPart(Pointer, MemoryOwner);
	}
}
