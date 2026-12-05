using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.HonamiStory.Data;

public class HonamiStoryPlayerData
{
	private const int INVALID_NUM = -1;

	public int PowerLevel = -1;

	public int LifeSupportLevel = -1;

	public int LifeSupportId = -1;

	private string NormalIconPath = string.Empty;

	private string NormalDangerPath = string.Empty;

	private string MainInstPath = string.Empty;

	private readonly Dictionary<int, int> LifeSupportLevelMap = new Dictionary<int, int>();

	public static HonamiStoryPlayerData Create()
	{
		return new HonamiStoryPlayerData();
	}

	public void SetLifeSupportLevel(int value)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (LifeSupportLevelMap.Count == 0)
		{
			int activityId = HonamiStoryModel.Instance.ActivityId;
			IReadOnlyList<HonamiStoryLifeSupport> lifeSupportList = HonamiStoryConfig.Instance.GetLifeSupportList(activityId);
			if (lifeSupportList == null)
			{
				return;
			}
			foreach (HonamiStoryLifeSupport item in lifeSupportList)
			{
				HonamiStoryLifeSupport current = item;
				LifeSupportLevelMap[current.Level] = current.Id;
			}
		}
		if (LifeSupportLevelMap.TryGetValue(value, out var value2))
		{
			Nullable lifeSupport = HonamiStoryConfig.Instance.GetLifeSupport(value2);
			if (lifeSupport.HasValue)
			{
				LifeSupportLevel = value;
				HonamiStoryLifeSupport value3 = lifeSupport.Value;
				LifeSupportId = value3.Id;
			}
		}
	}

	public int GetCurLevelId(int level)
	{
		return LifeSupportLevelMap.GetValueOrDefault(level, 0);
	}

	public int GetCurMaxValue()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!LifeSupportLevelMap.TryGetValue(LifeSupportLevel, out var value))
		{
			return 0;
		}
		HonamiStoryLifeSupport value2 = HonamiStoryConfig.Instance.GetLifeSupport(value).Value;
		return value2.SteadyValue;
	}

	public void UpdatePowerLevel()
	{
		PowerLevel = HonamiStoryModel.Instance.GetPlayerBackpackData().GetPowerLevel(isForShow: true);
	}

	public int GetLifeSupportMaxLevel()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in LifeSupportLevelMap)
		{
			item.Deconstruct(out var key, out var _);
			num = Math.Max(key, num);
		}
		return num;
	}

	public string GetLifeSupportIcon()
	{
		if (!FunctionModel.Instance.IsOpen(10105))
		{
			if (string.IsNullOrEmpty(MainInstPath))
			{
				MainInstPath = UiResourceConfig.Instance.GetResourcePath("SP_MainBarIconFirst");
			}
			return MainInstPath;
		}
		EFormationAttributeId attrId = EFormationAttributeId.HonamiStoryLifeSupport;
		float value = FormationAttributeController.Instance.GetValue(attrId);
		float max = FormationAttributeController.Instance.GetMax(attrId);
		if (value > max / 2f)
		{
			if (string.IsNullOrEmpty(NormalIconPath))
			{
				NormalIconPath = UiResourceConfig.Instance.GetResourcePath("SP_MainBarIcon");
			}
			return NormalIconPath;
		}
		if (string.IsNullOrEmpty(NormalDangerPath))
		{
			NormalDangerPath = UiResourceConfig.Instance.GetResourcePath("SP_MainBarIconDanger");
		}
		return NormalDangerPath;
	}
}
