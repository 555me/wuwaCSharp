using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomAttrItem : GridProxyAbstract<IPhantomAttrItemData>
{
	private class EPhantomAttrItemCom
	{
		public const int AttrText = 0;

		public const int ElementsLayout = 1;

		public const int ElementItem = 2;

		public const int FinishSprite = 3;

		public const int NoSprite = 4;

		public const int BlackGroundItem = 5;

		public const int AdaptationParentItem = 6;

		public const int AdaptationAttrText = 7;

		public const int AdaptationElementsLayout = 8;
	}

	public AffixEntry AffixEntry;

	private RoguelikeInfo RoguelikeInfo;

	private GenericLayout<ElementItem, ElementInfo> ElementLayout;

	private GenericLayout<ElementItem, ElementInfo> AdaptationElementLayout;

	private LevelSequencePlayer LevelSequencePlayer;

	public void Update(IPhantomAttrItemData data)
	{
		AffixEntry = data.AffixEntry;
		RoguelikeInfo = data.RoguelikeInfo;
		RefreshPanel();
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	private ElementItem CreateElementItem()
	{
		return new ElementItem();
	}

	public override void Refresh(IPhantomAttrItemData data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	private void RefreshPanel()
	{
		RefreshUnlock();
		RefreshAttrText();
		RefreshLayout();
		RefreshElement();
	}

	private void RefreshUnlock()
	{
		bool isUnlock = RoguelikeInfo.GetIsUnlock(AffixEntry);
		((UUIItem)GetSprite(3)).SetUIActive(isUnlock);
		((UUIItem)GetSprite(4)).SetUIActive(!isUnlock);
	}

	private void RefreshAttrText()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueAffixConfig = RoguelikeConfig.Instance.GetRogueAffixConfig(AffixEntry.Id.Value);
		if (rogueAffixConfig.HasValue)
		{
			EDescModel descModel = RoguelikeModel.Instance.GetDescModel();
			UUIText text = GetText(0);
			UUIText text2 = GetText(7);
			AffixEntry affixEntry = AffixEntry;
			((UUIItem)text2).SetColor((affixEntry != null && affixEntry.IsUnlock == true) ? FColor.FromHex("BEFE58FF") : FColor.FromHex("ECE5D8FF"));
			AffixEntry affixEntry2 = AffixEntry;
			((UUIItem)text).SetColor((affixEntry2 != null && affixEntry2.IsUnlock == true) ? FColor.FromHex("BEFE58FF") : FColor.FromHex("ECE5D8FF"));
			RogueAffix value;
			if (descModel == EDescModel.SIMPLE)
			{
				value = rogueAffixConfig.Value;
				text.ShowTextNew(value.AffixDescSimple);
				value = rogueAffixConfig.Value;
				text2.ShowTextNew(value.AffixDescSimple);
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			value = rogueAffixConfig.Value;
			string affixDesc = value.AffixDesc;
			value = rogueAffixConfig.Value;
			instance.SetLocalTextNew(text, affixDesc, value.AffixDescParam());
			LguiUtil instance2 = LguiUtil.Instance;
			value = rogueAffixConfig.Value;
			string affixDesc2 = value.AffixDesc;
			value = rogueAffixConfig.Value;
			instance2.SetLocalTextNew(text2, affixDesc2, value.AffixDescParam());
		}
	}

	private void RefreshLayout()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		bool flag = text.GetTextRenderSize().X < ((UUIItem)text).Width;
		UUIItem parentAsUIItem = ((ULGUIBehaviour)GetHorizontalLayout(1)).GetRootComponent().GetParentAsUIItem();
		UUIItem item = GetItem(6);
		UActorComponent componentByClass = ((UActorComponent)GetItem(5)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		UActorComponent obj = ((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		AActor val = (flag ? ((UActorComponent)parentAsUIItem).GetOwner() : ((UActorComponent)item).GetOwner());
		AUIBaseActor targetActor = (AUIBaseActor)(object)((val is AUIBaseActor) ? val : null);
		((UUISizeControlByOther)obj).SetTargetActor(targetActor);
		parentAsUIItem.SetUIActive(flag);
		item.SetUIActive(!flag);
		if (ElementLayout == null)
		{
			ElementLayout = new GenericLayout<ElementItem, ElementInfo>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateElementItem);
		}
		if (AdaptationElementLayout == null)
		{
			UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(8);
			Func<ElementItem> gridProxyCreateFunction = CreateElementItem;
			AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
			AdaptationElementLayout = new GenericLayout<ElementItem, ElementInfo>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
	}

	private void RefreshElement()
	{
		List<ElementInfo> sortElementInfoArrayByCount = AffixEntry.GetSortElementInfoArrayByCount();
		ElementLayout?.RefreshByData(sortElementInfoArrayByCount);
		AdaptationElementLayout?.RefreshByData(sortElementInfoArrayByCount);
	}

	public void PlayComplete()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Complete");
	}
}
