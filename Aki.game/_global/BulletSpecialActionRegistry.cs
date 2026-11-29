using System;
using System.Collections.Generic;

public class BulletSpecialActionRegistry : IStaticVariableResetter
{
	private static Dictionary<int, object>? SpecialBulletMapInternal;

	private static HashSet<List<BulletActionOverride>>? CanonicalArraysInternal;

	private static List<List<BulletActionOverride>>? CanonicalSetsInternal;

	private static Dictionary<int, object> SpecialBulletMap => SpecialBulletMapInternal;

	private static HashSet<List<BulletActionOverride>> CanonicalArrays => CanonicalArraysInternal;

	private static List<List<BulletActionOverride>> CanonicalSets => CanonicalSetsInternal;

	static BulletSpecialActionRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SpecialBulletMapInternal = new Dictionary<int, object>();
		CanonicalArraysInternal = new HashSet<List<BulletActionOverride>>();
		CanonicalSetsInternal = new List<List<BulletActionOverride>>();
	}

	public static void ResetStaticDefaultValue()
	{
		SpecialBulletMapInternal = null;
		CanonicalArraysInternal = null;
		CanonicalSetsInternal = null;
	}

	public static void Register<T>(int modelId, EBulletAction type, bool isPersistentAction, params string[] bulletRowNames) where T : BulletActionBase
	{
		if (bulletRowNames.Length == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("modelId", modelId);
			buffer[1] = ("type", type);
			instance.Error((ELogModule)74, (ELogAuthor)21, "特殊Action声明未指定子弹RowName（如需该发射者全部子弹生效请用RegisterForAllBullets）", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			foreach (string bulletRowName in bulletRowNames)
			{
				AddSlot(modelId, bulletRowName, MakeSlot(type, typeof(T), isPersistentAction));
			}
		}
	}

	public static void RegisterForAllBullets<T>(int modelId, EBulletAction type, bool isPersistentAction) where T : BulletActionBase
	{
		AddSlot(modelId, null, MakeSlot(type, typeof(T), isPersistentAction));
	}

	private static BulletActionOverride MakeSlot(EBulletAction type, Type actionClass, bool isPersistentAction)
	{
		return new BulletActionOverride
		{
			Type = type,
			ActionClass = actionClass,
			IsPersistentAction = isPersistentAction
		};
	}

	private static void AddSlot(int modelId, string? bulletRowName, BulletActionOverride slot)
	{
		SpecialBulletMap.TryGetValue(modelId, out object value);
		List<BulletActionOverride> value2;
		if (bulletRowName == null)
		{
			if (value is Dictionary<string, List<BulletActionOverride>>)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "该发射者已按RowName注册特殊子弹，不能再注册全量", new ReadOnlySpan<(string, object)>(("modelId", (object)modelId)));
			}
			else if (value == null)
			{
				SpecialBulletMap[modelId] = new List<BulletActionOverride> { slot };
			}
			else
			{
				AppendSlot((List<BulletActionOverride>)value, slot, modelId, bulletRowName);
			}
		}
		else if (value == null)
		{
			SpecialBulletMap[modelId] = new Dictionary<string, List<BulletActionOverride>> { [bulletRowName] = new List<BulletActionOverride> { slot } };
		}
		else if (!(value is Dictionary<string, List<BulletActionOverride>> dictionary))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("modelId", modelId);
			buffer[1] = ("bulletRowName", bulletRowName);
			instance.Error((ELogModule)74, (ELogAuthor)21, "该发射者已注册全量特殊子弹，不能再按RowName注册", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!dictionary.TryGetValue(bulletRowName, out value2))
		{
			dictionary[bulletRowName] = new List<BulletActionOverride> { slot };
		}
		else
		{
			AppendSlot(value2, slot, modelId, bulletRowName);
		}
	}

	private static void AppendSlot(List<BulletActionOverride> overrides, BulletActionOverride slot, int modelId, string? bulletRowName)
	{
		if (CanonicalArrays.Contains(overrides))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("modelId", modelId);
			buffer[1] = ("bulletRowName", bulletRowName ?? "");
			buffer[2] = ("type", slot.Type);
			instance.Error((ELogModule)74, (ELogAuthor)21, "特殊Action声明过晚：该替换集已被子弹配置使用，新增槽位不会生效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		foreach (BulletActionOverride @override in overrides)
		{
			if (@override.Type == slot.Type)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("modelId", modelId);
				buffer2[1] = ("bulletRowName", bulletRowName ?? "");
				buffer2[2] = ("type", slot.Type);
				instance2.Error((ELogModule)74, (ELogAuthor)21, "特殊Action槽位重复声明", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
		}
		overrides.Add(slot);
	}

	public static List<BulletActionOverride>? GetOverrides(int modelId, string bulletRowName)
	{
		if (!SpecialBulletMap.TryGetValue(modelId, out object value))
		{
			return null;
		}
		if (value is Dictionary<string, List<BulletActionOverride>> dictionary)
		{
			if (!dictionary.TryGetValue(bulletRowName, out var value2))
			{
				return null;
			}
			List<BulletActionOverride> list = ToCanonical(value2);
			if (list != value2)
			{
				dictionary[bulletRowName] = list;
			}
			return list;
		}
		List<BulletActionOverride> list2 = (List<BulletActionOverride>)value;
		List<BulletActionOverride> list3 = ToCanonical(list2);
		if (list3 != list2)
		{
			SpecialBulletMap[modelId] = list3;
		}
		return list3;
	}

	private static List<BulletActionOverride> ToCanonical(List<BulletActionOverride> overrides)
	{
		if (CanonicalArrays.Contains(overrides))
		{
			return overrides;
		}
		overrides.Sort((BulletActionOverride a, BulletActionOverride b) => a.Type - b.Type);
		foreach (List<BulletActionOverride> canonicalSet in CanonicalSets)
		{
			if (ContentEquals(canonicalSet, overrides))
			{
				return canonicalSet;
			}
		}
		CanonicalSets.Add(overrides);
		CanonicalArrays.Add(overrides);
		return overrides;
	}

	private static bool ContentEquals(List<BulletActionOverride> a, List<BulletActionOverride> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			BulletActionOverride bulletActionOverride = a[i];
			BulletActionOverride bulletActionOverride2 = b[i];
			if (bulletActionOverride.Type != bulletActionOverride2.Type || bulletActionOverride.ActionClass != bulletActionOverride2.ActionClass || bulletActionOverride.IsPersistentAction != bulletActionOverride2.IsPersistentAction)
			{
				return false;
			}
		}
		return true;
	}
}
