using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class SurvivorsRogueGainData
{
	private const int PERMYRIAD_RATIO = 10000;

	private readonly Dictionary<int, SurvivorsGainData> GainMap = new Dictionary<int, SurvivorsGainData>();

	private readonly Dictionary<int, SurvivorsRoleGainData> RoleGainMap = new Dictionary<int, SurvivorsRoleGainData>();

	public readonly Dictionary<int, SurvivorsWeaponGainData> WeaponGainMap = new Dictionary<int, SurvivorsWeaponGainData>();

	private readonly Dictionary<int, SurvivorsItemGainData> ItemGainMap = new Dictionary<int, SurvivorsItemGainData>();

	public int WeaponMaxCount;

	public List<int> WeaponUnlockWaves = new List<int>();

	public int WeaponUiMaxShowCount => ConfigCommonParamById.GetIntConfig("SurvivorsRogueWeaponUiMaxCount").GetValueOrDefault();

	public static SurvivorsRogueGainData Create()
	{
		return new SurvivorsRogueGainData();
	}

	public void InitGain(IList<SurvivorsGainData> dataList, int weaponMaxCount, IList<int> weaponUnlockWaves)
	{
		Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			AddGain(dataList[i]);
		}
		WeaponMaxCount = weaponMaxCount;
		WeaponUnlockWaves.Clear();
		for (int j = 0; j < weaponUnlockWaves.Count; j++)
		{
			WeaponUnlockWaves.Add(weaponUnlockWaves[j]);
		}
	}

	public void Clear()
	{
		RoleGainMap.Clear();
		WeaponGainMap.Clear();
		ItemGainMap.Clear();
		GainMap.Clear();
		WeaponMaxCount = 0;
		WeaponUnlockWaves.Clear();
	}

	public void AddGain(SurvivorsGainData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		DataOneofCase dataCase = data.DataCase;
		switch (dataCase - 1)
		{
		case 0:
		{
			SurvivorsRoleGainData survivorsRoleGainData = new SurvivorsRoleGainData(data.IncId, data.ConfigId, data.SurvivorsRole);
			RoleGainMap[data.IncId] = survivorsRoleGainData;
			GainMap[data.IncId] = survivorsRoleGainData;
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("Type", (int)survivorsRoleGainData.Type);
			buffer3[1] = ("Id", survivorsRoleGainData.ConfigId);
			buffer3[2] = ("IncId", survivorsRoleGainData.IncId);
			instance4.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 新增角色增益", (ReadOnlySpan<(string, object)>)buffer3);
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueRoleGainUpdate, data.ConfigId);
			break;
		}
		case 1:
		{
			SurvivorsWeaponGainData survivorsWeaponGainData = new SurvivorsWeaponGainData(data.IncId, data.ConfigId, data.SurvivorsWeapon);
			WeaponGainMap[data.IncId] = survivorsWeaponGainData;
			GainMap[data.IncId] = survivorsWeaponGainData;
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Type", (int)survivorsWeaponGainData.Type);
			buffer2[1] = ("Id", survivorsWeaponGainData.ConfigId);
			buffer2[2] = ("IncId", survivorsWeaponGainData.IncId);
			instance3.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 新增武器增益", (ReadOnlySpan<(string, object)>)buffer2);
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueWeaponGainUpdate, data.ConfigId, p2: true);
			break;
		}
		case 2:
		{
			SurvivorsItemGainData survivorsItemGainData = new SurvivorsItemGainData(data.IncId, data.ConfigId, data.SurvivorsToken);
			ItemGainMap[data.IncId] = survivorsItemGainData;
			GainMap[data.IncId] = survivorsItemGainData;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Type", (int)survivorsItemGainData.Type);
			buffer[1] = ("Id", survivorsItemGainData.ConfigId);
			buffer[2] = ("IncId", survivorsItemGainData.IncId);
			instance2.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 新增道具增益", (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		default:
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Type", ((object)data.DataCase/*cast due to constrained. prefix*/).ToString());
			instance.Error((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 增益信息类型未实现", new ReadOnlySpan<(string, object)>(in reference));
			break;
		}
		}
	}

	public void UpdateGain(SurvivorsGainData data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (GainMap.TryGetValue(data.IncId, out SurvivorsGainData _))
		{
			DataOneofCase dataCase = data.DataCase;
			switch (dataCase - 1)
			{
			case 0:
				RoleGainMap[data.IncId].Data = data.SurvivorsRole;
				EventSystem.Instance.Emit(EEventName.SurvivorsRogueRoleGainUpdate, data.ConfigId);
				break;
			case 1:
			{
				SurvivorsWeaponGainData survivorsWeaponGainData = WeaponGainMap[data.IncId];
				bool p = survivorsWeaponGainData.Data.Level < data.SurvivorsWeapon.Level;
				survivorsWeaponGainData.Data = data.SurvivorsWeapon;
				EventSystem.Instance.Emit(EEventName.SurvivorsRogueWeaponGainUpdate, data.ConfigId, p);
				break;
			}
			case 2:
				ItemGainMap[data.IncId].Data = data.SurvivorsToken;
				break;
			default:
			{
				Log instance = Log.Instance;
				(string, object) reference = ("Type", ((object)data.DataCase/*cast due to constrained. prefix*/).ToString());
				instance.Error((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 增益信息更新类型未实现", new ReadOnlySpan<(string, object)>(in reference));
				break;
			}
			}
		}
	}

	public void RemoveGain(int incId)
	{
		if (GainMap.ContainsKey(incId))
		{
			RoleGainMap.Remove(incId);
			WeaponGainMap.Remove(incId);
			ItemGainMap.Remove(incId);
			GainMap.Remove(incId);
			Log.Instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 删除增益", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
	}

	public SurvivorsRoleGainData? GetRoleGainData()
	{
		using (Dictionary<int, SurvivorsRoleGainData>.ValueCollection.Enumerator enumerator = RoleGainMap.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	public List<SurvivorsItemGainData> GetItemGainList()
	{
		List<SurvivorsItemGainData> list = new List<SurvivorsItemGainData>();
		foreach (SurvivorsItemGainData value in ItemGainMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<SurvivorsWeaponGainData> GetWeaponGainList()
	{
		List<SurvivorsWeaponGainData> list = new List<SurvivorsWeaponGainData>();
		foreach (SurvivorsWeaponGainData value in WeaponGainMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public SurvivorsWeaponGainData? GetWeaponDataByWeaponId(int weaponId)
	{
		foreach (SurvivorsWeaponGainData value in WeaponGainMap.Values)
		{
			if (value.ConfigId == weaponId)
			{
				return value;
			}
		}
		return null;
	}

	public int GetWeaponBondOwnedWeaponId(int previewWeaponId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(previewWeaponId);
		if (!survivorsWeapon.HasValue)
		{
			return 0;
		}
		foreach (SurvivorsWeaponGainData value in WeaponGainMap.Values)
		{
			if (value.Data.WeaponBondId == 0)
			{
				if (ContainsBindWeaponId(survivorsWeapon.Value, value.ConfigId))
				{
					return value.ConfigId;
				}
				Nullable survivorsWeapon2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(value.ConfigId);
				if (survivorsWeapon2.HasValue && ContainsBindWeaponId(survivorsWeapon2.Value, previewWeaponId))
				{
					return value.ConfigId;
				}
			}
		}
		return 0;
	}

	private static bool ContainsBindWeaponId(SurvivorsWeapon config, int weaponId)
	{
		for (int i = 0; i < config.BindWeaponsIdLength; i++)
		{
			if (config.BindWeaponsId(i) == weaponId)
			{
				return true;
			}
		}
		return false;
	}

	public List<ISurvivorsWeaponWithBondInfo> GetWeaponGainListWithBondInfo(IReadOnlyList<SurvivorsWeaponGainData>? weaponList = null)
	{
		if (weaponList == null)
		{
			weaponList = GetWeaponGainList();
		}
		Dictionary<int, SurvivorsWeaponGainData> dictionary = new Dictionary<int, SurvivorsWeaponGainData>();
		for (int i = 0; i < weaponList.Count; i++)
		{
			dictionary[weaponList[i].ConfigId] = weaponList[i];
		}
		List<ISurvivorsWeaponWithBondInfo> list = new List<ISurvivorsWeaponWithBondInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		for (int j = 0; j < weaponList.Count; j++)
		{
			SurvivorsWeaponGainData survivorsWeaponGainData = weaponList[j];
			if (!hashSet.Contains(survivorsWeaponGainData.IncId))
			{
				int weaponBondId = survivorsWeaponGainData.Data.WeaponBondId;
				SurvivorsWeaponGainData survivorsWeaponGainData2 = ((weaponBondId > 0 && dictionary.TryGetValue(weaponBondId, out var value)) ? value : null);
				bool flag = survivorsWeaponGainData2 != null && !hashSet.Contains(survivorsWeaponGainData2.IncId);
				list.Add(new SurvivorsWeaponWithBondInfo
				{
					WeaponData = survivorsWeaponGainData,
					BondPosition = (flag ? 1 : 0)
				});
				hashSet.Add(survivorsWeaponGainData.IncId);
				if (flag && survivorsWeaponGainData2 != null)
				{
					list.Add(new SurvivorsWeaponWithBondInfo
					{
						WeaponData = survivorsWeaponGainData2,
						BondPosition = -1
					});
					hashSet.Add(survivorsWeaponGainData2.IncId);
				}
			}
		}
		return list;
	}

	public List<ISurvivorsWeaponGridData> GetWeaponGridDataList(IReadOnlyList<ISurvivorsWeaponWithBondInfo>? weaponGridList = null, int? weaponMaxCount = null)
	{
		if (weaponGridList == null)
		{
			weaponGridList = GetWeaponGainListWithBondInfo();
		}
		if (!weaponMaxCount.HasValue)
		{
			weaponMaxCount = WeaponMaxCount;
		}
		List<ISurvivorsWeaponGridData> list = new List<ISurvivorsWeaponGridData>();
		int num = ((WeaponUiMaxShowCount > weaponMaxCount.Value) ? WeaponUiMaxShowCount : weaponMaxCount.Value);
		for (int i = 0; i < num; i++)
		{
			if (weaponGridList.Count <= i)
			{
				if (weaponMaxCount.Value <= i)
				{
					list.Add(new SurvivorsWeaponGridData
					{
						IsLock = false,
						IsDisable = true
					});
				}
				else
				{
					int? unlockBatch = ((i < WeaponUnlockWaves.Count) ? new int?(WeaponUnlockWaves[i]) : ((int?)null));
					list.Add(new SurvivorsWeaponGridData
					{
						IsLock = true,
						IsDisable = false,
						UnlockBatch = unlockBatch
					});
				}
			}
			else
			{
				ISurvivorsWeaponWithBondInfo survivorsWeaponWithBondInfo = weaponGridList[i];
				list.Add(new SurvivorsWeaponGridData
				{
					WeaponData = survivorsWeaponWithBondInfo.WeaponData,
					IsLock = false,
					IsDisable = false,
					BondPosition = survivorsWeaponWithBondInfo.BondPosition
				});
			}
		}
		return list;
	}

	public float GetRoleSpecialPropertyValue(int propertyId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRoleGainData roleGainData = GetRoleGainData();
		if (roleGainData == null)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < roleGainData.Data.Affixs.Count; i++)
		{
			int lvId = roleGainData.Data.Affixs[i];
			Nullable survivorsRoleLv = SurvivorsRogueConfig.Instance.GetSurvivorsRoleLv(lvId);
			if (!survivorsRoleLv.HasValue)
			{
				continue;
			}
			SurvivorsRoleLv value = survivorsRoleLv.Value;
			if (value.PropertyId == propertyId)
			{
				value = survivorsRoleLv.Value;
				if (value.BuffCategoryType == 1)
				{
					float num2 = num;
					value = survivorsRoleLv.Value;
					num = num2 + (float)value.PropertyValue / 10000f;
				}
			}
		}
		return num;
	}
}
