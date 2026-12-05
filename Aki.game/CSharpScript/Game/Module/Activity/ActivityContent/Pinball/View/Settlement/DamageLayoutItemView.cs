using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class DamageLayoutItemView : GridProxyAbstract<IDamageLayoutItemData>
{
	private enum EDamageLayoutItemComponent
	{
		SpriteBg,
		HeadTexture,
		TextName,
		SpriteBarBg,
		SpriteSuccessBar,
		SpriteFailBar,
		TextDamageProgressPercent,
		TextDamageProgress
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IDamageLayoutItemData data, bool isSelected, int gridIndex)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(data.RoleId);
		if (!pinballRoleConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)data.RoleId)));
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		PinballRoleConfig value = pinballRoleConfigById.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		if (!roleConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "角色表角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)data.RoleId)));
			return;
		}
		value = pinballRoleConfigById.Value;
		TrySetTextureByPath(value.MiddleIcon, GetTexture(1));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(2);
		RoleInfo value2 = roleConfig.Value;
		instance2.TrySetLocalTextNew(text, value2.Name);
		UUIText? text2 = GetText(7);
		if (text2 != null)
		{
			text2.SetText(((int)Math.Round(data.Damage * 100f)).ToString(), true);
		}
		if (data.IsWin)
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				sprite.SetFillAmount(data.Damage);
			}
		}
		else
		{
			UUISprite? sprite2 = GetSprite(5);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(data.Damage);
			}
		}
		UUISprite? sprite3 = GetSprite(4);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(data.IsWin);
		}
		UUISprite? sprite4 = GetSprite(5);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(!data.IsWin);
		}
		UUISprite? sprite5 = GetSprite(0);
		if (sprite5 != null)
		{
			bool flag = !data.IsWin;
			Nullable val = ((UUIItem)GetSprite(0)).changeColor;
			((UUIItem)sprite5).SetChangeColor(flag, ref val);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			bool flag2 = !data.IsWin;
			Nullable val = ((UUIItem)GetText(2)).changeColor;
			((UUIItem)text3).SetChangeColor(flag2, ref val);
		}
		UUISprite? sprite6 = GetSprite(3);
		if (sprite6 != null)
		{
			bool flag3 = !data.IsWin;
			Nullable val = ((UUIItem)GetSprite(3)).changeColor;
			((UUIItem)sprite6).SetChangeColor(flag3, ref val);
		}
		UUIText? text4 = GetText(6);
		if (text4 != null)
		{
			bool flag4 = !data.IsWin;
			Nullable val = ((UUIItem)GetText(6)).changeColor;
			((UUIItem)text4).SetChangeColor(flag4, ref val);
		}
		UUIText? text5 = GetText(7);
		if (text5 != null)
		{
			bool flag5 = !data.IsWin;
			Nullable val = ((UUIItem)GetText(7)).changeColor;
			((UUIItem)text5).SetChangeColor(flag5, ref val);
		}
	}
}
