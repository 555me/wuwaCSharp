using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleColorRule.ST_ConsciousnessManifestBubbleColorRule")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ST_ConsciousnessManifestBubbleColorRule : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleColorRule.ST_ConsciousnessManifestBubbleColorRule";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_RequiredTag;

	internal static int __PropertyOffset_Colors;

	private TArray<TEnumAsByte<BPE_BubbleColor>>? _Colors;

	public unsafe FGameplayTag RequiredTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequiredTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequiredTag), value);
		}
	}

	public TArray<TEnumAsByte<BPE_BubbleColor>> Colors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Colors ?? (_Colors = new TArray<TEnumAsByte<BPE_BubbleColor>>(((UnrealObject)this).NativePtr + __PropertyOffset_Colors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<BPE_BubbleColor>>(Colors, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleColorRule.ST_ConsciousnessManifestBubbleColorRule", ref _ScriptStructPtr));
	}

	public ST_ConsciousnessManifestBubbleColorRule()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public ST_ConsciousnessManifestBubbleColorRule(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public ST_ConsciousnessManifestBubbleColorRule(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new ST_ConsciousnessManifestBubbleColorRule(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new ST_ConsciousnessManifestBubbleColorRule(Pointer, MemoryOwner);
	}
}
