using Aki.Config;

public class FloroRanchSkillData
{
	private readonly FloroRanchSkill Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSkill config = Config;
			return config.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSkill config = Config;
			return config.Name;
		}
	}

	public string Icon
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSkill config = Config;
			return config.Icon;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSkill config = Config;
			return config.Desc;
		}
	}

	public bool IsActiveSkill
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSkill config = Config;
			return config.Type == 0;
		}
	}

	public FloroRanchSkillData(FloroRanchSkill config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public string GetRealName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchSkill config = Config;
		return ConfigMultiTextLang.GetLocalTextNew(config.Name, (string)null);
	}
}
