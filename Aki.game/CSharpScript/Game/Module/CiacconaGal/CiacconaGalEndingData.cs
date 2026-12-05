using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalEndingData
{
	private bool IsFinishedInternal;

	private bool IsRewardedInternal;

	private readonly CiacconaGalEnding Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.Id;
		}
	}

	public string Title
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.Title;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.Desc;
		}
	}

	public string ImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.BackgroundImage;
		}
	}

	public string DetailImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.DetailBackgroundImage;
		}
	}

	public ECiacconaGalEndingType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return (ECiacconaGalEndingType)config.Type;
		}
	}

	public int RewardId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalEnding config = Config;
			return config.Reward;
		}
	}

	public bool IsFinished => IsFinishedInternal;

	public bool IsRewarded => IsRewardedInternal;

	public CiacconaGalEndingData(CiacconaGalEnding config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		IsFinishedInternal = false;
		IsRewardedInternal = false;
	}

	public void UpdateByServerData(CiacconaActivityResultPbData data)
	{
		IsFinishedInternal = true;
		IsRewardedInternal = data.TakeReward;
	}
}
