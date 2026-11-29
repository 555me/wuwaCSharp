using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopSpRewardData
{
	public int Id;

	public ECoopSpRewardState State;

	public Nullable GetConfig => CoopConfig.Instance.GetCoopSpRewardConfigById(Id);

	public CoopSpRewardData(int id, ECoopSpRewardState state)
	{
		Id = id;
		State = state;
	}

	public void SetState(ECoopSpRewardState state)
	{
		State = state;
	}
}
