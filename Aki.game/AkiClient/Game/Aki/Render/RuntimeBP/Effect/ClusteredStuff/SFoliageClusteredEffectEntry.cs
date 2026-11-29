using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.ClusteredStuff;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/ClusteredStuff/SFoliageClusteredEffectEntry.SFoliageClusteredEffectEntry")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFoliageClusteredEffectEntry : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/ClusteredStuff/SFoliageClusteredEffectEntry.SFoliageClusteredEffectEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FoliageType;

	internal static int __PropertyOffset_EffectSetting;

	internal static int __PropertyOffset_NumMin;

	internal static int __PropertyOffset_NumMax;

	public unsafe UFoliageType? FoliageType
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UFoliageType>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FoliageType));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FoliageType), (IUnrealUObject)(object)value);
		}
	}

	public unsafe EffectClusteredStuffSettings? EffectSetting
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectClusteredStuffSettings>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSetting));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSetting), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int NumMin
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumMin);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumMin) = value;
		}
	}

	public unsafe int NumMax
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumMax);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumMax) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Effect/ClusteredStuff/SFoliageClusteredEffectEntry.SFoliageClusteredEffectEntry", ref _ScriptStructPtr));
	}

	public SFoliageClusteredEffectEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFoliageClusteredEffectEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFoliageClusteredEffectEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFoliageClusteredEffectEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFoliageClusteredEffectEntry(Pointer, MemoryOwner);
	}
}
