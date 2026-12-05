using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RollBlockDefind
{
	public const int RB_HALF_HEIGHT = 50;

	public static readonly FName RB_SEQ_BINDING_TAG = new FName("Cube");

	public const string RB_JUMP_SEQ_PATH = "/Game/Aki/Data/Gameplay/RollBlock/Sequence/RollBlockJump.RollBlockJump";

	public const string RB_CONFIG_DA_PATH = "/Game/Aki/Data/Gameplay/RollBlock/DA_RollBlockSetting.DA_RollBlockSetting";

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, RbGridDirection> Input2RbGridDirection = new Dictionary<string, RbGridDirection>
	{
		{
			"向前移动",
			(RbGridDirection)0
		},
		{
			"向后移动",
			(RbGridDirection)1
		},
		{
			"向左移动",
			(RbGridDirection)3
		},
		{
			"向右移动",
			(RbGridDirection)2
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<RbGridDirection, string> RbGridDirection2Input = new Dictionary<RbGridDirection, string>
	{
		{
			(RbGridDirection)0,
			"向前移动"
		},
		{
			(RbGridDirection)1,
			"向后移动"
		},
		{
			(RbGridDirection)3,
			"向左移动"
		},
		{
			(RbGridDirection)2,
			"向右移动"
		}
	};

	public static bool isRbBlockIdleState(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> state)
	{
		return state.IsT1;
	}

	public static bool isRbBlockRollState(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (state.IsT3)
		{
			RbRollMovement asT = state.AsT3;
			if (asT == null)
			{
				return false;
			}
			_ = asT.Direction;
			return true;
		}
		return false;
	}

	public static bool isRbBlockJumpState(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (state.IsT2)
		{
			RbJumpMovement asT = state.AsT2;
			if (asT == null)
			{
				return false;
			}
			_ = asT.Direction;
			return true;
		}
		return false;
	}

	public static bool isRbBreakableObstacleInfo(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
		if (info.IsT1)
		{
			RbBreakableObstaclePbType asT = info.AsT1;
			return ((asT != null) ? asT.LinkPoints : null) != null;
		}
		return false;
	}

	static RollBlockDefind()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
