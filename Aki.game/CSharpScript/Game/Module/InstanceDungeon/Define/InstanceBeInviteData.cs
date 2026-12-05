using System;
using Aki.Config;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceBeInviteData
{
	private int PlayerId;

	private int InstanceId;

	private string Name = "";

	private long LimitTimestamp;

	public void SetPlayerId(int value)
	{
		PlayerId = value;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public void SetInstanceId(int value)
	{
		InstanceId = value;
	}

	public int GetInstanceId()
	{
		return InstanceId;
	}

	public void SetName(string value)
	{
		Name = value;
	}

	public string GetName()
	{
		return Name;
	}

	public void SetLimitTimestamp(long value)
	{
		LimitTimestamp = value;
	}

	public long GetLimitTimestamp()
	{
		return LimitTimestamp;
	}

	public string? GetInstanceName()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInstanceDungeonById.GetConfig(InstanceId, true);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
		}
		return null;
	}
}
