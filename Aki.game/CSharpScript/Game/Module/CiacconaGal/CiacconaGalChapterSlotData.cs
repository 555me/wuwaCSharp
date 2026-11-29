using Aki.Config;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterSlotData
{
	private readonly CiacconaChapterSlot Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaChapterSlot config = Config;
			return config.Id;
		}
	}

	public int ChapterId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaChapterSlot config = Config;
			return config.ChapterId;
		}
	}

	public string SlotImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaChapterSlot config = Config;
			return config.SlotImage;
		}
	}

	public string SlotLockImagePath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaChapterSlot config = Config;
			return config.SlotLockImage;
		}
	}

	public string RomanNumberIconPath
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaChapterSlot config = Config;
			return config.RomanNumberIcon;
		}
	}

	public CiacconaGalChapterSlotData(CiacconaChapterSlot config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}
}
