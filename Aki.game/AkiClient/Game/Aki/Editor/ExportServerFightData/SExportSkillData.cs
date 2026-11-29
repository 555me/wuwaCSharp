using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportSkillData.SExportSkillData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportSkillData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportSkillData.SExportSkillData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TemplateId;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_SkillName;

	internal static int __PropertyOffset_SkillGenre;

	internal static int __PropertyOffset_SkillGenreGroup;

	private TArray<int>? _SkillGenreGroup;

	internal static int __PropertyOffset_SkillGroup;

	internal static int __PropertyOffset_MontageIds;

	private TArray<int>? _MontageIds;

	internal static int __PropertyOffset_SkillTags;

	private TArray<string>? _SkillTags;

	internal static int __PropertyOffset_CooldownConfig;

	private SSkillCooldownInfo? _CooldownConfig;

	internal static int __PropertyOffset_SkillGA;

	internal static int __PropertyOffset_SkillBehaviorGroup;

	private SSkillBehavior? _SkillBehaviorGroup;

	internal static int __PropertyOffset_ToughRatio;

	internal static int __PropertyOffset_SkillStartBuff;

	private TArray<long>? _SkillStartBuff;

	internal static int __PropertyOffset_SkillEndBuff;

	private TArray<long>? _SkillEndBuff;

	internal static int __PropertyOffset_SkillBuff;

	private TArray<long>? _SkillBuff;

	internal static int __PropertyOffset_RootMotion;

	private TArray<float>? _RootMotion;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_SpecialMontageIds;

	private TArray<int>? _SpecialMontageIds;

	internal static int __PropertyOffset_SkillBehaviorBullet;

	private TArray<string>? _SkillBehaviorBullet;

	internal static int __PropertyOffset_SkillBehaviorBuff;

	private TArray<long>? _SkillBehaviorBuff;

	internal static int __PropertyOffset_IsPublic;

	internal static int __PropertyOffset_MaxCounterCount;

	internal static int __PropertyOffset_DtType;

	internal static int __PropertyOffset_StartRemoveBuffIds;

	private TArray<long>? _StartRemoveBuffIds;

	internal static int __PropertyOffset_EndRemoveBuffIds;

	private TArray<long>? _EndRemoveBuffIds;

	internal static int __PropertyOffset_GameplayData;

	private TArray<SExportGameplayData>? _GameplayData;

	public unsafe int TemplateId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId) = value;
		}
	}

	public unsafe long SkillId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public unsafe string SkillName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillName), value);
		}
	}

	public unsafe int SkillGenre
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenre);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenre) = value;
		}
	}

	public TArray<int> SkillGenreGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillGenreGroup ?? (_SkillGenreGroup = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenreGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SkillGenreGroup, value);
		}
	}

	public unsafe int SkillGroup
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGroup);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGroup) = value;
		}
	}

	public TArray<int> MontageIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MontageIds ?? (_MontageIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_MontageIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(MontageIds, value);
		}
	}

	public TArray<string> SkillTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillTags ?? (_SkillTags = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(SkillTags, value);
		}
	}

	public SSkillCooldownInfo CooldownConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CooldownConfig ?? (_CooldownConfig = new SSkillCooldownInfo(((UnrealObject)this).NativePtr + __PropertyOffset_CooldownConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillCooldownInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CooldownConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe string SkillGA
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGA));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGA), value);
		}
	}

	public SSkillBehavior SkillBehaviorGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorGroup ?? (_SkillBehaviorGroup = new SSkillBehavior(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorGroup, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehavior.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorGroup, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float ToughRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToughRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToughRatio) = value;
		}
	}

	public TArray<long> SkillStartBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillStartBuff ?? (_SkillStartBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillStartBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SkillStartBuff, value);
		}
	}

	public TArray<long> SkillEndBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillEndBuff ?? (_SkillEndBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillEndBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SkillEndBuff, value);
		}
	}

	public TArray<long> SkillBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBuff ?? (_SkillBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SkillBuff, value);
		}
	}

	public TArray<float> RootMotion
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RootMotion ?? (_RootMotion = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_RootMotion, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(RootMotion, value);
		}
	}

	public unsafe FName AssetPath
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public TArray<int> SpecialMontageIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecialMontageIds ?? (_SpecialMontageIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SpecialMontageIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SpecialMontageIds, value);
		}
	}

	public TArray<string> SkillBehaviorBullet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorBullet ?? (_SkillBehaviorBullet = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorBullet, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(SkillBehaviorBullet, value);
		}
	}

	public TArray<long> SkillBehaviorBuff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorBuff ?? (_SkillBehaviorBuff = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorBuff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SkillBehaviorBuff, value);
		}
	}

	public unsafe bool IsPublic
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPublic);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPublic) = value;
		}
	}

	public unsafe int MaxCounterCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCounterCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCounterCount) = value;
		}
	}

	public unsafe TEnumAsByte<ECharacterLoadType> DtType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterLoadType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DtType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DtType), value);
		}
	}

	public TArray<long> StartRemoveBuffIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StartRemoveBuffIds ?? (_StartRemoveBuffIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_StartRemoveBuffIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(StartRemoveBuffIds, value);
		}
	}

	public TArray<long> EndRemoveBuffIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EndRemoveBuffIds ?? (_EndRemoveBuffIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_EndRemoveBuffIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(EndRemoveBuffIds, value);
		}
	}

	public TArray<SExportGameplayData> GameplayData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _GameplayData ?? (_GameplayData = new TArray<SExportGameplayData>(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayData, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportGameplayData>(GameplayData, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportSkillData.SExportSkillData", ref _ScriptStructPtr));
	}

	public SExportSkillData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportSkillData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportSkillData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkillData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkillData(Pointer, MemoryOwner);
	}
}
