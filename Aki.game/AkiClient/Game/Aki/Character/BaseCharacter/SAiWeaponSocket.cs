using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SAiWeaponSocket.SAiWeaponSocket")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiWeaponSocket : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SAiWeaponSocket.SAiWeaponSocket";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AiModelConfig;

	private TMap<int, SWeaponSocket>? _AiModelConfig;

	internal static int __PropertyOffset_CollisionRadius;

	internal static int __PropertyOffset_Mass;

	public TMap<int, SWeaponSocket> AiModelConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AiModelConfig ?? (_AiModelConfig = new TMap<int, SWeaponSocket>(((UnrealObject)this).NativePtr + __PropertyOffset_AiModelConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, SWeaponSocket>(AiModelConfig, value);
		}
	}

	public unsafe float CollisionRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRadius) = value;
		}
	}

	public unsafe float Mass
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mass);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mass) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SAiWeaponSocket.SAiWeaponSocket", ref _ScriptStructPtr));
	}

	public SAiWeaponSocket()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiWeaponSocket(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiWeaponSocket(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiWeaponSocket(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiWeaponSocket(Pointer, MemoryOwner);
	}
}
