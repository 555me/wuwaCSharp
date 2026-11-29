using System.Collections.Generic;

public static class CharacterUnifiedStateTypes
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ECharPositionState, HashSet<ECharMoveState>> LegalMoveStates = new Dictionary<ECharPositionState, HashSet<ECharMoveState>>
	{
		[ECharPositionState.Ground] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.Stand,
			ECharMoveState.Walk,
			ECharMoveState.WalkStop,
			ECharMoveState.Run,
			ECharMoveState.RunStop,
			ECharMoveState.Sprint,
			ECharMoveState.SprintStop,
			ECharMoveState.Dodge,
			ECharMoveState.LandRoll,
			ECharMoveState.KnockDown,
			ECharMoveState.Parry,
			ECharMoveState.SoftKnock,
			ECharMoveState.HeavyKnock,
			ECharMoveState.NormalClimb,
			ECharMoveState.FastClimb,
			ECharMoveState.Glide,
			ECharMoveState.KnockUp,
			ECharMoveState.Captured,
			ECharMoveState.Flying,
			ECharMoveState.StandUp,
			ECharMoveState.BreakWeakness
		},
		[ECharPositionState.Climb] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.NormalClimb,
			ECharMoveState.FastClimb,
			ECharMoveState.ExitClimb,
			ECharMoveState.EnterClimb
		},
		[ECharPositionState.Air] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.Dodge,
			ECharMoveState.KnockDown,
			ECharMoveState.Parry,
			ECharMoveState.SoftKnock,
			ECharMoveState.HeavyKnock,
			ECharMoveState.Glide,
			ECharMoveState.KnockUp,
			ECharMoveState.Swing,
			ECharMoveState.Captured,
			ECharMoveState.Slide,
			ECharMoveState.Flying,
			ECharMoveState.Soar,
			ECharMoveState.Roll,
			ECharMoveState.Kite,
			ECharMoveState.WalkOnAir,
			ECharMoveState.BreakWeakness
		},
		[ECharPositionState.Water] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.FastSwim,
			ECharMoveState.NormalSwim,
			ECharMoveState.Diving
		},
		[ECharPositionState.Ski] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.NormalSki
		},
		[ECharPositionState.Ride] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.Gongduola,
			ECharMoveState.NpcVehicle
		},
		[ECharPositionState.RailSlide] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.Stand,
			ECharMoveState.Walk,
			ECharMoveState.Run
		},
		[ECharPositionState.Floating] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.KnockDown,
			ECharMoveState.Parry,
			ECharMoveState.SoftKnock,
			ECharMoveState.HeavyKnock,
			ECharMoveState.KnockUp,
			ECharMoveState.Captured,
			ECharMoveState.Floating,
			ECharMoveState.Rise,
			ECharMoveState.Drop,
			ECharMoveState.FloatingGround
		},
		[ECharPositionState.MechAllTerrain] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.MechHover,
			ECharMoveState.MechJetFlight,
			ECharMoveState.MechHoverMoving,
			ECharMoveState.MechHoverMoveStop
		},
		[ECharPositionState.FlowerAllTerrain] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.FlowerFlying
		},
		[ECharPositionState.BudClimbing] = new HashSet<ECharMoveState>
		{
			ECharMoveState.Other,
			ECharMoveState.BudClimbing
		}
	};
}
