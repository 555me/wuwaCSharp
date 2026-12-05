using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRankItem : GridProxyAbstract<MotorFightRankData>
{
	private class EComponent
	{
		public const int TextureBgLight = 0;

		public const int TextureBg = 1;

		public const int ArtTextRankNum = 2;

		public const int TextureRole = 3;

		public const int TextPlayerName = 4;

		public const int TextScore = 5;

		public const int ScrollLayoutItem = 6;

		public const int ItemBase = 7;

		public const int BtnGoto = 8;

		public const int TextEmpty = 9;

		public const int TextureRoleShadow = 10;
	}

	private MotorFightRankData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnGotoBtnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(MotorFightRankData data, bool isSelected, int gridIndex)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (gridIndex != -1 && gridIndex < 3)
		{
			SetTextureByPath(MotorFightRankItemStatic.rankLightBgList[gridIndex], GetTexture(0));
			SetTextureByPath(MotorFightRankItemStatic.rankBgList[gridIndex], GetTexture(1));
			UUIArtText? artText = GetArtText(2);
			if (artText != null)
			{
				((UUIItem)artText).SetColor(FColor.FromHex(MotorFightRankItemStatic.rankNumberColor[gridIndex]));
			}
		}
		else
		{
			UUITexture? texture = GetTexture(0);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			SetTextureByPath(MotorFightRankItemStatic.rankBgList[3], GetTexture(1));
			UUIArtText? artText2 = GetArtText(2);
			if (artText2 != null)
			{
				((UUIItem)artText2).SetColor(FColor.FromHex(MotorFightRankItemStatic.rankNumberColor[3]));
			}
		}
		SetTextureByPath(data.TexturePath, GetTexture(3));
		SetTextureByPath(data.TexturePath, GetTexture(10));
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(data.Name, true);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(data.Score.ToString(), true);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.HasData);
		}
		if (!data.HasData)
		{
			UUIArtText? artText3 = GetArtText(2);
			if (artText3 != null)
			{
				artText3.SetText("--");
			}
			((ULGUIBehaviour)GetScrollViewWithScrollbar(6)).RootUIComp.Get().SetUIActive(false);
			UUIText? text3 = GetText(9);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "MotorFightGame_RankingInfo_01");
			return;
		}
		int num = gridIndex + 1;
		UUIArtText? artText4 = GetArtText(2);
		if (artText4 != null)
		{
			artText4.SetText((num / 10 < 1) ? $"0{num}" : $"{num}");
		}
		new GenericScrollViewNew<MotorFightItemSmallGrid, MotorFightItemData>(GetScrollViewWithScrollbar(6), CreateItem).RefreshByData(data.ItemList);
		UUIText? text4 = GetText(9);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(data.ItemList.Count == 0);
		}
	}

	private MotorFightItemSmallGrid CreateItem()
	{
		return new MotorFightItemSmallGrid();
	}

	private void OnGotoBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightRankDetailView, Data);
	}
}
