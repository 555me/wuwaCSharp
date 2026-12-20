using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSpecialDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int Icon = 0;

		public const int BgIcon = 1;

		public const int Name = 2;

		public const int StarLayout = 3;

		public const int RemainTimeText = 4;

		public const int Desc = 5;

		public const int StoryDesc = 6;

		public const int CloseButton = 7;

		public const int Niagara = 8;

		public const int NiagaraNor = 9;
	}

	private RogueGainEntry? GainEntryData;

	private Action<bool?>? CloseCallBack;

	private GenericLayout<RoguelikeSelectSpecialStarItem, bool>? StarLayout;

	private readonly Func<RoguelikeSelectSpecialStarItem> CreateStarItem = () => new RoguelikeSelectSpecialStarItem();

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
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (!(OpenParam is object[] array))
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)59, "RoguelikeSpecialDetailView无效输入", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GainEntryData = array[0] as RogueGainEntry;
		CloseCallBack = array[1] as Action<bool?>;
		StarLayout = new GenericLayout<RoguelikeSelectSpecialStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateStarItem);
		RefreshUi(GainEntryData);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)RoguelikeDataRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)RoguelikeDataRefresh);
	}

	private void RefreshUi(RogueGainEntry data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		Nullable roguelikeSpecialConfig = RoguelikeConfig.Instance.GetRoguelikeSpecialConfig(data.ConfigId);
		if (roguelikeSpecialConfig.HasValue)
		{
			UUITexture iconTexture = GetTexture(0);
			((UUIItem)iconTexture).SetUIActive(false);
			RougeMiraclecreation value = roguelikeSpecialConfig.Value;
			SetTextureByPath(value.Icon, iconTexture, null, (bool _) =>
			{
				((UUIItem)iconTexture).SetUIActive(true);
			});
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = roguelikeSpecialConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			EDescModel? eDescModel = RoguelikeModel.Instance?.GetDescModel();
			string text2;
			if (eDescModel != EDescModel.SIMPLE)
			{
				value = roguelikeSpecialConfig.Value;
				text2 = value.Describe;
			}
			else
			{
				value = roguelikeSpecialConfig.Value;
				text2 = value.BriefDescribe;
			}
			string textStringId = text2;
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
			LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId, args);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text3 = GetText(6);
			value = roguelikeSpecialConfig.Value;
			instance2.SetLocalTextNew(text3, value.StoryDescribe);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RogueSpecialRemainTime", new _003C_003Ez__ReadOnlySingleElementList<object>(data.RestCount));
			((UUIItem)GetText(4)).SetUIActive(data.RestCount != 0);
			value = roguelikeSpecialConfig.Value;
			int colorType = value.ColorType;
			Nullable roguelikeMiraclecreationColorConfig = RoguelikeConfig.Instance.GetRoguelikeMiraclecreationColorConfig(colorType);
			FKuroCurveLinearColor val = GetUiNiagara(8).ColorParameter.Get("Color");
			RougeMiraclecreationColor value2 = roguelikeMiraclecreationColorConfig.Value;
			FColor val2 = FColor.FromHex(value2.NiaColor);
			val.Constant = FLinearColor.FromSRGBColor(ref val2);
			FKuroCurveLinearColor val3 = GetUiNiagara(9).ColorParameter.Get("Color");
			value2 = roguelikeMiraclecreationColorConfig.Value;
			val2 = FColor.FromHex(value2.NiaNorColor);
			val3.Constant = FLinearColor.FromSRGBColor(ref val2);
			value = roguelikeSpecialConfig.Value;
			int level = value.Level;
			value = roguelikeSpecialConfig.Value;
			RefreshStarLayout(level, value.MaxLevel);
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

	private void RoguelikeDataRefresh()
	{
		RefreshUi(GainEntryData);
	}

	private void OnClickCloseBtn()
	{
		CloseMe((bool success) =>
		{
			CloseCallBack?.Invoke(success);
		});
	}
}
