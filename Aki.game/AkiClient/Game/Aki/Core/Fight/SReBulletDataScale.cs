using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataScale.SReBulletDataScale")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataScale : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataScale.SReBulletDataScale";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_缩放倍率;

	internal static int __PropertyOffset_缩放倍率曲线;

	internal static int __PropertyOffset_特定形状开关;

	public unsafe FVector 缩放倍率
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放倍率));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放倍率), value);
		}
	}

	public unsafe UCurveVector? 缩放倍率曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放倍率曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放倍率曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 特定形状开关
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_特定形状开关);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_特定形状开关) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataScale.SReBulletDataScale", ref _ScriptStructPtr));
	}

	public SReBulletDataScale()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataScale(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataScale(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataScale(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataScale(Pointer, MemoryOwner);
	}
}
