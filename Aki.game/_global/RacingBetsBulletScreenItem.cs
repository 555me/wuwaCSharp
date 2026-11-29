using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsBulletScreenItem : UiPanelBase
{
	private enum EComponent
	{
		BulletIcon,
		BulletText,
		BulletBigIcon,
		FrameItem,
		TextBulletItem
	}

	private Nullable BulletConfig;

	private bool IsShowFrame;

	public List<int> OccupiedTracks = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISizeControlByOther)),
			(4, typeof(UUIItem))
		};
	}

	public void RefreshUi(int bulletScreenId, bool isShowFrame)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		BulletConfig = RacingBetsConfig.Instance.GetRacingBetsBulletScreen(bulletScreenId);
		if (!BulletConfig.HasValue)
		{
			return;
		}
		IsShowFrame = isShowFrame;
		UUITexture texture = GetTexture(0);
		UUITexture texture2 = GetTexture(2);
		UUIText text = GetText(1);
		RacingBetsBulletScreen value = BulletConfig.Value;
		if (value.Type == 1)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (texture2 != null)
			{
				value = BulletConfig.Value;
				SetTextureShowUntilLoaded(value.Icon, texture2);
			}
		}
		else
		{
			value = BulletConfig.Value;
			if (value.Type == 2)
			{
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
				}
				if (texture2 != null)
				{
					((UUIItem)texture2).SetUIActive(false);
				}
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				UUIItem? item2 = GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
				DangoManager instance = DangoManager.Instance;
				value = BulletConfig.Value;
				DangoData dangoData = instance.GetDangoData(value.DangoId);
				if (texture != null)
				{
					Dango value2 = dangoData.DangoConfig.Value;
					SetTextureShowUntilLoaded(value2.IconSmall, texture);
				}
				if (text != null)
				{
					value = BulletConfig.Value;
					text.ShowTextNew(value.Name);
				}
			}
			else
			{
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(false);
				}
				if (texture2 != null)
				{
					((UUIItem)texture2).SetUIActive(false);
				}
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				UUIItem? item3 = GetItem(4);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
				if (text != null)
				{
					value = BulletConfig.Value;
					text.ShowTextNew(value.Name);
				}
			}
		}
		UUISizeControlByOther? uiSizeControlByOther = GetUiSizeControlByOther(3);
		if (uiSizeControlByOther != null)
		{
			UUIItem val = ((ULGUIBehaviour)uiSizeControlByOther).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isShowFrame);
			}
		}
	}

	public float GetBulletScreenItemWidth()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		RacingBetsBulletScreen value = BulletConfig.Value;
		if (value.Type == 1)
		{
			UUITexture? texture = GetTexture(2);
			num = ((texture != null) ? ((UUIItem)texture).GetWidth() : 0f) + 200f;
		}
		else
		{
			value = BulletConfig.Value;
			if (value.Type == 2)
			{
				UUIText? text = GetText(1);
				Nullable val = ((text != null) ? new Nullable(text.GetTextRenderSize()) : ((Nullable)null));
				UUITexture? texture2 = GetTexture(0);
				float num2 = ((texture2 != null) ? ((UUIItem)texture2).GetWidth() : 0f);
				num = (val?.X ?? 0f) + num2;
			}
			else
			{
				UUIText? text2 = GetText(1);
				num = ((text2 != null) ? new Nullable(text2.GetTextRenderSize()) : ((Nullable)null))?.X ?? 0f;
			}
		}
		if (IsShowFrame)
		{
			UUISizeControlByOther uiSizeControlByOther = GetUiSizeControlByOther(3);
			if (uiSizeControlByOther != null)
			{
				return num + uiSizeControlByOther.AdditionalWidth / 2f;
			}
		}
		return num;
	}

	public float GetBulletScreenItemHeight()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(0);
		float num = ((texture != null) ? ((UUIItem)texture).GetHeight() : 0f);
		RacingBetsBulletScreen value = BulletConfig.Value;
		if (value.Type == 1)
		{
			UUITexture? texture2 = GetTexture(2);
			num = ((texture2 != null) ? ((UUIItem)texture2).GetHeight() : 0f);
		}
		if (IsShowFrame)
		{
			UUISizeControlByOther uiSizeControlByOther = GetUiSizeControlByOther(3);
			if (uiSizeControlByOther != null)
			{
				return num + uiSizeControlByOther.AdditionalHeight;
			}
		}
		return num;
	}

	public void MoveLeft(float delta)
	{
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAnchorOffsetX(rootItem.GetAnchorOffsetX() - delta);
		}
	}
}
