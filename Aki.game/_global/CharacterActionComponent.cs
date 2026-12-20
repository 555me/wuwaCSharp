using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CharacterActionComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartBounce_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharacterActionComponent _003C_003E4__this;

		public IBounce config;

		private CharacterCatapultComponent _003CcatapultComp_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterActionComponent characterActionComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				_003CcatapultComp_003E5__2 = ((EntityComponent)characterActionComponent).Entity.GetComponent<CharacterCatapultComponent>();
				if (_003CcatapultComp_003E5__2 != null && characterActionComponent.SkillComp != null)
				{
					val = characterActionComponent.SkillComp.BeginSkillAsync(400104, new SkillParam
					{
						Reason = "CharacterActionComponent.StartBounce"
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartBounce_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_00b1:
				if (val.GetResult())
				{
					Entity entity = ((EntityComponent)characterActionComponent).Entity;
					if (entity != null && ((ObjectBase)entity).Valid)
					{
						Vector actorLocationProxy = characterActionComponent.ActorComp.ActorLocationProxy;
						TmpVector.DeepCopy(actorLocationProxy);
						GravityUtils.Instance.AddZnInGravityForActor(characterActionComponent.ActorComp, TmpVector, config.Height);
						_003CcatapultComp_003E5__2.SetConfig(config.Time ?? 2f, actorLocationProxy, TmpVector, TmpVector, config.MotionCurve, 0f, characterActionComponent.ActorComp.ActorRotationProxy, characterActionComponent.ActorComp.ActorGravityDirectProxy);
						characterActionComponent.IsUseCatapultUpAnim = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcatapultComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcatapultComp_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartBounceWithHorizontalOffset_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CharacterActionComponent _003C_003E4__this;

		public Vector offset;

		public float height;

		public float time;

		public string curve;

		private CharacterCatapultComponent _003CcatapultComp_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterActionComponent characterActionComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				_003CcatapultComp_003E5__2 = ((EntityComponent)characterActionComponent).Entity.GetComponent<CharacterCatapultComponent>();
				if (_003CcatapultComp_003E5__2 == null)
				{
					result = false;
				}
				else
				{
					if (characterActionComponent.SkillComp != null)
					{
						val = characterActionComponent.SkillComp.BeginSkillAsync(100035, new SkillParam
						{
							Reason = "CharacterActionComponent.StartBounce"
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartBounceWithHorizontalOffset_003Ed__99>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00d8:
				result = false;
				goto end_IL_000e;
				IL_00b8:
				if (!val.GetResult())
				{
					goto IL_00d8;
				}
				Entity entity = ((EntityComponent)characterActionComponent).Entity;
				if (entity == null || !((ObjectBase)entity).Valid)
				{
					goto IL_00d8;
				}
				Vector actorLocationProxy = characterActionComponent.ActorComp.ActorLocationProxy;
				double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(characterActionComponent.ActorComp, actorLocationProxy);
				GravityUtils.Instance.ConvertToPlanarVectorForActor(characterActionComponent.ActorComp, offset);
				TmpVector.DeepCopy(actorLocationProxy);
				TmpVector.AdditionEqual(offset);
				GravityUtils.Instance.SetZnInGravityForActor(characterActionComponent.ActorComp, TmpVector, znInGravityForActor + (double)height);
				_003CcatapultComp_003E5__2.SetConfig((time != 0f) ? time : 2f, actorLocationProxy, TmpVector, TmpVector, curve, 0f, characterActionComponent.ActorComp.ActorRotationProxy, characterActionComponent.ActorComp.ActorGravityDirectProxy);
				characterActionComponent.IsUseCatapultUpAnim = false;
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcatapultComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcatapultComp_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartCatapultToTargetByTime_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CharacterActionComponent _003C_003E4__this;

		public int skillId;

		public Vector targetLocation;

		public Vector locationOffset;

		public float time1;

		public bool overrideVelocityDuringCatapult;

		private CharacterCatapultComponent _003CcatapultComp_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterActionComponent characterActionComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				_003CcatapultComp_003E5__2 = ((EntityComponent)characterActionComponent).Entity.GetComponent<CharacterCatapultComponent>();
				if (_003CcatapultComp_003E5__2 == null)
				{
					result = false;
				}
				else
				{
					if (characterActionComponent.SkillComp != null && characterActionComponent.ActorComp != null)
					{
						if (skillId != 0)
						{
							val = characterActionComponent.SkillComp.BeginSkillAsync(skillId, new SkillParam
							{
								Reason = "CharacterActionComponent.StartCatapultToTargetByTime"
							}).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartCatapultToTargetByTime_003Ed__96>(ref val, ref this);
								return;
							}
							goto IL_00cc;
						}
						goto IL_00f3;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00cc:
				if (val.GetResult())
				{
					Entity entity = ((EntityComponent)characterActionComponent).Entity;
					if (entity != null && ((ObjectBase)entity).Valid)
					{
						goto IL_00f3;
					}
				}
				result = false;
				goto end_IL_000e;
				IL_00f3:
				Vector actorGravityDirectProxy = characterActionComponent.ActorComp.ActorGravityDirectProxy;
				CatapultToTargetResult catapultResult = CatapultResult;
				ActionUtils.CalcCatapultToTargetConfigByTime(characterActionComponent.ActorComp.ActorLocationProxy, targetLocation, locationOffset, time1, actorGravityDirectProxy, characterActionComponent.ActorComp.ActorForwardProxy, catapultResult);
				_003CcatapultComp_003E5__2.SetConfig(catapultResult.Time1, catapultResult.StartPoint, catapultResult.MiddlePoint, catapultResult.EndPoint, string.Empty, catapultResult.GravityMagnitude, catapultResult.EndRotator, actorGravityDirectProxy);
				_003CcatapultComp_003E5__2.StartCatapult(null, overrideVelocityDuringCatapult);
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcatapultComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcatapultComp_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int FOURTY_FIVE = 45;

	private const float ZERO_EIGHT = 0.8f;

	private const int FIVETY = 50;

	private const int ONE_HUNDRED_FOURTY = 140;

	private const int COLLISION_RADIUS_IN = 15;

	private const int COLLISION_RADIUS_OUT = 50;

	private const int COLLISION_RESET_ANGLE = 91;

	private const float DEFAULT_CATAPULT_TIME = 0.6f;

	private const int DEFAULT_CATAPULT_GRAVITY = 1960;

	private const int CATAPULT_SKILL_ID = 400102;

	private const int SUPER_CATAPULT_SKILL_ID = 400107;

	private const int BOUNCE_SKILL_ID = 400104;

	private const int FAITH_JUMP_SKILL_MALE = 1501103;

	private const int FAITH_JUMP_SKILL_FEMALE = 1502103;

	public const int LEAVE_VEHICLE_BOUNCE_SKILL_ID = 100035;

	private const int MAX_ANIM_STATE_CHANGE_COUNT = 600;

	private const int PI_DEG_DOUBLE = 360;

	private CharacterUnifiedStateComponent? StateComp;

	private BaseTagComponent? TagComp;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterSkillComponent? SkillComp;

	public float OriginCapsuleHalfHeight;

	public float OriginCapsuleRadius;

	public bool IsSitDownInternal;

	private bool SummonSitDownLockedInternal;

	public bool IsStandingUp;

	private Entity? ChairInternal;

	private bool ChairNeedSetMorph;

	public int SitDownTypeIndex;

	public int EnterSitDownIndex;

	public int LeaveSitDownIndex;

	public bool IsUseCatapultUpAnim;

	private float? AnimChangeAngle;

	private UTraceLineElement? ExecutionVisibleTrace;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private ITagTask? OnSitDownEndChangedTask;

	private ITagTask? OnSuperJumpTask;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	private bool MarkForResetCollision;

	private Vector2D? MainChairDir;

	private Vector2D? StandUpActorForward;

	private bool IsInit;

	public AActor? Giant;

	private bool IsRotatingBeforeManipulate;

	private readonly Vector InteractionTargetLocation = Vector.Create();

	public Action? OnLeaveSitDown;

	[StaticVariableRuleIgnore]
	private static readonly int[] DisableTags = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]
	};

	private bool LimitStandUpFromOneSide;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly CatapultToTargetResult CatapultResult = new CatapultToTargetResult();

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterUnifiedStateComponent),
		typeof(BaseTagComponent)
	};

	public bool IsSitDown => IsSitDownInternal;

	public bool IsSummonSitDownLocked => SummonSitDownLockedInternal;

	public Entity? Chair
	{
		get
		{
			return ChairInternal;
		}
		set
		{
			if (ChairInternal != value)
			{
				if (ChairInternal != null && EventSystem.Instance.HasWithTarget((object)ChairInternal, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveChair)))
				{
					EventSystem.Instance.RemoveWithTarget((object)ChairInternal, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveChair));
				}
				if (value != null && !EventSystem.Instance.HasWithTarget((object)value, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveChair)))
				{
					EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(value, EEventName.RemoveEntity, OnRemoveChair);
				}
				ChairInternal = value;
				ChairNeedSetMorph = ((value == null) ? ((bool?)null) : value.GetComponent<SceneItemProceduralMaterialComponent>()?.HasCustomType(SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair)) == true;
			}
		}
	}

	public UTraceLineElement ExecutionTrace
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (ExecutionVisibleTrace == null)
			{
				ExecutionVisibleTrace = new UTraceLineElement();
				((UTraceBaseElement)ExecutionVisibleTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
				((UTraceBaseElement)ExecutionVisibleTrace).bIgnoreSelf = true;
				((UTraceBaseElement)ExecutionVisibleTrace).bIsSingle = true;
				((UTraceBaseElement)ExecutionVisibleTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
				((UTraceBaseElement)ExecutionVisibleTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			}
			return ExecutionVisibleTrace;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void ApplySummonSitDownLock(string reason)
	{
		if (!SummonSitDownLockedInternal)
		{
			SummonSitDownLockedInternal = true;
			Log.Instance.Info((ELogModule)29, (ELogAuthor)37, "ApplySummonSitDownLock", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		}
	}

	public void ReleaseSummonSitDownLock(string reason)
	{
		if (SummonSitDownLockedInternal)
		{
			SummonSitDownLockedInternal = false;
			Log.Instance.Info((ELogModule)29, (ELogAuthor)37, "ReleaseSummonSitDownLock", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		}
	}

	public void SetIsSitDown(bool isSitDown, string reason)
	{
		if (IsSitDownInternal != isSitDown)
		{
			if (!isSitDown && ChairInternal != null && ChairNeedSetMorph)
			{
				AnimController.Instance.SetSeatMorph(ChairInternal, ((ObjectBase)((EntityComponent)this).Entity).Id, 0.0);
			}
			IsSitDownInternal = isSitDown;
			ActorComp?.ClearInput();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("isSitDown", isSitDown);
			buffer[1] = ("reason", reason);
			instance.Info((ELogModule)29, (ELogAuthor)37, "SetIsSitDown", (ReadOnlySpan<(string, object)>)buffer);
			if (IsSitDownInternal)
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			}
			else
			{
				ReleaseSummonSitDownLock("SetIsSitDown false: " + reason);
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			}
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharActionStateChange, ECharacterActionType.Sit, isSitDown);
		}
	}

	private void OnRemoveChair(ERemoveEntityType removeType, EntityHandle handle)
	{
		Chair = null;
	}

	private void OnSitDownEndChanged(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			LeaveSitDownAction();
		}
	}

	private void OnDisableTagChanged(int tagId, bool tagExist)
	{
		if (tagExist && IsSitDown)
		{
			PreLeaveSitDownAction($"OnDisableTagChanged {tagId}");
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		OriginCapsuleRadius = ActorComp.Radius;
		OriginCapsuleHalfHeight = ActorComp.HalfHeight;
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		if (StateComp == null)
		{
			return false;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (TagComp == null)
		{
			return false;
		}
		SetIsSitDown(isSitDown: false, "OnStart");
		Chair = null;
		Giant = null;
		MarkForResetCollision = false;
		IsInit = false;
		OnSuperJumpTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.超级跳跃"], OnSuperJumpStateChanged);
		return true;
	}

	protected override void OnActivate()
	{
		if (!ActorComp.IsAutonomousProxy || IsInit)
		{
			return;
		}
		OnSitDownEndChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.结束"], OnSitDownEndChanged);
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			int[] disableTags = DisableTags;
			foreach (int value in disableTags)
			{
				TagListeners.Add(TagComp.ListenForTagAddOrRemove(value, OnDisableTagChanged));
			}
		}
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, TeleportStart);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, PlotNetworkStart);
		IsInit = true;
	}

	private void TeleportStart(bool b)
	{
		if (IsSitDown)
		{
			PreLeaveSitDownAction("TeleportStart");
		}
	}

	private void PlotNetworkStart(PlotInfo plotInfo)
	{
		if (IsSitDown && plotInfo.PlotLevel != EPlotLevel.LevelD && plotInfo.PlotLevel != EPlotLevel.LevelE && !plotInfo.KeepMainRolePose)
		{
			PreLeaveSitDownAction("PlotNetworkStart");
		}
	}

	protected override bool OnEnd()
	{
		if (!IsInit)
		{
			return true;
		}
		if (IsSitDown)
		{
			PreLeaveSitDownAction("OnEnd");
		}
		OnSitDownEndChangedTask.EndTask();
		OnSitDownEndChangedTask = null;
		OnSuperJumpTask.EndTask();
		OnSuperJumpTask = null;
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(TeleportStart));
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(PlotNetworkStart));
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!ActorComp.IsAutonomousProxy)
		{
			return;
		}
		if (IsSitDown)
		{
			if (Chair != null && ChairNeedSetMorph)
			{
				CharacterActorComponent? actorComp = ActorComp;
				float? num;
				if (actorComp == null)
				{
					num = null;
				}
				else
				{
					USkeletalMeshComponent mesh = ((ACharacter)actorComp.Actor).Mesh;
					if (mesh == null)
					{
						num = null;
					}
					else
					{
						UAnimInstance animInstance = mesh.GetAnimInstance();
						num = ((animInstance != null) ? new float?(animInstance.GetCurveValue(CharacterNameDefines.Instance.SEAT_MORPH)) : ((float?)null));
					}
				}
				float? num2 = num;
				float valueOrDefault = num2.GetValueOrDefault();
				AnimController.Instance.SetSeatMorph(Chair, ((ObjectBase)((EntityComponent)this).Entity).Id, valueOrDefault);
			}
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.持续"]) && MoveComp.HasMoveInput && !IsSummonedChairLeaveBlocked())
			{
				PreLeaveSitDownAction("HasMoveInput");
			}
		}
		if (MarkForResetCollision)
		{
			Vector actorLocationProxy = Chair.GetComponent<SceneItemActorComponent>().ActorLocationProxy;
			Vector actorLocationProxy2 = ActorComp.ActorLocationProxy;
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			double num3 = Vector2D.Create(actorLocationProxy2.X - actorLocationProxy.X, actorLocationProxy2.Y - actorLocationProxy.Y).DotProduct(MainChairDir);
			Vector2D val = Vector2D.Create(actorForwardProxy.X, actorForwardProxy.Y);
			val.Normalize(9.99999993922529E-09);
			float value = (float)(Math.Acos(StandUpActorForward.DotProduct(val)) * 57.295780181884766);
			if (num3 < 15.0 || (num3 > 50.0 && MoveComp.HasMoveInput) || Math.Abs(value) > 91f)
			{
				ResetCollision();
			}
		}
		if (IsRotatingBeforeManipulate && ActorComp.ActorRotationProxy.Equals(ActorComp.InputRotatorProxy, 0.0001f))
		{
			IsRotatingBeforeManipulate = false;
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.操控巨物.开始"]);
			CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
			InputController.Instance.AddInputHandler(component);
			CameraController.Instance.SetInputEnable(Global.BaseCharacter, bVisible: true);
		}
	}

	private void IgnoreActorsCollision(SceneItemActorComponent actorComp, bool bCollision)
	{
		int pbDataId = ((EntityComponent)actorComp).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
		int? ownerEntity = CreatureModel.Instance.GetOwnerEntity(pbDataId);
		SceneItemActorComponent sceneItemActorComponent = null;
		if (ownerEntity.HasValue)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(ownerEntity.Value);
			sceneItemActorComponent = ((entityByPbDataId == null || !entityByPbDataId.Valid) ? actorComp : ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>());
		}
		else
		{
			sceneItemActorComponent = actorComp;
		}
		TArray<AActor> val = new TArray<AActor>();
		sceneItemActorComponent.Owner.GetAttachedActors(ref val, true);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = val.Get(i);
			TArray<AActor> val3 = new TArray<AActor>();
			val2.GetAttachedActors(ref val3, true);
			int num2 = val3.Num();
			for (int j = 0; j < num2; j++)
			{
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving(val3.Get(j), bCollision);
			}
		}
	}

	public void ResetCollision()
	{
		MarkForResetCollision = false;
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)2);
		if (Chair != null)
		{
			SceneItemActorComponent component = Chair.GetComponent<SceneItemActorComponent>();
			if (component != null && ((EntityComponent)component).Entity != null)
			{
				IgnoreActorsCollision(component, bCollision: false);
			}
			Chair = null;
		}
	}

	public bool GetSitDownState()
	{
		return IsSitDown;
	}

	private bool IsSummonedChairSitBlocked(Entity sceneItem)
	{
		int num = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		IPlayerFollowerChairHandler playerFollowerChairHandler = FollowUtils.GetPlayerFollowHandler(num, EPlayerFollowerHandlerType.Chair) as IPlayerFollowerChairHandler;
		if (playerFollowerChairHandler == null || !playerFollowerChairHandler.IsSummonedChairManualSitBlocked(sceneItem))
		{
			return playerFollowerChairHandler?.IsChairSpaceOccupied(sceneItem) ?? false;
		}
		return true;
	}

	public bool IsSummonedChairLeaveBlocked()
	{
		if (Chair == null)
		{
			return false;
		}
		int num = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		return (FollowUtils.GetPlayerFollowHandler(num, EPlayerFollowerHandlerType.Chair) as IPlayerFollowerChairHandler)?.IsSummonedChairSitDownNotSettled(Chair) ?? false;
	}

	private bool CanEnterSitDownAction(Entity sceneItem)
	{
		if (TagComp.HasAnyTag((IEnumerable<int>)new int[3]
		{
			GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下"],
			GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止坐下"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]
		}))
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)80, "[CharacterActionComponent] 进入坐下失败: 当前处于坐下/禁止坐下/技能中互斥状态", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		if (TeleportModel.Instance.IsTeleport)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)80, "[CharacterActionComponent] 进入坐下失败: 传送期间禁止坐下", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		if (IsSummonedChairSitBlocked(sceneItem))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("SceneItemId", ((ObjectBase)sceneItem).Id);
			instance.Warn((ELogModule)29, (ELogAuthor)80, "[CharacterActionComponent] 进入坐下失败: 召唤椅尚未进入已起身态或被占用, 禁止重新坐下", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (sceneItem.GetComponent<SceneItemActorComponent>() == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("SceneItemId", ((ObjectBase)sceneItem).Id);
			instance2.Warn((ELogModule)29, (ELogAuthor)80, "[CharacterActionComponent] 进入坐下失败: 目标实体缺少 SceneItemActorComponent, 非可坐场景物", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}

	public bool EnterSitDownAction(Entity sceneItem, int type, bool limitStandUpFromOneSide = false)
	{
		if (!CanEnterSitDownAction(sceneItem))
		{
			return false;
		}
		SceneItemActorComponent component = sceneItem.GetComponent<SceneItemActorComponent>();
		if (MarkForResetCollision && Chair != null)
		{
			ResetCollision();
		}
		SkillComp.StopAllSkills("CharacterActionComponent.EnterSitDownAction");
		SitDownTypeIndex = type;
		EnterSitDownIndex = (int)(IsChairCanInteract(sceneItem) - 1);
		LimitStandUpFromOneSide = limitStandUpFromOneSide;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnBeforeCharActionWithTarget, ECharacterActionType.Sit);
		SetIsSitDown(isSitDown: true, "角色进入坐下动作");
		MarkForResetCollision = false;
		Chair = sceneItem;
		RegisterSitSpecialAnimMachineState();
		HoldingHandsController.Instance.SitOnCharCheckHoldHands(((EntityComponent)this).Entity, component);
		return true;
	}

	private void RegisterSitSpecialAnimMachineState()
	{
		RequestSitDownAction(null, null);
	}

	private void RequestSitDownAction(List<int>? states, List<int>? specialStates)
	{
		long creatureDataId = 0L;
		if (Chair != null)
		{
			creatureDataId = Chair.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0;
		}
		AnimationStateChangedRequest val = AnimationStateChangedRequest.Create();
		if (states != null)
		{
			val.States.AddRange((IEnumerable<int>)states);
			if (val.States.Count > 600)
			{
				Log.Instance.Error((ELogModule)133, (ELogAuthor)20, "RequestSitDownAction同步数据过大", new ReadOnlySpan<(string, object)>(("States", (object)val.States)));
			}
		}
		if (specialStates != null)
		{
			val.SpecialStates.AddRange((IEnumerable<int>)specialStates);
		}
		LevelGamePlayController.Instance.RequestChairSit(creatureDataId, IsSitDown, val);
	}

	public void OnResponseSit(bool isSitDown, int errorCode)
	{
		if (errorCode != 0)
		{
			SetIsSitDown(!isSitDown, "服务器返回错误");
		}
	}

	public void DoSitDownAction()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (Chair != null)
		{
			TempVector.Reset();
			MoveComp.SetForceSpeed((IVector)(object)TempVector);
			SceneItemActorComponent component = Chair.GetComponent<SceneItemActorComponent>();
			PawnInteractNewComponent component2 = Chair.GetComponent<PawnInteractNewComponent>();
			TempVector.DeepCopy(component2.GetInteractPoint());
			Vector tempVector = TempVector;
			tempVector.Z += (double)OriginCapsuleHalfHeight;
			TempRotator.DeepCopy(component.ActorRotationProxy);
			Rotator tempRotator = TempRotator;
			tempRotator.Yaw += 90f;
			ActorComp.SetInputRotator((IRotator)(object)TempRotator);
			ActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), TempRotator.ToUeRotator(), "角色坐下");
			((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent<FightCameraLogicComponent>().ResetArmLocation(fading: true, 0.5f);
			IgnoreCollision();
		}
	}

	private void IgnoreCollision()
	{
		SceneItemActorComponent component = Chair.GetComponent<SceneItemActorComponent>();
		if (component != null && ((EntityComponent)component).Entity != null)
		{
			IgnoreActorsCollision(component, bCollision: true);
		}
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)0);
	}

	public void PreLeaveSitDownAction(string reason = "")
	{
		SetIsSitDown(isSitDown: false, reason);
		IsStandingUp = true;
		if (LimitStandUpFromOneSide)
		{
			LeaveSitDownIndex = 0;
			LimitStandUpFromOneSide = false;
		}
		else
		{
			CalculateLeaveSitDownIndex();
		}
		RequestSitDownAction(null, null);
		OnLeaveSitDown?.Invoke();
	}

	private void CalculateLeaveSitDownIndex()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (Chair == null || Chair.IsEnd)
		{
			Chair = null;
			return;
		}
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)1,
			Context = "[CharacterActionComponent.CalculateLeaveSitDownIndex]"
		});
		TempVector.DeepCopy(ActorComp.InputDirectProxy);
		TempVector.Normalize(9.99999993922529E-09);
		IInteractSectorRange sectorRange = Chair.GetComponent<PawnInteractNewComponent>().GetInteractController().SectorRange;
		if (TempVector.DotProduct(ActorComp.ActorForwardProxy) > 0.800000011920929 || sectorRange == null)
		{
			LeaveSitDownIndex = 0;
			return;
		}
		TempVector.CrossProduct(ActorComp.ActorForwardProxy, TempVector2);
		if (TempVector2.Z >= 0.0)
		{
			if (sectorRange.Begin < -45f)
			{
				LeaveSitDownIndex = 1;
			}
			else
			{
				LeaveSitDownIndex = 0;
			}
		}
		else if (sectorRange.End > 45f)
		{
			LeaveSitDownIndex = 2;
		}
		else
		{
			LeaveSitDownIndex = 0;
		}
	}

	public void LeaveSitDownAction()
	{
		IsStandingUp = false;
		if (Chair != null && ActorComp.IsAutonomousProxy)
		{
			MarkForResetCollision = true;
			CalculateChairDir();
		}
	}

	public void CalculateChairDir()
	{
		if (Chair != null && ActorComp != null)
		{
			Vector actorLocationProxy = Chair.GetComponent<SceneItemActorComponent>().ActorLocationProxy;
			Vector actorLocationProxy2 = ActorComp.ActorLocationProxy;
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			MainChairDir = Vector2D.Create(actorLocationProxy2.X - actorLocationProxy.X, actorLocationProxy2.Y - actorLocationProxy.Y);
			MainChairDir.Normalize(9.99999993922529E-09);
			StandUpActorForward = Vector2D.Create(actorForwardProxy.X, actorForwardProxy.Y);
			StandUpActorForward.Normalize(9.99999993922529E-09);
		}
	}

	public EChairInteractDirection IsChairCanInteract(Entity sceneItem)
	{
		SceneItemActorComponent component = sceneItem.GetComponent<SceneItemActorComponent>();
		if (component == null)
		{
			return EChairInteractDirection.None;
		}
		ActorComp.ActorLocationProxy.Subtraction(component.ActorLocationProxy, TempVector);
		TempVector.Z = 0.0;
		TempVector.Normalize(9.99999993922529E-09);
		float num = (float)(Math.Acos(TempVector.DotProduct(component.ActorRightProxy)) * 57.295780181884766);
		TempVector.CrossProduct(component.ActorRightProxy, TempVector2);
		if (TempVector2.Z < 0.0)
		{
			num *= -1f;
		}
		if (num >= -50f && num <= 50f)
		{
			return EChairInteractDirection.Forward;
		}
		if (num >= 50f && num <= 140f)
		{
			return EChairInteractDirection.Left;
		}
		if (num >= -140f && num <= -50f)
		{
			return EChairInteractDirection.Right;
		}
		return EChairInteractDirection.Backward;
	}

	public void StartCatapult(Entity entity, ICatapult config)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		StartCatapultInternal(entity, OneOf<ICatapult, ISuperCatapult>.op_Implicit(config));
	}

	public void StartCatapult(Entity entity, ISuperCatapult config)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		StartCatapultInternal(entity, OneOf<ICatapult, ISuperCatapult>.op_Implicit(config));
	}

	private void StartCatapultInternal(Entity entity, Nullable config)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null || (config.Value.IsT1 && config.Value.AsT1.Param == null) || (config.Value.IsT2 && config.Value.AsT2.Param == null))
		{
			return;
		}
		CharacterCatapultComponent catapultComp = ((EntityComponent)this).Entity.GetComponent<CharacterCatapultComponent>();
		if (catapultComp == null || SkillComp == null)
		{
			return;
		}
		Nullable val = null;
		ICatapultParam param = null;
		if (config.Value.IsT1)
		{
			val = ((ILeisureInteractType)config.Value.AsT1).Type;
			param = config.Value.AsT1.Param;
		}
		else
		{
			val = ((ILeisureInteractType)config.Value.AsT2).Type;
			param = config.Value.AsT2.Param;
		}
		bool isSuperCatapult = (int)val.Value == 5;
		int skillId = (isSuperCatapult ? 400107 : 400102);
		UniTaskExtensions.ContinueWith<bool>(SkillComp.BeginSkillAsync(skillId, new SkillParam
		{
			Reason = "CharacterActionComponent.StartCatapult"
		}), (Action<bool>)((bool result) =>
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				Entity entity2 = ((EntityComponent)this).Entity;
				if (entity2 != null && ((ObjectBase)entity2).Valid)
				{
					BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
					Nullable val2 = null;
					if (component != null && ((EntityComponent)component).Valid)
					{
						AActor? owner = component.Owner;
						val2 = ((owner != null) ? new Nullable(owner.D_GetTransform()) : ((Nullable)null));
					}
					else
					{
						val2 = entity.GetComponent<CreatureDataComponent>()?.D_GetTransform();
					}
					FTransformDouble value = val2.Value;
					Vector val3 = Vector.Create((IVector)(object)value.GetLocation());
					value = val2.Value;
					Quat val4 = Quat.Create(value.GetRotation());
					float time = param.Time ?? 0.6f;
					float gravity = param.Gravity ?? 1960f;
					TmpVector.FromConfigVector(param.P1);
					val4.RotateVector(TmpVector, TmpVector);
					TmpVector.AdditionEqual(val3);
					TmpVector2.FromConfigVector(param.P2);
					val4.RotateVector(TmpVector2, TmpVector2);
					TmpVector2.AdditionEqual(val3);
					catapultComp.SetConfig(time, val3, Vector.Create((IVector)(object)TmpVector), Vector.Create((IVector)(object)TmpVector2), string.Empty, gravity, null, component?.ActorGravityDirectProxy, isSuperCatapult);
					Vector val5 = Vector.Create((IVector)(object)TmpVector);
					val5.SubtractionEqual(val3);
					val5.Normalize(9.99999993922529E-09);
					Vector val6 = Vector.Create(0.0, 0.0, 1.0);
					double num = MathUtils.Instance.DotProduct((IVector)(object)val6, (IVector)(object)val5);
					IsUseCatapultUpAnim = num > Math.Cos((double)(GetAnimChangeAngle() / 2f / 180f) * Math.PI);
					InteractionTargetLocation.DeepCopy(TmpVector2);
				}
			}
		}));
	}

	public void EndCatapult()
	{
	}

	[AsyncStateMachine(typeof(_003CStartCatapultToTargetByTime_003Ed__96))]
	public UniTask<bool> StartCatapultToTargetByTime(Vector targetLocation, Vector locationOffset, float time1, int skillId = 0, bool overrideVelocityDuringCatapult = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CStartCatapultToTargetByTime_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetLocation = targetLocation;
		obj.locationOffset = locationOffset;
		obj.time1 = time1;
		obj.skillId = skillId;
		obj.overrideVelocityDuringCatapult = overrideVelocityDuringCatapult;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartCatapultToTargetByTime_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartBounce_003Ed__97))]
	public UniTask StartBounce(IBounce config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBounce_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBounce_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StartBounceFromAns(float time, float height, string curvePath)
	{
		CharacterCatapultComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterCatapultComponent>();
		if (component != null)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				Vector actorLocationProxy = ActorComp.ActorLocationProxy;
				TmpVector.DeepCopy(actorLocationProxy);
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, height);
				component.SetConfig((time != 0f) ? time : 2f, actorLocationProxy, TmpVector, TmpVector, curvePath, 0f, ActorComp.ActorRotationProxy, ActorComp.ActorGravityDirectProxy);
				IsUseCatapultUpAnim = false;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartBounceWithHorizontalOffset_003Ed__99))]
	public UniTask<bool> StartBounceWithHorizontalOffset(float height, Vector offset, float time, string curve)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBounceWithHorizontalOffset_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.height = height;
		obj.offset = offset;
		obj.time = time;
		obj.curve = curve;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBounceWithHorizontalOffset_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EndBounce()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (SkillComp != null)
		{
			Skill currentSkill = SkillComp.CurrentSkill;
			if (currentSkill == null || currentSkill.SkillId == 400104)
			{
				CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
				component.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
				component.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterActionComponent.EndBounce]"
				});
			}
		}
	}

	public Vector GetInteractionTargetLocation()
	{
		return InteractionTargetLocation;
	}

	private void OnSuperJumpStateChanged(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			MoveComp.JumpUpRate = 1f;
		}
	}

	public void PlayCustomCommonSkill(int inSkillId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		CharacterSkillComponent? skillComp = SkillComp;
		if (skillComp != null && skillComp.CheckIsLoaded())
		{
			SkillComp.BeginSkillAsync(inSkillId, new SkillParam
			{
				Reason = "CharacterActionComponent.PlayCustomCommonSkill"
			});
		}
	}

	private float GetAnimChangeAngle()
	{
		if (!AnimChangeAngle.HasValue)
		{
			AnimChangeAngle = ConfigCommonParamById.GetFloatConfig("CatapultAnimAngle");
		}
		return AnimChangeAngle.Value;
	}

	public void PlayFaithJumpSkill()
	{
		CharacterSkillComponent? skillComp = SkillComp;
		if (skillComp != null && skillComp.CheckIsLoaded())
		{
			if (SkillComp.HasAbility(1502103))
			{
				SkillComp.BeginSkill(1502103, new SkillParam
				{
					Reason = "CharacterActionComponent.PlayFaithJumpSkill"
				});
			}
			else if (SkillComp.HasAbility(1501103))
			{
				SkillComp.BeginSkill(1501103, new SkillParam
				{
					Reason = "CharacterActionComponent.PlayFaithJumpSkill"
				});
			}
			else
			{
				Log instance = Log.Instance;
				(string, object) reference = ("Role", ActorComp?.CreatureData.GetPbDataId());
				instance.Error((ELogModule)133, (ELogAuthor)43, "角色没有信仰之跃技能", new ReadOnlySpan<(string, object)>(in reference));
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterActionComponent characterActionComponent = (CharacterActionComponent)(object)componentTemplate;
		if (characterActionComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterActionComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterActionComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterActionComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterActionComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		OriginCapsuleHalfHeight = characterActionComponent.OriginCapsuleHalfHeight;
		OriginCapsuleRadius = characterActionComponent.OriginCapsuleRadius;
		IsSitDownInternal = characterActionComponent.IsSitDownInternal;
		SummonSitDownLockedInternal = characterActionComponent.SummonSitDownLockedInternal;
		IsStandingUp = characterActionComponent.IsStandingUp;
		if (characterActionComponent.ChairInternal == null)
		{
			ChairInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairInternal), "ChairInternal"))
		{
			return false;
		}
		ChairNeedSetMorph = characterActionComponent.ChairNeedSetMorph;
		SitDownTypeIndex = characterActionComponent.SitDownTypeIndex;
		EnterSitDownIndex = characterActionComponent.EnterSitDownIndex;
		LeaveSitDownIndex = characterActionComponent.LeaveSitDownIndex;
		IsUseCatapultUpAnim = characterActionComponent.IsUseCatapultUpAnim;
		AnimChangeAngle = characterActionComponent.AnimChangeAngle;
		if (characterActionComponent.ExecutionVisibleTrace == null)
		{
			ExecutionVisibleTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExecutionVisibleTrace), "ExecutionVisibleTrace"))
		{
			return false;
		}
		if (characterActionComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterActionComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterActionComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (characterActionComponent.OnSitDownEndChangedTask == null)
		{
			OnSitDownEndChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSitDownEndChangedTask), "OnSitDownEndChangedTask"))
		{
			return false;
		}
		if (characterActionComponent.OnSuperJumpTask == null)
		{
			OnSuperJumpTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSuperJumpTask), "OnSuperJumpTask"))
		{
			return false;
		}
		if (characterActionComponent.TagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagListeners), "TagListeners"))
		{
			return false;
		}
		MarkForResetCollision = characterActionComponent.MarkForResetCollision;
		if (characterActionComponent.MainChairDir == null)
		{
			MainChairDir = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainChairDir), "MainChairDir"))
		{
			return false;
		}
		if (characterActionComponent.StandUpActorForward == null)
		{
			StandUpActorForward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StandUpActorForward), "StandUpActorForward"))
		{
			return false;
		}
		IsInit = characterActionComponent.IsInit;
		if (characterActionComponent.Giant == null)
		{
			Giant = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Giant), "Giant"))
		{
			return false;
		}
		IsRotatingBeforeManipulate = characterActionComponent.IsRotatingBeforeManipulate;
		if (characterActionComponent.InteractionTargetLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractionTargetLocation), "InteractionTargetLocation"))
		{
			return false;
		}
		if (characterActionComponent.OnLeaveSitDown == null)
		{
			OnLeaveSitDown = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnLeaveSitDown), "OnLeaveSitDown"))
		{
			return false;
		}
		LimitStandUpFromOneSide = characterActionComponent.LimitStandUpFromOneSide;
		return true;
	}
}
