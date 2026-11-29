using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/STargetSelectionConfig.STargetSelectionConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class STargetSelectionConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/STargetSelectionConfig.STargetSelectionConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DisplayName;

	internal static int __PropertyOffset_SelectionMode;

	internal static int __PropertyOffset_GapTime;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_ScreenRadius;

	internal static int __PropertyOffset_DistanceWeight;

	internal static int __PropertyOffset_ScreenRadiusWeight;

	internal static int __PropertyOffset_TargetRequiredTags;

	private FGameplayTagContainer? _TargetRequiredTags;

	internal static int __PropertyOffset_TargetIgnoredTags;

	private FGameplayTagContainer? _TargetIgnoredTags;

	internal static int __PropertyOffset_TargetBuff;

	private TArray<long>? _TargetBuff;

	internal static int __PropertyOffset_SelfAddTag;

	internal static int __PropertyOffset_GroundForwardDistance;

	internal static int __PropertyOffset_GroundTraceHeight;

	internal static int __PropertyOffset_GroundEffect;

	public unsafe string DisplayName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisplayName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisplayName), value);
		}
	}

	public unsafe TEnumAsByte<ETargetSelectionMode> SelectionMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ETargetSelectionMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectionMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectionMode), value);
		}
	}

	public unsafe float GapTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GapTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GapTime) = value;
		}
	}

	public unsafe float Distance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe float ScreenRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenRadius) = value;
		}
	}

	public unsafe float DistanceWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceWeight) = value;
		}
	}

	public unsafe float ScreenRadiusWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenRadiusWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenRadiusWeight) = value;
		}
	}

	public FGameplayTagContainer TargetRequiredTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TargetRequiredTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TargetRequiredTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_TargetRequiredTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TargetRequiredTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer TargetIgnoredTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TargetIgnoredTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TargetIgnoredTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_TargetIgnoredTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TargetIgnoredTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<long> TargetBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TargetBuff ?? (_TargetBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(TargetBuff, value);
		}
	}

	public unsafe FGameplayTag SelfAddTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfAddTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfAddTag), value);
		}
	}

	public unsafe float GroundForwardDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundForwardDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundForwardDistance) = value;
		}
	}

	public unsafe float GroundTraceHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundTraceHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundTraceHeight) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> GroundEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_GroundEffect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GroundEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/STargetSelectionConfig.STargetSelectionConfig", ref _ScriptStructPtr));
	}

	public STargetSelectionConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public STargetSelectionConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public STargetSelectionConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new STargetSelectionConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new STargetSelectionConfig(Pointer, MemoryOwner);
	}
}
