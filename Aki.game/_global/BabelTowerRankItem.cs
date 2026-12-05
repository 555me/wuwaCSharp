using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerRankItem : GridProxyAbstract<BabelTowerRankItemData>
{
	private enum EComponents
	{
		UnlockItem,
		LockItem,
		RankNumTexture,
		RankNorTexture,
		RankNumText,
		AvatarTexture,
		PlayerNameText,
		TitlesComItem,
		RoleListHLayout,
		ItemBase,
		TxtNumText,
		TxtTimeText,
		AvatarBtn
	}

	private const int MAX_ROLE_COUNT = 3;

	private GenericLayout<RoleGridProxy, RoleData>? RoleLayout;

	private PlayerTitleItem? TitleItem;

	private BabelTowerRankItemData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickAvatarBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(8);
		Func<RoleGridProxy> gridProxyCreateFunction = () => new RoleGridProxy();
		UUIItem? item = GetItem(9);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		RoleLayout = new GenericLayout<RoleGridProxy, RoleData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		TitleItem = new PlayerTitleItem();
		TitleItem.CreateThenShowByActor(((UActorComponent)GetItem(7)).GetOwner());
	}

	public override void Refresh(BabelTowerRankItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		int rank = gridIndex + 1;
		if (data.HasData)
		{
			RefreshRankDisplay(rank);
			RefreshPlayerInfo(data);
			RefreshRoleList(data);
			bool selfInteractive = !data.IsMyRank && data.ShowName;
			UUIButtonComponent? button = GetButton(12);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
			}
		}
		else
		{
			ShowLockState();
		}
	}

	public void ShowLockState()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	private void RefreshRankDisplay(int rank)
	{
		UUITexture texture = GetTexture(2);
		UUITexture texture2 = GetTexture(3);
		UUIText text = GetText(4);
		if (rank <= 3)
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
			if (text != null)
			{
				text.SetText(rank.ToString(), true);
			}
			SetRankTextOutline(text, rank);
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			LoadTopRankDecoration(rank, texture);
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
			if (text != null)
			{
				text.SetText(rank.ToString(), true);
			}
			UUIItem? item3 = GetItem(0);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(1);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			SetRankTextOutline(text, rank);
		}
	}

	private void SetRankTextOutline(UUIText? text, int rank)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (text != null)
		{
			text.SetFontOutlineColor(FColor.FromHex(rank switch
			{
				1 => "#cb9c38", 
				2 => "#727794", 
				3 => "#8b7368", 
				_ => "#696969", 
			}));
		}
	}

	private void LoadTopRankDecoration(int rank, UUITexture? texture)
	{
		if (texture == null)
		{
			return;
		}
		string text = ((rank >= 0 && rank < BabelTowerDefine.babelTowerRankDecoPath.Count) ? BabelTowerDefine.babelTowerRankDecoPath[rank] : null);
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = UiResourceConfig.Instance?.GetResourcePath(text);
			if (!string.IsNullOrEmpty(text2))
			{
				SetTextureByPath(text2, texture);
				return;
			}
		}
		((UUIItem)texture).SetUIActive(false);
	}

	private void RefreshPlayerInfo(BabelTowerRankItemData data)
	{
		if (data.HasData)
		{
			UUIText text = GetText(6);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (!data.ShowName)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "BabelRanking_Anonymous");
			}
			else if (text != null)
			{
				text.SetText(data.Name, true);
			}
			RefreshHeadIcon(data.HeadId, data.ShowName);
			RefreshTitle(data);
			UUIText? text2 = GetText(10);
			if (text2 != null)
			{
				text2.SetText(data.PassStar.ToString(), true);
			}
			string timeDataFormatWithHour = TimeUtil.Instance.GetTimeDataFormatWithHour(data.PassTime);
			UUIText? text3 = GetText(11);
			if (text3 != null)
			{
				text3.SetText(timeDataFormatWithHour, true);
			}
		}
	}

	private void RefreshTitle(BabelTowerRankItemData data)
	{
		if (TitleItem != null)
		{
			if (data.ShowName && data.TitleId > 0)
			{
				int? sex = PersonalModel.Instance?.GetSex();
				TitleItem.Refresh(data.TitleId, data.TitleStarLevel, sex);
			}
			else
			{
				TitleItem.SetUiActive(visibility: false);
			}
		}
	}

	private void RefreshHeadIcon(int headId, bool bShowName = true)
	{
		UUITexture headTexture = GetTexture(5);
		if (headTexture == null)
		{
			return;
		}
		if (!bShowName)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconRoleHeadCircle256_2031_UI");
			SetTextureShowUntilLoaded(resourcePath, headTexture);
		}
		else if (headId > 0)
		{
			PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(headId, needLog: false);
			if (playerHeadData != null)
			{
				((UUIItem)headTexture).SetUIActive(false);
				SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), headTexture, null, (bool _) =>
				{
					((UUIItem)headTexture).SetUIActive(true);
				});
			}
		}
		else
		{
			((UUIItem)headTexture).SetUIActive(false);
		}
	}

	private void RefreshRoleList(BabelTowerRankItemData data)
	{
		if (!data.ShowRoleList)
		{
			RoleLayout?.SetActive(bActive: false);
			return;
		}
		RoleLayout?.SetActive(bActive: true);
		List<int> list = data.RoleIdList ?? new List<int>();
		List<int> list2 = data.RoleLevelList ?? new List<int>();
		List<RoleData> list3 = new List<RoleData>();
		for (int i = 0; i < 3; i++)
		{
			if (i < list.Count)
			{
				list3.Add(new RoleData
				{
					RoleId = list[i],
					RoleLevel = ((i < list2.Count) ? list2[i] : 0)
				});
			}
			else
			{
				list3.Add(new RoleData
				{
					RoleId = 0,
					RoleLevel = 0
				});
			}
		}
		if (RoleLayout != null)
		{
			RoleLayout.RefreshByData(list3);
		}
	}

	private void OnClickAvatarBtn()
	{
		if (CurrentData != null && CurrentData.ShowName && CurrentData.PlayerId > 0)
		{
			FriendModel instance = FriendModel.Instance;
			if (instance.IsMyFriend(CurrentData.PlayerId))
			{
				instance.SelectedPlayerId = CurrentData.PlayerId;
				instance.ShowingView = EUiViewName.FriendView;
				instance.FilterState = EFriendFilter.FriendList;
				UiManager.Instance.OpenView(EUiViewName.FriendProcessView);
			}
		}
	}
}
