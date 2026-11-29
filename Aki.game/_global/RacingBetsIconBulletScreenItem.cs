using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsIconBulletScreenItem : GridProxyAbstract<RacingBetsBulletScreen>
{
	private enum EComponent
	{
		Button,
		Icon
	}

	private RacingBetsBulletScreen Data;

	private Action<RacingBetsBulletScreen>? ClickBulletScreenCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUITexture)),
			(0, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBulletScreenButton)) };
	}

	public override void Refresh(RacingBetsBulletScreen data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetTextureShowUntilLoaded(data.Icon, GetTexture(1));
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
