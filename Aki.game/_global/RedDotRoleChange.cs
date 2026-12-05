using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

public class RedDotRoleChange : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.DirectTrainMakeRoleChange, defaultValue: false);
		if (ActivityDirectTrainHelper.IsProOpen)
		{
			return !player;
		}
		return false;
	}
}
