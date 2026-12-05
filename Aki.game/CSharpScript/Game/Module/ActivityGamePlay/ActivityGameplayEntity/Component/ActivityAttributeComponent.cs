using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

public class ActivityAttributeComponent : ActivityGameplayComponentBase
{
	private readonly Dictionary<int, int> AttributeMap = new Dictionary<int, int>();

	private readonly Dictionary<int, HashSet<TActivityAttributeChangedCallback>> ChangedCallbacks = new Dictionary<int, HashSet<TActivityAttributeChangedCallback>>();

	public void SetAttribute(int attrId, int value)
	{
		int oldValue = (AttributeMap.TryGetValue(attrId, out var value2) ? value2 : 0);
		AttributeMap[attrId] = value;
		if (!ChangedCallbacks.TryGetValue(attrId, out HashSet<TActivityAttributeChangedCallback> value3))
		{
			return;
		}
		foreach (TActivityAttributeChangedCallback item in value3)
		{
			item(oldValue, value);
		}
	}

	public int GetAttribute(int attrId)
	{
		if (!AttributeMap.TryGetValue(attrId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool HasAttribute(int attrId)
	{
		return AttributeMap.ContainsKey(attrId);
	}

	public void AddChangedListener(int attrId, TActivityAttributeChangedCallback callback)
	{
		if (!ChangedCallbacks.TryGetValue(attrId, out HashSet<TActivityAttributeChangedCallback> value))
		{
			value = new HashSet<TActivityAttributeChangedCallback>();
			ChangedCallbacks[attrId] = value;
		}
		value.Add(callback);
	}

	public void RemoveChangedListener(int attrId, TActivityAttributeChangedCallback callback)
	{
		if (ChangedCallbacks.TryGetValue(attrId, out HashSet<TActivityAttributeChangedCallback> value))
		{
			value.Remove(callback);
		}
	}

	public void ClearData()
	{
		AttributeMap.Clear();
	}

	protected override void OnEnd()
	{
		AttributeMap.Clear();
		ChangedCallbacks.Clear();
	}
}
