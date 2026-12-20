using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleComboStage.ST_ConsciousnessManifestBubbleComboStage")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ST_ConsciousnessManifestBubbleComboStage : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleComboStage.ST_ConsciousnessManifestBubbleComboStage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GameplayCueIds;

	private TArray<long>? _GameplayCueIds;

	public TArray<long> GameplayCueIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _GameplayCueIds ?? (_GameplayCueIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayCueIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(GameplayCueIds, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/GamePlay/ConsciousnessManifest/ST_ConsciousnessManifestBubbleComboStage.ST_ConsciousnessManifestBubbleComboStage", ref _ScriptStructPtr));
	}

	public ST_ConsciousnessManifestBubbleComboStage()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public ST_ConsciousnessManifestBubbleComboStage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public ST_ConsciousnessManifestBubbleComboStage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new ST_ConsciousnessManifestBubbleComboStage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new ST_ConsciousnessManifestBubbleComboStage(Pointer, MemoryOwner);
	}
}
