using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SLinkBurstNotifyConfig.SLinkBurstNotifyConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SLinkBurstNotifyConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SLinkBurstNotifyConfig.SLinkBurstNotifyConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_RoleCount;

	internal static int __PropertyOffset_LinkCharacterIds;

	private TArray<int>? _LinkCharacterIds;

	internal static int __PropertyOffset_SplitScreenSequence;

	internal static int __PropertyOffset_EnableSequenceCameraHandoff;

	private SLinkBurstSequenceCameraHandoffConfig? _EnableSequenceCameraHandoff;

	public unsafe int RoleCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleCount) = value;
		}
	}

	public TArray<int> LinkCharacterIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LinkCharacterIds ?? (_LinkCharacterIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCharacterIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(LinkCharacterIds, value);
		}
	}

	public TSoftObjectPtr<ULevelSequence> SplitScreenSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public SLinkBurstSequenceCameraHandoffConfig EnableSequenceCameraHandoff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EnableSequenceCameraHandoff ?? (_EnableSequenceCameraHandoff = new SLinkBurstSequenceCameraHandoffConfig(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSequenceCameraHandoff, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SLinkBurstSequenceCameraHandoffConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EnableSequenceCameraHandoff, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SLinkBurstNotifyConfig.SLinkBurstNotifyConfig", ref _ScriptStructPtr));
	}

	public SLinkBurstNotifyConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SLinkBurstNotifyConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SLinkBurstNotifyConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SLinkBurstNotifyConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SLinkBurstNotifyConfig(Pointer, MemoryOwner);
	}
}
