using Aki.Config;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffData
{
	public readonly int Id;

	public readonly FlagChallengeRoleBuff Config;

	private int StartLevel;

	private int EndLevel;

	private int Index;

	private bool IsSelectedIntl;

	public bool IsSelected
	{
		get
		{
			return IsSelectedIntl;
		}
		set
		{
			IsSelectedIntl = value;
		}
	}

	public FlagChallengeBuffData(int id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Config = FlagChallengeConfig.Instance.GetRoleBuffConfig(id).Value;
		EndLevel = Config.Level;
	}

	public EFlagChallengeBuffStatus GetBuffStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeRoleBuff config = Config;
		int activityId = config.ActivityId;
		config = Config;
		int level = config.Level;
		int calculatedLevel = FlagChallengeModel.Instance.GetCalculatedLevel(activityId);
		if (calculatedLevel >= level)
		{
			return EFlagChallengeBuffStatus.Active;
		}
		int tempLevel = FlagChallengeModel.Instance.GetTempLevel(activityId);
		if (calculatedLevel + tempLevel >= level)
		{
			return EFlagChallengeBuffStatus.TempActive;
		}
		return EFlagChallengeBuffStatus.NotActive;
	}

	public bool IsNotActive()
	{
		return GetBuffStatus() == EFlagChallengeBuffStatus.NotActive;
	}

	public bool IsActive()
	{
		return GetBuffStatus() == EFlagChallengeBuffStatus.Active;
	}

	public bool IsTempActive()
	{
		return GetBuffStatus() == EFlagChallengeBuffStatus.TempActive;
	}

	public bool IsActiveOrTempActive()
	{
		if (!IsActive())
		{
			return IsTempActive();
		}
		return true;
	}

	public void SetStartLevel(int level)
	{
		StartLevel = level;
	}

	public int GetStartLevel()
	{
		return StartLevel;
	}

	public int GetEndLevel()
	{
		return EndLevel;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public int GetIndex()
	{
		return Index;
	}
}
