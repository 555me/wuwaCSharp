using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Audio;

public class RoleAudioCoolDownTime
{
	public ERoleAudioType Type;

	public double[] CurrentTeamTime = new double[3];

	public double TeamIntervalTime;

	public int GroupId;

	public AudioCoolDownWithTagInfo ProbabilityCooldown = new AudioCoolDownWithTagInfo
	{
		DefaultCooldownTime = 0,
		DefaultProbability = 1.0
	};

	public RoleAudioCoolDownTime(ERoleAudioType type)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		Nullable config = ConfigRoleAudioRulesById.GetConfig((int)type, true);
		int num;
		RoleAudioRules val;
		if (!config.HasValue)
		{
			num = 10000;
		}
		else
		{
			val = config.GetValueOrDefault();
			num = val.TeamColdTime;
		}
		TeamIntervalTime = num;
		int num2;
		if (!config.HasValue)
		{
			num2 = 10000;
		}
		else
		{
			val = config.GetValueOrDefault();
			num2 = val.CharacterColdTime;
		}
		int defaultCooldownTime = num2;
		int num3;
		if (!config.HasValue)
		{
			num3 = 100;
		}
		else
		{
			val = config.GetValueOrDefault();
			num3 = val.PostProbability;
		}
		double defaultProbability = (double)num3 / 100.0;
		ProbabilityCooldown = new AudioCoolDownWithTagInfo
		{
			DefaultCooldownTime = defaultCooldownTime,
			DefaultProbability = defaultProbability
		};
		GroupId = 0;
		if (config.HasValue)
		{
			val = config.Value;
			switch (val.GroupID)
			{
			case 1:
				GroupId = 1;
				break;
			case 2:
				GroupId = 2;
				break;
			case 3:
				GroupId = 4;
				break;
			case 4:
				GroupId = 8;
				break;
			default:
				GroupId = 0;
				break;
			}
		}
	}

	public void RefreshCoolDownTime(int entityId, bool log = true)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GameAudioModel.Instance?.UpdateAudioCooldownRecord(entityId, OneOf<int, string>.op_Implicit((int)Type), ProbabilityCooldown.DefaultProbability, ProbabilityCooldown.DefaultCooldownTime, log);
	}

	public bool CheckCoolDownTime(int roleId, int entityId, bool update = true, bool log = true)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		List<SceneTeamItem> list = SceneTeamModel.Instance?.GetTeamItems();
		if (list == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[CheckAndUpdateCoolDownTime] GetTeamItems失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		foreach (SceneTeamItem item in list)
		{
			if (item.GetConfigId == roleId)
			{
				playerId = item.GetPlayerId();
				break;
			}
		}
		int num = 0;
		if (GameModeModel.Instance.IsMulti)
		{
			num = (OnlineModel.Instance.GetCurrentTeamListById(playerId)?.PlayerNumber ?? 1) - 1;
			if (num < 0)
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[CheckAndUpdateCoolDownTime] GetCurrentTeamListById失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		double num2 = Time.Instance.Now - CurrentTeamTime[num];
		flag = flag && num2 >= TeamIntervalTime;
		_ = (num2 < TeamIntervalTime) & log;
		flag = flag && (GameAudioModel.Instance?.CheckAudioProbabilityInfo(entityId, OneOf<int, string>.op_Implicit((int)Type), ProbabilityCooldown, update: false, log) ?? false);
		if (flag & update)
		{
			CurrentTeamTime[num] = Time.Instance.Now;
			RefreshCoolDownTime(entityId, log);
		}
		return flag;
	}
}
