using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Audio;

[UnrealObjectPath("/Game/Aki/Audio/SFootstepAudioEventParam.SFootstepAudioEventParam")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFootstepAudioEventParam : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Audio/SFootstepAudioEventParam.SFootstepAudioEventParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_碰撞信息;

	private FHitResult? _碰撞信息;

	internal static int __PropertyOffset_状态_地面_Walk;

	internal static int __PropertyOffset_状态_地面_Run;

	internal static int __PropertyOffset_状态_地面_Sprint;

	internal static int __PropertyOffset_状态_跑停_WalkStop;

	internal static int __PropertyOffset_状态_跑停_RunStop;

	internal static int __PropertyOffset_状态_跑停_SprintStop;

	internal static int __PropertyOffset_缓存角色位置;

	internal static int __PropertyOffset_WalkAkAudioEvent;

	internal static int __PropertyOffset_RunAkAudioEvent;

	internal static int __PropertyOffset_SprintAkAudioEvent;

	internal static int __PropertyOffset_FallbackAkAudioEvent;

	public FHitResult 碰撞信息
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FHitResult obj = _碰撞信息;
			if (obj == null)
			{
				FHitResult val = new FHitResult(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞信息, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FHitResult val2 = val;
				_碰撞信息 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_碰撞信息, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 状态_地面_Walk
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Walk);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Walk) = value;
		}
	}

	public unsafe bool 状态_地面_Run
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Run);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Run) = value;
		}
	}

	public unsafe bool 状态_地面_Sprint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Sprint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Sprint) = value;
		}
	}

	public unsafe bool 状态_跑停_WalkStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_WalkStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_WalkStop) = value;
		}
	}

	public unsafe bool 状态_跑停_RunStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_RunStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_RunStop) = value;
		}
	}

	public unsafe bool 状态_跑停_SprintStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_SprintStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_SprintStop) = value;
		}
	}

	public unsafe FVector 缓存角色位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缓存角色位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缓存角色位置), value);
		}
	}

	public unsafe UAkAudioEvent? WalkAkAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkAkAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkAkAudioEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? RunAkAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RunAkAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RunAkAudioEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? SprintAkAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintAkAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintAkAudioEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? FallbackAkAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FallbackAkAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FallbackAkAudioEvent), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Audio/SFootstepAudioEventParam.SFootstepAudioEventParam", ref _ScriptStructPtr));
	}

	public SFootstepAudioEventParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFootstepAudioEventParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFootstepAudioEventParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFootstepAudioEventParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFootstepAudioEventParam(Pointer, MemoryOwner);
	}
}
