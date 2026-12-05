using System;
using AkiClient.Game.Aki.Data.PathLine.PathLine_Bullet;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionSpline.SBatchBulletPositionSpline")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBatchBulletPositionSpline : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SBatchBulletPositionSpline.SBatchBulletPositionSpline";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SplineClass;

	internal static int __PropertyOffset_StartKey;

	internal static int __PropertyOffset_EndKey;

	internal static int __PropertyOffset_RotatorKey;

	internal static int __PropertyOffset_DurationKey;

	internal static int __PropertyOffset_Delay;

	internal static int __PropertyOffset_DestroyAllOnEnd;

	internal static int __PropertyOffset_DestroySummonBullet;

	internal static int __PropertyOffset_BulletIdOfEnd;

	internal static int __PropertyOffset_EffectOfEnd;

	internal static int __PropertyOffset_BulletIdOnBreak;

	internal static int __PropertyOffset_EffectOnBreak;

	public TSoftClassPtr<BP_BasePathLineBullet_C> SplineClass
	{
		get
		{
			return new TSoftClassPtr<BP_BasePathLineBullet_C>(((UnrealObject)this).NativePtr + __PropertyOffset_SplineClass, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SplineClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string StartKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartKey), value);
		}
	}

	public unsafe string EndKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndKey), value);
		}
	}

	public unsafe string RotatorKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorKey), value);
		}
	}

	public unsafe string DurationKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DurationKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DurationKey), value);
		}
	}

	public unsafe float Delay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delay) = value;
		}
	}

	public unsafe bool DestroyAllOnEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyAllOnEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyAllOnEnd) = value;
		}
	}

	public unsafe bool DestroySummonBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroySummonBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroySummonBullet) = value;
		}
	}

	public unsafe string BulletIdOfEnd
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletIdOfEnd));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletIdOfEnd), value);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> EffectOfEnd
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOfEnd, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOfEnd, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string BulletIdOnBreak
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletIdOnBreak));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletIdOnBreak), value);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> EffectOnBreak
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOnBreak, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOnBreak, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionSpline.SBatchBulletPositionSpline", ref _ScriptStructPtr));
	}

	public SBatchBulletPositionSpline()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBatchBulletPositionSpline(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBatchBulletPositionSpline(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionSpline(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionSpline(Pointer, MemoryOwner);
	}
}
