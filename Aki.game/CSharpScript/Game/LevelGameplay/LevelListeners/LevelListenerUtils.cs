using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelListenerUtils
{
	private static List<FieldInfo> GetAllFields(Type type)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		list.AddRange(type.GetFields(BindingFlags.Instance | BindingFlags.Public));
		Type type2 = type;
		while (type2 != null && type2 != typeof(object))
		{
			FieldInfo[] fields = type2.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!(fieldInfo.DeclaringType != type2))
				{
					list.Add(fieldInfo);
				}
			}
			type2 = type2.BaseType;
		}
		list.Reverse();
		return list;
	}

	public static bool ClearListener<T>(T listener, T listenerTemplate) where T : LevelListenerBase
	{
		foreach (FieldInfo allField in GetAllFields(listener.GetType()))
		{
			object value = allField.GetValue(listenerTemplate);
			if (value == null)
			{
				allField.SetValue(listener, null);
			}
			else if (allField.FieldType.IsValueType)
			{
				allField.SetValue(listener, value);
			}
			else if (allField.FieldType == typeof(string))
			{
				allField.SetValue(listener, value);
			}
			else if (!ClearObject(allField.GetValue(listener)))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Listener", listener.GetType().Name);
				buffer[1] = ("Field", allField.Name);
				instance.Error((ELogModule)300, (ELogAuthor)40, "监听器存在未定义清理方式的Object", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		return true;
	}

	private static bool ClearObject(object? obj)
	{
		if (obj == null)
		{
			return true;
		}
		if (obj is Stat || obj is Delegate)
		{
			return true;
		}
		if (obj is IList list)
		{
			list.Clear();
			return true;
		}
		IClearable val = (IClearable)((obj is IClearable) ? obj : null);
		if (val != null)
		{
			val.Clear();
			return true;
		}
		if (obj is IDictionary dictionary)
		{
			dictionary.Clear();
			return true;
		}
		IClear val2 = (IClear)((obj is IClear) ? obj : null);
		if (val2 != null)
		{
			return val2.ClearObject();
		}
		Type type = obj.GetType();
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(HashSet<>) || genericTypeDefinition == typeof(TArray<>) || genericTypeDefinition == typeof(TSet<>) || genericTypeDefinition == typeof(TMap<, >) || genericTypeDefinition == typeof(ConditionalWeakTable<, >) || genericTypeDefinition == typeof(WeakSet<>) || genericTypeDefinition == typeof(WeakMap<, >))
			{
				((dynamic)obj).Clear();
				return true;
			}
		}
		return false;
	}
}
