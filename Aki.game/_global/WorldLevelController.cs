using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class WorldLevelController : UiControllerBase
{
	private static WorldLevelController? _Instance;

	public static WorldLevelController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OriginWorldLevelUp, (Action)OnOriginWorldLevelUp);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<bool>(EEventName.TsResponseWorldLevelChangeInFight, OnTsResponseWorldLevelChangeInFight);
		EventSystem.Instance.Add(EEventName.TsSyncWorldLevelChangeEvent, (Action)TsSyncWorldLevelChangeEvent);
		EventSystem.Instance.Add(EEventName.TsSyncOriginWorldLevelUpEvent, (Action)TsSyncOriginWorldLevelUpEvent);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OriginWorldLevelUp, (Action)OnOriginWorldLevelUp);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.TsResponseWorldLevelChangeInFight, (Delegate)new Action<bool>(OnTsResponseWorldLevelChangeInFight));
		EventSystem.Instance.Remove(EEventName.TsSyncWorldLevelChangeEvent, (Action)TsSyncWorldLevelChangeEvent);
		EventSystem.Instance.Remove(EEventName.TsSyncOriginWorldLevelUpEvent, (Action)TsSyncOriginWorldLevelUpEvent);
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	public void OnBasicInfoNotify(RepeatedField<PlayerAttr> attributes)
	{
		SetWorldLevelAttributes(attributes);
	}

	public void OnPlayerAttrNotify(RepeatedField<PlayerAttr> attributes)
	{
		SetWorldLevelAttributes(attributes);
	}

	public void SetWorldLevelAttributes(RepeatedField<PlayerAttr> attributes)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		foreach (PlayerAttr attribute in attributes)
		{
			if ((int)attribute.Key == 10)
			{
				WorldLevelModel.Instance.OriginWorldLevel = attribute.Int32Value;
			}
			if ((int)attribute.Key == 11)
			{
				WorldLevelModel.Instance.CurWorldLevel = attribute.Int32Value;
			}
			if ((int)attribute.Key == 12)
			{
				WorldLevelModel.Instance.LastChangeWorldLevelTimeStamp = attribute.Int32Value;
			}
			if ((int)attribute.Key == 9)
			{
				WorldLevelModel.Instance.Sex = attribute.Int32Value;
				PersonalModel.Instance.SetSex(attribute.Int32Value);
			}
			if ((int)attribute.Key == 8)
			{
				PersonalModel.Instance.SetSignature(attribute.StringValue);
			}
			if ((int)attribute.Key == 15)
			{
				string[] array = attribute.StringValue.Split('_');
				int? starLevel = ((array.Length == 2) ? new int?(int.Parse(array[1])) : ((int?)null));
				if (!int.TryParse(array[0], out var result))
				{
					result = 0;
				}
				PersonalModel.Instance.SetDressedPlayerTitle(result, starLevel);
			}
		}
	}

	public void OnOriginWorldLevelUp()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldLevelUpView))
		{
			EventSystem.Instance.Emit(EEventName.WorldLevelUpViewRefresh);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.WorldLevelUpView);
		}
	}

	public void OpenWorldLevelInfoView()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.WorldLevelInfoView))
		{
			UiManager.Instance.OpenView(EUiViewName.WorldLevelInfoView);
		}
	}

	public void SendWorldLevelDownRequest()
	{
		WorldLevelDownRequest val = WorldLevelDownRequest.Create();
		Net.Instance.Call((ERequestMessageId)19725, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			WorldLevelDownResponse val2 = (WorldLevelDownResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WorldLevelModel.Instance.OriginWorldLevel = val2.OriginWorldLevel;
					WorldLevelModel.Instance.CurWorldLevel = val2.CurWorldLevel;
					WorldLevelModel.Instance.LastChangeWorldLevelTimeStamp = val2.WorldLevelTimeStamp;
					ScrollingTipsController.Instance.ShowTipsByText(GetLocalText("WorldLevelAdjustTo", WorldLevelModel.Instance.CurWorldLevel.ToString()));
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25272);
				}
			}
		}), 0);
	}

	public void SendWorldLevelRegainRequest()
	{
		WorldLevelRegainRequest val = WorldLevelRegainRequest.Create();
		Net.Instance.Call((ERequestMessageId)17978, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			WorldLevelRegainResponse val2 = (WorldLevelRegainResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WorldLevelModel.Instance.OriginWorldLevel = val2.OriginWorldLevel;
					WorldLevelModel.Instance.CurWorldLevel = val2.CurWorldLevel;
					WorldLevelModel.Instance.LastChangeWorldLevelTimeStamp = val2.WorldLevelTimeStamp;
					ScrollingTipsController.Instance.ShowTipsByText(GetLocalText("WorldLevelAdjustTo", WorldLevelModel.Instance.CurWorldLevel.ToString()));
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23129);
				}
			}
		}), 0);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.FunctionView && UiManager.Instance.IsViewShow(EUiViewName.WorldLevelInfoView))
		{
			UiManager.Instance.CloseView(EUiViewName.WorldLevelInfoView);
		}
	}

	private void OnBackLoginView()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldLevelInfoView))
		{
			UiManager.Instance.CloseView(EUiViewName.WorldLevelInfoView);
		}
	}

	public string GetLocalText(string textId, string param1)
	{
		string text = TextConfig.Instance.GetTextById(textId);
		TArray<string> val = new TArray<string>();
		val.Add(param1);
		if (text == null)
		{
			text = "";
		}
		return UKuroStaticLibrary.KuroFormatText(text, val);
	}

	private void OnTsResponseWorldLevelChangeInFight(bool state)
	{
		WorldLevelModel.Instance.TsFightState = state;
	}

	private void TsSyncWorldLevelChangeEvent()
	{
		EventSystem.Instance.Emit(EEventName.CurWorldLevelChange);
	}

	private void TsSyncOriginWorldLevelUpEvent()
	{
		EventSystem.Instance.Emit(EEventName.OriginWorldLevelUp);
	}

	public static WorldLevelController GetOrCreateInstance()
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
		_Instance = new WorldLevelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldLevelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
