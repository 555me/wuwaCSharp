using System;
using System.Collections;
using System.Collections.Generic;
using Aki.Common.Proxy;
using UnrealEngine;

public sealed class GameplayTagRuntimeTable
{
	private sealed class ParentTagIdView : IReadOnlyDictionary<int, int>, IEnumerable<KeyValuePair<int, int>>, IEnumerable, IReadOnlyCollection<KeyValuePair<int, int>>
	{
		public int this[int key]
		{
			get
			{
				if (TryGetValue(key, out var value))
				{
					return value;
				}
				Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameplayTag不存在父tag或id不合法", new ReadOnlySpan<(string, object)>(("TagId", (object)key)));
				return 0;
			}
		}

		public int Count => 15997;

		public IEnumerable<int> Keys
		{
			get
			{
				Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "ParentTagIdMap为生成查询表，不支持遍历Keys", default(ReadOnlySpan<(string, object)>));
				return Array.Empty<int>();
			}
		}

		public IEnumerable<int> Values
		{
			get
			{
				Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "ParentTagIdMap为生成查询表，不支持遍历Values", default(ReadOnlySpan<(string, object)>));
				return Array.Empty<int>();
			}
		}

		public bool TryGetValue(int key, out int value)
		{
			return GameplayTagDefine.TryGetParentTagId(key, out value);
		}

		public bool ContainsKey(int key)
		{
			int value;
			return TryGetValue(key, out value);
		}

		public IEnumerator<KeyValuePair<int, int>> GetEnumerator()
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "ParentTagIdMap为生成查询表，不支持遍历", default(ReadOnlySpan<(string, object)>));
			return ((IEnumerable<KeyValuePair<int, int>>)Array.Empty<KeyValuePair<int, int>>()).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private readonly Dictionary<int, int> TagId2UglyTagIdMapInternal = new Dictionary<int, int>();

	public readonly IReadOnlyDictionary<string, int> EUglyGameplayTagId;

	public readonly IReadOnlyDictionary<string, int> EGameplayTagId;

	public readonly IReadOnlyDictionary<int, int> ParentTagIdMap;

	public IReadOnlyDictionary<int, int> TagId2UglyTagIdMap => TagId2UglyTagIdMapInternal;

	public GameplayTagRuntimeTable()
	{
		EUglyGameplayTagId = new GameplayTagIdLookup(this, allowOriginalNameRemap: false);
		EGameplayTagId = new GameplayTagIdLookup(this, allowOriginalNameRemap: true);
		ParentTagIdMap = new ParentTagIdView();
	}

	public bool TryGetTagId(string tagName, bool allowOriginalNameRemap, out int tagId)
	{
		tagId = UGASBPLibrary.FnvHash(tagName);
		if (allowOriginalNameRemap && GameplayTagDefine.TryRemapTagId(tagId, out var tagId2))
		{
			TagId2UglyTagIdMapInternal[tagId] = tagId2;
			tagId = tagId2;
			return true;
		}
		if (!GameplayTagDefine.TryGetParentTagId(tagId, out var _))
		{
			return GameplayTagDefine.IsRootTagId(tagId);
		}
		return true;
	}
}
