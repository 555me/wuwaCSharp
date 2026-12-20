using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Container;

[StaticVariableRuleIgnore]
public static class MarkSpritePool
{
	public const int MAX_SPRITE_HANDLE_CACHE_TIME = 10000;

	private static readonly Dictionary<int, HashSet<string>> ComponentAndSpriteRefMap = new Dictionary<int, HashSet<string>>();

	private static readonly Dictionary<string, IMarkSpritePoolObj> SpriteHandleCacheMap = new Dictionary<string, IMarkSpritePoolObj>();

	private static readonly List<string> ToRemoveElements = new List<string>();

	public static ULGUISpriteData_BaseObject? Get(int componentId, string spritePath)
	{
		if (SpriteHandleCacheMap.TryGetValue(spritePath, out IMarkSpritePoolObj value))
		{
			ULGUISpriteData_BaseObject obj = value.Obj;
			if (obj != null && ((UnrealObject)obj).IsValid())
			{
				Ref(componentId, spritePath, value.Obj);
				return value.Obj;
			}
			SpriteHandleCacheMap.Remove(spritePath);
		}
		return null;
	}

	public static void Ref(int componentId, string spritePath, ULGUISpriteData_BaseObject sprite)
	{
		if (!ComponentAndSpriteRefMap.TryGetValue(componentId, out HashSet<string> value))
		{
			value = new HashSet<string>();
			ComponentAndSpriteRefMap[componentId] = value;
		}
		value.Add(spritePath);
		if (SpriteHandleCacheMap.TryGetValue(spritePath, out IMarkSpritePoolObj value2))
		{
			ULGUISpriteData_BaseObject obj = value2.Obj;
			if (obj != null && ((UnrealObject)obj).IsValid())
			{
				value2.RefComponents.Add(componentId);
				return;
			}
		}
		value2 = new MarkSpritePoolObj
		{
			SpritePath = spritePath,
			RecycleTimeStamp = 0.0,
			Obj = sprite
		};
		value2.RefComponents.Add(componentId);
		SpriteHandleCacheMap[spritePath] = value2;
	}

	public static void UnRef(int componentId)
	{
		if (!ComponentAndSpriteRefMap.TryGetValue(componentId, out HashSet<string> value))
		{
			return;
		}
		foreach (string item in value)
		{
			if (SpriteHandleCacheMap.TryGetValue(item, out IMarkSpritePoolObj value2))
			{
				value2.RefComponents.Remove(componentId);
				if (value2.Ref <= 0)
				{
					value2.RecycleTimeStamp = Time.Instance.ServerTimeStamp;
					SpriteHandleCacheMap.Remove(item);
				}
			}
		}
		ComponentAndSpriteRefMap.Remove(componentId);
	}

	public static void Tick()
	{
		ToRemoveElements.Clear();
		foreach (IMarkSpritePoolObj value in SpriteHandleCacheMap.Values)
		{
			double num = Time.Instance.ServerTimeStamp - value.RecycleTimeStamp;
			if (value.Ref > 0 || !(num > 10000.0))
			{
				ULGUISpriteData_BaseObject obj = value.Obj;
				if (obj != null && ((UnrealObject)obj).IsValid())
				{
					continue;
				}
			}
			ToRemoveElements.Add(value.SpritePath);
		}
		foreach (string toRemoveElement in ToRemoveElements)
		{
			SpriteHandleCacheMap.Remove(toRemoveElement);
		}
	}

	public static void Dispose()
	{
		ComponentAndSpriteRefMap.Clear();
		SpriteHandleCacheMap.Clear();
	}
}
