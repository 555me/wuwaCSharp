using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillNode : UiPanelBase
{
	public class ERoguelikeSkillNodeDefine
	{
		public const int InPos1 = 0;

		public const int InPos2 = 1;

		public const int InPos3 = 2;

		public const int OutPos1 = 3;

		public const int OutPos2 = 4;

		public const int OutPos3 = 5;

		public const int LockItem = 6;

		public const int UnlockItem = 7;

		public const int ActivateItem = 8;

		public const int SkillIcon = 9;

		public const int UpItem = 10;

		public const int Toggle = 11;

		public const int SpriteLock = 12;
	}

	public Nullable Data;

	public UUIItem? PreItem;

	public List<RoguelikeSkillLine> LineComponentList = new List<RoguelikeSkillLine>();

	public UUIItem? GridPanelItem;

	public RoguelikeSkillNode(UUIItem parent, RogueTalentTree data, UUIItem gridPanelItem)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PreItem = parent;
		GridPanelItem = gridPanelItem;
	}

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			EventSystem.Instance.Emit(EEventName.RoguelikeSelectSkill, this);
		}
	}

	protected override void OnStart()
	{
		GetExtendToggle(11).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(11).bLockStateOnSelect = true;
	}

	public void Refresh(Nullable data = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		Data = data ?? Data;
		UActorComponent componentByClass = ((UActorComponent)RootItem).GetOwner().GetAttachParentActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UUIItem val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		float parentWidth = val.GetWidth();
		float parentHeight = val.GetHeight();
		float rootWidth = GetItem(4).GetAnchorOffsetX();
		float lineDefaultWidth = (parentWidth / 2f - rootWidth) * 2f;
		Dictionary<int, int> roguelikeSkillDataMap = RoguelikeModel.Instance.RoguelikeSkillDataMap;
		RogueTalentTree value = Data.Value;
		int num = roguelikeSkillDataMap[value.Id];
		value = Data.Value;
		bool flag = num == value.ConsuleLength;
		int i = 0;
		while (true)
		{
			int num2 = i;
			value = Data.Value;
			if (num2 >= value.PostIdLength)
			{
				break;
			}
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			value = Data.Value;
			Nullable rogueTalentTreeById = instance.GetRogueTalentTreeById(value.PostId(i));
			Dictionary<int, int> roguelikeSkillDataMap2 = RoguelikeModel.Instance.RoguelikeSkillDataMap;
			value = rogueTalentTreeById.Value;
			int childLevel = roguelikeSkillDataMap2[value.Id];
			value = rogueTalentTreeById.Value;
			int row = value.Row;
			value = Data.Value;
			int offset = row - value.Row;
			UUIItem outPosItem = GetOutPosItem(offset);
			if (LineComponentList.Count <= i || LineComponentList[i] == null)
			{
				UniTaskExtensions.ContinueWith<AActor>(LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_RoguelikeSkillLine", outPosItem, null, (EResourceLoadPriority)100), (Action<AActor>)((AActor prefab) =>
				{
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_004d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0052: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
					if (prefab != null)
					{
						RoguelikeSkillLine component = new RoguelikeSkillLine();
						UActorComponent componentByClass2 = prefab.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						UUIItem val2 = (UUIItem)(object)((componentByClass2 is UUIItem) ? componentByClass2 : null);
						Dictionary<int, int> roguelikeSkillDataMap4 = RoguelikeModel.Instance.RoguelikeSkillDataMap;
						RogueTalentTree value5 = Data.Value;
						int curLevel = roguelikeSkillDataMap4[value5.Id];
						if (offset == 0)
						{
							val2.SetWidth(lineDefaultWidth);
						}
						else
						{
							val2.SetWidth((float)Math.Sqrt(parentWidth * parentWidth + parentHeight * parentHeight) - rootWidth * 2f);
						}
						UniTaskExtensions.ContinueWith(component.CreateThenShowByActorAsync(prefab), (Action)(() =>
						{
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							//IL_0045: Unknown result type (might be due to invalid IL or missing references)
							RoguelikeSkillLine roguelikeSkillLine2 = component;
							bool isUnlock2 = curLevel > 0 && childLevel > 0;
							int offset3 = offset;
							RogueTalentTree value6 = Data.Value;
							roguelikeSkillLine2.Refresh(isUnlock2, offset3, value6.Row);
						}));
						while (LineComponentList.Count <= i)
						{
							LineComponentList.Add(null);
						}
						LineComponentList[i] = component;
					}
				}));
			}
			else
			{
				RoguelikeSkillLine roguelikeSkillLine = LineComponentList[i];
				Dictionary<int, int> roguelikeSkillDataMap3 = RoguelikeModel.Instance.RoguelikeSkillDataMap;
				value = Data.Value;
				int num3 = roguelikeSkillDataMap3[value.Id];
				bool isUnlock = num3 > 0 && childLevel > 0;
				int offset2 = offset;
				value = Data.Value;
				roguelikeSkillLine.Refresh(isUnlock, offset2, value.Row);
			}
			i++;
		}
		RoguelikeConfig instance2 = RoguelikeConfig.Instance;
		value = Data.Value;
		Nullable rogueTalentTreeDescConfig = instance2.GetRogueTalentTreeDescConfig(value.Describe);
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		RoguelikeModel instance3 = RoguelikeModel.Instance;
		int? num4;
		if (instance3 == null)
		{
			num4 = null;
		}
		else
		{
			RogueParam value2 = paramConfigBySeasonId.Value;
			num4 = instance3.GetRoguelikeCurrency(value2.SkillPoint);
		}
		int? num5 = num4;
		int num6;
		if (num >= 0)
		{
			value = Data.Value;
			if (num < value.ConsuleLength)
			{
				int value3 = num5.Value;
				value = Data.Value;
				num6 = ((value3 >= value.Consule(num)) ? 1 : 0);
				goto IL_031c;
			}
		}
		num6 = 0;
		goto IL_031c;
		IL_031c:
		bool flag2 = (byte)num6 != 0;
		RogueTalentTreeDesc value4 = rogueTalentTreeDescConfig.Value;
		SetSpriteByPath(value4.TalentIcon, GetSprite(9), setSize: false);
		if (num < 0)
		{
			GetItem(6).SetUIActive(true);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(10).SetUIActive(false);
			GetItem(12).SetUIActive(true);
			((UUIItem)GetSprite(9)).SetColor(FColor.FromHex("808080"));
		}
		else if (num == 0)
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
