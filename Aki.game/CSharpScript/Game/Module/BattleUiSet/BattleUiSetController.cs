using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.BattleUiSet;

[Controller(0)]
public class BattleUiSetController : UiControllerBase
{
	private static BattleUiSetController? _Instance;

	public static BattleUiSetController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17038, (Action<IMessage, CallbackStatus>)SettingNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17038);
	}

	private static void SettingNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SettingNotify val = (SettingNotify)msg;
		Log.Instance.Info((ELogModule)192, (ELogAuthor)17, "SettingNotify 通知移动端按键设置", new ReadOnlySpan<(string, object)>(("notify", (object)val)));
		RepeatedField<MobileButtonSetting> mobileButtonSettings = val.MobileButtonSettings;
		if (mobileButtonSettings == null)
		{
			return;
		}
		BattleUiSetModel instance = BattleUiSetModel.Instance;
		foreach (MobileButtonSetting item in mobileButtonSettings)
		{
			int id = item.Id;
			BattleUiSetPanelItemData panelItemDataByConfigId = instance.GetPanelItemDataByConfigId(id);
			if (panelItemDataByConfigId == null)
			{
				break;
			}
			panelItemDataByConfigId.Size = item.Size;
			panelItemDataByConfigId.EditSize = item.Size;
			panelItemDataByConfigId.Alpha = item.Transparency;
			panelItemDataByConfigId.EditAlpha = item.Transparency;
			panelItemDataByConfigId.OffsetX = item.ScreenX;
			panelItemDataByConfigId.EditOffsetX = item.ScreenX;
			panelItemDataByConfigId.OffsetY = item.ScreenY;
			panelItemDataByConfigId.EditOffsetY = item.ScreenY;
			panelItemDataByConfigId.HierarchyIndex = item.ButtonLevel;
			panelItemDataByConfigId.EditorHierarchyIndex = item.ButtonLevel;
		}
	}

	public static void MobileButtonSettingUpdateRequest(IReadOnlyList<MobileButtonSetting> settings)
	{
		MobileButtonSettingUpdateRequest val = MobileButtonSettingUpdateRequest.Create();
		val.MobileButtonSettings.AddRange((IEnumerable<MobileButtonSetting>)settings);
		Log.Instance.Info((ELogModule)192, (ELogAuthor)17, "MobileButtonSettingUpdateRequest 客户端请求移动端键位设置", new ReadOnlySpan<(string, object)>(("request", (object)val)));
		Net.Instance.Call((ERequestMessageId)25947, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)MobileButtonSettingUpdateResponse, 0);
	}

	private static void MobileButtonSettingUpdateResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		MobileButtonSettingUpdateResponse val = (MobileButtonSettingUpdateResponse)msg;
		Log.Instance.Info((ELogModule)192, (ELogAuthor)17, "MobileButtonSettingUpdateResponse 服务端返回移动端键位设置", new ReadOnlySpan<(string, object)>(("response", (object)val)));
		if ((int)val.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 22058);
			return;
		}
		GenericPromptController instance = GenericPromptController.Instance;
		BattleUiPureModeData? pureModeData = BattleUiModel.Instance.PureModeData;
		instance.ShowPromptByCode((pureModeData != null && pureModeData.IsOpen) ? "SaveButtonPureMode" : "SaveButton");
	}

	public static BattleUiSetController GetOrCreateInstance()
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
		_Instance = new BattleUiSetController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleUiSetController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
