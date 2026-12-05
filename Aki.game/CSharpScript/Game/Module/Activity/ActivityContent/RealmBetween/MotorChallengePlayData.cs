using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class MotorChallengePlayData
{
	public int TabIndex;

	public int PlayId;

	public int JumpId;

	public string NameTextId = "";

	public List<int> RewardIds = new List<int>();

	public bool IsUnlock;

	public bool IsNew;

	public int HighestPoint;

	public int ClassId;

	public Func<int[], bool> CheckRedDot;

	public Func<int[], bool> CheckFinished;

	public bool HasRedDot => CheckRedDot(RewardIds.ToArray());

	public bool IsFinished => CheckFinished(RewardIds.ToArray());
}
