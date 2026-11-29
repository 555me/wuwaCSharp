using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChoiceData
{
	private bool HasInspiredInternal = true;

	private bool HasChosenInternal;

	private bool IsUnlockedInternal = true;

	private readonly CiacconaGalChoice Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.Id;
		}
	}

	public string Content
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.Content;
		}
	}

	public int RequiredInspiration
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.RequiredInspiration;
		}
	}

	public bool NeedInspiration
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.RequiredInspiration > 0;
		}
	}

	public bool IsAvailable => State == ECiacconaGalStepState.Normal;

	public ECiacconaGalStepState State
	{
		get
		{
			if (!IsUnlocked)
			{
				return ECiacconaGalStepState.LockingByCondition;
			}
			if (!HasInspired)
			{
				return ECiacconaGalStepState.LockingByInspiration;
			}
			if (HasChosen)
			{
				return ECiacconaGalStepState.Chosen;
			}
			return ECiacconaGalStepState.Normal;
		}
	}

	public int ToStepId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.ToStep;
		}
	}

	public int CorrSubEndingId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalChoice config = Config;
			return config.CorrSubEnding;
		}
	}

	private bool HasChosen => HasChosenInternal;

	private bool HasInspired
	{
		get
		{
			if (NeedInspiration)
			{
				return HasInspiredInternal;
			}
			return true;
		}
	}

	private bool IsUnlocked => IsUnlockedInternal;

	public CiacconaGalChoiceData(CiacconaGalChoice config)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateByServerData(CiacconaChapterPbData chapterData)
	{
		foreach (CiacconaChapterChoicePbData choiceData in chapterData.ChoiceDatas)
		{
			if (choiceData.ChoiceId == Id)
			{
				HasInspiredInternal = choiceData.InspirationUnlock;
				IsUnlockedInternal = choiceData.ConditionUnlock;
				break;
			}
		}
		bool hasChosenInternal = false;
		for (int i = 0; i < chapterData.ResultDatas.Count; i++)
		{
			CiacconaChapterResultPbData val = chapterData.ResultDatas[i];
			if (val.ResultId == CorrSubEndingId && val.Finish)
			{
				hasChosenInternal = true;
				break;
			}
		}
		HasChosenInternal = hasChosenInternal;
	}
}
