using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballRankItem : GridProxyAbstract<PinballRankData>
{
	private enum EComponents
	{
		RankIcon,
		TxtNum,
		TxtNone,
		TxtName,
		TxtLevel,
		TxtTime,
		PhiPlaylist,
		Empty,
		RankRoleHead
	}

	private GenericLayout<PinballRankRoleHeadItem, PinballRankRoleHeadData>? FormationLayout;

	private const int TOP_RANK_COUNT = 3;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
		Func<PinballRankRoleHeadItem> gridProxyCreateFunction = CreateRoleHeadItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		FormationLayout = new GenericLayout<PinballRankRoleHeadItem, PinballRankRoleHeadData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(PinballRankData data, bool isSelected, int gridIndex)
	{
		int rank = gridIndex + 1;
		if (data.HasData)
		{
			RefreshRankDisplay(rank);
		}
		else
		{
			UUITexture? texture = GetTexture(0);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			UUIText? text = GetText(1);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		RefreshPlayerInfo(data);
		RefreshFormationList(data);
	}

	private void RefreshRankDisplay(int rank)
	{
		UUITexture texture = GetTexture(0);
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		if (rank <= 3)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			if (texture == null)
			{
				return;
			}
			string topRankIconPath = GetTopRankIconPath(rank);
			if (!string.IsNullOrEmpty(topRankIconPath))
			{
				SetTextureByPath(topRankIconPath, texture);
				return;
			}
			((UUIItem)texture).SetUIActive(false);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text != null)
			{
				text.SetText(rank.ToString(), true);
			}
		}
		else
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			if (text != null)
			{
				text.SetText(rank.ToString(), true);
			}
		}
	}

	private string? GetTopRankIconPath(int rank)
	{
		string text = default;
		if (!ListExtensions.TryGetValue<string>((IReadOnlyList<string>)PinballDefine.pinballRankTopIconResourceKeys, rank, ref text))
		{
			return null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				return resourcePath;
			}
		}
		return null;
	}

	private void RefreshPlayerInfo(PinballRankData data)
	{
		if (data.HasData)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				text3.SetText(data.Name, true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "Pinball_Level_TowerLevelInfo", new _003C_003Ez__ReadOnlySingleElementList<object>(data.TowerLevel));
			string timeDataFormatWithHour = TimeUtil.Instance.GetTimeDataFormatWithHour(data.CostTime);
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				text4.SetText(timeDataFormatWithHour, true);
			}
			return;
		}
		UUIText? text5 = GetText(3);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(true);
		}
		UUIText? text6 = GetText(2);
		if (text6 != null)
		{
			((UUIItem)text6).SetUIActive(true);
		}
		UUIText? text7 = GetText(3);
		if (text7 != null)
		{
			text7.SetText(data.Name, true);
		}
		UUIText? text8 = GetText(4);
		if (text8 != null)
		{
			text8.SetText("", true);
		}
		UUIText? text9 = GetText(5);
		if (text9 != null)
		{
			text9.SetText("", true);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIText? text10 = GetText(1);
		if (text10 != null)
		{
			((UUIItem)text10).SetUIActive(false);
		}
	}

	private void RefreshFormationList(PinballRankData data)
	{
		List<(int, int)> formation = data.Formation;
		if (formation != null && formation.Count > 0)
		{
			GenericLayout<PinballRankRoleHeadItem, PinballRankRoleHeadData>? formationLayout = FormationLayout;
			if (formationLayout != null)
			{
				UUIItem? rootUiItem = formationLayout.GetRootUiItem();
				if (rootUiItem != null)
				{
					rootUiItem.SetUIActive(true);
				}
			}
			UUIText? text = GetText(7);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			List<PinballRankRoleHeadData> list = new List<PinballRankRoleHeadData>();
			foreach (var item in formation)
			{
				PinballRankRoleHeadData pinballRankRoleHeadData = new PinballRankRoleHeadData();
				(pinballRankRoleHeadData.RoleId, pinballRankRoleHeadData.Level) = item;
				list.Add(pinballRankRoleHeadData);
			}
			FormationLayout?.RefreshByData(list);
			return;
		}
		GenericLayout<PinballRankRoleHeadItem, PinballRankRoleHeadData>? formationLayout2 = FormationLayout;
		if (formationLayout2 != null)
		{
			UUIItem? rootUiItem2 = formationLayout2.GetRootUiItem();
			if (rootUiItem2 != null)
			{
				rootUiItem2.SetUIActive(false);
			}
		}
		if (data.IsMyRank && !data.HasData)
		{
			UUIText? text2 = GetText(7);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
		}
		else
		{
			UUIText? text3 = GetText(7);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
		}
	}

	private PinballRankRoleHeadItem CreateRoleHeadItem()
	{
		return new PinballRankRoleHeadItem();
	}
}
