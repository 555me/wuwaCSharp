using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishEffectChannel")]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 28)]
public class FKuroNiagaraFishEffectChannel : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishEffectChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_FadeIn;

	internal static int __PropertyOffset_FadeOut;

	internal static int __PropertyOffset_CoverageRatio;

	internal static int __PropertyOffset_Duration;

	public unsafe FGameplayTag Tag
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_Tag);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_Tag) = value;
		}
	}

	public unsafe float FadeIn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeIn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeIn) = value;
		}
	}

	public unsafe float FadeOut
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeOut);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeOut) = value;
		}
	}

	public unsafe float CoverageRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CoverageRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CoverageRatio) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishEffectChannel", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishEffectChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishEffectChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishEffectChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishEffectChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishEffectChannel(Pointer, MemoryOwner);
	}
}
