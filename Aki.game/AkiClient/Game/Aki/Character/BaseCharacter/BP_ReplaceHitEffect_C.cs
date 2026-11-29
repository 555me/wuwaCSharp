using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_ReplaceHitEffect.BP_ReplaceHitEffect_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ReplaceHitEffect_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_ReplaceHitEffect.BP_ReplaceHitEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_震屏;

	internal static int __PropertyOffset_受击特效;

	internal static int __PropertyOffset_受击音效;

	internal static int __PropertyOffset_命中特效;

	internal static int __PropertyOffset_替换近战子弹顿帧;

	internal static int __PropertyOffset_顿帧;

	private STimeScale? _顿帧;

	internal static int __PropertyOffset_不替换的部位;

	private TArray<FName>? _不替换的部位;

	public TSoftClassPtr<UKuroCameraShake> 震屏
	{
		get
		{
			return new TSoftClassPtr<UKuroCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_震屏, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_震屏, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> 受击特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelAudio> 受击音效
	{
		get
		{
			return new TSoftObjectPtr<EffectModelAudio>(((UnrealObject)this).NativePtr + __PropertyOffset_受击音效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_受击音效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> 命中特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_命中特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_命中特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool 替换近战子弹顿帧
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_替换近战子弹顿帧);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_替换近战子弹顿帧) = value;
		}
	}

	public STimeScale 顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _顿帧 ?? (_顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_顿帧, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<FName> 不替换的部位
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _不替换的部位 ?? (_不替换的部位 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_不替换的部位, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(不替换的部位, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_ReplaceHitEffect.BP_ReplaceHitEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ReplaceHitEffect_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ReplaceHitEffect_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_ReplaceHitEffect_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
