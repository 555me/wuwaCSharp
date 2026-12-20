using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.NewWorld.Character.Common.Component.Abilities.GameplayCueSFX;
using Aki.Protocol;
using CSharpScript.Game.Utils;
using Google.Protobuf;

public class BaseGameplayCueComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly Stat AddGameplayCueStat = Stat.Create("BaseGameplayCueComponent.AddCue", "", "");

	private readonly Dictionary<long, GameplayCueBase> CueContainer = new Dictionary<long, GameplayCueBase>();

	private readonly Dictionary<int, long> CuePriorityGroup = new Dictionary<int, long>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnStart()
	{
		return true;
	}

	protected override bool OnEnd()
	{
		long[] array = new long[CueContainer.Count];
		CueContainer.Keys.CopyTo(array, 0);
		long[] array2 = array;
		foreach (long cueHandleId in array2)
		{
			RemoveCueByHandle(cueHandleId);
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		float delta2 = delta * (float)TimeUtil.Instance.Millisecond;
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			item.Tick(delta2);
		}
	}

	protected override void OnAfterTick(float delta)
	{
		float delta2 = delta * (float)TimeUtil.Instance.Millisecond;
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			item.AfterTick(delta2);
		}
	}

	public int AddCue(long cueId, GameplayCueParam? cueParam = null)
	{
		GameplayCueBase gameplayCueBase = CreateGameplayCueInner(cueId, cueParam);
		if (gameplayCueBase == null)
		{
			return 0;
		}
		if (cueParam.HasValue && cueParam.GetValueOrDefault().Instant)
		{
			return -1;
		}
		int num = GameplayCueController.GenerateHandle();
		gameplayCueBase.Add(num, (cueParam?.Buff?.Handle).GetValueOrDefault());
		CueContainer[num] = gameplayCueBase;
		return num;
	}

	public void RemoveCue(long cueId)
	{
		foreach (long item in GetCueHandlesByCueId(cueId))
		{
			RemoveCueByHandle(item);
		}
	}

	public void RemoveCueByHandle(long cueHandleId)
	{
		if (CueContainer.TryGetValue(cueHandleId, out GameplayCueBase value))
		{
			value.Remove(cueHandleId);
			if (value.CueHandleIds.Count == 0)
			{
				value.Destroy();
				RemoveFromPriorityGroup(value);
			}
			CueContainer.Remove(cueHandleId);
		}
	}

	public virtual void AddCueEffectToSet(int effectViewHandle, ETimeScaleType timeScaleType, ECueHideRule hideRule)
	{
	}

	protected virtual EntityHandle? GetEntityHandle()
	{
		return null;
	}

	public IEnumerable<GameplayCueBase> GetAllCurrentCueRef()
	{
		HashSet<GameplayCueBase> cueRefSet = new HashSet<GameplayCueBase>();
		foreach (GameplayCueBase value in CueContainer.Values)
		{
			if (cueRefSet.Add(value))
			{
				yield return value;
			}
		}
	}

	public GameplayCueBase? GetCueByHandle(long cueHandleId)
	{
		return CueContainer.GetValueOrDefault(cueHandleId);
	}

	public GameplayCueBase? GetCueByCueId(long cueId)
	{
		foreach (GameplayCueBase value in CueContainer.Values)
		{
			if (value.CueConfig.Id == cueId)
			{
				return value;
			}
		}
		return null;
	}

	public void ChangeBuffHandle(long cueHandleId, IActiveBuff newBuff)
	{
		if (CueContainer.TryGetValue(cueHandleId, out GameplayCueBase value))
		{
			value.ChangeBuffHandle(newBuff.Handle);
		}
	}

	private void GameplayCueRequest(long cueId)
	{
		GameplayCuePush val = GameplayCuePush.Create();
		val.CueConfigId = cueId;
		CombatNet.Instance.Send((EPushMessageId)28705, (Entity)(object)GetEntityHandle().Entity, (IMessage)(object)val);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void GameplayCueNotify(Entity? entity, GameplayCueNotify data, CombatCommon? combatCommon = null)
	{
		CharacterGameplayCueComponent obj = ((entity != null) ? entity.GetComponent<CharacterGameplayCueComponent>() : null);
		long cueConfigId = data.CueConfigId;
		obj?.AddCue(cueConfigId, new GameplayCueParam
		{
			Instant = true
		});
	}

	private List<long> GetCueHandlesByCueId(long cueId)
	{
		List<long> list = new List<long>();
		foreach (var (item, gameplayCueBase2) in CueContainer)
		{
			if (gameplayCueBase2.CueConfig.Id == cueId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private GameplayCueBase? CreateGameplayCueInner(long cueId, GameplayCueParam? cueParam = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		Nullable configById = GameplayCueController.GetConfigById(cueId);
		if (configById.HasValue)
		{
			GameplayCue cueConfig = configById.GetValueOrDefault();
			if (!IsPriorityGroupSatisfied(cueConfig))
			{
				return null;
			}
			IActiveBuff buff = cueParam?.Buff;
			bool flag = cueParam?.Instant ?? false;
			(Func<GameplayCueBase>, bool)? gameplayCueClass = GetGameplayCueClass(in cueConfig, flag);
			if (gameplayCueClass.HasValue)
			{
				(Func<GameplayCueBase>, bool) valueOrDefault = gameplayCueClass.GetValueOrDefault();
				GameplayCueBase gameplayCueBase = GetCueByCueId(cueId);
				if (gameplayCueBase == null || !valueOrDefault.Item2)
				{
					Func<GameplayCueBase> item = valueOrDefault.Item1;
					GameplayCueParam param = new GameplayCueParam
					{
						CueConfig = cueConfig,
						EntityHandle = GetEntityHandle(),
						CueComp = this,
						Buff = buff,
						Instant = flag,
						BeginCallback = cueParam?.BeginCallback,
						EndCallback = cueParam?.EndCallback,
						Instigator = cueParam?.Instigator,
						SocketNameOverride = cueParam?.SocketNameOverride,
						RelativePositionOverride = cueParam?.RelativePositionOverride,
						RelativeRotationOverride = cueParam?.RelativeRotationOverride,
						ScaleOverride = cueParam?.ScaleOverride
					};
					gameplayCueBase = GameplayCueBase.Spawn(item, in param);
					AddToPriorityGroup(cueConfig);
				}
				if (cueParam.HasValue && cueParam.GetValueOrDefault().Sync == true)
				{
					GameplayCueRequest(cueId);
				}
				return gameplayCueBase;
			}
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CueId", cueId);
			buffer[1] = ("Cue类型", cueConfig.CueType);
			instance.Error(CombatLog.EDebugModule.Cue, entity, "不存在这种Cue特效类型", buffer);
			return null;
		}
		CombatLog.Instance.Error(CombatLog.EDebugModule.Cue, ((EntityComponent)this).Entity, "Cue特效表不存在CueId", ("CueId", (object)cueId));
		return null;
	}

	private bool IsPriorityGroupSatisfied(GameplayCue cueConfig)
	{
		if (cueConfig.Group <= 0)
		{
			return true;
		}
		if (!CuePriorityGroup.TryGetValue(cueConfig.Group, out var value))
		{
			return true;
		}
		GameplayCueBase cueByCueId = GetCueByCueId(value);
		if (cueByCueId == null)
		{
			return true;
		}
		if (cueByCueId.CueConfig.Priority <= cueConfig.Priority)
		{
			return true;
		}
		return false;
	}

	private void AddToPriorityGroup(GameplayCue cueConfig)
	{
		if (cueConfig.Group <= 0)
		{
			return;
		}
		if (CuePriorityGroup.TryGetValue(cueConfig.Group, out var value))
		{
			if (value == cueConfig.Id)
			{
				return;
			}
			GameplayCueBase cueByCueId = GetCueByCueId(value);
			if (cueByCueId != null && cueByCueId.CueConfig.Priority > cueConfig.Priority)
			{
				return;
			}
			RemoveCue(value);
		}
		CuePriorityGroup[cueConfig.Group] = cueConfig.Id;
	}

	private void RemoveFromPriorityGroup(GameplayCueBase? cueRef = null)
	{
		if (cueRef != null && cueRef.CueConfig.Group > 0)
		{
			CuePriorityGroup.Remove(cueRef.CueConfig.Group);
		}
	}

	private static (Func<GameplayCueBase> SpawnArgs, bool IsSingleInstance)? GetGameplayCueClass(in GameplayCue cueConfig, bool isInstant)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		GameplayCue val = cueConfig;
		switch ((ECueType)val.CueType)
		{
		case ECueType.Effect:
			val = cueConfig;
			if (val.BSoftFollow)
			{
				return (() => new GameplayCueFollow(), GameplayCueBase.IsSingleInstance());
			}
			return (() => new GameplayCueEffect(), GameplayCueBase.IsSingleInstance());
		case ECueType.Material:
			return (() => new GameplayCueMaterial(), GameplayCueBase.IsSingleInstance());
		case ECueType.UITexture:
		case ECueType.UIPrefab:
		case ECueType.StateUITexture:
		case ECueType.RoleSideEnergyBar:
		case ECueType.MoraleBuffTips:
		case ECueType.RoleUITexture:
		case ECueType.CustomStyleUITexture:
		case ECueType.BossBuffNum:
		case ECueType.RoverlikeQSkill:
			if (!isInstant)
			{
				return (() => new GameplayCueUIEffect(), GameplayCueUIEffect.IsSingleInstance());
			}
			return null;
		case ECueType.UIDamage:
			return (() => new GameplayCueUIEffect(), GameplayCueUIEffect.IsSingleInstance());
		case ECueType.MoveSpline:
			return (() => new GameplayCueMoveSpline(), GameplayCueBase.IsSingleInstance());
		case ECueType.Beam:
			if (!isInstant)
			{
				return (() => new GameplayCueBeam(), GameplayCueBeam.IsSingleInstance());
			}
			return null;
		case ECueType.HookUp:
			if (!isInstant)
			{
				return (() => new GameplayCueHookUp(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.FixHook:
			if (!isInstant)
			{
				return (() => new GameplayCueFixHook(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.MotorcycleFixHook:
			if (!isInstant)
			{
				return (() => new GameplayCueMotorcycleFixHook(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.MotorcyclePullCollection:
			if (!isInstant)
			{
				return (() => new GameplayCueMotorcyclePullCollection(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.MechaRangedCollect:
			if (!isInstant)
			{
				return (() => new GameplayCueMechaRangedCollect(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.MechaHookInteract:
			if (!isInstant)
			{
				return (() => new GameplayCueMechaHookInteract(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.MotorcycleAssemble:
			if (!isInstant)
			{
				return (() => new GameplayCueMotorcycleAssemble(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.CameraEffect:
			return (() => new GameplayCueCameraEffect(), GameplayCueBase.IsSingleInstance());
		case ECueType.FromSummoned:
			return (() => new GameplayCueFromSummoned(), GameplayCueBase.IsSingleInstance());
		case ECueType.HideMesh:
			return (() => new GameplayCueHideMesh(), GameplayCueBase.IsSingleInstance());
		case ECueType.HideBone:
			return (() => new GameplayCueHideBone(), GameplayCueBase.IsSingleInstance());
		case ECueType.ManipulateInteract:
			if (!isInstant)
			{
				return (() => new GameplayCueManipulateInteract(), GameplayCueBase.IsSingleInstance());
			}
			return null;
		case ECueType.HitEffect:
			return (() => new GameplayCueHitEffect(), GameplayCueBase.IsSingleInstance());
		case ECueType.SkillTargetBeam:
			return (() => new GameplayCueSkillTargetBeam(), GameplayCueBase.IsSingleInstance());
		case ECueType.AnimBeam:
			return (() => new GameplayCueAnimBeam(), GameplayCueBase.IsSingleInstance());
		case ECueType.TraceRay:
			return (() => new GameplayCueTraceRay(), GameplayCueBase.IsSingleInstance());
		case ECueType.SkinDamage:
			return (() => new GameplayCueSkinDamage(), GameplayCueBase.IsSingleInstance());
		case ECueType.AudioEvent:
			return (() => new GameplayCueAudioEvent(), GameplayCueBase.IsSingleInstance());
		case ECueType.EffectNiagara:
			return (() => new GamePlayCueEffectNiagara(), GameplayCueBase.IsSingleInstance());
		case ECueType.CharacterAudioEvent:
			return (() => new GameplayCueCharacterAudioEvent(), GameplayCueBase.IsSingleInstance());
		case ECueType.Ghost:
			return (() => new GameplayCueGhost(), GameplayCueBase.IsSingleInstance());
		case ECueType.ReferenceCue:
			return (() => new GameplayCueReference(), GameplayCueBase.IsSingleInstance());
		case ECueType.Rtpc:
			return (() => new GameplayCueRtpc(), GameplayCueBase.IsSingleInstance());
		case ECueType.AdjacentCue:
			return (() => new GameplayCueAdjacent(), GameplayCueBase.IsSingleInstance());
		case ECueType.RopeVerletPhysics:
			if (!isInstant)
			{
				return (() => new GameplayCueRopeVerletPhysics(), GameplayCueRopeVerletPhysics.IsSingleInstance());
			}
			return null;
		case ECueType.RopeEffectComponent:
			if (!isInstant)
			{
				return (() => new GameplayCueRopeEffectComponent(), GameplayCueRopeEffectComponent.IsSingleInstance());
			}
			return null;
		case ECueType.MonsterBeam:
			if (!isInstant)
			{
				return (() => new GameplayCueMonsterBeam(), GameplayCueBeam.IsSingleInstance());
			}
			return null;
		case ECueType.TargetEffect:
			return (() => new GameplayCueTargetEffect(), GameplayCueBase.IsSingleInstance());
		case ECueType.ArcRope:
			if (!isInstant)
			{
				return (() => new GameplayCueArcRope(), GameplayCueArcRope.IsSingleInstance());
			}
			return null;
		case ECueType.Fall:
			return (() => new GameplayCueFall(), GameplayCueBase.IsSingleInstance());
		case ECueType.TrailChain:
			return (() => new GameplayCueTrailChain(), GameplayCueBase.IsSingleInstance());
		default:
			return null;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseGameplayCueComponent baseGameplayCueComponent = (BaseGameplayCueComponent)(object)componentTemplate;
		if (baseGameplayCueComponent.CueContainer != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CueContainer), "CueContainer"))
		{
			return false;
		}
		if (baseGameplayCueComponent.CuePriorityGroup != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CuePriorityGroup), "CuePriorityGroup"))
		{
			return false;
		}
		return true;
	}
}
