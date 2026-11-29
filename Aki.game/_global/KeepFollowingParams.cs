using System;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game.LevelGamePlay;

public class KeepFollowingParams
{
	public bool DebugDraw;

	public CharacterActorComponent? Leader;

	public EHandType? HandType;

	public bool FollowingOnce;

	public Action<ELevelEventState>? Callback;

	private FollowingMoveParams? MoveParamsInternal;

	private FollowingRotatorParams? RotatorParamsInternal;

	public FollowingMoveParams MoveParams
	{
		get
		{
			if (MoveParamsInternal == null)
			{
				MoveParamsInternal = new FollowingMoveParams();
			}
			return MoveParamsInternal;
		}
	}

	public FollowingRotatorParams RotatorParams
	{
		get
		{
			if (RotatorParamsInternal == null)
			{
				RotatorParamsInternal = new FollowingRotatorParams();
			}
			return RotatorParamsInternal;
		}
	}

	public KeepFollowingParams(CharacterActorComponent leader, EHandType? handType = null)
	{
		Leader = leader;
		HandType = handType;
	}

	public void InitWithDataAsset(BP_KeepFollowingConfig_C data)
	{
		DebugDraw = data.DebugDraw;
		MoveParamsInternal = new FollowingMoveParams(data);
		RotatorParamsInternal = new FollowingRotatorParams(data);
	}

	public void InitWithParams(FollowingMoveParams moveParams, FollowingRotatorParams rotParams, bool? debug = null)
	{
		DebugDraw = debug == true;
		MoveParamsInternal = moveParams;
		RotatorParamsInternal = rotParams;
	}
}
