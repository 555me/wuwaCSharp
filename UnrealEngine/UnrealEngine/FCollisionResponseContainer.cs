using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CollisionResponseContainer")]
[UnrealStructLayout(32, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FCollisionResponseContainer : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.CollisionResponseContainer";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WorldStatic;

	internal static int __PropertyOffset_WorldDynamic;

	internal static int __PropertyOffset_Pawn;

	internal static int __PropertyOffset_Visibility;

	internal static int __PropertyOffset_Camera;

	internal static int __PropertyOffset_PhysicsBody;

	internal static int __PropertyOffset_Vehicle;

	internal static int __PropertyOffset_Destructible;

	internal static int __PropertyOffset_EngineTraceChannel1;

	internal static int __PropertyOffset_EngineTraceChannel2;

	internal static int __PropertyOffset_EngineTraceChannel3;

	internal static int __PropertyOffset_EngineTraceChannel4;

	internal static int __PropertyOffset_EngineTraceChannel5;

	internal static int __PropertyOffset_EngineTraceChannel6;

	internal static int __PropertyOffset_GameTraceChannel1;

	internal static int __PropertyOffset_GameTraceChannel2;

	internal static int __PropertyOffset_GameTraceChannel3;

	internal static int __PropertyOffset_GameTraceChannel4;

	internal static int __PropertyOffset_GameTraceChannel5;

	internal static int __PropertyOffset_GameTraceChannel6;

	internal static int __PropertyOffset_GameTraceChannel7;

	internal static int __PropertyOffset_GameTraceChannel8;

	internal static int __PropertyOffset_GameTraceChannel9;

	internal static int __PropertyOffset_GameTraceChannel10;

	internal static int __PropertyOffset_GameTraceChannel11;

	internal static int __PropertyOffset_GameTraceChannel12;

	internal static int __PropertyOffset_GameTraceChannel13;

	internal static int __PropertyOffset_GameTraceChannel14;

	internal static int __PropertyOffset_GameTraceChannel15;

	internal static int __PropertyOffset_GameTraceChannel16;

	internal static int __PropertyOffset_GameTraceChannel17;

	internal static int __PropertyOffset_GameTraceChannel18;

	public unsafe TEnumAsByte<ECollisionResponse> WorldStatic
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_WorldStatic);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_WorldStatic) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> WorldDynamic
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_WorldDynamic);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_WorldDynamic) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> Pawn
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Pawn);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Pawn) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> Visibility
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Visibility);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Visibility) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> Camera
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Camera);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Camera) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> PhysicsBody
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_PhysicsBody);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_PhysicsBody) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> Vehicle
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Vehicle);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Vehicle) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> Destructible
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Destructible);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_Destructible) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel1
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel1);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel1) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel2
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel2);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel2) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel3
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel3);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel3) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel4
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel4);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel4) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel5
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel5);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel5) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> EngineTraceChannel6
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel6);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_EngineTraceChannel6) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel1
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel1);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel1) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel2
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel2);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel2) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel3
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel3);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel3) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel4
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel4);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel4) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel5
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel5);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel5) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel6
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel6);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel6) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel7
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel7);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel7) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel8
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel8);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel8) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel9
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel9);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel9) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel10
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel10);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel10) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel11
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel11);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel11) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel12
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel12);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel12) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel13
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel13);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel13) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel14
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel14);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel14) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel15
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel15);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel15) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel16
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel16);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel16) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel17
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel17);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel17) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> GameTraceChannel18
	{
		get
		{
			return *(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel18);
		}
		set
		{
			*(TEnumAsByte<ECollisionResponse>*)(NativePtr + __PropertyOffset_GameTraceChannel18) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.CollisionResponseContainer", ref _ScriptStructPtr);
	}

	public FCollisionResponseContainer()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCollisionResponseContainer(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCollisionResponseContainer(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCollisionResponseContainer(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCollisionResponseContainer(Pointer, MemoryOwner);
	}
}
