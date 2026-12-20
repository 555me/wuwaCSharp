using System;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ReportController : UiControllerBase
{
	private static ReportController? _Instance;

	public static ReportController Instance => _Instance;

	public static void ReportPlayerRequest(ReportPersonInfo targetPlayerInfo, int reportReason, string reportMessage, ReportChatInfo? reportChatInfo = null)
	{
		ReportPlayerRequest val = ReportPlayerRequest.Create();
		val.TargetPlayerId = targetPlayerInfo.GetPlayerId();
		val.ReportReason = reportReason;
		val.ReportMessage = reportMessage;
		val.ReportSource = (int)targetPlayerInfo.GetSourceType();
		if (reportChatInfo != null)
		{
			val.ChatInfo = reportChatInfo;
		}
		else
		{
			ReportChatInfo val2 = ReportChatInfo.Create();
			val2.ChatMessage = string.Empty;
			val.ChatInfo = val2;
		}
		ReportTargetInfo val3 = ReportTargetInfo.Create();
		val3.Name = targetPlayerInfo.GetName();
		val3.Signature = targetPlayerInfo.GetSignature();
		val.TargetInfo = val3;
		Net.Instance.Call((ERequestMessageId)15758, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ReportPlayerResponse val4 = (ReportPlayerResponse)msg;
			if (val4 != null)
			{
				if ((int)val4.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 21923);
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsById("ReportSuccess");
					if (UiManager.Instance.IsViewShow(EUiViewName.ReportView))
					{
						UiManager.Instance.CloseView(EUiViewName.ReportView);
					}
				}
			}
		}), 0);
	}

	public void OpenReportView(IPlayerData friendData, EReportSourceType sourceType)
	{
		ReportPersonInfo param = new ReportPersonInfo(friendData.PlayerId, friendData.PlayerName, friendData.Signature, sourceType);
		UiManager.Instance.OpenView(EUiViewName.ReportView, param);
	}

	public static ReportController GetOrCreateInstance()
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
		_Instance = new ReportController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ReportController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
