using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class InviteNewbieModel : ModelBase
{
	public string? GmUrl;

	private InviteNewbieProtocolContext? ProtocolContext;

	private static InviteNewbieModel? _Instance;

	public ActivityBaseData ActivityData
	{
		get
		{
			if (ProtocolContext == null)
			{
				ProtocolContext = new InviteNewbieProtocolContext(this);
			}
			return ProtocolContext;
		}
	}

	public int CurrentActivityId => ProtocolContext?.Id ?? 0;

	public bool HasRedDot => ProtocolContext?.RedPointShowState ?? false;

	public int HelpId => ProtocolContext?.GetHelpId() ?? 0;

	public string InviteCode => ProtocolContext?.InviteCode ?? "";

	public string ScoreTextId
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (ProtocolContext == null)
			{
				return "";
			}
			Nullable config = ConfigH5CircumUrlById.GetConfig(ProtocolContext.Id, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				H5CircumUrl valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.ScoreText;
			}
			if (obj == null)
			{
				obj = " ";
			}
			return (string)obj;
		}
	}

	public int Score => ProtocolContext?.Score ?? 0;

	public string? RootUrl
	{
		get
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			if (GmUrl != null && GmUrl != "")
			{
				return GmUrl;
			}
			if (ProtocolContext == null)
			{
				return null;
			}
			Nullable config = ConfigH5CircumUrlById.GetConfig(ProtocolContext.Id, true);
			H5CircumUrl valueOrDefault;
			if (!KuroSdkController.Instance.GetIfGlobalSdk())
			{
				if (!config.HasValue)
				{
					return null;
				}
				valueOrDefault = config.GetValueOrDefault();
				return valueOrDefault.RootUrl;
			}
			if (!config.HasValue)
			{
				return null;
			}
			valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.OverseaRootUrl;
		}
	}

	public bool IsInternalBrowser
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (ProtocolContext == null)
			{
				return false;
			}
			Nullable config = ConfigH5CircumUrlById.GetConfig(ProtocolContext.Id, true);
			if (!config.HasValue)
			{
				return false;
			}
			H5CircumUrl valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.IsInternalBrowser;
		}
	}

	public static InviteNewbieModel Instance => _Instance;

	protected override bool OnInit()
	{
		ProtocolContext = new InviteNewbieProtocolContext(this);
		return true;
	}

	protected override bool OnClear()
	{
		ProtocolContext?.Dispose();
		ProtocolContext = null;
		return true;
	}

	public void SaveClickState()
	{
		ProtocolContext?.SaveClickRedDotState();
	}

	public void SyncActivityNotify(H5CircumFluenceActivityDataNotify notify)
	{
		H5CircumFluenceActivityData activityData = notify.ActivityData;
		if (ProtocolContext != null)
		{
			ProtocolContext.InviteCode = ((activityData != null) ? activityData.InviteCode : null);
			ProtocolContext.Score = ((activityData != null) ? activityData.Score : 0);
			ProtocolContext.RewardClaimState = activityData != null && activityData.AllRewardClaimed;
			ProtocolContext.ChangeServerRedDotState(activityData != null && activityData.RedDot);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, CurrentActivityId);
	}

	public static InviteNewbieModel GetOrCreateInstance()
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
		_Instance = new InviteNewbieModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InviteNewbieModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
