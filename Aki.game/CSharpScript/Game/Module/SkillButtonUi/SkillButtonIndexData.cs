using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonIndexData
{
	public bool IsNormalButtonTypeList;

	public IList<int> ButtonTypeList = new List<int>();

	public List<SkillButtonIndex> ButtonIndexConfigList = new List<SkillButtonIndex>();

	public bool ButtonIndexIsDesktop;

	public List<int> DefaultButtonTypeList = new List<int>();

	public readonly List<int[]> ButtonIndexTagIdList = new List<int[]>();

	public readonly HashSet<int> ButtonIndexTagIdSet = new HashSet<int>();

	public readonly List<List<int>> ButtonIndexTypeList = new List<List<int>>();

	public readonly Dictionary<int, List<int>> ButtonTypeTagMap = new Dictionary<int, List<int>>();

	public int[] MotorPadButtonTypeList = Array.Empty<int>();

	public bool IsRoundJoystick;

	public readonly Dictionary<int, int[]> MotorPadButtonTypeTagMap = new Dictionary<int, int[]>();

	public readonly Dictionary<int, int[]> MotorJoystickPadButtonTypeTagMap = new Dictionary<int, int[]>();

	public void RefreshSkillButtonIndex(EntityHandle? entityHandle)
	{
		IsNormalButtonTypeList = false;
		BaseTagComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseTagComponent>();
		int num = 0;
		foreach (int[] buttonIndexTagId in ButtonIndexTagIdList)
		{
			bool flag = true;
			int[] array = buttonIndexTagId;
			foreach (int tagId in array)
			{
				if (!component.HasTag(tagId))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				ButtonTypeList = ButtonIndexTypeList[num];
				return;
			}
			num++;
		}
		foreach (KeyValuePair<int, List<int>> item in ButtonTypeTagMap)
		{
			int key = item.Key;
			List<int> value = item.Value;
			if (component.HasTag(key))
			{
				ButtonTypeList = value;
				return;
			}
		}
		ButtonTypeList = DefaultButtonTypeList;
		IsNormalButtonTypeList = true;
	}

	public void RefreshSkillButtonIndexByTag(EntityHandle? entityHandle, int tagId)
	{
		if (!IsNormalButtonTypeList)
		{
			RefreshSkillButtonIndex(entityHandle);
			return;
		}
		IsNormalButtonTypeList = false;
		if (ButtonIndexTagIdSet.Contains(tagId))
		{
			RefreshSkillButtonIndex(entityHandle);
			return;
		}
		if (ButtonTypeTagMap.TryGetValue(tagId, out List<int> value))
		{
			ButtonTypeList = value;
			return;
		}
		ButtonTypeList = DefaultButtonTypeList;
		IsNormalButtonTypeList = true;
	}

	public void UpdateSkillButtonIndexConfigList(IReadOnlyList<SkillButtonIndex> skillButtonIndexConfigList, bool isDesktop)
	{
		ButtonIndexIsDesktop = isDesktop;
		ButtonIndexConfigList.Clear();
		ButtonIndexConfigList.AddRange(skillButtonIndexConfigList);
		ButtonIndexConfigList.Sort((SkillButtonIndex a, SkillButtonIndex b) => a.Id.CompareTo(b.Id));
		UpdateConfigInner();
	}

	public void UpdateSkillButtonIndexConfig(Nullable skillButtonIndexConfig, bool isDesktop)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ButtonIndexIsDesktop = isDesktop;
		ButtonIndexConfigList.Clear();
		if (skillButtonIndexConfig.HasValue)
		{
			ButtonIndexConfigList.Add(skillButtonIndexConfig.Value);
		}
		UpdateConfigInner();
	}

	public void UpdateIsDesktop(bool isDesktop)
	{
		if (ButtonIndexIsDesktop != isDesktop)
		{
			ButtonIndexIsDesktop = isDesktop;
			UpdateConfigInner();
		}
	}

	private void UpdateConfigInner()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		ButtonIndexTagIdList.Clear();
		ButtonIndexTagIdSet.Clear();
		ButtonIndexTypeList.Clear();
		ButtonTypeTagMap.Clear();
		DefaultButtonTypeList.Clear();
		if (ButtonIndexConfigList.Count <= 0)
		{
			return;
		}
		foreach (SkillButtonIndex buttonIndexConfig in ButtonIndexConfigList)
		{
			SkillButtonIndex current = buttonIndexConfig;
			foreach (GameplayTagArray item in current.TagListIter())
			{
				GameplayTagArray current2 = item;
				List<int> list = new List<int>();
				for (int i = 0; i < current2.ArrayStringLength; i++)
				{
					string text = current2.ArrayString(i);
					int? num = GameplayTagUtils.GetTagIdByName(text);
					if (num.HasValue && num != 0)
					{
						list.Add(num.Value);
						ButtonIndexTagIdSet.Add(num.Value);
						continue;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("tag", text);
					buffer[1] = ("Id", current.Id);
					instance.Error((ELogModule)35, (ELogAuthor)17, "技能按钮索引配置了不存在的Tag", (ReadOnlySpan<(string, object)>)buffer);
				}
				if (list.Count == 0)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "技能按钮索引组合Tag出现空元素，请确认改数组最后一个元素后面没有逗号", new ReadOnlySpan<(string, object)>(("Id", (object)current.Id)));
					break;
				}
				ButtonIndexTagIdList.Add(list.ToArray());
			}
			if (ButtonIndexIsDesktop)
			{
				foreach (IntArray item2 in current.TagDesktopButtonTypeListIter())
				{
					IntArray current3 = item2;
					List<int> list2 = new List<int>();
					for (int j = 0; j < current3.ArrayIntLength; j++)
					{
						list2.Add(current3.ArrayInt(j));
					}
					ButtonIndexTypeList.Add(list2);
				}
			}
			else
			{
				foreach (IntArray item3 in current.TagPadButtonTypeListIter())
				{
					IntArray current4 = item3;
					List<int> list3 = new List<int>();
					for (int k = 0; k < current4.ArrayIntLength; k++)
					{
						list3.Add(current4.ArrayInt(k));
					}
					ButtonIndexTypeList.Add(list3);
				}
			}
			if (ButtonIndexTagIdList.Count != ButtonIndexTypeList.Count)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Id", current.Id);
				buffer2[1] = ("TagLength", ButtonIndexTagIdList.Count);
				buffer2[2] = ("ButtonLength", ButtonIndexTypeList.Count);
				instance2.Error((ELogModule)35, (ELogAuthor)17, "技能按钮索引组合Tag和按钮索引数组的数量不匹配", (ReadOnlySpan<(string, object)>)buffer2);
			}
			IntArray value2;
			if (ButtonIndexIsDesktop)
			{
				foreach (DicIntIntArray item4 in current.DesktopButtonTypeMapIter())
				{
					DicIntIntArray current5 = item4;
					int key = current5.Key;
					Nullable value = current5.Value;
					if (!value.HasValue)
					{
						continue;
					}
					List<int> list4 = new List<int>();
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						value2 = value.Value;
						if (num3 >= value2.ArrayIntLength)
						{
							break;
						}
						value2 = value.Value;
						list4.Add(value2.ArrayInt(num2));
						num2++;
					}
					ButtonTypeTagMap[key] = list4;
				}
			}
			else
			{
				foreach (DicIntIntArray item5 in current.PadButtonTypeMapIter())
				{
					DicIntIntArray current6 = item5;
					int key2 = current6.Key;
					Nullable value3 = current6.Value;
					if (!value3.HasValue)
					{
						continue;
					}
					List<int> list5 = new List<int>();
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						value2 = value3.Value;
						if (num5 >= value2.ArrayIntLength)
						{
							break;
						}
						value2 = value3.Value;
						list5.Add(value2.ArrayInt(num4));
						num4++;
					}
					ButtonTypeTagMap[key2] = list5;
				}
			}
			if (DefaultButtonTypeList.Count > 0)
			{
				continue;
			}
			if (ButtonIndexIsDesktop)
			{
				foreach (int item6 in current.DesktopButtonTypeListIter())
				{
					DefaultButtonTypeList.Add(item6);
				}
				continue;
			}
			foreach (int item7 in current.PadButtonTypeListIter())
			{
				DefaultButtonTypeList.Add(item7);
			}
		}
	}

	public void RefreshMotorPadSkillButtonIndex(EntityHandle entityHandle, bool isRoundJoystick)
	{
		IsRoundJoystick = isRoundJoystick;
		BaseTagComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseTagComponent>();
		foreach (var (tagId, motorPadButtonTypeList) in IsRoundJoystick ? MotorJoystickPadButtonTypeTagMap : MotorPadButtonTypeTagMap)
		{
			if (component.HasTag(tagId))
			{
				MotorPadButtonTypeList = motorPadButtonTypeList;
				break;
			}
		}
	}

	public void InitMotorPadSkillButtonIndexConfig()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		MotorPadButtonTypeTagMap.Clear();
		MotorJoystickPadButtonTypeTagMap.Clear();
		foreach (SkillButtonIndex buttonIndexConfig in ButtonIndexConfigList)
		{
			SkillButtonIndex current = buttonIndexConfig;
			IntArray value;
			foreach (DicIntIntArray item in current.MotorPadButtonTypeMapIter())
			{
				DicIntIntArray current2 = item;
				Dictionary<int, int[]> motorPadButtonTypeTagMap = MotorPadButtonTypeTagMap;
				int key = current2.Key;
				value = current2.Value.Value;
				motorPadButtonTypeTagMap[key] = value.GetArrayIntBytes().ToArray();
			}
			foreach (DicIntIntArray item2 in current.MotorJoystickPadButtonTypeMapIter())
			{
				DicIntIntArray current3 = item2;
				Dictionary<int, int[]> motorJoystickPadButtonTypeTagMap = MotorJoystickPadButtonTypeTagMap;
				int key2 = current3.Key;
				value = current3.Value.Value;
				motorJoystickPadButtonTypeTagMap[key2] = value.GetArrayIntBytes().ToArray();
			}
		}
	}
}
