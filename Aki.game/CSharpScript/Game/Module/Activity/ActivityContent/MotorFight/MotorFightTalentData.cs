using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightTalentData
{
	private MotorFightTalent Config;

	private bool IsFinishPreConditionInternal;

	private bool IsUnLockInternal;

	public bool IsUnLock
	{
		get
		{
			return IsUnLockInternal;
		}
		set
		{
			IsUnLockInternal = value;
		}
	}

	public bool IsFinishPreCondition
	{
		get
		{
			return IsFinishPreConditionInternal;
		}
		set
		{
			IsFinishPreConditionInternal = value;
		}
	}

	public int Id => Config.Id;

	public string Name => Config.Name;

	public int Column => Config.Column;

	public int Row => Config.Row;

	public int Cost => Config.Consume;

	public string Desc => Config.Desc;

	public string[] DescParams => Config.DescParam();

	public Span<int> PreNode => Config.GetPreNodeBytes();

	public string Icon => Config.Icon;

	public int ConditionId => Config.UnlockCondition;

	public MotorFightTalentData(MotorFightTalent config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}
}
