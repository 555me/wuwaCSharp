using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryWeaponData
{
	private readonly int Id;

	private bool IsUnlockInternal;

	public List<int> PluginTags = new List<int>();

	public List<int> SuitId = new List<int>();

	public Dictionary<int, int> ExtraSuitAddEnhanceLevel = new Dictionary<int, int>();

	public bool IsShowReward;

	public string Desc = "";

	public List<string> DescArgs = new List<string>();

	public string DescSimple = "";

	public List<string> DescSimpleArgs = new List<string>();

	public int WeaponId => Id;

	public bool IsUnlock => IsUnlockInternal;

	public Nullable Config => HonamiStoryConfig.Instance.GetWeaponConfig(Id);

	public EHonamiStoryWeaponType WeaponType
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryWeapon value = Config.Value;
			return (EHonamiStoryWeaponType)value.Type;
		}
	}

	public HonamiStoryWeaponData(int id)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		IsUnlockInternal = false;
		Nullable config = Config;
		HonamiStoryWeapon value = config.Value;
		PluginTags = new List<int>(value.PluginTags());
		value = config.Value;
		SuitId = new List<int>(value.SuitId());
		ExtraSuitAddEnhanceLevel = new Dictionary<int, int>();
		value = config.Value;
		foreach (KeyValuePair<int, int> item in value.ExtraSuitAddEnhanceLevel())
		{
			ExtraSuitAddEnhanceLevel.Add(item.Key, item.Value);
		}
		value = config.Value;
		IsShowReward = value.IsShowReward;
		value = config.Value;
		Desc = value.AttributesDescription;
		value = config.Value;
		DescArgs = new List<string>(value.AttributesDescriptionArgs());
		value = config.Value;
		DescSimple = value.AttributesDescriptionSimple;
		value = config.Value;
		DescSimpleArgs = new List<string>(value.AttributesDescriptionSimpleArgs());
	}

	public void SetUnlock(bool isUnlock)
	{
		IsUnlockInternal = isUnlock;
	}
}
