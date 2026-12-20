using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeInfo
{
	public RogueGainEntry RoleEntry;

	public RogueGainEntry? PhantomEntry;

	public List<RogueGainEntry> BuffEntryList;

	public Dictionary<int, int> ElementDict;

	public List<RogueGainEntry> SpecialEntryList;

	public Dictionary<int, int> AttributeDict = new Dictionary<int, int>();

	public RoguelikeInfo(RoguelikeInstInfo roguelikeInfo)
	{
		RoleEntry = new RogueGainEntry(roguelikeInfo.RoleEntry);
		if (roguelikeInfo.PhantomEntry != null)
		{
			PhantomEntry = new RogueGainEntry(roguelikeInfo.PhantomEntry);
		}
		BuffEntryList = new List<RogueGainEntry>();
		if (roguelikeInfo.BuffEntryList != null)
		{
			foreach (RogueGainEntry buffEntry in roguelikeInfo.BuffEntryList)
			{
				BuffEntryList.Add(new RogueGainEntry(buffEntry));
			}
		}
		ElementDict = new Dictionary<int, int>();
		if (roguelikeInfo.ElementDict != null)
		{
			foreach (KeyValuePair<int, int> item in roguelikeInfo.ElementDict)
			{
				int value = item.Value;
				if (value != 0)
				{
					ElementDict.Add(item.Key, value);
				}
			}
		}
		SpecialEntryList = new List<RogueGainEntry>();
		if (roguelikeInfo.MiraclecreationList == null)
		{
			return;
		}
		foreach (RogueGainEntry miraclecreation in roguelikeInfo.MiraclecreationList)
		{
			SpecialEntryList.Add(new RogueGainEntry(miraclecreation));
		}
	}

	public void Update(RoguelikeGainDataUpdateNotify notify)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Invalid comparison between Unknown and I4
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Invalid comparison between Unknown and I4
		if ((int)notify.GainDataUpdateType == 2)
		{
			if (notify.RogueGainEntry != null)
			{
				RoguelikeGainDataType type = notify.RogueGainEntry.Type;
				switch (type - 1)
				{
				default:
					if ((int)type == 8)
					{
						int num2 = SpecialEntryList.FindIndex((RogueGainEntry entry) => entry.IncId == notify.RogueGainEntry.IncId);
						if (num2 != -1)
						{
							SpecialEntryList[num2] = new RogueGainEntry(notify.RogueGainEntry);
						}
					}
					break;
				case 2:
					RoleEntry = new RogueGainEntry(notify.RogueGainEntry);
					break;
				case 0:
					PhantomEntry = new RogueGainEntry(notify.RogueGainEntry);
					break;
				case 3:
				{
					int num = BuffEntryList.FindIndex((RogueGainEntry entry) => entry.IncId == notify.RogueGainEntry.IncId);
					if (num != -1)
					{
						BuffEntryList[num] = new RogueGainEntry(notify.RogueGainEntry);
					}
					break;
				}
				case 1:
					break;
				}
			}
		}
		else if ((int)notify.GainDataUpdateType == 0)
		{
			if (notify.RogueGainEntry != null)
			{
				RoguelikeGainDataType type = notify.RogueGainEntry.Type;
				if ((int)type != 1)
				{
					if ((int)type != 4)
					{
						if ((int)type == 8)
						{
							SpecialEntryList.Add(new RogueGainEntry(notify.RogueGainEntry));
						}
					}
					else
					{
						BuffEntryList.Add(new RogueGainEntry(notify.RogueGainEntry));
					}
				}
				else
				{
					PhantomEntry = new RogueGainEntry(notify.RogueGainEntry);
				}
			}
		}
		else if ((int)notify.GainDataUpdateType == 1 && notify.RogueGainEntry != null)
		{
			RoguelikeGainDataType type = notify.RogueGainEntry.Type;
			if ((int)type != 1)
			{
				if ((int)type != 4)
				{
					if ((int)type == 8)
					{
						int num3 = SpecialEntryList.FindIndex((RogueGainEntry entry) => entry.IncId == notify.RogueGainEntry.IncId);
						if (num3 != -1)
						{
							SpecialEntryList.RemoveAt(num3);
						}
					}
				}
				else
				{
					int num4 = BuffEntryList.FindIndex((RogueGainEntry entry) => entry.IncId == notify.RogueGainEntry.IncId);
					if (num4 != -1)
					{
						BuffEntryList.RemoveAt(num4);
					}
				}
			}
			else
			{
				PhantomEntry = null;
			}
		}
		ElementDict = new Dictionary<int, int>();
		if (notify.ElementDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in notify.ElementDict)
		{
			int value = item.Value;
			if (value != 0)
			{
				ElementDict.Add(item.Key, value);
			}
		}
	}

	public bool GetIsUnlock(AffixEntry affixEntry)
	{
		foreach (KeyValuePair<int, int> item in affixEntry.ElementDict)
		{
			int key = item.Key;
			int value = item.Value;
			int num = 0;
			if (ElementDict.TryGetValue(key, out var value2))
			{
				num = value2;
			}
			if (num < value)
			{
				return false;
			}
		}
		return true;
	}

	public float GetAttributeValue(int attrId)
	{
		int value;
		if (AttributeDict.Count > 0)
		{
			return AttributeDict.TryGetValue(attrId, out value) ? value : 0;
		}
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		if (teamNormalRoleItems.Count <= 0)
		{
			return 0f;
		}
		return RoleModel.Instance.GetRoleDataById(teamNormalRoleItems[0].GetConfigId)?.GetShowAttributeValueById(attrId) ?? 0f;
	}

	public List<AttrListScrollData> GetShowAttrList()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeDict.Count > 0)
		{
			List<AttrListScrollData> list = new List<AttrListScrollData>();
			IReadOnlyList<PropertyIndex> propertyIndexList = PropertyIndexConfig.Instance.GetPropertyIndexList();
			if (propertyIndexList == null)
			{
				return list;
			}
			foreach (PropertyIndex item in propertyIndexList)
			{
				PropertyIndex current = item;
				if (current.IsShow)
				{
					int num = (AttributeDict.TryGetValue(current.Id, out var value) ? value : 0);
					list.Add(new RoleAttrListScrollData(current.Id, num, 0.0, current.Priority, isRatio: false, CommonComponentDefine.EAttributeType.NormalType));
				}
			}
			list.Sort((AttrListScrollData a, AttrListScrollData b) => a.Priority - b.Priority);
			return list;
		}
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		if (teamNormalRoleItems.Count <= 0)
		{
			return new List<AttrListScrollData>();
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(teamNormalRoleItems[0].GetConfigId);
		if (roleDataById == null)
		{
			return new List<AttrListScrollData>();
		}
		return roleDataById.GetShowAttrList();
	}
}
