using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class ErrorCodeController : UiControllerBase
{
	public bool IsErrorCodeOpen = true;

	public readonly Action<string> OpenConfirmBoxByText = (string text) =>
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
		confirmBoxDataNew.SetTextArgs(text);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	};

	private static ErrorCodeController? _Instance;

	public static ErrorCodeController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		Net.Instance.SetExceptionHandle((TExceptionHandle)OpenExceptionTipView);
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23909, (Action<IMessage, CallbackStatus>)OnMessageDecodeFailNotify);
		Net.Instance.Register((ENotifyMessageId)15239, (Action<IMessage, CallbackStatus>)OnErrorNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23909);
		Net.Instance.UnRegister((ENotifyMessageId)15239);
	}

	private void OnMessageDecodeFailNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		MessageDecodeFailNotify val = (MessageDecodeFailNotify)msg;
		MessageDecodeData messageDecodeData = new MessageDecodeData();
		messageDecodeData.s_channel_id = val.ChannelId;
		messageDecodeData.i_kcp_conv = val.Conv;
		messageDecodeData.i_error_code = (int)val.Code;
		messageDecodeData.i_seq_no = val.SeqNo;
		messageDecodeData.s_client_ip = PublicUtil.Instance.GetLocalHost();
		(messageDecodeData.i_message_id, messageDecodeData.i_crc, messageDecodeData.s_before_hexdump, messageDecodeData.s_after_hexdump) = Net.Instance.GetCachedMessageData(val.SeqNo);
		LogReportController.Instance.LogReport(messageDecodeData);
	}

	private void OnErrorNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SysInfoNotify val = (SysInfoNotify)msg;
		RepeatedField<string> errorParams = val.ErrorParams;
		ErrorCode errorCode = val.ErrorCode;
		string[] array = new string[errorParams.Count];
		for (int i = 0; i < errorParams.Count; i++)
		{
			array[i] = errorParams[i];
		}
		OpenErrorCodeScrollingTipsView(errorCode, array);
	}

	public void OpenErrorCodeScrollingTipsView(ErrorCode errorCode, string[] errorParams)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(errorCode);
		if ((int)errorCode == 200121)
		{
			string s = errorParams[0];
			errorParams[0] = PropertyIndexConfig.Instance.GetPropertyIndexLocalName(int.Parse(s));
		}
		string text = ReplaceWildCard(textByErrorId, errorParams);
		ScrollingTipsController.Instance.ShowTipsByText(text);
	}

	public void OpenErrorCodeTipView(ErrorCode errorCode, EResponseMessageId messageId, IReadOnlyList<string>? errorParams = null, bool showToScreen = true, bool isShowErrorCode = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		OpenErrorCodeTipView(errorCode, (int)messageId, errorParams, showToScreen, isShowErrorCode);
	}

	public void OpenErrorCodeTipView(ErrorCode errorCode, int messageId, IReadOnlyList<string>? errorParams = null, bool showToScreen = true, bool isShowErrorCode = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected I4, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if ((int)errorCode == 2600062 || (int)errorCode == 600059)
		{
			return;
		}
		ErrorCodeConfig instance = ErrorCodeConfig.Instance;
		string textByErrorId = instance.GetTextByErrorId(errorCode);
		string text = ReplaceWildCard(textByErrorId, errorParams);
		bool flag = instance.IsTipsOnly(errorCode);
		bool flag2 = BaseConfigController.Instance.GetPackageConfigOrDefault("Stream", (string)null) == "mainline";
		if (showToScreen && IsErrorCodeOpen)
		{
			if (!(!flag | flag2))
			{
				GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { text });
				return;
			}
			if (isShowErrorCode)
			{
				text = FormatErrorCodeInfo(messageId, errorCode, text);
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
			confirmBoxDataNew.SetTextArgs(text);
			confirmBoxDataNew.ErrorCode = (int)errorCode;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("error", text);
		buffer[1] = ("errorCode", errorCode);
		buffer[2] = ("errorParams", errorParams);
		instance2.Error((ELogModule)49, (ELogAuthor)8, "服务器错误信息", (ReadOnlySpan<(string, object)>)buffer);
	}

	private string FormatErrorCodeInfo(int messageId, ErrorCode errorCode, string showText)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		if (messageId <= 0)
		{
			return $"[-][{(int)errorCode}]:{showText}";
		}
		return $"[{messageId}][{(int)errorCode}]:{showText}";
	}

	public void LogOnlyErrorCode(ErrorCode errorCode, IReadOnlyList<string>? errorParams = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(errorCode);
		string value = ReplaceWildCard(textByErrorId, errorParams);
		value = $"[{(int)errorCode}]:{value}";
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("error", value);
		buffer[1] = ("errorParams", errorParams);
		instance.Error((ELogModule)49, (ELogAuthor)8, "服务器错误信息", (ReadOnlySpan<(string, object)>)buffer);
	}

	private string ReplaceWildCard(string text, IReadOnlyList<string>? @params)
	{
		string text2 = text;
		if (@params != null)
		{
			for (int i = 0; i < @params.Count; i++)
			{
				string newValue = @params[i];
				string oldValue = $"{{{i}}}";
				text2 = text2.Replace(oldValue, newValue);
			}
		}
		return text2;
	}

	public void OpenLoginStatusCodeTipView(ErrorCode errorCode)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (IsErrorCodeOpen)
		{
			OpenErrorCodeTipView(errorCode, 0);
		}
		Log.Instance.Error((ELogModule)49, (ELogAuthor)8, "Http登录返回错误码", new ReadOnlySpan<(string, object)>(("code", (object)(int)errorCode)));
	}

	private void OpenExceptionTipView(int rpcId, int errorCode, int messageId, object message, string errorMessage)
	{
		if (errorCode == 64)
		{
			ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("FunctionClose", (string)null));
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("errorCode", errorCode);
			buffer[1] = ("RpcId", rpcId);
			buffer[2] = ("msgId", messageId);
			buffer[3] = ("message", message);
			buffer[4] = ("errorMessage", errorMessage);
			instance.Info((ELogModule)49, (ELogAuthor)38, "服务器异常: 功能关闭", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("errorCode", errorCode);
			buffer2[1] = ("RpcId", rpcId);
			buffer2[2] = ("msgId", messageId);
			buffer2[3] = ("message", message);
			buffer2[4] = ("errorMessage", errorMessage);
			instance2.Error((ELogModule)49, (ELogAuthor)8, "服务器异常", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void OpenConfirmBoxByTextId(string textId)
	{
		if (IsErrorCodeOpen)
		{
			string textById = TextConfig.Instance.GetTextById(textId);
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
			confirmBoxDataNew.SetTextArgs(textById);
			confirmBoxDataNew.NotAddChildToTopStackView = true;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void OpenConfirmBoxByTextIdNew(string textId)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
		confirmBoxDataNew.SetTextArgs(localTextNew);
		confirmBoxDataNew.NotAddChildToTopStackView = true;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public bool CheckErrorCode(Nullable response, EResponseMessageId msgId, bool isShowTip = true)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!response.HasValue)
		{
			return true;
		}
		if ((int)response.Value != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ErrorCode", response.Value);
			buffer[1] = ("MsgId", msgId);
			instance.Info((ELogModule)49, (ELogAuthor)70, "CheckErrorCode", (ReadOnlySpan<(string, object)>)buffer);
			if (isShowTip)
			{
				OpenErrorCodeTipView(response.Value, msgId);
			}
			return true;
		}
		return false;
	}

	public static ErrorCodeController GetOrCreateInstance()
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
		_Instance = new ErrorCodeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ErrorCodeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
