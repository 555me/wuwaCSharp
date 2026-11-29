using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsTextBulletScreenItem : GridProxyAbstract<RacingBetsBulletScreen>
{
	private enum EComponent
	{
		Button,
		Icon,
		Text,
		NormalIcon
	}

	private RacingBetsBulletScreen Data;

	private Action<RacingBetsBulletScreen>? ClickBulletScreenCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(0, typeof(UUIButtonComponent)),
			(3, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBulletScreenButton)) };
	}

	public override void Refresh(RacingBetsBulletScreen data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(data.Name);
		}
		if (data.Type == 2)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			DangoData dangoData = DangoManager.Instance.GetDangoData(data.DangoId);
			Dango value = dangoData.DangoConfig.Value;
			SetTextureShowUntilLoaded(value.IconSmall, GetTexture(1));
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(1);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUISprite? sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(true);
			}
		}
	}

	public void BindClickBulletScreenCallBack(Action<RacingBetsBulletScreen> callBack)
	{
		ClickBulletScreenCallBack = callBack;
	}

	private void OnClickBulletScreenButton()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ClickBulletScreenCallBack?.Invoke(Data);
	}
}
