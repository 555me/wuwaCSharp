using CSharpScript.Game.Module.Map;

public class TeleportStateConditionChecker : ISkipConditionChecker
{
	public ISkipCondition<ESkipConditionType> Parse(int[] @params)
	{
		return new TeleportStateConditionImpl
		{
			ConditionType = ESkipConditionType.TeleportState,
			MarkId = @params[0],
			CheckTeleportState = (ETeleportState)@params[1]
		};
	}

	public bool Check(int[] @params)
	{
		if (!(Parse(@params) is TeleportStateConditionImpl { MarkId: var markId, CheckTeleportState: var checkTeleportState }))
		{
			return false;
		}
		bool flag = MapModel.Instance.CheckTeleportUnlocked(markId);
		if (checkTeleportState == ETeleportState.Inactive)
		{
			return !flag;
		}
		return flag;
	}
}
