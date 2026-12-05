using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushBuffSelectInGameItem : UiPanelBase
{
	private class EComponent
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

		public const int ButtonItem = 10;
	}

	public Action<BossRushBuffSelectInGameItem?> ClickCallBack;

	[StaticVariableRuleIgnore]
	private static Regex regex = new Regex("\\[(.*?)\\]");

	public void SetClickCallBack(Action<BossRushBuffSelectInGameItem?> callback)
	{
		ClickCallBack = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(SelfToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetHorizontalLayout(3)).RootUIComp.Get().SetUIActive(false);
		GetItem(6).SetUIActive(false);
		((UUIItem)GetSprite(7)).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	public void RefreshItem(int buffId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = BossRushConfig.Instance?.GetBossRushBuffConfigById(buffId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		BossRushBuff value = val.Value;
		instance.SetLocalTextNew(text, value.Name);
		List<string> list = new List<string>();
		value = val.Value;
		foreach (string item in value.DescriptionParamIter())
		{
			Match match = regex.Match(item);
			if (match.Success && match.Groups.Count > 1)
			{
				list.AddRange(match.Groups[1].Value.Split(','));
			}
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(4);
		value = val.Value;
		instance2.SetLocalTextNew(text2, value.Description, list.ToArray());
		value = val.Value;
		SetTextureByPath(value.Texture, GetTexture(1));
	}

	private void SelfToggle(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		ClickCallBack?.Invoke(((int)state == 1) ? this : null);
	}

	public void SetToggleUnCheck()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
	}
}
