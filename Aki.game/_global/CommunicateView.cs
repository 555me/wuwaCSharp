using System;
using System.Collections.Generic;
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

	private int ConfigCloseTime;

	private float RemainStayTime;

	private bool CountDownTrigger;

	private int CommunicateId;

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
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(4);
		text.SetRichText(true);
		((UUIItem)text).SetHeight(100f);
		LguiUtil.Instance.SetLocalText(text, "QuestCommunicateConnect");
		ConfigCloseTime = ConfigCommonParamById.GetIntConfig("CommunicateViewCloseTime").Value;
		RemainStayTime = ConfigCloseTime;
		CountDownItem = new GuideCountDownItem(ConfigCloseTime);
		CountDownItem.Init(GetItem(0));
		CommunicateId = (OpenParam as int?).GetValueOrDefault();
		if (CommunicateId == 0)
		{
			return;
		}
		Nullable config = ConfigCommunicateById.GetConfig(CommunicateId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)104, (ELogAuthor)19, "找不到通讯配置", new ReadOnlySpan<(string, object)>(("communicateId", (object)CommunicateId)));
			return;
		}
		Communicate value = config.Value;
		Nullable config2 = ConfigSpeakerById.GetConfig(value.Talker, true);
		if (!config2.HasValue)
		{
			Log instance = Log.Instance;
			value = config.Value;
			(string, object) reference = ("talkerId", value.Talker);
			instance.Error((ELogModule)104, (ELogAuthor)19, "找不到通讯对话人配置", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			SetCallContent(config2.Value);
			SetHeadTexture(config2.Value);
		}
	}

	private void SetCallContent(Speaker speaker)
	{
		string textById = TextConfig.Instance.GetTextById("QuestCommunicateRequest");
		UUIText? text = GetText(1);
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
		if (RootItem.bIsUIActive)
		{
			if (RemainStayTime <= 0f && !CountDownTrigger)
			{
				CountDownTrigger = true;
				CloseView();
			}
			else
			{
				RemainStayTime -= delta;
				CountDownItem.OnDurationChange(RemainStayTime);
			}
		}
	}

	private void ReceiveCommunicate()
	{
		CloseView((bool success) =>
		{
			EventSystem.Instance.Emit(EEventName.CommunicateFinished, CommunicateId);
		});
	}

	private void CloseView(Action<bool>? closeCallback = null)
	{
		CloseMe(closeCallback);
	}
}
