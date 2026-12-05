using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRewardProgressData
{
	public int Id;

	public int Goal;

	public SignState State;

	public FishingRewardProgressData(int id, int goal)
	{
		Id = id;
		Goal = goal;
	}

	public bool IsFulfilled()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)State != 1)
		{
			return (int)State == 2;
		}
		return true;
	}

	public bool IsReceivable()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)State == 1;
	}

	public bool IsDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)State == 2;
	}
}
