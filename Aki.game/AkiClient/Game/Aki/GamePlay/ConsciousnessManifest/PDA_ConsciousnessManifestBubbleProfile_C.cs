using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleProfile.PDA_ConsciousnessManifestBubbleProfile_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_ConsciousnessManifestBubbleProfile_C : PDA_ConsciousnessManifestProfile_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleProfile.PDA_ConsciousnessManifestBubbleProfile_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxAimDistance;

	internal static int __PropertyOffset_WorldTraceChannel;

	internal static int __PropertyOffset_BubbleColorTags;

	private TMap<TEnumAsByte<BPE_BubbleColor>, FGameplayTag>? _BubbleColorTags;

	internal static int __PropertyOffset_BubbleColorUnlockRules;

	private TArray<ST_ConsciousnessManifestBubbleColorRule>? _BubbleColorUnlockRules;

	internal static int __PropertyOffset_BubbleUseDynamicScanBounds;

	internal static int __PropertyOffset_BubbleScanRadiusScale;

	internal static int __PropertyOffset_BubbleScanRadiusPadding;

	internal static int __PropertyOffset_BubbleEliminateAkEvent;

	internal static int __PropertyOffset_CoreHitAkEvent;

	internal static int __PropertyOffset_CoreBurstAkEvent;

	internal static int __PropertyOffset_BubbleHitAkEvent;

	public unsafe float MaxAimDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance) = value;
		}
	}

	public unsafe TEnumAsByte<ETraceTypeQuery> WorldTraceChannel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ETraceTypeQuery>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTraceChannel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTraceChannel), value);
		}
	}

	public TMap<TEnumAsByte<BPE_BubbleColor>, FGameplayTag> BubbleColorTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BubbleColorTags ?? (_BubbleColorTags = new TMap<TEnumAsByte<BPE_BubbleColor>, FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleColorTags, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<BPE_BubbleColor>, FGameplayTag>(BubbleColorTags, value);
		}
	}

	public TArray<ST_ConsciousnessManifestBubbleColorRule> BubbleColorUnlockRules
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BubbleColorUnlockRules ?? (_BubbleColorUnlockRules = new TArray<ST_ConsciousnessManifestBubbleColorRule>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleColorUnlockRules, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ST_ConsciousnessManifestBubbleColorRule>(BubbleColorUnlockRules, value);
		}
	}

	public unsafe bool BubbleUseDynamicScanBounds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleUseDynamicScanBounds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleUseDynamicScanBounds) = value;
		}
	}

	public unsafe float BubbleScanRadiusScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleScanRadiusScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleScanRadiusScale) = value;
		}
	}

	public unsafe float BubbleScanRadiusPadding
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleScanRadiusPadding);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleScanRadiusPadding) = value;
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> BubbleEliminateAkEvent
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleEliminateAkEvent, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleEliminateAkEvent, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> CoreHitAkEvent
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitAkEvent, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitAkEvent, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> CoreBurstAkEvent
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstAkEvent, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstAkEvent, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> BubbleHitAkEvent
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleHitAkEvent, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleHitAkEvent, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleProfile.PDA_ConsciousnessManifestBubbleProfile_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_ConsciousnessManifestBubbleProfile_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_ConsciousnessManifestBubbleProfile_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_ConsciousnessManifestBubbleProfile_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
