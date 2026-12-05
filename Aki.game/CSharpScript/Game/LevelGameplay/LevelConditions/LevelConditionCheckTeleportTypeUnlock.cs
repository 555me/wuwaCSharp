using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTeleportTypeUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (GameModeModel.Instance.IsMulti && PlayerInfoModel.Instance.GetId() != CreatureModel.Instance.GetWorldOwner())
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("TeleportType");
		Nullable config = ConfigTeleporterById.GetConfig((int)eventArgs[0], true);
		if (!config.HasValue || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		Teleporter value = config.Value;
		return value.Type == result;
	}
}
