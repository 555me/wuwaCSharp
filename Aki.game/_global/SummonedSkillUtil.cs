using System;
using System.Collections.Generic;
using UnrealEngine;

public sealed class SummonedSkillUtil : IStaticVariableResetter
{
	private sealed class PendingSlotAttachHide
	{
		public readonly CharacterActorComponent Actor;

		public readonly int Handle;

		public PendingSlotAttachHide(CharacterActorComponent actor, int handle)
		{
			Actor = actor;
			Handle = handle;
		}
	}

	private static Dictionary<Entity, SummonedSkillSession>? Sessions;

	private static Dictionary<Entity, PendingSlotAttachHide>? PendingSlotAttachHides;

	static SummonedSkillUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Sessions = new Dictionary<Entity, SummonedSkillSession>();
		PendingSlotAttachHides = new Dictionary<Entity, PendingSlotAttachHide>();
	}

	public static void ResetStaticDefaultValue()
	{
		if (Sessions != null)
		{
			foreach (SummonedSkillSession item in new List<SummonedSkillSession>(Sessions.Values))
			{
				item.Clear();
			}
		}
		Sessions = null;
		if (PendingSlotAttachHides != null)
		{
			foreach (PendingSlotAttachHide item2 in new List<PendingSlotAttachHide>(PendingSlotAttachHides.Values))
			{
				ReleaseSlotAttachHide(item2);
			}
			PendingSlotAttachHides.Clear();
		}
		PendingSlotAttachHides = null;
	}

	public static bool UseSummonedSkill(Entity summoner, Entity entity, SummonedSkillConfig config, Entity? target = null, Skill? summonerSkill = null)
	{
		if (!((ObjectBase)summoner).Valid || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		CharacterSkillComponent component2 = entity.GetComponent<CharacterSkillComponent>();
		BaseActorComponent component3 = summoner.GetComponent<BaseActorComponent>();
		if (component == null || component2 == null || component3 == null)
		{
			return false;
		}
		bool flag = component2.GetSkillInfo(config.SkillId)?.AutonomouslyBySimulate ?? false;
		bool flag2 = !component3.IsAutonomousProxy && !flag;
		if (!flag2 && !component.IsAutonomousProxy && !flag)
		{
			return false;
		}
		SummonedSkillSession session = GetSession(entity);
		SummonedSkillSession summonedSkillSession = new SummonedSkillSession(config, entity, summoner, component, component2, component3, flag2);
		if (flag2)
		{
			summonedSkillSession.StartPresentation(session, summonerSkill);
		}
		else
		{
			summonedSkillSession.Start(session, target, summonerSkill);
		}
		return true;
	}

	public static bool EndSummonedSkill(Entity summoner, Entity entity, SummonedSkillEndConfig config)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (!((ObjectBase)summoner).Valid || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		CharacterSkillComponent component2 = entity.GetComponent<CharacterSkillComponent>();
		BaseActorComponent component3 = summoner.GetComponent<BaseActorComponent>();
		if (component == null || component2 == null || component3 == null)
		{
			return false;
		}
		Skill currentSkill = component2.CurrentSkill;
		SummonedSkillSession session = GetSession(entity);
		int skillId = currentSkill?.SkillId ?? session?.SkillId ?? 0;
		bool flag = component2.GetSkillInfo(skillId)?.AutonomouslyBySimulate ?? false;
		bool flag2 = !component3.IsAutonomousProxy && !flag;
		if (!flag2 && !component.IsAutonomousProxy && !flag)
		{
			return false;
		}
		SummonedSkillSession summonedSkillSession = new SummonedSkillSession(new SummonedSkillConfig
		{
			SkillId = skillId,
			EnableEntity = false,
			HideOnSkillEnd = false,
			SkillEndHideDelay = Math.Max(0f, config.HideDelay),
			EndMaterial = config.EndMaterial,
			EndEffect = config.EndEffect,
			EffectLocationOffset = config.EffectLocationOffset,
			Reason = config.Reason
		}, entity, summoner, component, component2, component3, flag2);
		if (flag2)
		{
			summonedSkillSession.EndPresentation(session, currentSkill);
		}
		else
		{
			summonedSkillSession.End(session, currentSkill);
		}
		return true;
	}

	internal static SummonedSkillSession? GetSession(Entity entity)
	{
		Dictionary<Entity, SummonedSkillSession>? sessions = Sessions;
		if (sessions == null || !sessions.TryGetValue(entity, out SummonedSkillSession value))
		{
			return null;
		}
		return value;
	}

	internal static void RegisterSession(SummonedSkillSession session)
	{
		Sessions[session.Entity] = session;
	}

	internal static void RemoveSession(SummonedSkillSession session)
	{
		if (GetSession(session.Entity) == session)
		{
			Sessions.Remove(session.Entity);
		}
	}

	internal static void BeginSlotAttachTransition(Entity entity, CharacterActorComponent actor)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		if (!((ObjectBase)entity).Valid || !((EntityComponent)actor).Valid)
		{
			return;
		}
		TsBaseCharacter actor2 = actor.Actor;
		if (actor2 != null && ((UnrealObject)actor2).IsValid())
		{
			PendingSlotAttachHide pending = new PendingSlotAttachHide(actor, actor.DisableActor("SummonedSkillUtil.SlotAttachTransition"));
			if (PendingSlotAttachHides.Remove(entity, out PendingSlotAttachHide value))
			{
				ReleaseSlotAttachHide(value);
			}
			PendingSlotAttachHides[entity] = pending;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ReleaseSlotAttachHide(entity, pending);
			}), (Stat)null, "SummonedSkillUtil.SlotAttachTransitionFallback");
		}
	}

	internal static bool TryTakeSlotAttachTransition(Entity entity, CharacterActorComponent actor, out int handle)
	{
		handle = 0;
		Dictionary<Entity, PendingSlotAttachHide>? pendingSlotAttachHides = PendingSlotAttachHides;
		if (pendingSlotAttachHides == null || !pendingSlotAttachHides.Remove(entity, out PendingSlotAttachHide value))
		{
			return false;
		}
		if (value.Actor != actor || !((EntityComponent)actor).Valid)
		{
			ReleaseSlotAttachHide(value);
			return false;
		}
		handle = value.Handle;
		return true;
	}

	private static void ReleaseSlotAttachHide(Entity entity, PendingSlotAttachHide expected)
	{
		Dictionary<Entity, PendingSlotAttachHide>? pendingSlotAttachHides = PendingSlotAttachHides;
		if (pendingSlotAttachHides != null && pendingSlotAttachHides.TryGetValue(entity, out PendingSlotAttachHide value) && value == expected)
		{
			PendingSlotAttachHides.Remove(entity);
			ReleaseSlotAttachHide(expected);
		}
	}

	private static void ReleaseSlotAttachHide(PendingSlotAttachHide pending)
	{
		if (((EntityComponent)pending.Actor).Valid)
		{
			pending.Actor.EnableActor(pending.Handle);
		}
	}
}
