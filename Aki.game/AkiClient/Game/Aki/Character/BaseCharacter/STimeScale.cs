using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/STimeScale.STimeScale")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class STimeScale : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/STimeScale.STimeScale";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_时间膨胀变化曲线;

	internal static int __PropertyOffset_时间膨胀时长;

	internal static int __PropertyOffset_时间膨胀值;

	internal static int __PropertyOffset_优先级;

	public unsafe UCurveFloat? 时间膨胀变化曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀变化曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀变化曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 时间膨胀时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀时长) = value;
		}
	}

	public unsafe float 时间膨胀值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀值) = value;
		}
	}

	public unsafe int 优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_优先级) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/STimeScale.STimeScale", ref _ScriptStructPtr));
	}

	public STimeScale()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public STimeScale(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public STimeScale(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new STimeScale(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new STimeScale(Pointer, MemoryOwner);
	}
}
