using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Entity.Struct;

[UnrealObjectPath("/Game/Aki/Data/Entity/Struct/SEntityConfig.SEntityConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SEntityConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Entity/Struct/SEntityConfig.SEntityConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_EntityType;

	internal static int __PropertyOffset_Title;

	private FText? _Title;

	internal static int __PropertyOffset_ModleId;

	internal static int __PropertyOffset_IsExchangeControl;

	internal static int __PropertyOffset_Tag;

	private TArray<FName>? _Tag;

	internal static int __PropertyOffset_InteractionId;

	private TArray<FName>? _InteractionId;

	internal static int __PropertyOffset_AiControllerId;

	internal static int __PropertyOffset_PropertyId;

	internal static int __PropertyOffset_StateType;

	internal static int __PropertyOffset_MapMarkId;

	internal static int __PropertyOffset_SpEnergyBar;

	internal static int __PropertyOffset_Camp;

	internal static int __PropertyOffset_remarks;

	internal static int __PropertyOffset_Bones;

	private TArray<FName>? _Bones;

	internal static int __PropertyOffset_FocusPriority;

	internal static int __PropertyOffset_DropConfig;

	private TMap<int, int>? _DropConfig;

	internal static int __PropertyOffset_EntityPropertyID;

	internal static int __PropertyOffset_RageModeId;

	internal static int __PropertyOffset_HardnessModeId;

	internal static int __PropertyOffset_BeHitIgnoreRotate;

	internal static int __PropertyOffset_SceneOwnerDropConfig;

	private TMap<int, int>? _SceneOwnerDropConfig;

	internal static int __PropertyOffset_BossStateViewType;

	internal static int __PropertyOffset_HeadStateSocketName;

	internal static int __PropertyOffset_HeadStateZOffset;

	internal static int __PropertyOffset_HeadStateForwardOffset;

	internal static int __PropertyOffset_SceneItemFunctionID;

	internal static int __PropertyOffset_AiWeaponSocket;

	private SAiWeaponSocket? _AiWeaponSocket;

	internal static int __PropertyOffset_AiWeaponConfigId;

	internal static int __PropertyOffset_ForceLockOnCoefficient;

	internal static int __PropertyOffset_NpcMessageId;

	internal static int __PropertyOffset_param;

	private TMap<string, string>? _param;

	internal static int __PropertyOffset_AOILOD;

	internal static int __PropertyOffset_BornBuff;

	private TArray<long>? _BornBuff;

	internal static int __PropertyOffset_AffectDistance;

	public unsafe int ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID) = value;
		}
	}

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe TEnumAsByte<EEntityType> EntityType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEntityType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType), value);
		}
	}

	public unsafe FText Title
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FText obj = _Title;
			if (obj == null)
			{
				FText val = new FText(((UnrealObject)this).NativePtr + __PropertyOffset_Title, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FText val2 = val;
				_Title = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			FText.NativeCopy((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Title), (void*)((UnrealObject)value).NativePtr, 1);
		}
	}

	public unsafe int ModleId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModleId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModleId) = value;
		}
	}

	public unsafe bool IsExchangeControl
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsExchangeControl);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsExchangeControl) = value;
		}
	}

	public TArray<FName> Tag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Tag ?? (_Tag = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_Tag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(Tag, value);
		}
	}

	public TArray<FName> InteractionId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InteractionId ?? (_InteractionId = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionId, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(InteractionId, value);
		}
	}

	public unsafe int AiControllerId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiControllerId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiControllerId) = value;
		}
	}

	public unsafe int PropertyId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PropertyId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PropertyId) = value;
		}
	}

	public unsafe FName StateType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateType), value);
		}
	}

	public TSoftObjectPtr<UTexture> MapMarkId
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_MapMarkId, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MapMarkId, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe TSubclassOf<UUserWidget> SpEnergyBar
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UUserWidget>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpEnergyBar));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpEnergyBar), value);
		}
	}

	public unsafe TEnumAsByte<ECamp> Camp
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECamp>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camp));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camp), value);
		}
	}

	public unsafe string remarks
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_remarks));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_remarks), value);
		}
	}

	public TArray<FName> Bones
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Bones ?? (_Bones = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_Bones, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(Bones, value);
		}
	}

	public unsafe int FocusPriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusPriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusPriority) = value;
		}
	}

	public TMap<int, int> DropConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DropConfig ?? (_DropConfig = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_DropConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(DropConfig, value);
		}
	}

	public unsafe int EntityPropertyID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityPropertyID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityPropertyID) = value;
		}
	}

	public unsafe int RageModeId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RageModeId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RageModeId) = value;
		}
	}

	public unsafe int HardnessModeId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HardnessModeId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HardnessModeId) = value;
		}
	}

	public unsafe bool BeHitIgnoreRotate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitIgnoreRotate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitIgnoreRotate) = value;
		}
	}

	public TMap<int, int> SceneOwnerDropConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SceneOwnerDropConfig ?? (_SceneOwnerDropConfig = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_SceneOwnerDropConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(SceneOwnerDropConfig, value);
		}
	}

	public unsafe TEnumAsByte<EBossStateViewType> BossStateViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBossStateViewType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BossStateViewType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BossStateViewType), value);
		}
	}

	public unsafe FName HeadStateSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateSocketName), value);
		}
	}

	public unsafe int HeadStateZOffset
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateZOffset);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateZOffset) = value;
		}
	}

	public unsafe int HeadStateForwardOffset
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateForwardOffset);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadStateForwardOffset) = value;
		}
	}

	public unsafe int SceneItemFunctionID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneItemFunctionID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneItemFunctionID) = value;
		}
	}

	public SAiWeaponSocket AiWeaponSocket
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AiWeaponSocket ?? (_AiWeaponSocket = new SAiWeaponSocket(((UnrealObject)this).NativePtr + __PropertyOffset_AiWeaponSocket, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiWeaponSocket.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AiWeaponSocket, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int AiWeaponConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiWeaponConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiWeaponConfigId) = value;
		}
	}

	public unsafe int ForceLockOnCoefficient
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceLockOnCoefficient);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceLockOnCoefficient) = value;
		}
	}

	public unsafe int NpcMessageId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcMessageId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcMessageId) = value;
		}
	}

	public TMap<string, string> param
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _param ?? (_param = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_param, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(param, value);
		}
	}

	public unsafe int AOILOD
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AOILOD);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AOILOD) = value;
		}
	}

	public TArray<long> BornBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BornBuff ?? (_BornBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BornBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BornBuff, value);
		}
	}

	public unsafe float AffectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AffectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AffectDistance) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Entity/Struct/SEntityConfig.SEntityConfig", ref _ScriptStructPtr));
	}

	public SEntityConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SEntityConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SEntityConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SEntityConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SEntityConfig(Pointer, MemoryOwner);
	}
}
