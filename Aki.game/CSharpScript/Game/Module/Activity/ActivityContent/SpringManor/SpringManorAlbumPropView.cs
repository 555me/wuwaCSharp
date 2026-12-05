using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAlbumPropView : UiViewBase
{
	private const int DEFAULT_AUTO_CLOSE_TIME = 4000;

	private TimerHandle? AutoCloseTimer;

	public SpringManorAlbumPropView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	protected override void OnBeforeDestroy()
	{
		ClearAutoCloseTimer();
	}

	protected override void OnBeforeShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RefreshView();
		AutoCloseTimer = TimerSystem.Instance.Delay((TTimerAction)OnAutoClose, 4000f, (Stat)null, (string)null, true, 1f);
	}

	private void RefreshView()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		SpringManorAlbumPropViewOpenParam springManorAlbumPropViewOpenParam = OpenParam as SpringManorAlbumPropViewOpenParam;
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureById(springManorAlbumPropViewOpenParam.BrochureId);
		if (val.HasValue)
		{
			Brochure value = val.Value;
			switch ((EBrochureType)value.Type)
			{
			case EBrochureType.Character:
			{
				UUIText? text2 = GetText(2);
				if (text2 != null)
				{
					text2.ShowTextNew("PrefabTextItem_1493464652_Text");
				}
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_AlbumPropIcon01");
				SetTextureByPath(resourcePath2, GetTexture(1));
				break;
			}
			case EBrochureType.EasterEggBook:
			{
				UUIText? text = GetText(2);
				if (text != null)
				{
					text.ShowTextNew("PrefabTextItem_3103733560_Text");
				}
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_AlbumPropIcon00");
				SetTextureByPath(resourcePath, GetTexture(1));
				break;
			}
			}
		}
		Nullable val2 = SpringManorConfig.Instance?.GetSpringManorBookItemById(springManorAlbumPropViewOpenParam.ConfigId);
		if (!val2.HasValue)
		{
			return;
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			object obj;
			if (!val2.HasValue)
			{
				obj = null;
			}
			else
			{
				BookItem valueOrDefault = val2.GetValueOrDefault();
				obj = valueOrDefault.DescriptionTitle;
			}
			text3.ShowTextNew((string)obj);
		}
	}

	private void OnAutoClose(float _)
	{
		AutoCloseTimer = null;
		CloseMe();
	}

	private void ClearAutoCloseTimer()
	{
		TimerHandle? autoCloseTimer = AutoCloseTimer;
		if (autoCloseTimer != null && autoCloseTimer.Valid())
		{
			TimerSystem.Instance.Remove(AutoCloseTimer);
			AutoCloseTimer = null;
		}
	}

	private void OnClickButton()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SpringManorAlbumPropViewOpenParam springManorAlbumPropViewOpenParam = OpenParam as SpringManorAlbumPropViewOpenParam;
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureById(springManorAlbumPropViewOpenParam.BrochureId);
		if (val.HasValue)
		{
			SpringManorAlbumViewOpenParam springManorAlbumViewOpenParam = new SpringManorAlbumViewOpenParam();
			Brochure value = val.Value;
			springManorAlbumViewOpenParam.OpenTab = (EBrochureType)value.Type;
			SpringManorAlbumViewOpenParam param = springManorAlbumViewOpenParam;
			UiManager.Instance.OpenView(EUiViewName.SpringManorAlbumView, param);
			CloseMe();
		}
	}
}
