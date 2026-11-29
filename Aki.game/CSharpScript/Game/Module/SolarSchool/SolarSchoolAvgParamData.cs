using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolAvgParamData : SolarSchoolRecordBase
{
	private readonly HashSet<string> TrueKeys = new HashSet<string>();

	public bool GetParam(string key)
	{
		return TrueKeys.Contains(key);
	}

	public void SetParam(string key, bool value)
	{
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		if (!SolarSchoolConfig.Instance.HasAvgParam(activityId, key))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("key", key);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] AVG 变量未在 SolarSchoolAvgParam 表中配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (value ? TrueKeys.Add(key) : TrueKeys.Remove(key))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("key", key);
			buffer2[1] = ("value", value);
			instance2.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] AVG 变量变更", (ReadOnlySpan<(string, object)>)buffer2);
			EventSystem.Instance.Emit(EEventName.SolarSchoolAvgParamChanged);
		}
	}

	public void Reset()
	{
		TrueKeys.Clear();
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolAvgDataPb val = SolarSchoolAvgDataPb.Create();
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolAvgParam item in SolarSchoolConfig.Instance.GetAvgParamListByActivityId(activityId))
		{
			SolarSchoolAvgParam current = item;
			if (current.Key != null && TrueKeys.Contains(current.Key))
			{
				SolarSchoolUtils.SetSaveBit(val.AvgParamBit, current.BitFlag);
			}
		}
		gameData.Avg = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TrueKeys.Clear();
		if (gameData.Avg == null)
		{
			return;
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolAvgParam item in SolarSchoolConfig.Instance.GetAvgParamListByActivityId(activityId))
		{
			SolarSchoolAvgParam current = item;
			if (current.Key != null && SolarSchoolUtils.GetSaveBit(gameData.Avg.AvgParamBit, current.BitFlag))
			{
				TrueKeys.Add(current.Key);
			}
		}
	}
}
