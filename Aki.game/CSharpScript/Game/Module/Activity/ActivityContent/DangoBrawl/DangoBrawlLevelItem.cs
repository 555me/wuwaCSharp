using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLevelItem : GridProxyAbstract<DangoBrawlLevelData>
{
	private enum EComponent
	{
		Toggle,
		StoryModeItem,
		TexLevelRole,
		TexLevelRoleSelect,
		AdventureModeItem,
		SprSword,
		SprRomanNum,
		TxtLevelName,
		UnlockItem,
		LockItem,
		RedDotItem,
		FinishItem,
		NormalBgItem,
		SpecialBgItem,
		SprSwordHard
	}

	public Action<DangoBrawlLevelItem>? OnClickToggleBack;

	private bool IsFinalAdventure;

	private const string DefaultColor = "FFFFFF";

	private const string DarkColor = "B2B2B2";

	public DangoBrawlLevelData? LevelData { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickLevel));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
	}

	public override void Refresh(DangoBrawlLevelData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		LevelData = data;
		bool flag = data.BgStyle == EDangoBrawlLevelBgStyle.Adventure;
		IsFinalAdventure = flag && data.IsLast;
		FColor color = FColor.FromHex(data.IsLocked ? "B2B2B2" : "FFFFFF");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), data.SimpleName);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(!IsFinalAdventure);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(IsFinalAdventure);
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(data.IsLocked);
		}
		UUIItem? item6 = GetItem(8);
		if (item6 != null)
		{
			item6.SetUIActive(!data.IsLocked);
		}
		UUIItem? item7 = GetItem(11);
		if (item7 != null)
		{
			item7.SetUIActive(data.IsPassed);
		}
		SetRedDotVisible(data.IsNew);
		if (flag)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!data.IsLast);
			}
			UUISprite? sprite2 = GetSprite(14);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(data.IsLast);
			}
			UUISprite? sprite3 = GetSprite(5);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetColor(color);
			}
			UUISprite? sprite4 = GetSprite(14);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetColor(color);
			}
			UUISprite? sprite5 = GetSprite(6);
			if (sprite5 != null)
			{
				((UUIItem)sprite5).SetColor(color);
			}
			string resourceId = $"SP_DangoBrawlRome{gridIndex + 1}";
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
			if (IsFinalAdventure)
			{
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_DangoBrawlSwordHardSel");
				SetSpriteByPath(resourcePath2, GetSprite(14), setSize: false);
			}
		}
		else
		{
			SetTextureByPath(data.Icon, GetTexture(2));
			SetTextureByPath(data.SelIcon, GetTexture(3));
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetColor(color);
			}
			UUITexture? texture2 = GetTexture(3);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetColor(color);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false, fireEvent);
	}

	private void SetToggleState(bool state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!state);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(state);
		}
	}

	private bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			return (int)extendToggle.GetToggleState() != 1;
		}
		return true;
	}

	public void SetRedDotVisible(bool isNew)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(isNew);
		}
	}

	private void OnClickLevel(EToggleState state)
	{
		if (LevelData != null)
		{
			OnClickToggleBack?.Invoke(this);
		}
	}
}
