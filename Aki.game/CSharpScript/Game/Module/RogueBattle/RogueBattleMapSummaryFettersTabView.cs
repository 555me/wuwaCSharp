using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapSummaryFettersTabView : UiTabViewBase
{
	private GenericScrollViewNew<RogueBattleMapFetterTabItem, IRogueBattleMapFetterTabInfo>? TabScrollView;

	private GenericLayout<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo>? MemberLayout;

	private GenericLayout<RogueBattleMapFetterInfoItem, IRogueBattleMapFetterInfo>? FetterLayout;

	private GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>? StarLvLayout;

	private List<IRogueBattleMapFetterTabInfo> DataList = new List<IRogueBattleMapFetterTabInfo>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(14, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIVerticalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(15, typeof(UUIHorizontalLayout)),
			(16, typeof(UUIItem))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryBondUpdate, (Delegate)new Action<int>(OnRefreshBond));
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryFettersSubTabUpdate, (Action)OnTabDataReady);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryBondUpdate, (Delegate)new Action<int>(OnRefreshBond));
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryFettersSubTabUpdate, (Action)OnTabDataReady);
	}

	protected override void OnStart()
	{
		TabScrollView = new GenericScrollViewNew<RogueBattleMapFetterTabItem, IRogueBattleMapFetterTabInfo>(GetScrollViewWithScrollbar(0), InitTabItem);
		MemberLayout = new GenericLayout<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo>((UUILayoutBase)(object)GetHorizontalLayout(8), InitMember);
		FetterLayout = new GenericLayout<RogueBattleMapFetterInfoItem, IRogueBattleMapFetterInfo>((UUILayoutBase)(object)GetVerticalLayout(10), InitFetter);
		StarLvLayout = new GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>((UUILayoutBase)(object)GetHorizontalLayout(15), InitStarLv);
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshTabScroll();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Start");
	}

	protected override void OnBeforeDestroy()
	{
		TabScrollView = null;
		MemberLayout = null;
		FetterLayout = null;
	}

	private RogueBattleMapFetterTabItem InitTabItem()
	{
		return new RogueBattleMapFetterTabItem();
	}

	private RogueBattleMapRoleLayoutGrid InitMember()
	{
		return new RogueBattleMapRoleLayoutGrid();
	}

	private RogueBattleMapFetterInfoItem InitFetter()
	{
		return new RogueBattleMapFetterInfoItem();
	}

	private MapRogueFetterStarLvItem InitStarLv()
	{
		return new MapRogueFetterStarLvItem();
	}

	private void OnRefreshBond(int bondId)
	{
		if (!UiViewSequence.HasSequenceNameInPlaying("Start"))
		{
			if (UiViewSequence.HasSequenceNameInPlaying("Switch"))
			{
				UiViewSequence.ReplaySequence("Switch");
			}
			else
			{
				UiViewSequence.PlaySequence("Switch");
			}
		}
		RefreshTxt(bondId);
		RefreshRole(bondId);
		RefreshDetail(bondId);
	}

	private void RefreshTabScroll()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResBond> allRogueResBond = RogueBattleConfig.Instance.GetAllRogueResBond();
		IReadOnlyList<RogueResSynergyType> allRogueResBondType = RogueBattleConfig.Instance.GetAllRogueResBondType();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (RogueResSynergyType item2 in allRogueResBondType)
		{
			RogueResSynergyType current = item2;
			dictionary[current.Id] = new List<int>();
		}
		foreach (RogueResBond item3 in allRogueResBond)
		{
			RogueResBond current2 = item3;
			RogueResBond value = RogueBattleConfig.Instance.GetRogueResBond(current2.Id).Value;
			int rarity = value.Rarity;
			if (!dictionary.TryGetValue(rarity, out var value2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("bondId", value.Id);
				buffer[1] = ("type", rarity);
				instance.Error((ELogModule)221, (ELogAuthor)78, "常驻肉鸽缺少羁绊类型", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value2.Add(value.Id);
			}
		}
		List<IRogueBattleMapFetterTabInfo> list = new List<IRogueBattleMapFetterTabInfo>();
		foreach (RogueResSynergyType item4 in allRogueResBondType)
		{
			RogueResSynergyType current3 = item4;
			if (dictionary.TryGetValue(current3.Id, out var value3) && value3.Count != 0)
			{
				List<int> list2 = new List<int>(value3);
				list2.Sort((int a, int b) =>
				{
					RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(a);
					RoleBondInfo roleBondDataById2 = RogueBattleModel.Instance.GetRoleBondDataById(b);
					int result = ((roleBondDataById.Level == roleBondDataById2.Level) ? ((roleBondDataById.CurStar == roleBondDataById2.CurStar) ? (roleBondDataById.ConfigId - roleBondDataById2.ConfigId) : (roleBondDataById2.CurStar - roleBondDataById.CurStar)) : (roleBondDataById2.Level - roleBondDataById.Level));
					return result;
				});
				if (RogueBattleModel.Instance.CurrentMapSummaryBond == 0 && list2.Count > 0)
				{
					RogueBattleModel.Instance.CurrentMapSummaryBond = list2[0];
				}
				RogueBattleMapFetterTabInfo item = new RogueBattleMapFetterTabInfo
				{
					IsSelected = value3.Contains(RogueBattleModel.Instance.CurrentMapSummaryBond),
					Config = list2
				};
				list.Add(item);
			}
		}
		DataList = list;
		TabScrollView.RefreshByData(list, () =>
		{
			EventSystem.Instance.Emit(EEventName.RogueResMapSummaryBondUpdate, RogueBattleModel.Instance.CurrentMapSummaryBond);
		});
	}

	private void RefreshTxt(int bondId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(bondId);
		RoleBondInfo roleBondDataById2 = RogueBattleModel.Instance.GetRoleBondDataById(bondId);
		RogueResBondLv value = RogueBattleConfig.Instance.GetBondLvConfigByLv(roleBondDataById.Level).Value;
		if (roleBondDataById2 == null)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)78, "未找到羁绊", new ReadOnlySpan<(string, object)>(("bondId", (object)bondId)));
			return;
		}
		FColor color = FColor.FromHex(value.LvColor);
		((UUIItem)GetText(6)).SetColor(color);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "RogueResSynergyLV", new _003C_003Ez__ReadOnlySingleElementList<object>(roleBondDataById2.Level));
		GetText(14).SetText($"{roleBondDataById2.CurStar}", true);
		RogueResBond value2 = RogueBattleConfig.Instance.GetRogueResBond(bondId).Value;
		((UUIItem)GetText(5)).SetColor(color);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value2.Name);
		SetTextureByPath(value2.Icon, GetTexture(4));
		SetTextureByPath(value2.Icon, GetTexture(3));
	}

	private void RefreshRole(int bondId)
	{
		List<IRogueBattleMapRoleGridInfo> roleListByBond = RogueBattleModel.Instance.GetRoleListByBond(bondId);
		MemberLayout?.RefreshByData(roleListByBond);
	}

	private void RefreshDetail(int bondId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(bondId);
		RogueResBond value = RogueBattleConfig.Instance.GetRogueResBond(bondId).Value;
		List<IRogueBattleMapFetterInfo> list = new List<IRogueBattleMapFetterInfo>();
		List<IFetterStarLvData> list2 = new List<IFetterStarLvData>();
		List<DicIntInt> list3 = new List<DicIntInt>(value.StarMapIter());
		list3.Sort((DicIntInt a, DicIntInt b) => a.Key - b.Key);
		if (list3.Count > 0)
		{
			DicIntInt val = list3[list3.Count - 1];
			int key = val.Key;
			foreach (DicIntInt item3 in list3)
			{
				DicIntInt current = item3;
				int key2 = current.Key;
				int value2 = current.Value;
				FetterStarLvData item = new FetterStarLvData
				{
					StageLv = key2,
					StageStarLv = value2,
					CurrentLv = roleBondDataById.Level,
					MaxLv = key
				};
				list2.Add(item);
				RogueBattleMapFetterInfo item2 = new RogueBattleMapFetterInfo
				{
					ConfigId = bondId,
					Level = key2,
					IsReached = (key2 <= roleBondDataById.Level)
				};
				list.Add(item2);
			}
			StarLvLayout.SetActive(bActive: true);
			FetterLayout.SetActive(bActive: true);
			StarLvLayout.RefreshByData(list2, null, playGridAnim: true);
			FetterLayout.RefreshByData(list);
		}
		else
		{
			StarLvLayout.SetActive(bActive: false);
			FetterLayout.SetActive(bActive: false);
		}
	}

	private void OnTabDataReady()
	{
		if (!RogueBattleModel.Instance.IsMapSummaryBondJumping)
		{
			return;
		}
		RogueBattleModel.Instance.IsMapSummaryBondJumping = false;
		float value = 0f;
		int num = 0;
		foreach (IRogueBattleMapFetterTabInfo data in DataList)
		{
			num++;
			for (int i = 0; i < data.Config.Count; i++)
			{
				if (data.Config[i] == RogueBattleModel.Instance.CurrentMapSummaryBond)
				{
					value = (float)i / (float)(data.Config.Count + num);
					break;
				}
			}
			if (value != 0f)
			{
				break;
			}
		}
		UUIScrollViewWithScrollbarComponent item = GetScrollViewWithScrollbar(0);
		TabScrollView?.BindLateUpdate((float _) =>
		{
			UUIScrollViewWithScrollbarComponent val = item;
			if (val != null)
			{
				((UUIScrollViewComponent)val).SetScrollProgress(value);
			}
			TabScrollView?.UnBindLateUpdate();
		});
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length < 3)
		{
			return null;
		}
		int num = int.Parse(configParams[1]);
		return (FetterLayout?.GetLayoutItemByIndex(num - 1))?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
