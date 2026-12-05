using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillNode : UiPanelBase
{
	public Nullable Data;

	public UUIItem? PreItem;

	public List<RogueResSkillLine> LineComponentList = new List<RogueResSkillLine>();

	public UUIItem? GridPanelItem;

	public RogueResSkillNode(UUIItem parent, RogueResTalentTree data, UUIItem gridPanelItem)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PreItem = parent;
		GridPanelItem = gridPanelItem;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(11, typeof(UUIExtendToggle)),
			(12, typeof(UUIItem))
		};
	}

	protected void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			EventSystem.Instance.Emit(EEventName.RogueResSelectSkill, this);
		}
	}

	protected override void OnStart()
	{
		GetExtendToggle(11).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(11).bLockStateOnSelect = true;
	}

	public void Refresh(Nullable data = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		Data = data ?? Data;
		UActorComponent componentByClass = ((UActorComponent)RootItem).GetOwner().GetAttachParentActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UUIItem val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		float parentWidth = val.GetWidth();
		float parentHeight = val.GetHeight();
		float rootWidth = GetItem(4).GetAnchorOffsetX();
		float lineDefaultWidth = (parentWidth / 2f - rootWidth) * 2f;
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		RogueResTalentTree value = Data.Value;
		int skillLevelById = instance.GetSkillLevelById(value.Id);
		value = Data.Value;
		bool flag = skillLevelById == value.ConsuleLength;
		value = Data.Value;
		Nullable config = ConfigRogueResSortById.GetConfig(value.Id, true);
		RogueResSort value2 = config.Value;
		int postIdLength = value2.PostIdLength;
		for (int i = 0; i < postIdLength; i++)
		{
			value2 = config.Value;
			Nullable config2 = ConfigRogueResSortById.GetConfig(value2.PostId(i), true);
			ActivityPermanentRogueModel instance2 = ActivityPermanentRogueModel.Instance;
			value2 = config2.Value;
			int skillLevelById2 = instance2.GetSkillLevelById(value2.Id);
			value2 = config2.Value;
			int row = value2.Row;
			value2 = config.Value;
			int num = row - value2.Row;
			UUIItem outPosItem = GetOutPosItem(num);
			if (i >= LineComponentList.Count || LineComponentList[i] == null)
			{
				int capturedI = i;
				int capturedOffset = num;
				int capturedCurLevel = skillLevelById;
				int capturedChildLevel = skillLevelById2;
				Nullable capturedSortParam = config;
				UniTaskExtensions.ContinueWith<AActor>(LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_RoguelikeSkillLine", outPosItem, null, (EResourceLoadPriority)100), (Action<AActor>)((AActor prefab) =>
				{
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_00af: Unknown result type (might be due to invalid IL or missing references)
					//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
					if (prefab != null)
					{
						RogueResSkillLine component = new RogueResSkillLine();
						UActorComponent componentByClass2 = prefab.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						UUIItem val2 = (UUIItem)(object)((componentByClass2 is UUIItem) ? componentByClass2 : null);
						if (capturedOffset == 0)
						{
							val2.SetWidth(lineDefaultWidth);
						}
						else
						{
							val2.SetWidth((float)Math.Sqrt(parentWidth * parentWidth + parentHeight * parentHeight) - rootWidth * 2f);
						}
						val2.SetAnchorOffsetX(0f);
						UniTaskExtensions.ContinueWith(component.CreateThenShowByActorAsync(prefab), (Action)(() =>
						{
							//IL_003b: Unknown result type (might be due to invalid IL or missing references)
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							RogueResSkillLine rogueResSkillLine2 = component;
							bool isUnlock2 = capturedCurLevel > 0 && capturedChildLevel > 0;
							int offset = capturedOffset;
							RogueResSort value5 = capturedSortParam.Value;
							rogueResSkillLine2.Refresh(isUnlock2, offset, value5.Row);
						}));
						while (LineComponentList.Count <= capturedI)
						{
							LineComponentList.Add(null);
						}
						LineComponentList[capturedI] = component;
					}
				}));
			}
			else
			{
				RogueResSkillLine rogueResSkillLine = LineComponentList[i];
				bool isUnlock = skillLevelById > 0 && skillLevelById2 > 0;
				value2 = config.Value;
				rogueResSkillLine.Refresh(isUnlock, num, value2.Row);
			}
		}
		value = Data.Value;
		Nullable config3 = ConfigRogueResTalentTreeDescById.GetConfig(value.Describe, true);
		value = Data.Value;
		Nullable config4 = ConfigRogueResThemeById.GetConfig(value.SeasonId, true);
		ActivityPermanentRogueModel instance3 = ActivityPermanentRogueModel.Instance;
		RogueResTheme value3 = config4.Value;
		int currency = instance3.GetCurrency(value3.SkillItem);
		int num2;
		if (skillLevelById >= 0)
		{
			value = Data.Value;
			if (skillLevelById < value.ConsuleLength)
			{
				value = Data.Value;
				num2 = value.Consule(skillLevelById);
				goto IL_02b2;
			}
		}
		num2 = 0;
		goto IL_02b2;
		IL_02b2:
		bool flag2 = currency >= num2;
		RogueResTalentTreeDesc value4 = config3.Value;
		SetSpriteByPath(value4.TalentIcon, GetSprite(9), setSize: false);
		int? num3 = ActivityPermanentRogueModel.Instance?.SelectSkillId;
		value = Data.Value;
		if (num3 == value.Id)
		{
			EventSystem.Instance.Emit(EEventName.RogueResSelectSkill, this);
		}
		if (skillLevelById < 0)
		{
			GetItem(6).SetUIActive(true);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(10).SetUIActive(false);
			GetItem(12).SetUIActive(true);
			((UUIItem)GetSprite(9)).SetColor(FColor.FromHex("808080"));
		}
		else if (skillLevelById == 0)
		{
			GetItem(6).SetUIActive(true);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(10).SetUIActive(flag2);
			GetItem(12).SetUIActive(false);
			((UUIItem)GetSprite(9)).SetColor(FColor.FromHex("FFFFFF"));
		}
		else
		{
			GetItem(6).SetUIActive(false);
			GetItem(7).SetUIActive(!flag);
			GetItem(8).SetUIActive(flag);
			GetItem(10).SetUIActive(!flag & flag2);
			GetItem(12).SetUIActive(false);
			((UUIItem)GetSprite(9)).SetColor(FColor.FromHex("FFFFFF"));
		}
	}

	public UUIItem GetOutPosItem(int offset)
	{
		if (offset > 0)
		{
			return GetItem(5);
		}
		if (offset < 0)
		{
			return GetItem(3);
		}
		return GetItem(4);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(11).SetToggleState(state, false, false, false);
	}
}
