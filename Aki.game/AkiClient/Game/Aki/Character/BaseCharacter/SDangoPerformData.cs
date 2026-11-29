using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SDangoPerformData.SDangoPerformData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SDangoPerformData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SDangoPerformData.SDangoPerformData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_动画类型;

	internal static int __PropertyOffset_动画目标类型;

	internal static int __PropertyOffset_堆叠上方团子动画类型;

	internal static int __PropertyOffset_持续时间;

	internal static int __PropertyOffset_特效列表;

	private TArray<SDangoPerformEffectData>? _特效列表;

	public unsafe TEnumAsByte<EDangoActionPerformType> 动画类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDangoActionPerformType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画类型), value);
		}
	}

	public unsafe TEnumAsByte<EDangoActionTargetType> 动画目标类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDangoActionTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画目标类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画目标类型), value);
		}
	}

	public unsafe TEnumAsByte<EDangoActionPerformType> 堆叠上方团子动画类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDangoActionPerformType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠上方团子动画类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠上方团子动画类型), value);
		}
	}

	public unsafe int 持续时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间) = value;
		}
	}

	public TArray<SDangoPerformEffectData> 特效列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _特效列表 ?? (_特效列表 = new TArray<SDangoPerformEffectData>(((UnrealObject)this).NativePtr + __PropertyOffset_特效列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SDangoPerformEffectData>(特效列表, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SDangoPerformData.SDangoPerformData", ref _ScriptStructPtr));
	}

	public SDangoPerformData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SDangoPerformData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SDangoPerformData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SDangoPerformData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SDangoPerformData(Pointer, MemoryOwner);
	}
}
