using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalSubEndingData
{
	private bool IsFinishedInternal;

	private bool IsRewardedInternal;

	private bool IsFakedInternal;

	private readonly CiacconaGalSubEnding Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.Id;
		}
	}

	public string Title
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.Title;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.Desc;
		}
	}

	public string ImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.BackgroundImage;
		}
	}

	public ECiacconaGalSubEndingType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return (ECiacconaGalSubEndingType)config.Type;
		}
	}

	public int RewardId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.Reward;
		}
	}

	public bool IsFinished => IsFinishedInternal;

	public bool IsRewarded => IsRewardedInternal;

	public bool ShouldExitOnFirstFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalSubEnding config = Config;
			return config.ExitOnFinish;
		}
	}

	public bool IsFaked => IsFakedInternal;

	public CiacconaGalSubEndingData(CiacconaGalSubEnding config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateByServerData(CiacconaChapterResultPbData data)
	{
		IsFinishedInternal = data.Finish;
		IsRewardedInternal = data.TakeReward;
		IsFakedInternal = false;
	}

	public void ClientSetFinished(bool isFinished)
	{
		if (IsFinishedInternal != isFinished)
		{
			IsFinishedInternal = isFinished;
			IsFakedInternal = true;
		}
	}
}
