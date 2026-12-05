using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Entity.Struct;

[UnrealObjectPath("/Game/Aki/Data/Entity/Struct/SDecorationConfig.SDecorationConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SDecorationConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Entity/Struct/SDecorationConfig.SDecorationConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tips;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_SetMasterFollow;

	internal static int __PropertyOffset_SubMeshName;

	internal static int __PropertyOffset_AnimBlueprint;

	internal static int __PropertyOffset_AttachSocket;

	private TArray<FName>? _AttachSocket;

	internal static int __PropertyOffset_AttachTrans;

	private TArray<FTransform>? _AttachTrans;

	internal static int __PropertyOffset_Effects;

	private TArray<SDecorationConfig_Effect>? _Effects;

	internal static int __PropertyOffset_DisplayTags;

	private FGameplayTagContainer? _DisplayTags;

	internal static int __PropertyOffset_HideTags;

	private FGameplayTagContainer? _HideTags;

	internal static int __PropertyOffset_UIDisplayTags;

	private FGameplayTagContainer? _UIDisplayTags;

	internal static int __PropertyOffset_UIHideTags;

	private FGameplayTagContainer? _UIHideTags;

	internal static int __PropertyOffset_UIAnimBlueprint;

	internal static int __PropertyOffset_SkinAttachTrans;

	private TMap<int, int>? _SkinAttachTrans;

	internal static int __PropertyOffset_UseStaticMesh;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_UIEffects;

	private TArray<SDecorationConfig_Effect>? _UIEffects;

	public unsafe string Tips
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tips));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tips), value);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> SkeletalMesh
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool SetMasterFollow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMasterFollow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMasterFollow) = value;
		}
	}

	public unsafe string SubMeshName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubMeshName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubMeshName), value);
		}
	}

	public TSoftClassPtr<UAnimInstance> AnimBlueprint
	{
		get
		{
			return new TSoftClassPtr<UAnimInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_AnimBlueprint, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AnimBlueprint, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<FName> AttachSocket
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AttachSocket ?? (_AttachSocket = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocket, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(AttachSocket, value);
		}
	}

	public TArray<FTransform> AttachTrans
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AttachTrans ?? (_AttachTrans = new TArray<FTransform>(((UnrealObject)this).NativePtr + __PropertyOffset_AttachTrans, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FTransform>(AttachTrans, value);
		}
	}

	public TArray<SDecorationConfig_Effect> Effects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Effects ?? (_Effects = new TArray<SDecorationConfig_Effect>(((UnrealObject)this).NativePtr + __PropertyOffset_Effects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SDecorationConfig_Effect>(Effects, value);
		}
	}

	public FGameplayTagContainer DisplayTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _DisplayTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_DisplayTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_DisplayTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DisplayTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer HideTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _HideTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_HideTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_HideTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HideTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer UIDisplayTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _UIDisplayTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_UIDisplayTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_UIDisplayTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UIDisplayTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer UIHideTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _UIHideTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_UIHideTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_UIHideTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UIHideTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftClassPtr<UAnimInstance> UIAnimBlueprint
	{
		get
		{
			return new TSoftClassPtr<UAnimInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_UIAnimBlueprint, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_UIAnimBlueprint, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<int, int> SkinAttachTrans
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkinAttachTrans ?? (_SkinAttachTrans = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_SkinAttachTrans, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(SkinAttachTrans, value);
		}
	}

	public unsafe bool UseStaticMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseStaticMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseStaticMesh) = value;
		}
	}

	public TSoftObjectPtr<UStaticMesh> StaticMesh
	{
		get
		{
			return new TSoftObjectPtr<UStaticMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<SDecorationConfig_Effect> UIEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UIEffects ?? (_UIEffects = new TArray<SDecorationConfig_Effect>(((UnrealObject)this).NativePtr + __PropertyOffset_UIEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SDecorationConfig_Effect>(UIEffects, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Entity/Struct/SDecorationConfig.SDecorationConfig", ref _ScriptStructPtr));
	}

	public SDecorationConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SDecorationConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SDecorationConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SDecorationConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SDecorationConfig(Pointer, MemoryOwner);
	}
}
