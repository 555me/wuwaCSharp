using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Role.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterClimbComponent : EntityComponent
{
	private const string PROFILE_KEY = "CharacterClimbComponent_DetectClimbFromTop";

	private const float THREAHOLD_JUMP_LEAVE = -0.707f;

	private const float THREADHOLD_ENTER_CLIMB_FORWARD_NEED = 0.707f;

	private const float THREAHOLD_ENTER_CLIMB_MIN_Z_SPEED = -500f;

	private const float FIVE_SECONDS = 5f;

	private const float NORMAL_CACHE_TIME = 200f;

	private const float FAST_CACHE_TIME = 100f;

	private const float CACHE_TIME_FROM_TOP = 400f;

	private const float CACHE_TIME_UP_ARRIVE = 300f;

	private const float EXIT_CLIMB_CACHE_TIME = 300f;

	private const float INPUT_ADD_LENGTH = 500f;

	private const float DOUBLE_HALFHEIGHT = 2f;

	private const float ONE_POINT_FIVE_HALFHRIGHT = 1.5f;

	private const float KINDA_LESS_THAN_ONE = 0.85f;

	private const float STRENGTH_THREADHOLD = 10f;

	private const float THREADHOLD_FORWARD_BLOCK = -0.707f;

	private const float THREADHOLD_MODEL_BUFFER = 0.9f;

	private const int NORMAL_GROUP_ID = 1;

	private const float SHORT_DRAW_TIME = 0.1f;

	private const float LONG_DRAW_TIME = 5f;

	private const float CAN_ENTER_CLIMB_CD = 500f;

	private const float CLIMBING_CAPSULE_SIZE = 5f;

	private const float MAX_ROLE_HALF_HEIGHT = 85f;

	private const float MAX_ROLE_RADIUS = 25f;

	private const float MAX_ROLE_CYLINDER_HALF_HEIGHT = 60f;

	private const float MAX_SAFETY_DIST = 100f;

	private const float ENTER_CLIMB_ANGLE = 35f;

	private const float ENTER_SPINT_VAULT_ANGLE = 45f;

	private const float DEFAULT_DETECT_LENGTH = 150f;

	private const float EXIT_CLIMB_TIME = 800f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor TraceColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor TraceSuccessColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly HashSet<ECharMoveState> CanEnterClimbAirStates = new HashSet<ECharMoveState>
	{
		ECharMoveState.Other,
		ECharMoveState.Flying,
		ECharMoveState.Glide,
		ECharMoveState.Slide
	};

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private Nullable ClimbConfig;

	private Nullable ClimbVault;

	private Nullable ClimbOnTop;

	private Nullable ClimbFromTop;

	private AkiClient.Game.Aki.Character.BaseCharacter.SClimbInfo ClimbInfo;

	private FClimbInfoStruct? ClimbInfoNew;

	private SClimbInfo? TsClimbInfo;

	private AkiClient.Game.Aki.Character.BaseCharacter.SClimbState OutputClimbState;

	private FClimbStateStruct? OutputClimbStateNew;

	private SClimbState? TsOutputClimbState;

	private Nullable ClimbUpNewTransform;

	private Vector ClimbUpNewLocation = Vector.Create();

	private Nullable ClimbSprintVault;

	private Nullable CacheTransformBeforeMove;

	private readonly Vector CacheLastMoveDirect = Vector.Create();

	private readonly Vector2D ClimbInputDirect = Vector2D.Create();

	private readonly Vector2D PrevClimbInputDirect = Vector2D.Create();

	private float CapsuleHalfHeight;

	private bool AwakeInput;

	private bool ClimbDownCompleted;

	private bool PreCharacterStateInClimb;

	private EClimbState ClimbState;

	private EExitClimb ExitClimbType = EExitClimb.未知方式;

	private EEnterClimb EnterClimbType;

	private float ExitClimbCountDown;

	public float LastExitClimbTime;

	public EExitClimb LastExitClimbType = EExitClimb.未知方式;

	private bool ClimbBlockingInternal;

	private float OnWallAngle;

	private bool IsAllowEarlyExitClimb;

	private FTransformDouble RefTransform;

	private float RefFloat;

	private readonly Vector LastSafeLocation = Vector.Create();

	private BaseTagComponent? TagComponent;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private readonly Vector BufferOffsetSpeed = Vector.Create();

	private float? BufferTimeLength;

	private float BufferNowTime;

	private readonly Vector SpeedDirect = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Transform TmpTransform = Transform.Create();

	private bool PendingExitFacing;

	private readonly Quat PendingExitFacingQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private UKuroClimbObject? KuroClimbObject;

	protected bool DebugNoTop;

	private EDrawDebugTrace DebugEnterClimbTrace;

	private EDrawDebugTrace DebugVaultClimbTrace;

	private EDrawDebugTrace DebugUpArriveClimbTrace;

	private EDrawDebugTrace DebugClimbingTrace;

	private UTraceSphereElement? TraceElement;

	private float NextCanEnterClimbTime;

	private int? ForbiddenClimbKey;

	private bool ForceFastClimb;

	private readonly Vector CachedActorLocation = Vector.Create();

	private readonly Stat OnTickStat1 = Stat.Create("OnTick1", "", "");

	private readonly Stat OnTickStat2 = Stat.Create("OnTick2", "", "");

	private readonly Stat OnTickStat3 = Stat.Create("OnTick3", "", "");

	private readonly Stat DetectClimbStat1 = Stat.Create("DetectClimb1", "", "");

	private readonly Stat DetectClimbStat2 = Stat.Create("DetectClimb2", "", "");

	private readonly Stat DetectClimbStat3 = Stat.Create("DetectClimb3", "", "");

	private readonly Stat DetectUpArriveBothVaultAndOnTopStat1 = Stat.Create("DetectUpArriveBothVaultAndOnTop1", "", "");

	private readonly Stat DetectUpArriveBothVaultAndOnTopStat2 = Stat.Create("DetectUpArriveBothVaultAndOnTop2", "", "");

	private readonly Stat DetectClimbWalkingStat1 = Stat.Create("DetectClimbWalking1", "", "");

	private Rotator Rotator180 = Rotator.Create(0f, 180f, 0f);

	private Stat DetectEnterClimbStat1 = Stat.Create("DetectEnterClimb1", "", "");

	private Stat DetectEnterClimbStat2 = Stat.Create("DetectEnterClimb2", "", "");

	private Transform? ClimbTrans;

	[StaticVariableRuleIgnore]
	private static Stat Stat1 = Stat.Create("ClimbStat1", "", "");

	[StaticVariableRuleIgnore]
	private static Stat Stat2 = Stat.Create("ClimbStat2", "", "");

	[StaticVariableRuleIgnore]
	private static Stat Stat3 = Stat.Create("ClimbStat3", "", "");

	private readonly HashSet<EExitClimb> NotConsumeStrengthExitClimbTypes = new HashSet<EExitClimb>
	{
		EExitClimb.到顶退出,
		EExitClimb.地面登上,
		EExitClimb.冲刺跨越近,
		EExitClimb.冲刺跨越远
	};

	private Stat ClimbingExitPositionFixStat1 = Stat.Create("ClimbingExitPositionFix1", "", "");

	private Stat ClimbingExitPositionFixStat2 = Stat.Create("ClimbingExitPositionFix2", "", "");

	private Stat ClimbingExitPositionFixStat3 = Stat.Create("ClimbingExitPositionFix3", "", "");

	[StaticVariableRuleIgnore]
	public static bool DebugLogController = false;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	protected bool ClimbBlocking
	{
		get
		{
			return ClimbBlockingInternal;
		}
		set
		{
			if (ClimbBlockingInternal != value)
			{
				ClimbBlockingInternal = value;
				if (ClimbBlockingInternal)
				{
					TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.攀爬受阻"]);
				}
				else
				{
					TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.攀爬受阻"]);
				}
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private void ReceiveClimbEvent(float deltaTime)
	{
		ClimbEvent(deltaTime);
	}

	private void OnStateInherit(Entity? other, bool notInheritMoveAndAnim)
	{
		if (notInheritMoveAndAnim || other == null || !((ObjectBase)other).Valid)
		{
			return;
		}
		CharacterClimbComponent component = other.GetComponent<CharacterClimbComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		if (component.ClimbInputDirect.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "OnStateInherit ClimbInput is Nan.", new ReadOnlySpan<(string, object)>(("ClimbInput", (object)component.ClimbInputDirect)));
			component.ClimbInputDirect.Reset();
		}
		ClimbInputDirect.DeepCopy(component.ClimbInputDirect);
		PrevClimbInputDirect.DeepCopy(component.PrevClimbInputDirect);
		PreCharacterStateInClimb = component.PreCharacterStateInClimb;
		AwakeInput = component.AwakeInput;
		ClimbUpNewTransform = component.ClimbUpNewTransform;
		ClimbUpNewLocation = component.ClimbUpNewLocation;
		LastExitClimbTime = component.LastExitClimbTime;
		LastSafeLocation.DeepCopy(component.LastSafeLocation);
		SetClimbState(component.ClimbState);
		SetEnterClimbType(component.EnterClimbType);
		SetExitClimbType(component.ExitClimbType);
		ExitClimbCountDown = component.ExitClimbCountDown;
		if (ClimbState != EClimbState.无)
		{
			UKuroClimbObject? kuroClimbObject = KuroClimbObject;
			if (kuroClimbObject != null)
			{
				kuroClimbObject.SyncFromOther(component.KuroClimbObject);
			}
			ActorComp?.ResetCachedVelocityTime();
		}
	}

	private void OnUseSkill(int entityId, int skillId, bool IsAutonomousProxy)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp?.CharacterMovement != null && (int)TEnumAsByte<EMovementMode>.op_Implicit(MoveComp.CharacterMovement.MovementMode) == 6 && MoveComp.CharacterMovement.CustomMovementMode == 0)
		{
			SSkillInfo skillInfo = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>().GetSkillInfo(skillId);
			if (1 == skillInfo.GroupId && (UnifiedStateComponent.MoveState == ECharMoveState.NormalClimb || UnifiedStateComponent.MoveState == ECharMoveState.FastClimb))
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterClimbComponent.OnUseSkill]"
				});
			}
		}
	}

	public void SetIsAllowEarlyExitClimb(bool adaptive)
	{
		IsAllowEarlyExitClimb = adaptive;
	}

	private void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		if (oldPositionState == newPositionState)
		{
			return;
		}
		if (oldPositionState == ECharPositionState.Climb && newPositionState == ECharPositionState.Air && ExitClimbType != EExitClimb.蹬墙退出 && ExitClimbType != EExitClimb.反斜登顶)
		{
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy);
			if (znInGravityForActor > 1.0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("退出模式", ExitClimbType);
				buffer[1] = ("速度", ActorComp.ActorVelocityProxy);
				buffer[2] = ("动作", AnimComp.MainAnimInstance.GetMainAnimsDebugText());
				instance.Warn((ELogModule)85, (ELogAuthor)6, "错误的退出攀爬", (ReadOnlySpan<(string, object)>)buffer);
				TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0.0 - znInGravityForActor);
				MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			}
		}
		if (oldPositionState == ECharPositionState.Climb)
		{
			Nullable val = null;
			bool flag = false;
			if (Math.Abs(ActorComp.ActorForwardProxy.DotProduct(MoveComp.GravityUp)) > 9.99999993922529E-09)
			{
				MathUtils.Instance.LookRotationUpFirst(ActorComp.ActorForwardProxy, MoveComp.GravityUp, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				ActorComp?.SetActorRotation(TmpRotator.ToUeRotator(), "ExitClimb", sweep: false);
				flag = true;
				if (AnimComp != null && !val.HasValue)
				{
					val = AnimComp.GetMeshTransform();
				}
			}
			if (!ActorComp.IsDefaultCapsule)
			{
				switch (LocomotionUtils.FindSpaceForExitClimb(ActorComp, ActorComp.DefaultHalfHeight, ActorComp.DefaultRadius, 5f, TmpVector))
				{
				case EResultForExitClimb.Safety:
					ActorComp.SetActorLocation(TmpVector.ToUeVector(false), "ExitClimb Capsule Safety", sweep: false);
					flag = true;
					if (AnimComp != null && !val.HasValue)
					{
						val = AnimComp.GetMeshTransform();
					}
					break;
				case EResultForExitClimb.NoSafety:
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("CurrentLocation", ActorComp?.ActorLocationProxy);
					buffer2[1] = ("Last", LastSafeLocation);
					instance2.Info((ELogModule)85, (ELogAuthor)6, "ExitClimb Capsule NotSafety", (ReadOnlySpan<(string, object)>)buffer2);
					ActorComp.SetActorLocation(LastSafeLocation.ToUeVector(false), "ExitClimb Capsule NotSafety", sweep: false);
					flag = true;
					if (AnimComp != null && !val.HasValue)
					{
						val = AnimComp.GetMeshTransform();
					}
					break;
				}
				}
			}
			if (flag && val.HasValue)
			{
				AnimComp.SetModelBuffer(val.Value, 100f);
			}
			ActorComp.ResetCapsuleRadiusAndHeight();
			CleanClimbState();
		}
		else if (newPositionState == ECharPositionState.Climb)
		{
			ActorComp.SetRadiusAndHalfHeight(5f, 5f, bUpdateOverlaps: false);
		}
	}

	private void OnForbiddenClimbChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		if (count > 0)
		{
			if (!ForbiddenClimbKey.HasValue)
			{
				ForbiddenClimbKey = ((EntityComponent)this).Disable("[CharacterClimbComponent.OnForbiddenClimbChanged] 禁用攀爬");
				if (UnifiedStateComponent.PositionState == ECharPositionState.Climb)
				{
					NormalExitClimb();
				}
			}
		}
		else if (ForbiddenClimbKey.HasValue)
		{
			((EntityComponent)this).Enable((int?)ForbiddenClimbKey.Value, "[CharacterClimbComponent.OnForbiddenClimbChanged] 启用攀爬");
			ForbiddenClimbKey = null;
		}
	}

	private void OnForbiddenClimbOnWall(int count, int tagId, int exactTagId, int oldCount)
	{
		if (count > 0 && UnifiedStateComponent.PositionState == ECharPositionState.Climb)
		{
			NormalExitClimb();
		}
	}

	private void OnForceFastClimb(int tagId, bool bTagExists)
	{
		ForceFastClimb = bTagExists;
	}

	public void UpdateClimbDebug()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.IsPlayInEditor)
		{
			TsCharacterDebugComponent tsCharacterDebugComponent = ActorComp.Actor.TsCharacterDebugComponent;
			DebugNoTop = tsCharacterDebugComponent.NoTop;
			DebugEnterClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit(tsCharacterDebugComponent.EnterClimbTrace);
			DebugVaultClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit(tsCharacterDebugComponent.VaultClimbTrace);
			DebugUpArriveClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit(tsCharacterDebugComponent.UpArriveClimbTrace);
			DebugClimbingTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit(tsCharacterDebugComponent.ClimbingTrace);
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ClimbUpNewTransform = FTransform.Identity;
		CacheTransformBeforeMove = FTransform.Identity;
		RefTransform = FTransformDouble.Identity;
		RefFloat = 0f;
		return true;
	}

	protected override bool OnInit()
	{
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		AwakeInput = true;
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChanged));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveClimb, (Delegate)new Action<float>(ReceiveClimbEvent));
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUseSkill, (Delegate)new Action<int, int, bool>(OnUseSkill));
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		RoleInfo value = ActorComp.CreatureData.GetRoleConfig().Value;
		string roleBody = value.RoleBody;
		if (!InitClimbConfig(roleBody))
		{
			return false;
		}
		ClimbDownCompleted = true;
		InitTraceElement();
		if (TagComponent != null && ((EntityComponent)TagComponent).Valid)
		{
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止攀爬"]))
			{
				ForbiddenClimbKey = ((EntityComponent)this).Disable("[CharacterClimbComponent.OnStart] 包含了禁止攀爬Tag");
			}
			TagComponent.ListenForTagAnyCountChanged(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止攀爬"], OnForbiddenClimbChanged);
			TagComponent.ListenForTagAnyCountChanged(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止上墙"], OnForbiddenClimbOnWall);
			TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制快速攀爬"], OnForceFastClimb);
		}
		LastSafeLocation.DeepCopy(ActorComp.ActorLocationProxy);
		return true;
	}

	private void InitTraceElement()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		TraceElement = new UTraceSphereElement();
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
		((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)TraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		((UTraceBaseElement)TraceElement).SetDrawDebugTrace(DebugEnterClimbTrace);
		((UTraceBaseElement)TraceElement).DrawTime = 5f;
		UTraceSphereElement? traceElement = TraceElement;
		Climb value = ClimbConfig.Value;
		traceElement.Radius = value.ClimbRadius * 0.85f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)TraceElement, TraceColor);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)TraceElement, TraceSuccessColor);
	}

	protected override void OnActivate()
	{
		CapsuleHalfHeight = ActorComp.ScaledHalfHeight;
		UpdateClimbDebug();
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChanged));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveClimb, (Delegate)new Action<float>(ReceiveClimbEvent));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnStateInherit));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUseSkill, (Delegate)new Action<int, int, bool>(OnUseSkill));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		TagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制快速攀爬"], OnForceFastClimb);
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Ride)
		{
			return;
		}
		if (PendingExitFacing)
		{
			PendingExitFacing = false;
			if (UnifiedStateComponent.PositionState != ECharPositionState.Climb)
			{
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FQuat val = PendingExitFacingQuat.ToUeQuat();
				actorTransform.SetRotation(ref val);
				SetCharacterTransformAndBuffer(actorTransform, 300f);
			}
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			double num = Vector.Dist(ActorComp.ActorLocationProxy, CachedActorLocation);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PrevLocation", CachedActorLocation);
			buffer[2] = ("CurrentLocation", ActorComp.ActorLocationProxy);
			buffer[3] = ("MovementMode", MoveComp.CharacterMovement.MovementMode);
			buffer[4] = ("CustomMode", MoveComp.CharacterMovement.CustomMovementMode);
			buffer[5] = ("Delta", delta);
			buffer[6] = ("Dist", num);
			ref(string, object) reference = ref buffer[7];
			UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
			reference = ("MainAnim", ((UKuroAnimInstance)((mainAnimInstance is UKuroAnimInstance) ? mainAnimInstance : null)).GetDebugAnimNodeString());
			instance.Warn((ELogModule)86, (ELogAuthor)6, "TickMove", (ReadOnlySpan<(string, object)>)buffer);
			if (num > (double)(2f * delta))
			{
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "OverSpeed", new ReadOnlySpan<(string, object)>(("Velocity", (object)ActorComp.ActorVelocityProxy)));
			}
			if (num > 500.0)
			{
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "OverSpeed2", new ReadOnlySpan<(string, object)>(("Velocity", (object)ActorComp.ActorVelocityProxy)));
			}
			UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
			((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
			actorTrace.Radius = 5f;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)CachedActorLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)ActorComp.ActorLocationProxy);
			if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "CharacterClimbComponent_DetectClimbFromTop", "CharacterClimbComponent_DetectClimbFromTop"))
			{
				UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Actor", hitResult.Actors.Get(0).Get());
				buffer2[1] = ("Comp", hitResult.Components.Get(0).Get());
				instance2.Warn((ELogModule)86, (ELogAuthor)6, "MoveHit Something", (ReadOnlySpan<(string, object)>)buffer2);
			}
			CachedActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		Vector inputDirectProxy = ActorComp.InputDirectProxy;
		if (ClimbState != EClimbState.无)
		{
			if (inputDirectProxy.ContainsNaN())
			{
				ClimbInputDirect.Reset();
				Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "Set Climb Input Nan.", new ReadOnlySpan<(string, object)>(("Input", (object)inputDirectProxy)));
			}
			else
			{
				ClimbInputDirect.X = inputDirectProxy.X;
				ClimbInputDirect.Y = inputDirectProxy.Y;
			}
			if (OnWallAngle != 0f)
			{
				if (PrevClimbInputDirect.IsNearlyZero(9.999999747378752E-05))
				{
					PrevClimbInputDirect.DeepCopy(ClimbInputDirect);
				}
				else if (!PrevClimbInputDirect.Equals(ClimbInputDirect, 9.999999747378752E-05))
				{
					OnWallAngle = 0f;
				}
			}
		}
		else
		{
			ClimbInputDirect.Reset();
			PrevClimbInputDirect.Reset();
		}
		bool flag = UnifiedStateComponent.PositionState == ECharPositionState.Climb;
		if (!flag)
		{
			LastSafeLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else if (ClimbState != EClimbState.退出攀爬)
		{
			Vector lastSafeLocation = LastSafeLocation;
			FVectorDouble val2 = KuroClimbObject.D_GetSafetyLocation();
			lastSafeLocation.FromUeVector(ref val2);
		}
		if (flag)
		{
			if (ExitClimbCountDown > 0f)
			{
				ExitClimbCountDown -= delta;
				if (ExitClimbCountDown <= 0f)
				{
					OnExitClimb();
					flag = false;
				}
			}
		}
		else
		{
			ExitClimbCountDown = 0f;
		}
		if (!flag && !PreCharacterStateInClimb)
		{
			if (!MoveComp.HasMoveInput)
			{
				CharacterUnifiedStateComponent? unifiedStateComponent2 = UnifiedStateComponent;
				if (unifiedStateComponent2 == null || unifiedStateComponent2.MoveState != ECharMoveState.Soar)
				{
					goto IL_0558;
				}
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.面朝方向"]) || MathUtils.Instance.DotProduct((IVector)(object)inputDirectProxy, (IVector)(object)ActorComp.ActorForwardProxy) > 0.7070000171661377)
			{
				SetClimbState(EClimbState.无);
				DetectClimb(delta);
			}
		}
		goto IL_0558;
		IL_0558:
		if (flag && FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) <= 0f && ClimbState != EClimbState.退出攀爬 && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFFID.体力消耗.攀爬跳跃"]))
		{
			NormalExitClimb();
		}
		PreCharacterStateInClimb = flag;
		if (DebugLogController & flag)
		{
			PrintClimbDebugLog();
		}
		if (flag && ForceFastClimb)
		{
			CharacterUnifiedStateComponent? unifiedStateComponent3 = UnifiedStateComponent;
			if (unifiedStateComponent3 != null && unifiedStateComponent3.MoveState == ECharMoveState.NormalClimb)
			{
				UnifiedStateComponent?.SwitchFastClimb(fastClimb: true);
			}
		}
	}

	public EExitClimb GetExitClimbType()
	{
		return ExitClimbType;
	}

	private void DetectClimb(float deltaTime)
	{
		if (UnifiedStateComponent.MoveState == ECharMoveState.Diving || (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.冲刺"])))
		{
			return;
		}
		bool flag = IsSprintClimb();
		if (flag && UnifiedStateComponent.MoveState != ECharMoveState.Glide && UnifiedStateComponent.MoveState != ECharMoveState.Soar)
		{
			DetectSprintVault();
			if (ClimbState != EClimbState.无)
			{
				return;
			}
		}
		if (flag || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.钩锁"]))
		{
			DetectClimbByMovementMode(bSprintEnter: true);
			CharacterActorComponent? actorComp = ActorComp;
			object obj;
			if (actorComp == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)actorComp).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
			}
			CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)obj;
			if (ClimbState != EClimbState.无)
			{
				characterSkillComponent.StopGroup1Skill("攀爬打断技能");
			}
		}
		else
		{
			DetectClimbByMovementMode(bSprintEnter: false);
		}
	}

	private void DetectClimbByMovementMode(bool bSprintEnter)
	{
		switch (UnifiedStateComponent.PositionState)
		{
		case ECharPositionState.Ground:
			DetectClimbWalking(bSprintEnter);
			break;
		case ECharPositionState.Air:
			if (!CanEnterClimbAirStates.Contains(UnifiedStateComponent.MoveState))
			{
				if (UnifiedStateComponent.MoveState == ECharMoveState.Soar)
				{
					DetectUpArriveBothVaultAndOnTop();
					if (ClimbState == EClimbState.无)
					{
						SpeedDirect.FromUeVector(ActorComp.ActorVelocityProxy);
						GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, SpeedDirect);
						DetectEnterClimbWithDirectInternal(bSprintEnter ? EEnterClimb.技能进入 : EEnterClimb.空中进入, SpeedDirect);
					}
				}
			}
			else if (IsForwardBlock())
			{
				DetectUpArriveBothVaultAndOnTop();
				if (ClimbState == EClimbState.无)
				{
					DetectEnterClimb(bSprintEnter ? EEnterClimb.技能进入 : (MoveComp.IsJump ? EEnterClimb.地面上爬进入 : EEnterClimb.空中进入));
				}
			}
			break;
		case ECharPositionState.Water:
			if (IsForwardBlock() && ((EntityComponent)this).Entity.GetComponent<CharacterSwimComponent>().CheckCanEnterClimbFromSwim())
			{
				DetectUpArriveBothVaultAndOnTop();
				if (ClimbState == EClimbState.无)
				{
					DetectEnterClimb(EEnterClimb.水中进入);
				}
			}
			break;
		case ECharPositionState.Climb:
			break;
		}
	}

	private void DetectUpArriveBothVaultAndOnTop()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		EClimbingArriveType val = TEnumAsByte<EClimbingArriveType>.op_Implicit(KuroClimbObject.D_TryUpArrives(ActorComp.ActorForward, GetTimeFromTraceType(DebugVaultClimbTrace), ref RefTransform));
		if ((int)val != 1)
		{
			if ((int)val == 2)
			{
				UpArrive(EExitClimb.地面登上, RefTransform);
			}
		}
		else
		{
			UpArrive(EExitClimb.到顶退出, RefTransform);
		}
	}

	private void DetectClimbWalking(bool bSprintEnter)
	{
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走"]))
		{
			DetectClimbFromTop();
			if (ClimbState != EClimbState.无)
			{
				return;
			}
		}
		if (IsForwardBlock())
		{
			DetectUpArriveBothVaultAndOnTop();
			if (ClimbState == EClimbState.无)
			{
				DetectEnterClimb(bSprintEnter ? EEnterClimb.技能进入 : EEnterClimb.地面上爬进入);
			}
		}
	}

	private void CleanClimbState()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		KuroClimbObject.ExitClimb();
		SetClimbState(EClimbState.无);
		SetExitClimbType(EExitClimb.未知方式);
		CacheLastMoveDirect.Set(0.0, 0.0, 0.0);
		ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		ClimbBlocking = false;
	}

	public bool CanClimbPress()
	{
		return true;
	}

	private void NormalExitClimb()
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) > 0.0)
		{
			TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector);
		}
		if (ClimbState == EClimbState.攀爬中)
		{
			ClimbingExitPositionFix();
		}
		if (UnifiedStateComponent.MoveState == ECharMoveState.FastClimb)
		{
			TmpVector.DeepCopy(ActorComp.InputDirectProxy);
			if (!TmpVector.IsNearlyZero(9.999999747378752E-05) && Math.Abs(TmpVector.Y) > 1E-08)
			{
				Vector actorForwardProxy = ActorComp.ActorForwardProxy;
				Vector actorRightProxy = ActorComp.ActorRightProxy;
				actorForwardProxy.Multiply(Math.Abs(TmpVector.X), TmpVector2);
				actorRightProxy.Multiply(TmpVector.Y, TmpVector3);
				TmpVector2.AdditionEqual(TmpVector3);
				MathUtils.Instance.LookRotationUpFirst(TmpVector2, MoveComp.GravityUp, (object)TmpQuat);
				if (UeTickManageDefine.MovementPredictMode)
				{
					PendingExitFacingQuat.DeepCopy(TmpQuat);
					PendingExitFacing = true;
				}
				else
				{
					FTransformDouble actorTransform = ActorComp.ActorTransform;
					FQuat val = TmpQuat.ToUeQuat();
					actorTransform.SetRotation(ref val);
					SetCharacterTransformAndBuffer(actorTransform, 300f);
				}
			}
		}
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterClimbComponent.NormalExitClimb]"
		});
	}

	public void ClimbPress(bool pressed)
	{
		CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Climb && (ClimbState == EClimbState.攀爬中 || (ClimbState == EClimbState.进入攀爬 && IsAllowEarlyExitClimb)))
		{
			NormalExitClimb();
			NextCanEnterClimbTime = (float)Time.Instance.Now + 500f;
		}
	}

	private float CalculateClimbAngle(Vector inputDirect, Vector wallNormal)
	{
		TmpVector.DeepCopy(wallNormal);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
		TmpVector.Normalize(9.99999993922529E-09);
		return GravityUtils.Instance.GetAngleOffsetInGravityForActor(ActorComp, wallNormal, inputDirect);
	}

	protected bool NeedProcessTransform()
	{
		if (ClimbState == EClimbState.进入攀爬 && !ClimbDownCompleted)
		{
			return false;
		}
		if (ClimbState != EClimbState.攀爬中 && ClimbState != EClimbState.进入攀爬)
		{
			return false;
		}
		return true;
	}

	private void ConfirmMove(FTransformDouble newTransform, float CachedTime = 200f)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector;
		FVectorDouble location = newTransform.GetLocation();
		tmpVector.FromUeVector(ref location);
		if (AnimComp != null && ((EntityComponent)AnimComp).Valid)
		{
			MathUtils instance = MathUtils.Instance;
			FQuat rotation = newTransform.GetRotation();
			object obj = rotation.GetForwardVector();
			FTransform value = CacheTransformBeforeMove.Value;
			rotation = value.GetRotation();
			if (instance.DotProduct((IVector)obj, (IVector)(object)rotation.GetForwardVector()) < 0.8999999761581421)
			{
				SetCharacterTransformAndBuffer(newTransform, CachedTime);
				goto IL_009b;
			}
		}
		ActorComp.SetActorTransform(newTransform, "攀爬.ConfirmMove");
		goto IL_009b;
		IL_009b:
		KuroClimbObject.ConfirmMove();
	}

	private bool IsForwardBlock()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector;
		FVector val = MoveComp.CharacterMovement.Kuro_GetBlockDirectWhenMove();
		tmpVector.FromUeVector(ref val);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
		if (!TmpVector.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		if (ActorComp.InputDirectProxy.DotProduct(TmpVector) > -0.7070000171661377)
		{
			return false;
		}
		return true;
	}

	private void UpArrive(EExitClimb exitType, FTransformDouble transform, bool changeMovementMode = true)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		if (UnifiedStateComponent.PositionState == ECharPositionState.Ground)
		{
			MoveComp.PlayerMotionRequest((MotionType)6);
		}
		else
		{
			MoveComp.PlayerMotionRequest((MotionType)7);
		}
		if (changeMovementMode)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)6,
				Context = "[CharacterClimbComponent.UpArrive]"
			});
		}
		SetClimbState(EClimbState.退出攀爬);
		ExitClimbCountDown = 800f;
		SetExitClimbType(exitType);
		EventSystem.Instance.Emit(EEventName.CharClimbStartExit, ((ObjectBase)((EntityComponent)this).Entity).Id, exitType);
		FVectorDouble val;
		if (IsSprintClimb())
		{
			switch (exitType)
			{
			case EExitClimb.到顶退出:
				SetExitClimbType(EExitClimb.跑墙退出);
				break;
			case EExitClimb.地面登上:
			{
				SetExitClimbType(EExitClimb.冲刺跨越近);
				TmpVector.Set(0.0, 0.0, (double)(ClimbVault.Value.Z - ClimbSprintVault.Value.Z));
				val = TmpVector.ToUeVector(false);
				FVectorDouble val2 = transform.TransformPosition(ref val);
				transform.SetLocation(ref val2);
				break;
			}
			}
		}
		Vector climbUpNewLocation = ClimbUpNewLocation;
		val = transform.GetLocation();
		climbUpNewLocation.FromUeVector(ref val);
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorForwardProxy) <= 0.0)
		{
			val = ActorComp.ActorLocation;
			transform.SetLocation(ref val);
			ClimbUpNewLocation.Subtraction(ActorComp.ActorLocationProxy, TmpVector);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 2.0);
		}
		else
		{
			TmpVector.DeepCopy(ClimbUpNewLocation);
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, TmpVector, GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorLocationProxy));
			val = TmpVector.ToUeVector(false);
			transform.SetLocation(ref val);
			TmpVector.Reset();
			ClimbUpNewLocation.Subtraction(ActorComp.ActorLocationProxy, TmpVector2);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector2) + 2.0);
		}
		BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "ClimbOnTopMove", TmpVector.X, TmpVector.Y, TmpVector.Z);
		if (exitType == EExitClimb.反斜登顶)
		{
			FVector secondMoveOffset = KuroClimbObject.GetSecondMoveOffset();
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "ClimbBlockUpSecondMove", secondMoveOffset.X, secondMoveOffset.Y, secondMoveOffset.Z);
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("NewLocation", transform.GetLocation());
			buffer[1] = ("From", ActorComp.ActorLocationProxy);
			buffer[2] = ("Forward", ActorComp.ActorForwardProxy);
			buffer[3] = ("ExitClimbType", ExitClimbType);
			instance.Warn((ELogModule)86, (ELogAuthor)6, "UpArrive", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (ExitClimbType == EExitClimb.冲刺跨越近 || ExitClimbType == EExitClimb.冲刺跨越远 || ExitClimbType == EExitClimb.跑墙退出)
		{
			SetCharacterTransformAndBuffer(transform, 100f);
		}
		else
		{
			SetCharacterTransformAndBuffer(transform, 300f);
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "UpArrive2", new ReadOnlySpan<(string, object)>(("Location", (object)ActorComp.ActorLocationProxy)));
		}
	}

	private float GetTimeFromTraceType(EDrawDebugTrace TraceType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)TraceType != 1)
		{
			if ((int)TraceType == 2)
			{
				return 5f;
			}
			return 0f;
		}
		return 0.1f;
	}

	private void DetectClimbFromTop()
	{
	}

	private void DetectEnterClimb(EEnterClimb enterType)
	{
		if ((double)NextCanEnterClimbTime > Time.Instance.Now || FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) <= 10f || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止上墙"]))
		{
			return;
		}
		if (UnifiedStateComponent.PositionState == ECharPositionState.Air && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			SpeedDirect.DeepCopy(ActorComp.InputDirectProxy);
		}
		else
		{
			Vector actorVelocityProxy = ActorComp.ActorVelocityProxy;
			if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, actorVelocityProxy) < -500.0)
			{
				return;
			}
			ActorComp.InputDirectProxy.Multiply(500.0, SpeedDirect);
			SpeedDirect.AdditionEqual(actorVelocityProxy);
		}
		DetectEnterClimbWithDirectInternal(enterType, SpeedDirect);
	}

	private void DetectEnterClimbWithDirectInternal(EEnterClimb enterType, Vector speedDirect, bool log = false)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		if (!speedDirect.Normalize(9.99999993922529E-09))
		{
			return;
		}
		if (ClimbTrans == null)
		{
			ClimbTrans = Transform.Create();
		}
		ClimbTrans.SetLocation((IVector)(object)ActorComp.ActorLocationProxy);
		ClimbTrans.SetScale3D((IVector)(object)ActorComp.ActorScaleProxy);
		MathUtils.Instance.LookRotationForwardFirst(speedDirect, MoveComp.GravityUp, (object)ClimbTrans.GetRotation());
		if (!KuroClimbObject.D_TryStartClimb(ClimbTrans.ToUeTransform(), GetTimeFromTraceType(DebugEnterClimbTrace), ref RefTransform))
		{
			if (log)
			{
				Log.Instance.Info((ELogModule)29, (ELogAuthor)43, "TryStartClimb检测非法，进入攀爬失败", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		TmpQuat.FromUeQuat(RefTransform.GetRotation());
		TmpQuat.GetForwardVector(TmpVector);
		if (GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(ActorComp, TmpVector, speedDirect) > 35f)
		{
			if (log)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("speedDirect", speedDirect);
				buffer[1] = ("TmpVector", TmpVector);
				instance.Info((ELogModule)29, (ELogAuthor)43, "超过一定角度则不允许进入攀爬", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 0,
			Context = "CharacterClimbComponent.DetectEnterClimbWithDirectInternal",
			Callback = () =>
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00df: Unknown result type (might be due to invalid IL or missing references)
				if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]))
				{
					SetClimbState(EClimbState.攀爬中);
				}
				else
				{
					SetClimbState(EClimbState.进入攀爬);
				}
				SetEnterClimbType(enterType);
				if (enterType == EEnterClimb.技能进入)
				{
					UnifiedStateComponent.SwitchFastClimb(fastClimb: true);
					FQuat rotation = RefTransform.GetRotation();
					Vector val = Vector.Create((IVector)(object)rotation.GetForwardVector());
					val.Normalize(1E-08);
					OnWallAngle = CalculateClimbAngle(ActorComp.ActorForwardProxy, val);
				}
				else
				{
					OnWallAngle = 0f;
				}
				ConfirmMove(RefTransform);
				ClimbDownCompleted = true;
				if (log)
				{
					Log.Instance.Info((ELogModule)29, (ELogAuthor)43, "成功进入攀爬状态", default(ReadOnlySpan<(string, object)>));
				}
			}
		});
	}

	private void DownArrive()
	{
		NormalExitClimb();
	}

	private void DetectSprintVault()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ESprintVaultType val = TEnumAsByte<ESprintVaultType>.op_Implicit(KuroClimbObject.D_TrySprintVault(GetTimeFromTraceType(DebugVaultClimbTrace), ref RefTransform, ref RefFloat));
		if ((int)val != 1)
		{
			if ((int)val != 2)
			{
				return;
			}
			FTransformDouble refTransform = RefTransform;
			UpArrive(EExitClimb.冲刺跨越远, refTransform);
			TmpQuat.FromUeQuat(refTransform.GetRotation());
			TmpQuat.RotateVector(Vector.ForwardVectorProxy, TmpVector);
			TmpVector.MultiplyEqual((double)RefFloat);
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "ClimbAddMove", TmpVector.X, TmpVector.Y, TmpVector.Z);
		}
		else
		{
			UpArrive(EExitClimb.冲刺跨越近, RefTransform);
		}
		RoleAudioController.Instance.PlayRoleAudio(((EntityComponent)this).Entity, ERoleAudioType.ClimbLeap);
	}

	public void DealClimbUpStart()
	{
	}

	public void DealClimbUpFinish()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		switch (LocomotionUtils.FindSpaceForExitClimb(ActorComp, ActorComp.DefaultHalfHeight, ActorComp.DefaultRadius, 5f, TmpVector))
		{
		case EResultForExitClimb.Safety:
			TmpTransform.Set((IVector)(object)TmpVector, (IQuat)(object)ActorComp.ActorQuatProxy, (IVector)(object)ActorComp.ActorScaleProxy);
			SetCharacterTransformAndBuffer(TmpTransform.ToUeTransform(), 100f, null, sweep: false);
			break;
		case EResultForExitClimb.NoSafety:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CurrentLocation", ActorComp?.ActorLocationProxy);
			buffer[1] = ("Last", LastSafeLocation);
			instance.Info((ELogModule)85, (ELogAuthor)6, "DealClimbUpFinish NotSafety", (ReadOnlySpan<(string, object)>)buffer);
			TmpTransform.Set((IVector)(object)LastSafeLocation, (IQuat)(object)ActorComp.ActorQuatProxy, (IVector)(object)ActorComp.ActorScaleProxy);
			SetCharacterTransformAndBuffer(TmpTransform.ToUeTransform(), 100f, null, sweep: false);
			break;
		}
		}
		ActorComp.ResetCapsuleRadiusAndHeight();
	}

	private void ClimbEvent(float deltaTime)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected I4, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = NeedProcessTransform();
		if (SundryModel.Instance.SceneCheckOn)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("Location", ActorComp.ActorLocationProxy);
			buffer[2] = ("HasKuroRootMotionAnim", AnimComp.GetAnimInstance().HasKuroRootMotionAnim());
			buffer[3] = ("MoveSpeed", MoveComp.CharacterMovement.AnimRootMotionVelocity);
			buffer[4] = ("DeltaTime", deltaTime);
			buffer[5] = ("NeedProcess", flag);
			instance.Warn((ELogModule)86, (ELogAuthor)6, "ProcessClimbing", (ReadOnlySpan<(string, object)>)buffer);
		}
		Vector tmpVector = TmpVector;
		FVector animRootMotionVelocity = MoveComp.CharacterMovement.AnimRootMotionVelocity;
		FVectorDouble val = FVectorDouble.op_Implicit(ref animRootMotionVelocity);
		tmpVector.DeepCopy(ref val);
		if (BufferTimeLength.HasValue)
		{
			BufferNowTime += deltaTime;
			float num = 0f;
			num = ((!(BufferNowTime > BufferTimeLength)) ? 1f : ((BufferTimeLength.Value - BufferNowTime + deltaTime) / deltaTime));
			BufferOffsetSpeed.Multiply((double)num, TmpVector2);
			TmpVector.AdditionEqual(TmpVector2);
			if (BufferNowTime > BufferTimeLength)
			{
				BufferTimeLength = null;
			}
		}
		if (!KuroClimbObject.D_ProcessClimbing(TmpVector.ToUeVector(false), deltaTime, flag, GetTimeFromTraceType(DebugClimbingTrace), ref RefTransform))
		{
			if (SundryModel.Instance.SceneCheckOn)
			{
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "ProcessClimbing Failed", new ReadOnlySpan<(string, object)>(("Location", (object)((AActor)ActorComp.Actor).D_K2_GetActorLocation())));
			}
			NormalExitClimb();
			return;
		}
		ClimbBlocking = KuroClimbObject.ClimbBlock();
		if (SundryModel.Instance.SceneCheckOn)
		{
			Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "ProcessClimbing Success", new ReadOnlySpan<(string, object)>(("Location", (object)((AActor)ActorComp.Actor).D_K2_GetActorLocation())));
		}
		ActorComp.ResetLocationCachedTime();
		if (flag)
		{
			EClimbingArriveType val2 = TEnumAsByte<EClimbingArriveType>.op_Implicit(KuroClimbObject.D_TryClimbingArrives(ActorComp.InputDirect, GetTimeFromTraceType(DebugUpArriveClimbTrace), ref RefTransform, IsSprintClimb()));
			switch (val2 - 1)
			{
			case 0:
				UpArrive(EExitClimb.到顶退出, RefTransform, changeMovementMode: false);
				break;
			case 1:
				UpArrive(EExitClimb.地面登上, RefTransform, changeMovementMode: false);
				break;
			case 2:
				DownArrive();
				break;
			case 3:
				UpArrive(EExitClimb.反斜登顶, RefTransform, changeMovementMode: false);
				break;
			}
		}
	}

	public AkiClient.Game.Aki.Character.BaseCharacter.SClimbInfo GetClimbInfo()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (ClimbInputDirect.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "GetClimbInfo Nan.", new ReadOnlySpan<(string, object)>(("ClimbInput", (object)ClimbInputDirect)));
			ClimbInputDirect.Reset();
		}
		ClimbInfo.攀爬移动中 = !AwakeInput;
		ClimbInfo.攀爬输入向量 = ClimbInputDirect.ToUeVector2D(false);
		return ClimbInfo;
	}

	public FClimbInfoStruct GetClimbInfoNew()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (ClimbInputDirect.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "GetClimbInfo Nan.", new ReadOnlySpan<(string, object)>(("ClimbInput", (object)ClimbInputDirect)));
			ClimbInputDirect.Reset();
		}
		ClimbInfoNew.IsClimbMoving = !AwakeInput;
		ClimbInfoNew.ClimbInput = ClimbInputDirect.ToUeVector2D(false);
		ClimbInfoNew.OnWallAngle = OnWallAngle;
		return ClimbInfoNew;
	}

	public SClimbInfo GetTsClimbInfo()
	{
		if (ClimbInputDirect.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "GetClimbInfo Nan.", new ReadOnlySpan<(string, object)>(("ClimbInput", (object)ClimbInputDirect)));
			ClimbInputDirect.Reset();
		}
		TsClimbInfo.攀爬移动中 = !AwakeInput;
		TsClimbInfo.攀爬输入向量.DeepCopy(ClimbInputDirect);
		TsClimbInfo.OnWallAngle = OnWallAngle;
		return TsClimbInfo;
	}

	public void FinishClimbDown()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		ClimbDownCompleted = true;
		if (KuroClimbObject.D_TryStartClimb(ActorComp.ActorTransform, 0f, ref RefTransform))
		{
			ConfirmMove(RefTransform);
			return;
		}
		Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "下爬动作完成后停留在了一个不太适合攀爬的地点", default(ReadOnlySpan<(string, object)>));
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterClimbComponent.FinishClimbDown]"
		});
	}

	public void SetCharacterTransformAndBuffer(FTransformDouble newTransform, float smoothTime, Vector? newLocation = null, bool sweep = true)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		BufferTimeLength = null;
		if (newLocation != null)
		{
			if (smoothTime > 0f)
			{
				Vector tmpVector = TmpVector;
				FVectorDouble translation = newTransform.GetTranslation();
				tmpVector.FromUeVector(ref translation);
				newLocation.Subtraction(TmpVector, BufferOffsetSpeed);
				BufferOffsetSpeed.DivisionEqual((double)smoothTime * TimeUtil.Instance.Millisecond);
				BufferNowTime = 0f;
				BufferTimeLength = smoothTime * (float)TimeUtil.Instance.Millisecond;
			}
			else
			{
				FVectorDouble translation = newLocation.ToUeVector(false);
				newTransform.SetLocation(ref translation);
			}
		}
		if (AnimComp != null && ((EntityComponent)AnimComp).Valid)
		{
			AnimComp.SetTransformWithModelBuffer(newTransform, smoothTime, null, sweep);
		}
		else
		{
			ActorComp.SetActorTransform(newTransform, "攀爬.SetCharacterTransformAndBuffer", sweep);
		}
	}

	public void KickWallExit()
	{
		SetExitClimbType(EExitClimb.蹬墙退出);
		SetClimbState(EClimbState.退出攀爬);
	}

	public void SetClimbState(EClimbState climbState)
	{
		if (ClimbState == climbState)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("From", ClimbState);
		buffer[2] = ("To", climbState);
		instance.Info((ELogModule)85, (ELogAuthor)6, "SetClimbState", (ReadOnlySpan<(string, object)>)buffer);
		ClimbState = climbState;
		TsOutputClimbState.攀爬状态 = climbState;
		if (UnifiedStateComponent.PositionState != ECharPositionState.Climb)
		{
			return;
		}
		switch (climbState)
		{
		case EClimbState.攀爬中:
			if (ClimbInputDirect.IsNearlyZero(9.999999747378752E-05))
			{
				UnifiedStateComponent.SetMoveState(ECharMoveState.Other);
			}
			else
			{
				UnifiedStateComponent.SwitchFastClimb(TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]), noMatterEnterExit: true);
			}
			break;
		case EClimbState.进入攀爬:
			UnifiedStateComponent.SetMoveState(ECharMoveState.EnterClimb);
			break;
		case EClimbState.退出攀爬:
			UnifiedStateComponent.SetMoveState(ECharMoveState.ExitClimb);
			break;
		}
	}

	public void SetEnterClimbType(EEnterClimb enterType)
	{
		EnterClimbType = enterType;
		TsOutputClimbState.进入攀爬类型 = enterType;
	}

	public void SetExitClimbType(EExitClimb exitClimbType)
	{
		bool flag = NotConsumeStrengthExitClimbTypes.Contains(ExitClimbType);
		bool flag2 = NotConsumeStrengthExitClimbTypes.Contains(exitClimbType);
		if (flag)
		{
			if (!flag2)
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFFID.体力消耗.Buff体力消耗无效"]);
			}
		}
		else if (flag2)
		{
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFFID.体力消耗.Buff体力消耗无效"]);
		}
		ExitClimbType = exitClimbType;
		TsOutputClimbState.退出攀爬类型 = exitClimbType;
		if (exitClimbType != EExitClimb.未知方式)
		{
			LastExitClimbType = exitClimbType;
			LastExitClimbTime = (float)Time.Instance.PlayerWorldTime;
		}
	}

	public AkiClient.Game.Aki.Character.BaseCharacter.SClimbState GetClimbState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		OutputClimbState.攀爬状态 = TEnumAsByte<EClimbState>.op_Implicit(ClimbState);
		OutputClimbState.进入攀爬类型 = TEnumAsByte<EEnterClimb>.op_Implicit(EnterClimbType);
		OutputClimbState.退出攀爬类型 = TEnumAsByte<EExitClimb>.op_Implicit(ExitClimbType);
		return OutputClimbState;
	}

	public FClimbStateStruct GetClimbStateNew()
	{
		OutputClimbStateNew.ClimbState = (EClimbStateType)ClimbState;
		OutputClimbStateNew.EnterClimbType = (EEnterClimbType)EnterClimbType;
		OutputClimbStateNew.ExitClimbType = (EExitClimbType)ExitClimbType;
		return OutputClimbStateNew;
	}

	public SClimbState GetTsClimbState()
	{
		return TsOutputClimbState;
	}

	public float GetOnWallAngle()
	{
		return OnWallAngle;
	}

	public void OnEnterClimb()
	{
		if (ClimbState == EClimbState.进入攀爬)
		{
			SetClimbState(EClimbState.攀爬中);
			SetExitClimbType(EExitClimb.未知方式);
		}
	}

	public void OnExitClimb()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "OnExitClimb", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		if (ClimbState != EClimbState.无)
		{
			switch (ExitClimbType)
			{
			case EExitClimb.到顶退出:
			case EExitClimb.到底退出:
			case EExitClimb.跑墙退出:
			case EExitClimb.地面登上:
			case EExitClimb.冲刺跨越近:
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterClimbComponent.OnExitClimb] Walking"
				});
				break;
			default:
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterClimbComponent.OnExitClimb] Falling"
				});
				break;
			}
			if (BufferTimeLength > 0f)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Now", BufferNowTime);
				buffer[1] = ("TimeLength", BufferTimeLength);
				instance.Error((ELogModule)85, (ELogAuthor)6, "ClimbUp Buffer is not finished", (ReadOnlySpan<(string, object)>)buffer);
				BufferTimeLength = null;
			}
		}
	}

	public void ClimbKeyPressed(bool pressed)
	{
		ClimbPress(pressed);
	}

	public void AwakeClimbInput(bool awake)
	{
		AwakeInput = awake;
	}

	public void KickExitCheck()
	{
		if (UnifiedStateComponent.PositionState != ECharPositionState.Climb)
		{
			return;
		}
		if (ClimbInputDirect.X < -0.7070000171661377)
		{
			KickWallExit();
			return;
		}
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (((EntityComponent)component).Valid)
		{
			component.ClimbDash();
		}
	}

	public float GetClimbRadius()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!ClimbConfig.HasValue)
		{
			return 0f;
		}
		Climb value = ClimbConfig.Value;
		return value.ClimbRadius;
	}

	public bool DetectClimbWithDirect(bool bSprintEnter, FVectorDouble direct, bool log = false)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Active || UnifiedStateComponent.PositionState == ECharPositionState.Climb)
		{
			if (log)
			{
				Log.Instance.Info((ELogModule)29, (ELogAuthor)43, "已处于攀爬状态，进入攀爬检测失败", default(ReadOnlySpan<(string, object)>));
			}
			return false;
		}
		SetClimbState(EClimbState.无);
		EClimbingArriveType val = TEnumAsByte<EClimbingArriveType>.op_Implicit(KuroClimbObject.D_TryUpArrives(direct, GetTimeFromTraceType(DebugEnterClimbTrace), ref RefTransform));
		if ((int)val != 1)
		{
			if ((int)val == 2)
			{
				UpArrive(EExitClimb.地面登上, RefTransform);
				if (log)
				{
					Log.Instance.Info((ELogModule)29, (ELogAuthor)43, "地面登上进入攀爬", default(ReadOnlySpan<(string, object)>));
				}
				return true;
			}
			SpeedDirect.FromUeVector(ref direct);
			DetectEnterClimbWithDirectInternal(bSprintEnter ? EEnterClimb.技能进入 : (MoveComp.IsJump ? EEnterClimb.地面上爬进入 : EEnterClimb.空中进入), SpeedDirect, log);
			return ClimbState != EClimbState.无;
		}
		UpArrive(EExitClimb.到顶退出, RefTransform);
		if (log)
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)43, "到顶退出进入攀爬", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	public void ResetClimbObjectConfig(string key)
	{
		InitClimbConfig(key);
	}

	private bool InitClimbConfig(string key)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		ClimbConfig = ConfigClimbById.GetConfig(key, true);
		if (!ClimbConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "没有配置攀爬", new ReadOnlySpan<(string, object)>(("RoleBody", (object)key)));
			return false;
		}
		if (KuroClimbObject == null)
		{
			KuroClimbObject = new UKuroClimbObject((UnrealUObject)(object)ActorComp.Actor, (string)null, (EObjectFlags)0);
		}
		TArray<FVector> val = new TArray<FVector>();
		Climb value = ClimbConfig.Value;
		foreach (Vector item in value.ClimbDetectPointsIter())
		{
			val.Add(WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector((Nullable)item)));
		}
		UKuroClimbObject? kuroClimbObject = KuroClimbObject;
		UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
		ECollisionChannel climb = KuroCollisionChannel.Climb;
		value = ClimbConfig.Value;
		float detectRadius = value.DetectRadius;
		value = ClimbConfig.Value;
		kuroClimbObject.InitBase((UShapeComponent)(object)capsuleComponent, climb, val, detectRadius, value.ClimbRadius, 150f, 0f, 0f);
		KuroClimbObject.InitClimbSafety(25f, 85f, 100f);
		value = ClimbConfig.Value;
		ClimbVault = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.ClimbVault));
		value = ClimbConfig.Value;
		ClimbOnTop = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.ClimbOnTop));
		value = ClimbConfig.Value;
		ClimbFromTop = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.ClimbFromTop));
		value = ClimbConfig.Value;
		ClimbSprintVault = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.ClimbSprintVault));
		ClimbInfo = default;
		ClimbInfoNew = new FClimbInfoStruct();
		TsClimbInfo = new SClimbInfo();
		OutputClimbState = default;
		OutputClimbStateNew = new FClimbStateStruct();
		TsOutputClimbState = new SClimbState();
		val.Empty(true);
		TArray<float> val2 = new TArray<float>();
		TArray<float> val3 = new TArray<float>();
		val.Add(ClimbOnTop.Value);
		value = ClimbConfig.Value;
		FloatRange value2 = value.UpArriveRange.Value;
		val2.Add(value2.Min);
		value = ClimbConfig.Value;
		value2 = value.UpArriveRange.Value;
		val3.Add(value2.Max);
		val.Add(ClimbVault.Value);
		value = ClimbConfig.Value;
		value2 = value.VaultRange.Value;
		val2.Add(value2.Min);
		value = ClimbConfig.Value;
		value2 = value.VaultRange.Value;
		val3.Add(value2.Max);
		KuroClimbObject.InitUpArrives(val, val2, val3);
		UKuroClimbObject? kuroClimbObject2 = KuroClimbObject;
		value = ClimbConfig.Value;
		float forwardBlockHeight = value.ForwardBlockHeight;
		value = ClimbConfig.Value;
		float forwardBlockRadius = value.ForwardBlockRadius;
		value = ClimbConfig.Value;
		value2 = value.ForwardBlockDistance.Value;
		float min = value2.Min;
		value = ClimbConfig.Value;
		value2 = value.ForwardBlockDistance.Value;
		float max = value2.Max;
		FVector value3 = ClimbSprintVault.Value;
		value = ClimbConfig.Value;
		value2 = value.SprintVaultRange.Value;
		float min2 = value2.Min;
		value = ClimbConfig.Value;
		value2 = value.SprintVaultRange.Value;
		float max2 = value2.Max;
		value = ClimbConfig.Value;
		float sprintVaultLongNeedDistance = value.SprintVaultLongNeedDistance;
		value = ClimbConfig.Value;
		float sprintVaultLongHeight = value.SprintVaultLongHeight;
		ETraceTypeQuery acrossBlock = KuroTraceTypeQuery.AcrossBlock;
		value = ClimbConfig.Value;
		value2 = value.SprintVaultLongRange.Value;
		float min3 = value2.Min;
		value = ClimbConfig.Value;
		value2 = value.SprintVaultLongRange.Value;
		kuroClimbObject2.InitSprintVault(forwardBlockHeight, forwardBlockRadius, min, max, value3, min2, max2, sprintVaultLongNeedDistance, sprintVaultLongHeight, acrossBlock, min3, value2.Max, 45f);
		UKuroClimbObject? kuroClimbObject3 = KuroClimbObject;
		value = ClimbConfig.Value;
		FVector val4 = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.BlockUpOffset));
		value = ClimbConfig.Value;
		float blockUpDetectRadius = value.BlockUpDetectRadius;
		value = ClimbConfig.Value;
		float blockUpDetectDistance = value.BlockUpDetectDistance;
		value = ClimbConfig.Value;
		float blockUpBackDistance = value.BlockUpBackDistance;
		value = ClimbConfig.Value;
		float blockUpBackMinDist = value.BlockUpBackMinDist;
		value = ClimbConfig.Value;
		Nullable val5 = WorldGlobal.ToUeVectorOld(VectorExtension.ToProtocolVector(value.BlockUpFinalMove));
		value = ClimbConfig.Value;
		value2 = value.BlockUpVerticalRange.Value;
		float min4 = value2.Min;
		value = ClimbConfig.Value;
		value2 = value.BlockUpVerticalRange.Value;
		kuroClimbObject3.InitBlockUps(val4, blockUpDetectRadius, blockUpDetectDistance, blockUpBackDistance, blockUpBackMinDist, val5, min4, value2.Max);
		return true;
	}

	private void ClimbingExitPositionFix()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector2;
		FVectorDouble val = KuroClimbObject.D_GetSafetyLocation();
		tmpVector.FromUeVector(ref val);
		ActorComp.ActorLocationProxy.Subtraction(TmpVector2, TmpVector);
		float num = ActorComp.DefaultHalfHeight - ActorComp.DefaultRadius;
		float num2 = 60f - num;
		double num3 = GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
		double num4 = TmpVector.SizeSquared();
		float num5 = 25f - ActorComp.DefaultRadius;
		if (num5 <= 0f)
		{
			TmpVector.Reset();
		}
		else if (num4 > (double)(num5 * num5))
		{
			float num6 = num5 / (float)Math.Sqrt(num4);
			TmpVector.MultiplyEqual((double)num6);
		}
		if (num2 <= 0f)
		{
			num3 = 0.0;
		}
		else if (num3 > (double)num2)
		{
			num3 = num2;
		}
		else if (num3 < (double)(0f - num2))
		{
			num3 = 0f - num2;
		}
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, num3);
		TmpVector.AdditionEqual(TmpVector2);
		MathUtils.Instance.LookRotationUpFirst(ActorComp.ActorForwardProxy, MoveComp.GravityUp, (object)TmpQuat);
		TmpTransform.Set((IVector)(object)TmpVector, (IQuat)(object)TmpQuat, (IVector)(object)ActorComp.ActorScaleProxy);
		SetCharacterTransformAndBuffer(TmpTransform.ToUeTransform(), 200f, null, sweep: false);
		ActorComp.ResetCapsuleRadiusAndHeight();
	}

	private bool IsSprintClimb()
	{
		if (!TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]) || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止"]))
		{
			return TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制快速攀爬"]);
		}
		return true;
	}

	public void SetLastSafeLocation(Vector location)
	{
		LastSafeLocation.DeepCopy(location);
	}

	private void OnTeleportStart(bool loading)
	{
		CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Climb)
		{
			OnExitClimb();
		}
	}

	private void PrintClimbDebugLog()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance mainAnimInstance = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>().MainAnimInstance;
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)mainAnimInstance, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			ABP_BaseRole_C aBP_BaseRole_C = mainAnimInstance as ABP_BaseRole_C;
			FVector2D climbInput = ((UKuroAnimInstanceChar)aBP_BaseRole_C).LogicParams.ClimbInfoRef.ClimbInput;
			float num = (float)(180.0 / Math.PI * Math.Atan2(climbInput.Y, climbInput.X));
			if (num < 0f)
			{
				num += 360f;
			}
			num += ((UKuroAnimInstanceChar)aBP_BaseRole_C).LogicParams.ClimbOnWallAngleRef;
			float num2 = 0f;
			if (num < 90f)
			{
				num2 = num / 90f;
			}
			else if (num < 180f)
			{
				num2 = 1f;
			}
			else
			{
				num2 = ((!(num < 270f)) ? ((num - 360f) / 90f) : (-1f));
			}
			num2 = MathUtils.Instance.Clamp(num2, -1f, 1f);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterClimbComponent characterClimbComponent = (CharacterClimbComponent)(object)componentTemplate;
		if (characterClimbComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterClimbComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterClimbComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		ClimbConfig = characterClimbComponent.ClimbConfig;
		ClimbVault = characterClimbComponent.ClimbVault;
		ClimbOnTop = characterClimbComponent.ClimbOnTop;
		ClimbFromTop = characterClimbComponent.ClimbFromTop;
		ClimbInfo = characterClimbComponent.ClimbInfo;
		if ((UnrealScriptStructProxy)(object)characterClimbComponent.ClimbInfoNew == (UnrealScriptStructProxy)null)
		{
			ClimbInfoNew = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbInfoNew), "ClimbInfoNew"))
		{
			return false;
		}
		if (characterClimbComponent.TsClimbInfo == null)
		{
			TsClimbInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TsClimbInfo), "TsClimbInfo"))
		{
			return false;
		}
		OutputClimbState = characterClimbComponent.OutputClimbState;
		if ((UnrealScriptStructProxy)(object)characterClimbComponent.OutputClimbStateNew == (UnrealScriptStructProxy)null)
		{
			OutputClimbStateNew = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OutputClimbStateNew), "OutputClimbStateNew"))
		{
			return false;
		}
		if (characterClimbComponent.TsOutputClimbState == null)
		{
			TsOutputClimbState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TsOutputClimbState), "TsOutputClimbState"))
		{
			return false;
		}
		ClimbUpNewTransform = characterClimbComponent.ClimbUpNewTransform;
		if (characterClimbComponent.ClimbUpNewLocation == null)
		{
			ClimbUpNewLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbUpNewLocation), "ClimbUpNewLocation"))
		{
			return false;
		}
		ClimbSprintVault = characterClimbComponent.ClimbSprintVault;
		CacheTransformBeforeMove = characterClimbComponent.CacheTransformBeforeMove;
		if (characterClimbComponent.CacheLastMoveDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheLastMoveDirect), "CacheLastMoveDirect"))
		{
			return false;
		}
		if (characterClimbComponent.ClimbInputDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbInputDirect), "ClimbInputDirect"))
		{
			return false;
		}
		if (characterClimbComponent.PrevClimbInputDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PrevClimbInputDirect), "PrevClimbInputDirect"))
		{
			return false;
		}
		CapsuleHalfHeight = characterClimbComponent.CapsuleHalfHeight;
		AwakeInput = characterClimbComponent.AwakeInput;
		ClimbDownCompleted = characterClimbComponent.ClimbDownCompleted;
		PreCharacterStateInClimb = characterClimbComponent.PreCharacterStateInClimb;
		ClimbState = characterClimbComponent.ClimbState;
		ExitClimbType = characterClimbComponent.ExitClimbType;
		EnterClimbType = characterClimbComponent.EnterClimbType;
		ExitClimbCountDown = characterClimbComponent.ExitClimbCountDown;
		LastExitClimbTime = characterClimbComponent.LastExitClimbTime;
		LastExitClimbType = characterClimbComponent.LastExitClimbType;
		ClimbBlockingInternal = characterClimbComponent.ClimbBlockingInternal;
		OnWallAngle = characterClimbComponent.OnWallAngle;
		IsAllowEarlyExitClimb = characterClimbComponent.IsAllowEarlyExitClimb;
		RefTransform = characterClimbComponent.RefTransform;
		RefFloat = characterClimbComponent.RefFloat;
		if (characterClimbComponent.LastSafeLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSafeLocation), "LastSafeLocation"))
		{
			return false;
		}
		if (characterClimbComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterClimbComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (characterClimbComponent.BufferOffsetSpeed != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BufferOffsetSpeed), "BufferOffsetSpeed"))
		{
			return false;
		}
		BufferTimeLength = characterClimbComponent.BufferTimeLength;
		BufferNowTime = characterClimbComponent.BufferNowTime;
		if (characterClimbComponent.SpeedDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpeedDirect), "SpeedDirect"))
		{
			return false;
		}
		if (characterClimbComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (characterClimbComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (characterClimbComponent.TmpVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector3), "TmpVector3"))
		{
			return false;
		}
		if (characterClimbComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (characterClimbComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (characterClimbComponent.TmpTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTransform), "TmpTransform"))
		{
			return false;
		}
		PendingExitFacing = characterClimbComponent.PendingExitFacing;
		if (characterClimbComponent.PendingExitFacingQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingExitFacingQuat), "PendingExitFacingQuat"))
		{
			return false;
		}
		if (characterClimbComponent.KuroClimbObject == null)
		{
			KuroClimbObject = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KuroClimbObject), "KuroClimbObject"))
		{
			return false;
		}
		DebugNoTop = characterClimbComponent.DebugNoTop;
		DebugEnterClimbTrace = characterClimbComponent.DebugEnterClimbTrace;
		DebugVaultClimbTrace = characterClimbComponent.DebugVaultClimbTrace;
		DebugUpArriveClimbTrace = characterClimbComponent.DebugUpArriveClimbTrace;
		DebugClimbingTrace = characterClimbComponent.DebugClimbingTrace;
		if (characterClimbComponent.TraceElement == null)
		{
			TraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceElement), "TraceElement"))
		{
			return false;
		}
		NextCanEnterClimbTime = characterClimbComponent.NextCanEnterClimbTime;
		ForbiddenClimbKey = characterClimbComponent.ForbiddenClimbKey;
		ForceFastClimb = characterClimbComponent.ForceFastClimb;
		if (characterClimbComponent.CachedActorLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorLocation), "CachedActorLocation"))
		{
			return false;
		}
		if (characterClimbComponent.OnTickStat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTickStat1), "OnTickStat1"))
		{
			return false;
		}
		if (characterClimbComponent.OnTickStat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTickStat2), "OnTickStat2"))
		{
			return false;
		}
		if (characterClimbComponent.OnTickStat3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTickStat3), "OnTickStat3"))
		{
			return false;
		}
		if (characterClimbComponent.DetectClimbStat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectClimbStat1), "DetectClimbStat1"))
		{
			return false;
		}
		if (characterClimbComponent.DetectClimbStat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectClimbStat2), "DetectClimbStat2"))
		{
			return false;
		}
		if (characterClimbComponent.DetectClimbStat3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectClimbStat3), "DetectClimbStat3"))
		{
			return false;
		}
		if (characterClimbComponent.DetectUpArriveBothVaultAndOnTopStat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectUpArriveBothVaultAndOnTopStat1), "DetectUpArriveBothVaultAndOnTopStat1"))
		{
			return false;
		}
		if (characterClimbComponent.DetectUpArriveBothVaultAndOnTopStat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectUpArriveBothVaultAndOnTopStat2), "DetectUpArriveBothVaultAndOnTopStat2"))
		{
			return false;
		}
		if (characterClimbComponent.DetectClimbWalkingStat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectClimbWalkingStat1), "DetectClimbWalkingStat1"))
		{
			return false;
		}
		if (characterClimbComponent.Rotator180 == null)
		{
			Rotator180 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Rotator180), "Rotator180"))
		{
			return false;
		}
		if (characterClimbComponent.DetectEnterClimbStat1 == null)
		{
			DetectEnterClimbStat1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectEnterClimbStat1), "DetectEnterClimbStat1"))
		{
			return false;
		}
		if (characterClimbComponent.DetectEnterClimbStat2 == null)
		{
			DetectEnterClimbStat2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectEnterClimbStat2), "DetectEnterClimbStat2"))
		{
			return false;
		}
		if (characterClimbComponent.ClimbTrans == null)
		{
			ClimbTrans = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbTrans), "ClimbTrans"))
		{
			return false;
		}
		if (characterClimbComponent.NotConsumeStrengthExitClimbTypes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EExitClimb>(NotConsumeStrengthExitClimbTypes), "NotConsumeStrengthExitClimbTypes"))
		{
			return false;
		}
		if (characterClimbComponent.ClimbingExitPositionFixStat1 == null)
		{
			ClimbingExitPositionFixStat1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbingExitPositionFixStat1), "ClimbingExitPositionFixStat1"))
		{
			return false;
		}
		if (characterClimbComponent.ClimbingExitPositionFixStat2 == null)
		{
			ClimbingExitPositionFixStat2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbingExitPositionFixStat2), "ClimbingExitPositionFixStat2"))
		{
			return false;
		}
		if (characterClimbComponent.ClimbingExitPositionFixStat3 == null)
		{
			ClimbingExitPositionFixStat3 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbingExitPositionFixStat3), "ClimbingExitPositionFixStat3"))
		{
			return false;
		}
		return true;
	}

	static CharacterClimbComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
