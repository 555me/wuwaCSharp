using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepData
{
	private int ChosenIdCache;

	private CiacconaGalStep Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Id;
		}
	}

	public ECiacconaGalStepType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return (ECiacconaGalStepType)config.Type;
		}
	}

	public string TalkTid
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Content;
		}
	}

	public string Content
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			if (StringUtils.IsEmpty(config.Content))
			{
				return string.Empty;
			}
			PublicUtil instance = PublicUtil.Instance;
			config = Config;
			string flowConfigLocalText = instance.GetFlowConfigLocalText(config.Content);
			return PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText);
		}
	}

	public string ImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			if (string.IsNullOrEmpty(config.ImageMale))
			{
				config = Config;
				return config.ImageFemale;
			}
			config = Config;
			if (string.IsNullOrEmpty(config.ImageFemale))
			{
				config = Config;
				return config.ImageMale;
			}
			switch (PlayerInfoModel.Instance.GetPlayerGender())
			{
			case EPlayerGender.Male:
				config = Config;
				return config.ImageMale;
			case EPlayerGender.Female:
				config = Config;
				return config.ImageFemale;
			default:
				return string.Empty;
			}
		}
	}

	public string AudioEvent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Audio;
		}
	}

	public string MusicState
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.MusicState;
		}
	}

	public string AnimPath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Anim;
		}
	}

	public int TriggerSubEndingId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.TriggerSubEnding;
		}
	}

	public int[] ChoiceIds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Choices();
		}
	}

	public int NextStepId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.Id + 1;
		}
	}

	public int SubEndingId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return config.TriggerSubEnding;
		}
	}

	public int TextAnimDefaultDuration => 3;

	public int ChosenId
	{
		get
		{
			return ChosenIdCache;
		}
		set
		{
			ChosenIdCache = value;
		}
	}

	public bool HasText
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaGalStep config = Config;
			return !string.IsNullOrEmpty(config.Content);
		}
	}

	public CiacconaGalStepData(CiacconaGalStep Config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.Config = Config;
	}
}
