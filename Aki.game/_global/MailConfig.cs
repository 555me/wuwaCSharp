using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MailConfig : ConfigBase
{
	private static MailConfig? _Instance;

	public static MailConfig Instance => _Instance;

	public int? GetMailSize()
	{
		return ConfigCommonParamById.GetIntConfig("mail_size");
	}

	public int? GetFavoriteMailSize()
	{
		return ConfigCommonParamById.GetIntConfig("MailFavoriteSize");
	}

	public int GetMailSpaceWarningThresholdRate()
	{
		return ConfigCommonParamById.GetIntConfig("MailWarningThreshold").GetValueOrDefault();
	}

	public int GetMailSpaceWarningThreshold()
	{
		int valueOrDefault = GetMailSize().GetValueOrDefault();
		int mailSpaceWarningThresholdRate = GetMailSpaceWarningThresholdRate();
		return (int)Math.Floor((double)(valueOrDefault * mailSpaceWarningThresholdRate) / 100.0);
	}

	public IReadOnlyList<MailFilter> GetAllMailFilterConfig()
	{
		IReadOnlyList<MailFilter> configList = ConfigMailFilterAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return new List<MailFilter>();
	}

	public EMailFilter[] GetFilterTypeList()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EMailFilter> hashSet = new HashSet<EMailFilter>();
		foreach (MailFilter item2 in GetAllMailFilterConfig())
		{
			MailFilter current = item2;
			EMailFilter id = (EMailFilter)current.Id;
			if (id != EMailFilter.FilterUnScanned)
			{
				hashSet.Add(id);
			}
		}
		List<EMailFilter> list = new List<EMailFilter>();
		EMailFilter[] mailFilterDisplayOrder = MailFilterDisplayOrder.mailFilterDisplayOrder;
		foreach (EMailFilter item in mailFilterDisplayOrder)
		{
			if (hashSet.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public MailFilter GetMailFilterConfigById(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMailFilterById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)58, (ELogAuthor)50, "缺少邮件筛选配置 ID:", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public Nullable GetMailToConfigById(int id)
	{
		if (id <= 0)
		{
			return null;
		}
		return ConfigMailToById.GetConfig(id, true);
	}

	public void ApplyTemplateJumpId(MailData mailData)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (mailData.GetSubContentJumpId() > 0)
		{
			return;
		}
		Nullable val = ((mailData.ConfigId > 0) ? ConfigMailByMailId.GetConfig(mailData.ConfigId, true) : ((Nullable)null));
		if (val.HasValue)
		{
			Mail value = val.Value;
			if (value.JumpId > 0)
			{
				value = val.Value;
				mailData.SetShowSubContentJumpId(value.JumpId);
			}
		}
	}

	public static MailConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MailConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MailConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
