using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMovementRotationSetting.SMovementRotationSetting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovementRotationSetting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMovementRotationSetting.SMovementRotationSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_最小旋转速度;

	internal static int __PropertyOffset_最大旋转速度;

	internal static int __PropertyOffset_最小角度差;

	internal static int __PropertyOffset_最大角度差;

	internal static int __PropertyOffset_渐变曲线;

	private SBaseCurve? _渐变曲线;

	public unsafe float 最小旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小旋转速度) = value;
		}
	}

	public unsafe float 最大旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大旋转速度) = value;
		}
	}

	public unsafe float 最小角度差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小角度差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小角度差) = value;
		}
	}

	public unsafe float 最大角度差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大角度差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大角度差) = value;
		}
	}

	public SBaseCurve 渐变曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _渐变曲线 ?? (_渐变曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_渐变曲线, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_渐变曲线, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMovementRotationSetting.SMovementRotationSetting", ref _ScriptStructPtr));
	}

	public SMovementRotationSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovementRotationSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovementRotationSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementRotationSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementRotationSetting(Pointer, MemoryOwner);
	}
}
