using System;
using System.Collections.Generic;

public class UiTagComponent
{
	private readonly Dictionary<int, int> TagMap = new Dictionary<int, int>();

	private readonly Dictionary<int, HashSet<TTagSwitchedCallback>> TagSwitchedCallbacks = new Dictionary<int, HashSet<TTagSwitchedCallback>>();

	public void AddTagById(int tagId, params object[] args)
	{
		if (tagId != 0)
		{
			int num = 0;
			if (TagMap.ContainsKey(tagId))
			{
				num = TagMap[tagId];
			}
			TagMap[tagId] = num + 1;
			DispatchEvent(tagId, num, num + 1, args);
		}
	}

	public void ReduceTagById(int tagId, params object[] args)
	{
		if (tagId != 0 && TagMap.ContainsKey(tagId))
		{
			int num = TagMap[tagId];
			switch (num)
			{
			case 0:
				return;
			case 1:
				TagMap.Remove(tagId);
				break;
			default:
				TagMap[tagId] = num - 1;
				break;
			}
			DispatchEvent(tagId, num, num - 1, args);
		}
	}

	public void RemoveTagById(int tagId, params object[] args)
	{
		if (tagId != 0 && TagMap.ContainsKey(tagId))
		{
			int oldCount = TagMap[tagId];
			TagMap.Remove(tagId);
			DispatchEvent(tagId, oldCount, 0, args);
		}
	}

	public bool ContainsTagById(int tagId)
	{
		return TagMap.ContainsKey(tagId);
	}

	public bool ContainsTagByName(string tagName)
	{
		int? num = GameplayTagUtils.GetTagIdByName(tagName);
		if (num.HasValue)
		{
			return ContainsTagById(num.Value);
		}
		return false;
	}

	public int GetTagCountById(int tagId)
	{
		if (tagId == 0)
		{
			return 0;
		}
		if (!TagMap.ContainsKey(tagId))
		{
			return 0;
		}
		return TagMap[tagId];
	}

	private void DispatchEvent(int tagId, int oldCount, int newCount, params object[] args)
	{
		if (tagId != 0 && oldCount != newCount)
		{
			bool flag = oldCount == 0 != (newCount == 0);
			bool tagExist = newCount > 0;
			if (flag && TagSwitchedCallbacks.ContainsKey(tagId))
			{
				Emit(tagId, tagExist, TagSwitchedCallbacks[tagId], args);
			}
		}
	}

	private void Emit(int tagId, bool tagExist, IEnumerable<TTagSwitchedCallback> callbacks, params object[] args)
	{
		if (tagId == 0 || callbacks == null)
		{
			return;
		}
		string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId);
		foreach (TTagSwitchedCallback item in new List<TTagSwitchedCallback>(callbacks))
		{
			try
			{
				item(tagId, tagExist, args);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("tag", nameByTagId);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)10, (ELogAuthor)44, "tag事件回调执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void AddListener(int tagId, TTagSwitchedCallback callback)
	{
		if (!TagSwitchedCallbacks.ContainsKey(tagId))
		{
			TagSwitchedCallbacks[tagId] = new HashSet<TTagSwitchedCallback>();
		}
		TagSwitchedCallbacks[tagId].Add(callback);
	}

	public void RemoveListener(int tagId, TTagSwitchedCallback callback)
	{
		if (TagSwitchedCallbacks.ContainsKey(tagId))
		{
			TagSwitchedCallbacks[tagId].Remove(callback);
		}
	}

	public void RemoveAllTag()
	{
		foreach (int item in new List<int>(TagMap.Keys))
		{
			RemoveTagById(item);
		}
	}
}
