using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MarqueeView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EMarqueeChildCom
	{
		public const int Text = 0;

		public const int Container = 1;

		public const int Icon = 2;
	}

	private const int TARGETPOSITIONOFFSET = 10;

	private int InitOffsetX;

	private UUIText? Text;

	private UUIItem? TextContainer;

	private UUISprite? Icon;

	private int CurOffsetX;

	private double? PerVisibleTime;

	private int Speed;

	private MarqueeData? CurrentMarqueeData;

	private bool CurrentShowState = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnChangeLanguage);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnChangeLanguage));
	}

	private void OnChangeLanguage(string oldLang, string newLang)
	{
		if (MarqueeModel.Instance.CurMarquee != null)
		{
			MarqueeModel.Instance.CurMarquee.RefreshContent();
			RefreshText(MarqueeModel.Instance.CurMarquee);
		}
	}

	protected override void OnStart()
	{
		MarqueeData marqueeData = MarqueeModel.Instance.PeekMarqueeData();
		if (marqueeData != null)
		{
			MarqueeModel.Instance.CurMarquee = marqueeData;
			TextContainer = GetItem(1);
			Text = GetText(0);
			RefreshText(marqueeData);
			Icon = GetSprite(2);
			InitOffsetX = (int)(TextContainer.GetWidth() / 2f + ((UUIItem)Icon).GetWidth());
			CurOffsetX = InitOffsetX;
			((UUIItem)Text).SetAnchorOffsetX((float)CurOffsetX);
			Speed = ConfigCommonParamById.GetIntConfig("marquee_speed").Value;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		MarqueeData curMarquee = MarqueeModel.Instance.CurMarquee;
		if (curMarquee == null || !MarqueeController.Instance.CheckCurMarqueeValid(curMarquee))
		{
			MarqueeController.Instance.CloseMarqueeView();
			return;
		}
		if (!curMarquee.UseLocalTextKey && curMarquee.Content != CurrentMarqueeData?.Content)
		{
			RefreshText(curMarquee);
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		MarqueeData nextMarquee = MarqueeModel.Instance.GetNextMarquee();
		if (nextMarquee != null && nextMarquee.BeginTime <= serverTime)
		{
			Log.Instance.Info((ELogModule)111, (ELogAuthor)8, "下一条跑马灯到播放时间", default(ReadOnlySpan<(string, object)>));
			MarqueeController.Instance.CloseMarqueeView();
			return;
		}
		if ((float)CurOffsetX < (float)InitOffsetX - TextContainer.GetWidth() - (((UUIItem)Text).GetWidth() + ((UUIItem)Icon).GetWidth()) - 10f)
		{
			if (!PerVisibleTime.HasValue)
			{
				PerVisibleTime = serverTime;
			}
			if (!(serverTime > PerVisibleTime + (double)curMarquee.ScrollInterval))
			{
				if (CurrentShowState)
				{
					UUIItem? rootItem = RootItem;
					if (rootItem != null)
					{
						rootItem.SetUIActive(false);
					}
					CurrentShowState = false;
				}
				return;
			}
			CurOffsetX = InitOffsetX;
			((UUIItem)Text).SetAnchorOffsetX((float)CurOffsetX);
			MarqueeModel.Instance.UpdateMarqueeStorageDataByDate(curMarquee);
			PerVisibleTime = null;
			if (!CurrentShowState)
			{
				UUIItem? rootItem2 = RootItem;
				if (rootItem2 != null)
				{
					rootItem2.SetUIActive(true);
				}
				CurrentShowState = true;
			}
		}
		CurOffsetX -= Speed;
		((UUIItem)Text).SetAnchorOffsetX((float)CurOffsetX);
	}

	private void RefreshText(MarqueeData data)
	{
		CurrentMarqueeData = data;
		if (data.UseLocalTextKey)
		{
			LguiUtil.Instance.SetLocalTextNew(Text, data.LocalTextKey);
			return;
		}
		string text = data.Content.Replace("\r\n", " ");
		if (text.Contains("{EndTime}"))
		{
			int num = (int)Math.Ceiling(MarqueeModel.Instance.GetMarqueeDataLeftTime(data) / 60.0);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("ShopMinuteText"), (string)null);
			localTextNew = localTextNew.Replace("{0}", num.ToString());
			text = text.Replace("{EndTime}", localTextNew);
		}
		Text.SetText(text, true);
	}
}
