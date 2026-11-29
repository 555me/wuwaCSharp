using System;

public class CdnServerDebugConfig : Singleton
{
	private bool IsOpenDebug;

	private ICdnServerAddress? Address;

	private static CdnServerDebugConfig? _instance;

	public static CdnServerDebugConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CdnServerDebugConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public string? TryGetMarqueeDebugUrl(string? normalHttp)
	{
		if (IsOpenDebug)
		{
			return PublicUtil.Instance.GetMarqueeUrl2(PublicUtil.Instance.GetGameId(), Address.MarqueeServerId);
		}
		return normalHttp;
	}

	public string TryGetGachaDetailDebugUrl(string urlPattern, string prefix, string serverId)
	{
		if (IsOpenDebug)
		{
			return StringUtils.Format(urlPattern, new string[2]
			{
				Address?.GachaDetailServerAddressPrefix,
				Address?.GachaDetailServerId
			});
		}
		return StringUtils.Format(urlPattern, new string[2] { prefix, serverId });
	}

	public string TryGetGachaRecordDebugUrl(string urlPattern, string prefix, string serverId)
	{
		if (IsOpenDebug)
		{
			return StringUtils.Format(urlPattern, new string[2]
			{
				Address?.GachaRecordServerAddressPrefix,
				Address?.GachaRecordServerId
			});
		}
		return StringUtils.Format(urlPattern, new string[2] { prefix, serverId });
	}

	public string TryGetGachaInfoDebugUrl(string urlPattern, string prefix, string serverId)
	{
		if (IsOpenDebug)
		{
			return StringUtils.Format(urlPattern, new string[2]
			{
				Address?.GachaInfoServerPrefixAddress,
				Address?.GachaInfoServerId
			});
		}
		return StringUtils.Format(urlPattern, new string[2] { prefix, serverId });
	}

	public string? TryGetNoticeServerPrefixAddress(string cdn)
	{
		if (IsOpenDebug)
		{
			return Address?.NoticeServerPrefixAddress;
		}
		return cdn;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CdnServerDebugConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CdnServerDebugConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
