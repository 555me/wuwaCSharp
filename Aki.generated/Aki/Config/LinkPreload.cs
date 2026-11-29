using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LinkPreload : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? CharacterDataAssetOverrideMapCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleIdListLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LinkPreloadType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CharacterDataAssetOverrideMapLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraSequencePathsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LinkPreload GetRootAsLinkPreload(ByteBuffer _bb)
	{
		return GetRootAsLinkPreload(_bb, default);
	}

	public static LinkPreload GetRootAsLinkPreload(ByteBuffer _bb, LinkPreload obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LinkPreload __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RoleIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRoleIdListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntString? CharacterDataAssetOverrideMap(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string ExtraSequencePaths(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Dictionary<int, string> CharacterDataAssetOverrideMap()
	{
		return CharacterDataAssetOverrideMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> CharacterDataAssetOverrideMapIter()
	{
		int length = CharacterDataAssetOverrideMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = CharacterDataAssetOverrideMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string[] ExtraSequencePaths()
	{
		return ExtraSequencePathsIter().ToArray();
	}

	public IEnumerable<string> ExtraSequencePathsIter()
	{
		int length = ExtraSequencePathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraSequencePaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] RoleIdList()
	{
		return GetRoleIdListArray();
	}

	public IEnumerable<int> RoleIdListIter()
	{
		int length = RoleIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleIdList(i);
		}
	}

	public string? GetCharacterDataAssetOverrideMap(int key)
	{
		EnsureCharacterDataAssetOverrideMapCacheIfNeeded();
		if (!CharacterDataAssetOverrideMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCharacterDataAssetOverrideMapCacheIfNeeded()
	{
		if (CharacterDataAssetOverrideMapCache == null)
		{
			CharacterDataAssetOverrideMapCache = CharacterDataAssetOverrideMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetCharacterDataAssetOverrideMapFrozenDict()
	{
		EnsureCharacterDataAssetOverrideMapCacheIfNeeded();
		return CharacterDataAssetOverrideMapCache;
	}
}
