using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillInfo.SSkillInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillInfo.SSkillInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkillName;

	internal static int __PropertyOffset_SkillIcon;

	private FSoftObjectPath? _SkillIcon;

	internal static int __PropertyOffset_SkillMode;

	internal static int __PropertyOffset_SkillTriggers;

	private TArray<SSkillTrigger>? _SkillTriggers;

	internal static int __PropertyOffset_SkillBehaviorGroup;

	private TArray<SSkillBehavior>? _SkillBehaviorGroup;

	internal static int __PropertyOffset_SkillGA;

	private FSoftClassPath? _SkillGA;

	internal static int __PropertyOffset_CodeId;

	internal static int __PropertyOffset_Animations;

	private TArray<FSoftObjectPath>? _Animations;

	internal static int __PropertyOffset_MontagePaths;

	private TArray<string>? _MontagePaths;

	internal static int __PropertyOffset_SkillTag;

	private TArray<FGameplayTag>? _SkillTag;

	internal static int __PropertyOffset_GroupId;

	internal static int __PropertyOffset_InterruptLevel;

	internal static int __PropertyOffset_SkillGenre;

	internal static int __PropertyOffset_SkillGenreGroup;

	private TArray<TEnumAsByte<ESkillGenre>>? _SkillGenreGroup;

	internal static int __PropertyOffset_IsLockOn;

	internal static int __PropertyOffset_SkillTarget;

	private SSkillTarget? _SkillTarget;

	internal static int __PropertyOffset_SkillDirection;

	internal static int __PropertyOffset_CooldownConfig;

	private SSkillCooldownInfo? _CooldownConfig;

	internal static int __PropertyOffset_WalkOffLedge;

	internal static int __PropertyOffset_SkillBuff;

	private TArray<long>? _SkillBuff;

	internal static int __PropertyOffset_SkillStartBuff;

	private TArray<long>? _SkillStartBuff;

	internal static int __PropertyOffset_StartRemoveBuffIds;

	private TArray<long>? _StartRemoveBuffIds;

	internal static int __PropertyOffset_SkillEndBuff;

	private TArray<long>? _SkillEndBuff;

	internal static int __PropertyOffset_EndRemoveBuffIds;

	private TArray<long>? _EndRemoveBuffIds;

	internal static int __PropertyOffset_ToughRatio;

	internal static int __PropertyOffset_StrengthCost;

	internal static int __PropertyOffset_IsFullBodySkill;

	internal static int __PropertyOffset_AutonomouslyBySimulate;

	internal static int __PropertyOffset_MoveControllerTime;

	internal static int __PropertyOffset_ImmuneFallDamageTime;

	internal static int __PropertyOffset_OverrideHit;

	internal static int __PropertyOffset_OverrideType;

	internal static int __PropertyOffset_ExportSpecialAnim;

	private TArray<FSoftObjectPath>? _ExportSpecialAnim;

	internal static int __PropertyOffset_MontageDelayOneFrame;

	internal static int __PropertyOffset_SkillStepUp;

	internal static int __PropertyOffset_SkillCanBeginWithoutControl;

	internal static int __PropertyOffset_MaxCounterCount;

	internal static int __PropertyOffset_SpecialBuffInCode;

	private TArray<long>? _SpecialBuffInCode;

	internal static int __PropertyOffset_BurstLockTime;

	public unsafe FName SkillName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillName), value);
		}
	}

	public FSoftObjectPath SkillIcon
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _SkillIcon;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_SkillIcon, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_SkillIcon = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SkillIcon, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ESkillMode> SkillMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillMode), value);
		}
	}

	public TArray<SSkillTrigger> SkillTriggers
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillTriggers ?? (_SkillTriggers = new TArray<SSkillTrigger>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTriggers, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillTrigger>(SkillTriggers, value);
		}
	}

	public TArray<SSkillBehavior> SkillBehaviorGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorGroup ?? (_SkillBehaviorGroup = new TArray<SSkillBehavior>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehavior>(SkillBehaviorGroup, value);
		}
	}

	public FSoftClassPath SkillGA
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftClassPath obj = _SkillGA;
			if (obj == null)
			{
				FSoftClassPath val = new FSoftClassPath(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftClassPath val2 = val;
				_SkillGA = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SkillGA, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe FName CodeId
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CodeId));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CodeId), value);
		}
	}

	public TArray<FSoftObjectPath> Animations
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Animations ?? (_Animations = new TArray<FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_Animations, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FSoftObjectPath>(Animations, value);
		}
	}

	public TArray<string> MontagePaths
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MontagePaths ?? (_MontagePaths = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePaths, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(MontagePaths, value);
		}
	}

	public TArray<FGameplayTag> SkillTag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillTag ?? (_SkillTag = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(SkillTag, value);
		}
	}

	public unsafe int GroupId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupId) = value;
		}
	}

	public unsafe int InterruptLevel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterruptLevel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterruptLevel) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillGenre> SkillGenre
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillGenre>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenre));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenre), value);
		}
	}

	public TArray<TEnumAsByte<ESkillGenre>> SkillGenreGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillGenreGroup ?? (_SkillGenreGroup = new TArray<TEnumAsByte<ESkillGenre>>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillGenreGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<ESkillGenre>>(SkillGenreGroup, value);
		}
	}

	public unsafe bool IsLockOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockOn) = value;
		}
	}

	public SSkillTarget SkillTarget
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillTarget ?? (_SkillTarget = new SSkillTarget(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTarget, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillTarget.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SkillTarget, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ESkillTargetDirection> SkillDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillTargetDirection>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillDirection), value);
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

	public unsafe bool WalkOffLedge
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOffLedge);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOffLedge) = value;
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

	public unsafe float StrengthCost
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StrengthCost);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StrengthCost) = value;
		}
	}

	public unsafe bool IsFullBodySkill
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFullBodySkill);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFullBodySkill) = value;
		}
	}

	public unsafe bool AutonomouslyBySimulate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutonomouslyBySimulate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutonomouslyBySimulate) = value;
		}
	}

	public unsafe float MoveControllerTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveControllerTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveControllerTime) = value;
		}
	}

	public unsafe float ImmuneFallDamageTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ImmuneFallDamageTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ImmuneFallDamageTime) = value;
		}
	}

	public unsafe bool OverrideHit
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideHit);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideHit) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillOverrideType> OverrideType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillOverrideType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideType), value);
		}
	}

	public TArray<FSoftObjectPath> ExportSpecialAnim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExportSpecialAnim ?? (_ExportSpecialAnim = new TArray<FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_ExportSpecialAnim, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FSoftObjectPath>(ExportSpecialAnim, value);
		}
	}

	public unsafe bool MontageDelayOneFrame
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageDelayOneFrame);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageDelayOneFrame) = value;
		}
	}

	public unsafe bool SkillStepUp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillStepUp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillStepUp) = value;
		}
	}

	public unsafe bool SkillCanBeginWithoutControl
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillCanBeginWithoutControl);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillCanBeginWithoutControl) = value;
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

	public TArray<long> SpecialBuffInCode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecialBuffInCode ?? (_SpecialBuffInCode = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SpecialBuffInCode, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SpecialBuffInCode, value);
		}
	}

	public unsafe float BurstLockTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BurstLockTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BurstLockTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillInfo.SSkillInfo", ref _ScriptStructPtr));
	}

	public SSkillInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillInfo(Pointer, MemoryOwner);
	}
}
