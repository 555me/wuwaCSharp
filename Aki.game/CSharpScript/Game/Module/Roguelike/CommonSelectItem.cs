using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class CommonSelectItem : GridProxyAbstract<RogueGainEntry>
{
	private class ECommonSelectItemCom
	{
		public const int QualityBgTexture = 0;

		public const int IconTexture = 1;

		public const int NameText = 2;

		public const int ElementLayout = 3;

		public const int DescText = 4;

		public const int SelfToggle = 5;

		public const int NewItem = 6;

		public const int QualityLineSprite = 7;

		public const int GoldItem = 8;

		public const int YellowItem = 9;
	}

	public RogueGainEntry RogueGainEntry;

	private ElementInfo ElementInfo;

	private GenericLayout<CommonElementItem, int> GenericLayout;

	public Action<CommonSelectItem> ClickCallBack;

	public void SetClickCallBack(Action<CommonSelectItem> callback)
	{
		ClickCallBack = callback;
	}

	protected override void OnStart()
	{
		GenericLayout = new GenericLayout<CommonElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateElement);
	}

	private CommonElementItem CreateElement()
	{
		return new CommonElementItem();
	}

	public override void Refresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(RogueGainEntry rogueGainEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)rogueGainEntry.RoguelikeGainDataType.GetValueOrDefault() == 4)
		{
			RogueGainEntry = rogueGainEntry;
			InitData();
		}
	}

	private void InitData()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		List<ElementInfo> sortElementInfoArrayByCount = RogueGainEntry.GetSortElementInfoArrayByCount();
		if (sortElementInfoArrayByCount.Count > 0)
		{
			ElementInfo = sortElementInfoArrayByCount[0];
			int[] array = new int[ElementInfo.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ElementInfo.ElementId;
			}
			UniTaskExtensions.ContinueWith(GenericLayout.RefreshByDataAsync(array), (Action)RefreshPanel);
		}
	}

	public void SetToggleUnDetermined()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)2, false, false, false);
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(SelfToggle));
		BtnBindInfo = list2;
	}

	private void SelfToggle(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		ClickCallBack?.Invoke(((int)state == 1) ? this : null);
	}

	public bool IsSelect()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(5).GetToggleState() == 1;
	}

	public void RefreshPanel()
	{
		if (RogueGainEntry != null)
		{
			RefreshCommon();
			RefreshCommonElementItem();
		}
	}

	private void RefreshCommon()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		GetItem(6).SetUIActive(RogueGainEntry.IsNew);
		Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(RogueGainEntry.ConfigId);
		if (rogueBuffConfig.HasValue)
		{
			UUIText? text = GetText(2);
			RogueBuffPool value = rogueBuffConfig.Value;
			text.ShowTextNew(value.BuffName);
			if (RoguelikeModel.Instance.GetDescModel() == EDescModel.SIMPLE)
			{
				UUIText? text2 = GetText(4);
				value = rogueBuffConfig.Value;
				text2.ShowTextNew(value.BuffDescSimple);
			}
			else
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text3 = GetText(4);
				value = rogueBuffConfig.Value;
				string buffDesc = value.BuffDesc;
				value = rogueBuffConfig.Value;
				instance.SetLocalTextNew(text3, buffDesc, value.BuffDescParam());
			}
			value = rogueBuffConfig.Value;
			SetTextureByPath(value.BuffIcon, GetTexture(1));
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			value = rogueBuffConfig.Value;
			Nullable rogueQualityConfigByQualityId = instance2.GetRogueQualityConfigByQualityId(value.Quality);
			RogueQualityConfig value2;
			if (rogueQualityConfigByQualityId.HasValue)
			{
				value2 = rogueQualityConfigByQualityId.Value;
				SetTextureByPath(value2.TokenBg, GetTexture(0));
			}
			UUISprite? sprite = GetSprite(7);
			value2 = rogueQualityConfigByQualityId.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value2.TokenColor));
			UUIItem? item = GetItem(9);
			value = rogueBuffConfig.Value;
			item.SetUIActive(value.Quality == 5);
			UUIItem? item2 = GetItem(8);
			value = rogueBuffConfig.Value;
			item2.SetUIActive(value.Quality == 6);
		}
	}

	private void RefreshCommonElementItem()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[ElementInfo.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ElementInfo.ElementId;
		}
		GenericLayout?.RefreshByDataAsync(array);
	}
}
