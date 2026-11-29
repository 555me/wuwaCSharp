using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleLogItem : GridProxyAbstract<DangoBrawlBattleLogInfo>
{
	private enum EComp
	{
		TexQuality,
		TexIcon,
		Bar,
		TxtItemName,
		TxtNum
	}

	private const float DPS_TICK_INTERVAL = 100f;

	private DangoBrawlBattleLogInfo? CurData;

	private TimerHandle? DpsTickHandle;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		base.OnStart();
		DpsTickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnDpsTick, 100f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
		if (DpsTickHandle != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(DpsTickHandle))
			{
				TimerSystem.GameplayTimeInstance.Remove(DpsTickHandle);
			}
			DpsTickHandle = null;
		}
		base.OnBeforeDestroy();
	}

	private void OnDpsTick(float delta)
	{
		if (CurData != null && IsUiActiveInHierarchy())
		{
			DangoBrawlFightingClock dangoBrawlFightingClock = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.FightingClock;
			if (dangoBrawlFightingClock != null)
			{
				SetNumText(CurData, dangoBrawlFightingClock.FightingElapsed);
			}
		}
	}

	private void SetNumText(DangoBrawlBattleLogInfo data, float elapsedMs)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{data.Value}", true);
		}
	}

	public override void Refresh(DangoBrawlBattleLogInfo data, bool isSelected, int gridIndex)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		CurData = data;
		SetNumText(data, (DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.FightingClock)?.FightingElapsed ?? 0f);
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			sprite.SetFillAmount(data.DamagePercent);
		}
		if (sprite != null)
		{
			bool isHeal = data.IsHeal;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(isHeal, ref val);
		}
		string path = "";
		string textStringId = "";
		bool flag = false;
		string path2 = "";
		switch (data.Source)
		{
		case EDangoBrawlDamageSource.Weapon:
		case EDangoBrawlDamageSource.Heal:
		{
			Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(data.ConfigId);
			if (itemConfigById.HasValue)
			{
				DangoBrawlItem value2 = itemConfigById.Value;
				path = value2.IconHandBook;
				value2 = itemConfigById.Value;
				textStringId = value2.Name;
				DangoBrawlConfig instance = DangoBrawlConfig.Instance;
				value2 = itemConfigById.Value;
				Nullable itemQualityConfigById = instance.GetItemQualityConfigById(value2.Quality);
				if (itemQualityConfigById.HasValue)
				{
					flag = true;
					DangoBrawlItemQuality value3 = itemQualityConfigById.Value;
					path2 = value3.HandBookSmallItemIcon;
				}
			}
			break;
		}
		case EDangoBrawlDamageSource.BuffTick:
		case EDangoBrawlDamageSource.BuffWeaponDamage:
		{
			Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(data.ConfigId);
			if (buffConfigById.HasValue)
			{
				DangoBrawlBuff value = buffConfigById.Value;
				path = value.Icon;
				value = buffConfigById.Value;
				textStringId = value.Name;
			}
			break;
		}
		case EDangoBrawlDamageSource.Reflect:
			textStringId = "DangoBrawlBuff_Name_04";
			path = UiResourceConfig.Instance.GetResourcePath("T_BuffIcon_02_a");
			break;
		case EDangoBrawlDamageSource.Lifesteal:
			textStringId = "DangoBrawlBuff_Name_03";
			path = UiResourceConfig.Instance.GetResourcePath("T_BuffIcon_07_a");
			break;
		}
		SetTextureByPath(path, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(path2, texture);
		}
	}
}
