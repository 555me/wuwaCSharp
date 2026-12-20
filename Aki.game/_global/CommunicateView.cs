using System;
using System.Collections.Generic;
using System.Globalization;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommunicateView : UiTickViewBase
{
	private static class EChildComponent
	{
		public const int CountDownItem = 0;

		public const int CallContentText = 1;

		public const int HeadTexture = 2;

		public const int ConnectItem = 3;

		public const int ConnectText = 4;

		public const int ReceiveBtn = 5;

		public const int CountDownParent = 6;
	}

	private GuideCountDownItem? CountDownItem;

	private float ConfigCloseTime;

	private float RemainStayTime;

	private bool CountDownTrigger;

	private int CommunicateId;

	private bool IsAutoAnswer;

	private const string AutoAnswerTimeKey = "Telecom.AutoAnswerTime";

	public CommunicateView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(ReceiveCommunicate)) };
	}

	protected override void OnStart()
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		CommunicateViewOpenParam communicateViewOpenParam = (CommunicateViewOpenParam)OpenParam;
		CommunicateId = communicateViewOpenParam.CommunicateId;
		IsAutoAnswer = communicateViewOpenParam.IsAutoAnswer;
		UUIText text = GetText(4);
		text.SetRichText(true);
		((UUIItem)text).SetHeight(100f);
		if (IsAutoAnswer)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MechaCallTips_01");
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
			ConfigCloseTime = GetAutoAnswerTime();
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text, "QuestCommunicateConnect");
			ConfigCloseTime = ConfigCommonParamById.GetIntConfig("CommunicateViewCloseTime").Value;
		}
		RemainStayTime = ConfigCloseTime;
		CountDownItem = new GuideCountDownItem(ConfigCloseTime);
		CountDownItem.Init(GetItem(0));
		if (CommunicateId == 0)
		{
			return;
		}
		Nullable config = ConfigCommunicateById.GetConfig(CommunicateId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "找不到通讯配置", new ReadOnlySpan<(string, object)>(("communicateId", (object)CommunicateId)));
			return;
		}
		Communicate value = config.Value;
		Nullable config2 = ConfigSpeakerById.GetConfig(value.Talker, true);
		if (!config2.HasValue)
		{
			Log instance = Log.Instance;
			value = config.Value;
			(string, object) reference = ("talkerId", value.Talker);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到通讯对话人配置", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			SetCallContent(config2.Value);
			SetHeadTexture(config2.Value);
		}
	}

	private float GetAutoAnswerTime()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		GlobalConfigFromCsv value = ConfigGlobalConfigFromCsvByName.GetConfig("Telecom.AutoAnswerTime", true).Value;
		return float.Parse(value.Value, CultureInfo.InvariantCulture) * 1000f;
	}

	private void SetCallContent(Speaker speaker)
	{
		string textById = TextConfig.Instance.GetTextById("QuestCommunicateRequest");
		UUIText? text = GetText(1);
		text.SetGameRichText(true);
		string configTextByTable = PublicUtil.Instance.GetConfigTextByTable(ETableText.SpeakerName, speaker.Id);
		text.SetText("【" + configTextByTable + "】" + textById, true);
	}

	private void SetHeadTexture(Speaker speaker)
	{
		UUITexture texture = GetTexture(2);
		SetTextureByPath(speaker.HeadIconAsset, texture);
	}

	protected override void OnTick(float delta)
	{
		if ((IsAutoAnswer && (CountDownTrigger || ClosePromise != null || !IsShowOrShowing || WaitToDestroy || IsDestroyByClear)) || !RootItem.bIsUIActive)
		{
			return;
		}
		if (RemainStayTime <= 0f && !CountDownTrigger)
		{
			CountDownTrigger = true;
			if (IsAutoAnswer)
			{
				CloseView((bool success) =>
				{
					EventSystem.Instance.Emit(EEventName.CommunicateFinished, CommunicateId);
				});
			}
			else
			{
				CloseView();
			}
		}
		else
		{
			RemainStayTime -= delta;
			CountDownItem.OnDurationChange(RemainStayTime);
		}
	}

	private void ReceiveCommunicate()
	{
		if (!IsAutoAnswer)
		{
			CloseView((bool success) =>
			{
				EventSystem.Instance.Emit(EEventName.CommunicateFinished, CommunicateId);
			});
		}
	}

	private void CloseView(Action<bool>? closeCallback = null)
	{
		CloseMe(closeCallback);
	}
}
