using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using UnrealEngine;

[Controller(0)]
[TickController(0)]
public class AiModelController : ControllerBase
{
	private sealed class FollowingMember(CharacterActorComponent actor)
	{
		public readonly CharacterActorComponent Actor = actor;

		public bool HasTarget;

		public FVectorDouble Target;
	}

	private readonly Dictionary<int, Dictionary<int, FollowingMember>> FollowingMembers = new Dictionary<int, Dictionary<int, FollowingMember>>();

	private readonly Dictionary<int, int> FollowingLeaderIds = new Dictionary<int, int>();

	private static AiModelController? _Instance;

	public AiModel? Model => AiModel.Instance;

	public static AiModelController Instance => _Instance;

	public void AddFollowingMember(CharacterActorComponent actor, int leaderEntityId)
	{
		int id = ((ObjectBase)((EntityComponent)actor).Entity).Id;
		if (id == leaderEntityId)
		{
			RemoveFollowingMember(id);
			return;
		}
		if (FollowingLeaderIds.TryGetValue(id, out var value))
		{
			if (value == leaderEntityId)
			{
				return;
			}
			RemoveFollowingMember(id);
		}
		if (!FollowingMembers.TryGetValue(leaderEntityId, out Dictionary<int, FollowingMember> value2))
		{
			value2 = new Dictionary<int, FollowingMember>();
			FollowingMembers.Add(leaderEntityId, value2);
		}
		value2.Add(id, new FollowingMember(actor));
		FollowingLeaderIds.Add(id, leaderEntityId);
	}

	public void RemoveFollowingMember(int entityId)
	{
		if (FollowingLeaderIds.Remove(entityId, out var value) && FollowingMembers.TryGetValue(value, out Dictionary<int, FollowingMember> value2))
		{
			value2.Remove(entityId);
			if (value2.Count == 0)
			{
				FollowingMembers.Remove(value);
			}
		}
	}

	public bool IsFollowingPositionOccupied(CharacterActorComponent follower, in FVectorDouble candidate)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (!FollowingLeaderIds.TryGetValue(((ObjectBase)((EntityComponent)follower).Entity).Id, out var value) || !FollowingMembers.TryGetValue(value, out Dictionary<int, FollowingMember> value2))
		{
			return false;
		}
		double num = follower.ScaledHalfHeight;
		FVectorDouble actorUp = follower.ActorUp;
		FVectorDouble val = (ref actorUp) * num;
		FVectorDouble candidateCenter = (ref candidate) + (ref val);
		foreach (KeyValuePair<int, FollowingMember> item in value2)
		{
			CharacterActorComponent actor = item.Value.Actor;
			if (item.Key == ((ObjectBase)((EntityComponent)follower).Entity).Id || !((EntityComponent)actor).Valid || !((EntityComponent)actor).Entity.Active)
			{
				continue;
			}
			if (item.Value.HasTarget)
			{
				FVectorDouble actorUp2 = actor.ActorUp;
				double num2 = actor.ScaledHalfHeight;
				FVectorDouble target = item.Value.Target;
				val = (ref actorUp2) * num2;
				if (OverlapsFollowingPosition(follower, in candidateCenter, actor, (ref target) + (ref val)))
				{
					return true;
				}
			}
			else if (OverlapsFollowingPosition(follower, in candidateCenter, actor, actor.ActorLocation))
			{
				return true;
			}
		}
		return false;
	}

	public void ReserveFollowingPosition(int entityId, in FVectorDouble target)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (FollowingLeaderIds.TryGetValue(entityId, out var value) && FollowingMembers.TryGetValue(value, out Dictionary<int, FollowingMember> value2) && value2.TryGetValue(entityId, out var value3))
		{
			value3.Target = target;
			value3.HasTarget = true;
		}
	}

	public void ClearFollowingPosition(int entityId)
	{
		if (FollowingLeaderIds.TryGetValue(entityId, out var value) && FollowingMembers.TryGetValue(value, out Dictionary<int, FollowingMember> value2) && value2.TryGetValue(entityId, out var value3))
		{
			value3.HasTarget = false;
		}
	}

	private static bool OverlapsFollowingPosition(CharacterActorComponent follower, in FVectorDouble candidateCenter, CharacterActorComponent other, in FVectorDouble otherCenter)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = (ref otherCenter) - (ref candidateCenter);
		FVectorDouble actorUp = follower.ActorUp;
		double num = FVectorDouble.DotProduct(ref val, ref actorUp);
		if (Math.Abs(num) >= (double)(follower.ScaledHalfHeight + other.ScaledHalfHeight))
		{
			return false;
		}
		double num2 = follower.ScaledRadius + other.ScaledRadius + 20f;
		return val.SizeSquared() - num * num < num2 * num2;
	}

	protected override bool OnClear()
	{
		FollowingMembers.Clear();
		FollowingLeaderIds.Clear();
		return ((ControllerBase)this).OnClear();
	}

	public void AddAiToTeam(AiController ai, int teamLevelId)
	{
		ai.AiTeam = Model.GetAiTeam(teamLevelId);
		ai.AiTeam.AddMember(ai);
	}

	public void RemoveAiFromTeam(AiController ai)
	{
		AiTeam aiTeam = ai.AiTeam;
		if (aiTeam != null)
		{
			aiTeam.RemoveMember(ai);
			ai.AiTeam = null;
		}
	}

	protected override void OnTick(float delta)
	{
		Model.AiScoreManager.Update();
		foreach (KeyValuePair<int, AiTeam> activeAiTeam in Model.ActiveAiTeams)
		{
			AiTeam value = activeAiTeam.Value;
			if (value.TeamMemberToGroup.Count > 0)
			{
				value.Tick();
			}
		}
		ShareHatredTarget();
		Model.UpdateEntityLookAt();
	}

	private void ShareHatredTarget()
	{
		foreach (KeyValuePair<int, Dictionary<long, HashSet<AiController>>> hatredGroup in Model.HatredGroups)
		{
			foreach (KeyValuePair<long, HashSet<AiController>> item in hatredGroup.Value)
			{
				HashSet<AiController> value = item.Value;
				List<AiController> list = new List<AiController>();
				foreach (AiController item2 in value)
				{
					CharacterAiComponent? charAiDesignComp = item2.CharAiDesignComp;
					if (charAiDesignComp == null || !((EntityComponent)charAiDesignComp).Valid || !((ObjectBase)((EntityComponent)item2.CharAiDesignComp).Entity).Valid)
					{
						list.Add(item2);
					}
				}
				foreach (AiController item3 in list)
				{
					value.Remove(item3);
				}
			}
		}
		foreach (KeyValuePair<int, Dictionary<long, HashSet<AiController>>> hatredGroup2 in Model.HatredGroups)
		{
			foreach (KeyValuePair<long, HashSet<AiController>> item4 in hatredGroup2.Value)
			{
				HashSet<AiController> value2 = item4.Value;
				foreach (AiController item5 in value2)
				{
					if (!item5.AiHateList.IsCurrentTargetInMaxArea)
					{
						continue;
					}
					int id = item5.AiHateList.GetCurrentTarget().Id;
					foreach (AiController item6 in value2)
					{
						if (item5 != item6)
						{
							item6.AiHateList.SharedHatredTarget(id);
						}
					}
				}
			}
		}
	}

	public static AiModelController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AiModelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AiModelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
