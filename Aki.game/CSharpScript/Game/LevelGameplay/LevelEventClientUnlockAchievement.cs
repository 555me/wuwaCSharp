using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventClientUnlockAchievement : LevelEventBase
{
	public LevelEventClientUnlockAchievement(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (PlayerInfoModel.Instance.GetId() != CreatureModel.Instance.GetWorldOwner())
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)32, "[LevelEventClientUnlockAchievement] 副机不跑", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ClientUnlockAchievementSystemItem val = (ClientUnlockAchievementSystemItem)(object)((inParams is ClientUnlockAchievementSystemItem) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventClientUnlockAchievement] 参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AchievementData achievementData = AchievementModel.Instance.GetAchievementData(val.Id);
		if (achievementData == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventClientUnlockAchievement] 成就数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (achievementData.GetFinishState() != EAchievementStateEnum.UnFinished)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)32, "[LevelEventClientUnlockAchievement] 成就已解锁", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AchievementFinishRequest val2 = AchievementFinishRequest.Create();
		val2.Id = val.Id;
		Net.Instance.Call((ERequestMessageId)22255, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)null, 0);
	}
}
