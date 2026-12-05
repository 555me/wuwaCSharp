using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class VisionNewRecommendRightPanelView : UiPanelBase
{
	private enum EComp
	{
		GuideBtn,
		FetterScroll,
		FetterItem,
		FirstVisionLayout,
		FirstVisionItem,
		VisionName,
		TrackBtn,
		VisionSkillScroll,
		VisionSkillDesc
	}

	private readonly VisionNewRecommendProxy Proxy;

	private GenericScrollViewNew<VisionNewRecommendFetterDescItem, VisionNewRecommendFetterDescItemData>? FetterDescLayout;

	private GenericLayout<VisionNewRecommendVisionView, VisionNewRecommendVisionItemData>? FirstVisionLayout;

	private readonly List<VisionNewRecommendFetterDescItemData> FetterDataList = new List<VisionNewRecommendFetterDescItemData>();

	private int CurrentSkillId;

	public VisionNewRecommendRightPanelView(VisionNewRecommendProxy proxy)
	{
		Proxy = proxy;
		Proxy.RefreshSelectedRecommendDetail = RefreshSelectedRecommendDetail;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickGuideBtn)),
			(6, new Action(OnClickTrackBtn))
		};
	}

	protected override void OnStart()
	{
		InitAllLayouts();
	}

	private void InitAllLayouts()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<VisionNewRecommendFetterDescItem> gridProxyCreateFunction = InitFetterDescItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		FetterDescLayout = new GenericScrollViewNew<VisionNewRecommendFetterDescItem, VisionNewRecommendFetterDescItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		FirstVisionLayout = new GenericLayout<VisionNewRecommendVisionView, VisionNewRecommendVisionItemData>(GetLayoutBase(3), InitVisionItem);
	}

	private VisionNewRecommendVisionView InitVisionItem()
	{
		return new VisionNewRecommendVisionView
		{
			OnSelectedCallback = OnVisionItemSelected
		};
	}

	private void OnVisionItemSelected(int index, VisionNewRecommendVisionItemData data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(data.VisionMonsterId);
		if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count != 0)
		{
			PhantomItem val = phantomItemByMonsterId[0];
			FirstVisionLayout?.SelectGridProxy(index);
			Proxy.CurrentSelectFirstVisionMonsterId = data.VisionMonsterId;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), val.MonsterName);
			CurrentSkillId = val.SkillId;
			RefreshSkillDesc();
		}
	}

	private void RefreshSkillDesc()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSkillId == 0)
		{
			return;
		}
		UUIText text = GetText(8);
		Nullable phantomSkillBySkillId = PhantomBattleConfig.Instance.GetPhantomSkillBySkillId(CurrentSkillId);
		PhantomSkill val;
		if (Proxy.IsSimpleMode)
		{
			object obj;
			if (!phantomSkillBySkillId.HasValue)
			{
				obj = null;
			}
			else
			{
				val = phantomSkillBySkillId.GetValueOrDefault();
				obj = val.SimplyDescription;
			}
			if (StringUtils.IsEmpty((string)obj))
			{
				if (text != null)
				{
					text.SetText("", true);
				}
			}
			else
			{
				LguiUtil instance = LguiUtil.Instance;
				val = phantomSkillBySkillId.Value;
				instance.SetLocalTextNew(text, val.SimplyDescription);
			}
		}
		else
		{
			PhantomBattleConfig instance2 = PhantomBattleConfig.Instance;
			val = phantomSkillBySkillId.Value;
			string[] phantomSkillDescExBySkillIdAndQuality = instance2.GetPhantomSkillDescExBySkillIdAndQuality(val.Id);
			LguiUtil instance3 = LguiUtil.Instance;
			val = phantomSkillBySkillId.Value;
			instance3.SetLocalTextNew(text, val.DescriptionEx, phantomSkillDescExBySkillIdAndQuality);
		}
	}

	private void RefreshSelectedRecommendDetail(Action? callback = null)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		VisionFetterRecommendInfo currentSelectRecommendInfo = Proxy.GetCurrentSelectRecommendInfo();
		if (currentSelectRecommendInfo == null)
		{
			return;
		}
		FetterDataList.Clear();
		foreach (IVisionFetterCount fetterCount in currentSelectRecommendInfo.GetFetterCountList())
		{
			FetterDataList.Add(new VisionNewRecommendFetterDescItemData
			{
				FetterData = fetterCount,
				IsNeedLine = false
			});
		}
		FetterDataList.Sort((VisionNewRecommendFetterDescItemData a, VisionNewRecommendFetterDescItemData b) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(a.FetterData.GroupId);
			PhantomFetterGroup fetterGroupById2 = PhantomBattleConfig.Instance.GetFetterGroupById(b.FetterData.GroupId);
			return (fetterGroupById.FetterType != fetterGroupById2.FetterType) ? (fetterGroupById2.FetterType - fetterGroupById.FetterType) : (b.FetterData.GroupId - a.FetterData.GroupId);
		});
		for (int num = 0; num < FetterDataList.Count; num++)
		{
			FetterDataList[num].IsNeedLine = num < FetterDataList.Count - 1;
		}
		FetterDescLayout?.RefreshByData(FetterDataList);
		int num2 = 2;
		List<MainPhantomRecommendInfo> mainPhantomList = currentSelectRecommendInfo.GetMainPhantomList();
		List<MainPhantomRecommendInfo> list = new List<MainPhantomRecommendInfo>();
		for (int num3 = 0; num3 < mainPhantomList.Count && num3 < num2; num3++)
		{
			list.Add(mainPhantomList[num3]);
		}
		List<VisionNewRecommendVisionItemData> list2 = new List<VisionNewRecommendVisionItemData>();
		foreach (MainPhantomRecommendInfo item in list)
		{
			int monsterId = item.GetMonsterId();
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
			Nullable val = ((phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0) ? new Nullable(phantomItemByMonsterId[0]) : ((Nullable)null));
			int num4;
			if (!val.HasValue)
			{
				num4 = 0;
			}
			else
			{
				PhantomItem valueOrDefault = val.GetValueOrDefault();
				num4 = valueOrDefault.Rarity;
			}
			int rareId = num4;
			Nullable phantomRareConfig = PhantomBattleConfig.Instance.GetPhantomRareConfig(rareId);
			int num5;
			if (!phantomRareConfig.HasValue)
			{
				num5 = 0;
			}
			else
			{
				PhantomRarity value = phantomRareConfig.Value;
				num5 = value.Cost;
			}
			int cost = num5;
			list2.Add(new VisionNewRecommendVisionItemData
			{
				VisionMonsterId = monsterId,
				FetterGroupId = item.GetFetterGroupId(),
				Cost = cost,
				Obtained = PhantomBattleModel.Instance.GetIfHasMonsterInInventory(monsterId),
				Usage = item.GetUsage()
			});
		}
		FirstVisionLayout?.RefreshByData(list2, () =>
		{
			if (Proxy.IsFromRoleDevFirstSelect)
			{
				FirstVisionLayout?.SelectGridProxyByKey(Proxy.GetSelectedFirstVisionMonsterIdCallBack(Proxy.CurrentSelectRoleId), fireEvent: true);
				Proxy.IsFromRoleDevFirstSelect = false;
			}
			else
			{
				FirstVisionLayout?.SelectGridProxy(0, fireEvent: true);
			}
		});
	}

	private VisionNewRecommendFetterDescItem InitFetterDescItem()
	{
		VisionNewRecommendFetterDescItem visionNewRecommendFetterDescItem = new VisionNewRecommendFetterDescItem();
		visionNewRecommendFetterDescItem.SetSimpleMode(Proxy.IsSimpleMode);
		return visionNewRecommendFetterDescItem;
	}

	public void RefreshSimpleMode()
	{
		foreach (VisionNewRecommendFetterDescItem item in FetterDescLayout?.GetScrollItemList() ?? new List<VisionNewRecommendFetterDescItem>())
		{
			item.SetSimpleMode(Proxy.IsSimpleMode);
		}
		RefreshSkillDesc();
	}

	private void OnClickGuideBtn()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		VisionFetterRecommendInfo currentSelectRecommendInfo = Proxy.GetCurrentSelectRecommendInfo();
		if (currentSelectRecommendInfo != null)
		{
			bool showFastFilter = RoleModel.Instance.IsRoleOwned(Proxy.CurrentSelectRoleId);
			UniTaskExtensions.Forget(PhantomBattleController.Instance.OpenPhantomBattleFetterView(currentSelectRecommendInfo.GetRecommendFetterGroupId(), Proxy.CurrentSelectRoleId, showFastFilter, currentSelectRecommendInfo.BuildFetterList()));
		}
	}

	private void OnClickTrackBtn()
	{
		CalabashController.Instance.JumpToCalabashCollectTabView(Proxy.CurrentSelectFirstVisionMonsterId);
	}
}
