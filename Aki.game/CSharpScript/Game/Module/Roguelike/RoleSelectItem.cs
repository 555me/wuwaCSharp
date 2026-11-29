using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleSelectItem : GridProxyAbstract<RogueGainEntry>
{
	public static class ERoleSelectItemCom
	{
		public const int QualityBgTexture = 0;

		public const int RoleTexture = 1;

		public const int LineTexture = 2;

		public const int BorderSprite = 3;

		public const int RoleNameText = 4;

		public const int DetailBtn = 5;

		public const int AttrItem = 6;

		public const int LevelUpItem = 7;

		public const int EmptyItem = 8;

		public const int QualityNiagara = 9;

		public const int ViewportItem = 10;

		public const int ContentItem = 11;

		public const int AttrLayout = 12;

		public const int ScrollComponent = 13;
	}

	private RogueGainEntry RogueGainEntry;

	private GenericLayout<RoleAttrItem, AffixEntry> RoleAttrLayout;

	private HashSet<long> NewAffixEntryIdList;

	private readonly Action DetailBtn = () =>
	{
	};

	private readonly Func<RoleAttrItem> CreateRoleAttrItem = () => new RoleAttrItem();

	public override void Refresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(RogueGainEntry rogueGainEntry)
	{
		RogueGainEntry = rogueGainEntry;
		RefreshPanel();
	}

	public void SetLevelUpItem(bool bActive)
	{
		GetItem(7).SetUIActive(bActive);
	}

	public void SetSecondColorForAttrItem(HashSet<long> affixEntryId)
	{
		NewAffixEntryIdList = affixEntryId;
		RefreshAffixEntryList();
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, DetailBtn);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RoleAttrLayout = new GenericLayout<RoleAttrItem, AffixEntry>((UUILayoutBase)(object)GetVerticalLayout(12), CreateRoleAttrItem);
	}

	public void RefreshPanel()
	{
		RefreshRole();
		RefreshAffixEntryList();
		RefreshEmptyItem();
	}

	private void RefreshRole()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (RoguelikeConfig.Instance.GetRogueCharacterConfig(RogueGainEntry.ConfigId).HasValue)
		{
			int num = Math.Min(5, RogueGainEntry.AffixEntryList.Count + 1);
			Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(num);
			Nullable rogueQualityConfigByQualityId = RoguelikeConfig.Instance.GetRogueQualityConfigByQualityId(num);
			if (qualityConfig.HasValue)
			{
				QualityInfo value = qualityConfig.Value;
				FColor color = FColor.FromHex(value.DropColor);
				((UUIItem)GetTexture(0)).SetColor(color);
				((UUIItem)GetTexture(2)).SetColor(color);
				((UUIItem)GetSprite(3)).SetColor(color);
			}
			if (rogueQualityConfigByQualityId.HasValue)
			{
				RogueQualityConfig value2 = rogueQualityConfigByQualityId.Value;
				FColor val = FColor.FromHex(value2.RoleNiagaraColor);
				FLinearColor val2 = new FLinearColor(ref val);
				GetUiNiagara(9).SetNiagaraVarLinearColor("Color", val2);
			}
			RoleDataBase? roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(RogueGainEntry.ConfigId);
			RoleInfo roleConfig = roguelikeRoleData.GetRoleConfig();
			GetText(4).ShowTextNew(roleConfig.Name);
			string formationRoleCard = roleConfig.FormationRoleCard;
			int roleSkinId = roguelikeRoleData.GetRoleSkinId();
			if (roleSkinId != -1)
			{
				RoleSkin value3 = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
				formationRoleCard = value3.FormationRoleCard;
			}
			SetTextureByPath(formationRoleCard, GetTexture(1));
		}
	}

	private void RefreshAffixEntryList()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(RoleAttrLayout.RefreshByDataAsync(RogueGainEntry.AffixEntryList ?? new List<AffixEntry>()), (Action)(() =>
		{
			if (NewAffixEntryIdList != null)
			{
				RoleAttrItem lastRoleAttrItem = null;
				foreach (RoleAttrItem layoutItem in RoleAttrLayout.GetLayoutItemList())
				{
					HashSet<long> newAffixEntryIdList = NewAffixEntryIdList;
					if (newAffixEntryIdList != null && newAffixEntryIdList.Contains(layoutItem.AffixEntry.Id.Value))
					{
						layoutItem.SetSecondColor();
						layoutItem.RefreshPanel();
						lastRoleAttrItem = layoutItem;
					}
				}
				if (lastRoleAttrItem != null)
				{
					UUIScrollViewWithScrollbarComponent scrollView = GetScrollViewWithScrollbar(13);
					int count = 0;
					((ULGUIBehaviour)scrollView).OnLateUpdate.Bind((Action<float>)((float deltaTime) =>
					{
						//IL_004f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0054: Unknown result type (might be due to invalid IL or missing references)
						//IL_009c: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
						count++;
						if (count == 2)
						{
							float num = 0f;
							float height = lastRoleAttrItem.GetRootItem().GetHeight();
							float height2 = scrollView.GetViewport().GetUIItem().GetHeight();
							float height3 = ((UUIScrollViewComponent)scrollView).ContentUIItem.Get().GetHeight();
							num = ((!(height > height2)) ? (height3 - height2) : (height3 - height2 * (float)(int)Math.Floor(height / height2) - height % height2 - 10f));
							num = Math.Max(num, 0f);
							((UUIScrollViewComponent)scrollView).ContentUIItem.Get().SetAnchorOffsetY(num);
							((FScriptDelegate)((ULGUIBehaviour)scrollView).OnLateUpdate).Unbind();
						}
					}));
				}
			}
		}));
	}

	private void RefreshEmptyItem()
	{
		GetItem(8).SetUIActive((RogueGainEntry.AffixEntryList?.Count ?? 0) <= 0);
	}
}
