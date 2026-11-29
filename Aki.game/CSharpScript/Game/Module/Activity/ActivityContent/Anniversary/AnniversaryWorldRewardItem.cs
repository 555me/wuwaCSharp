using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryWorldRewardItem : GridProxyAbstract<AnniversaryWorldRewardItemData>
{
	private class EComponents
	{
		public const int BtnItem = 0;

		public const int TexBgFinished = 1;

		public const int TexRewardIcon = 2;

		public const int TexFinishedIcon = 3;

		public const int PnlFinished = 4;

		public const int TxtProgress = 5;

		public const int FxEffect = 6;
	}

	private AnniversaryWorldRewardItemData? Data;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(AnniversaryWorldRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		Data = data;
		EAnniversaryProgressRewardState valueOrDefault = Data.State.GetValueOrDefault();
		bool flag = valueOrDefault == EAnniversaryProgressRewardState.Rewarded;
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			bool flag2 = !flag;
			Nullable val = null;
			((UUIItem)texture2).SetChangeColor(flag2, ref val);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(valueOrDefault == EAnniversaryProgressRewardState.CanReceive);
		}
		SetBgTexture(valueOrDefault);
		Nullable worldProgressCurveById = AnniversaryActivityConfig.Instance.GetWorldProgressCurveById(Data.CfgId);
		if (worldProgressCurveById.HasValue)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				WorldProgressCurve value = worldProgressCurveById.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.Percent / 100);
				defaultInterpolatedStringHandler.AppendLiteral("%");
				text.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
			}
		}
	}

	private void SetBgTexture(EAnniversaryProgressRewardState state)
	{
		string text = null;
		switch (state)
		{
		case EAnniversaryProgressRewardState.Lock:
			text = UiResourceConfig.Instance.GetResourcePath("T_AnniversaryCelebrationRewardBgNor");
			break;
		case EAnniversaryProgressRewardState.CanReceive:
			text = UiResourceConfig.Instance.GetResourcePath("T_AnniversaryCelebrationRewardGetTips");
			break;
		case EAnniversaryProgressRewardState.Rewarded:
			text = UiResourceConfig.Instance.GetResourcePath("T_AnniversaaryCelebrationRewardBgFinished");
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			TrySetTextureByPath(text, GetTexture(1));
		}
	}

	private void OnClick()
	{
		if (Data != null)
		{
			ClickCallback?.Invoke(Data.CfgId);
		}
	}
}
