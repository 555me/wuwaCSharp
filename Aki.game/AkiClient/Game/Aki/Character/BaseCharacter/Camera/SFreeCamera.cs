using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SFreeCamera.SFreeCamera")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFreeCamera : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SFreeCamera.SFreeCamera";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PC生效;

	internal static int __PropertyOffset_手机生效;

	internal static int __PropertyOffset_初始位置;

	internal static int __PropertyOffset_初始旋转;

	internal static int __PropertyOffset_初始FOV;

	internal static int __PropertyOffset_初始输入模式;

	internal static int __PropertyOffset_限制;

	private TMap<TEnumAsByte<EFreeCameraLimit>, float>? _限制;

	public unsafe bool PC生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC生效) = value;
		}
	}

	public unsafe bool 手机生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_手机生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_手机生效) = value;
		}
	}

	public unsafe FVector 初始位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始位置), value);
		}
	}

	public unsafe FRotator 初始旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始旋转), value);
		}
	}

	public unsafe float 初始FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始FOV) = value;
		}
	}

	public unsafe TEnumAsByte<EFreeCameraInputMode> 初始输入模式
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFreeCameraInputMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始输入模式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始输入模式), value);
		}
	}

	public TMap<TEnumAsByte<EFreeCameraLimit>, float> 限制
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _限制 ?? (_限制 = new TMap<TEnumAsByte<EFreeCameraLimit>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_限制, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFreeCameraLimit>, float>(限制, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SFreeCamera.SFreeCamera", ref _ScriptStructPtr));
	}

	public SFreeCamera()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFreeCamera(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFreeCamera(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFreeCamera(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFreeCamera(Pointer, MemoryOwner);
	}
}
