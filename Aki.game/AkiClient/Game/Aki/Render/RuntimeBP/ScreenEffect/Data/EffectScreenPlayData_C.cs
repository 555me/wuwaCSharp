using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/ScreenEffect/Data/EffectScreenPlayData.EffectScreenPlayData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class EffectScreenPlayData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/ScreenEffect/Data/EffectScreenPlayData.EffectScreenPlayData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Start;

	internal static int __PropertyOffset_Loop;

	internal static int __PropertyOffset_End;

	internal static int __PropertyOffset_LGUIPrefab;

	internal static int __PropertyOffset_bStopByCall;

	internal static int __PropertyOffset_bNormalizeTime;

	internal static int __PropertyOffset_Order;

	internal static int __PropertyOffset_fadeSpeed;

	internal static int __PropertyOffset_OverrideFadeOutSpeed;

	internal static int __PropertyOffset_fadeOutSpeedOverride;

	internal static int __PropertyOffset_bUsedForSequence;

	internal static int __PropertyOffset_RootType;

	internal static int __PropertyOffset_bAutoDestroy;

	internal static int __PropertyOffset_bUseAudio;

	internal static int __PropertyOffset_AudioEvent;

	internal static int __PropertyOffset_AudioEventEnd;

	internal static int __PropertyOffset_AudioEventEndDelay;

	internal static int __PropertyOffset_ConsoleCommandOnBegin;

	internal static int __PropertyOffset_ConsoleCommandOnEnd;

	internal static int __PropertyOffset_LinearColorParameter;

	private TMap<string, FKuroCurveLinearColor>? _LinearColorParameter;

	internal static int __PropertyOffset_FloatParameter;

	private TMap<string, FKuroCurveFloat>? _FloatParameter;

	internal static int __PropertyOffset_EffectTweenSpeed;

	internal static int __PropertyOffset_bStartLoopEndByCurve;

	public unsafe float Start
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start) = value;
		}
	}

	public unsafe float Loop
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop) = value;
		}
	}

	public unsafe float End
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_End);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_End) = value;
		}
	}

	public unsafe UPrefabAsset? LGUIPrefab
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrefabAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUIPrefab));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUIPrefab), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bStopByCall
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bStopByCall);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bStopByCall) = value;
		}
	}

	public unsafe bool bNormalizeTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bNormalizeTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bNormalizeTime) = value;
		}
	}

	public unsafe int Order
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Order);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Order) = value;
		}
	}

	public unsafe float fadeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_fadeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_fadeSpeed) = value;
		}
	}

	public unsafe bool OverrideFadeOutSpeed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideFadeOutSpeed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideFadeOutSpeed) = value;
		}
	}

	public unsafe float fadeOutSpeedOverride
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_fadeOutSpeedOverride);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_fadeOutSpeedOverride) = value;
		}
	}

	public unsafe bool bUsedForSequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUsedForSequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUsedForSequence) = value;
		}
	}

	public unsafe TEnumAsByte<E_SE_RootType> RootType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_SE_RootType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RootType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RootType), value);
		}
	}

	public unsafe bool bAutoDestroy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAutoDestroy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAutoDestroy) = value;
		}
	}

	public unsafe bool bUseAudio
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseAudio);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseAudio) = value;
		}
	}

	public unsafe UAkAudioEvent? AudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? AudioEventEnd
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEventEnd));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEventEnd), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float AudioEventEndDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEventEndDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEventEndDelay) = value;
		}
	}

	public unsafe string ConsoleCommandOnBegin
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConsoleCommandOnBegin));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConsoleCommandOnBegin), value);
		}
	}

	public unsafe string ConsoleCommandOnEnd
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConsoleCommandOnEnd));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConsoleCommandOnEnd), value);
		}
	}

	public TMap<string, FKuroCurveLinearColor> LinearColorParameter
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LinearColorParameter ?? (_LinearColorParameter = new TMap<string, FKuroCurveLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_LinearColorParameter, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FKuroCurveLinearColor>(LinearColorParameter, value);
		}
	}

	public TMap<string, FKuroCurveFloat> FloatParameter
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FloatParameter ?? (_FloatParameter = new TMap<string, FKuroCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FKuroCurveFloat>(FloatParameter, value);
		}
	}

	public unsafe float EffectTweenSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectTweenSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectTweenSpeed) = value;
		}
	}

	public unsafe bool bStartLoopEndByCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bStartLoopEndByCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bStartLoopEndByCurve) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/ScreenEffect/Data/EffectScreenPlayData.EffectScreenPlayData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public EffectScreenPlayData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public EffectScreenPlayData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected EffectScreenPlayData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
