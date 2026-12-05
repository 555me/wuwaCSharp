using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class RedDotDirectTrainProEntry : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityDirectTrainRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.ActivityDirectTrainRedDotUpdate, EventCheckWithUid);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!ActivityDirectTrainHelper.IsProOpen)
		{
			return false;
		}
		return DirectTrainModel.Instance?.HasUnReadSubActivity() ?? false;
	}
}
