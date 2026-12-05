using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSelectSpecialItem : GridProxyAbstract<RogueGainEntry>
{
	private class EComponent
	{
		public const int BackGroundIcon = 0;

		public const int Icon = 1;

		public const int StarLineItem = 2;

		public const int NoStarLineItem = 3;

		public const int StarLayout = 4;

		public const int NameText = 5;

		public const int DescText = 6;

		public const int RemainTimeText = 7;

		public const int DisableItem = 8;

		public const int ClickToggle = 9;

		public const int Niagara = 10;

		public const int NiagaraNor = 11;

		public const int NewItem = 12;

		public const int NiagaraSelect = 13;

		public const int NiagaraSelect1 = 14;
	}

	private RogueGainEntry? RogueGainEntry;

	private readonly Action<RoguelikeSelectSpecialItem, RogueGainEntry>? ClickSpecialItemCallback;

	private GenericLayout<RoguelikeSelectSpecialStarItem, bool>? StarLayout;

	private readonly Func<RoguelikeSelectSpecialStarItem> CreateStarItem = () => new RoguelikeSelectSpecialStarItem();

	public RoguelikeSelectSpecialItem(Action<RoguelikeSelectSpecialItem, RogueGainEntry> clickSpecialItemCallback)
	{
		ClickSpecialItemCallback = clickSpecialItemCallback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (11, typeof(UUINiagara));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(OnClickSpecialItem));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		StarLayout = new GenericLayout<RoguelikeSelectSpecialStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateStarItem);
	}

	public override void Refresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		RogueGainEntry = data;
		Nullable roguelikeSpecialConfig = RoguelikeConfig.Instance.GetRoguelikeSpecialConfig(data.ConfigId);
		if (roguelikeSpecialConfig.HasValue)
		{
			UUITexture iconTexture = GetTexture(1);
			((UUIItem)iconTexture).SetUIActive(false);
			RougeMiraclecreation value = roguelikeSpecialConfig.Value;
			SetTextureByPath(value.Icon, iconTexture, null, (bool _) =>
			{
				((UUIItem)iconTexture).SetUIActive(true);
			});
			EDescModel? eDescModel = RoguelikeModel.Instance.GetDescModel();
			string text;
			if (eDescModel != EDescModel.SIMPLE)
			{
				value = roguelikeSpecialConfig.Value;
				text = value.Describe;
			}
			else
			{
				value = roguelikeSpecialConfig.Value;
				text = value.BriefDescribe;
			}
			string textStringId = text;
			string[] array;
			if (eDescModel != EDescModel.SIMPLE)
			{
				value = roguelikeSpecialConfig.Value;
				array = value.DescParam();
			}
			else
			{
				value = roguelikeSpecialConfig.Value;
				array = value.BriefDescParam();
			}
			string[] args = array;
			LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId, args);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(5);
			value = roguelikeSpecialConfig.Value;
			instance.SetLocalTextNew(text2, value.Name);
			UUIText text3 = GetText(7);
			LguiUtil.Instance.SetLocalTextNew(text3, "RogueSpecialRemainTime", new _003C_003Ez__ReadOnlySingleElementList<object>(data.RestCount));
			((UUIItem)text3).SetUIActive(data.RestCount != 0);
			GetItem(12).SetUIActive(data.IsNew);
			value = roguelikeSpecialConfig.Value;
			if (value.Level > 0)
			{
				GetItem(2).SetUIActive(true);
				GetItem(3).SetUIActive(false);
				value = roguelikeSpecialConfig.Value;
				int level = value.Level;
				value = roguelikeSpecialConfig.Value;
				RefreshStarLayout(level, value.MaxLevel);
			}
			else
			{
				GetItem(2).SetUIActive(false);
				GetItem(3).SetUIActive(true);
			}
			if (data.IsValid)
			{
				GetItem(8).SetUIActive(false);
				((UUIItem)GetTexture(0)).SetAlpha(1f);
			}
			else
			{
				GetItem(8).SetUIActive(true);
				((UUIItem)GetTexture(0)).SetAlpha(0.6f);
			}
			value = roguelikeSpecialConfig.Value;
			int colorType = value.ColorType;
			Nullable roguelikeMiraclecreationColorConfig = RoguelikeConfig.Instance.GetRoguelikeMiraclecreationColorConfig(colorType);
			FKuroCurveLinearColor val = GetUiNiagara(10).ColorParameter.Get("Color");
			RougeMiraclecreationColor value2 = roguelikeMiraclecreationColorConfig.Value;
			FColor val2 = FColor.FromHex(value2.NiaColor);
			val.Constant = FLinearColor.FromSRGBColor(ref val2);
			FKuroCurveLinearColor val3 = GetUiNiagara(11).ColorParameter.Get("Color");
			value2 = roguelikeMiraclecreationColorConfig.Value;
			val2 = FColor.FromHex(value2.NiaNorColor);
			val3.Constant = FLinearColor.FromSRGBColor(ref val2);
			FKuroCurveLinearColor val4 = GetUiNiagara(13).ColorParameter.Get("Color");
			value2 = roguelikeMiraclecreationColorConfig.Value;
			val2 = FColor.FromHex(value2.NiaSelectColor);
			val4.Constant = FLinearColor.FromSRGBColor(ref val2);
			FKuroCurveLinearColor val5 = GetUiNiagara(14).ColorParameter.Get("Color");
			value2 = roguelikeMiraclecreationColorConfig.Value;
			val2 = FColor.FromHex(value2.NiaSelect1Color);
			val5.Constant = FLinearColor.FromSRGBColor(ref val2);
		}
	}

	private void RefreshStarLayout(int level, int maxLevel)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < maxLevel; i++)
		{
			bool item = level > i;
			list.Add(item);
		}
		StarLayout.RefreshByData(list);
	}

	public void SetSelect(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(9).SetToggleState(val, false, false, false);
	}

	private void OnClickSpecialItem(EToggleState state)
	{
		if (ClickSpecialItemCallback != null)
		{
			ClickSpecialItemCallback(this, RogueGainEntry);
		}
	}
}
