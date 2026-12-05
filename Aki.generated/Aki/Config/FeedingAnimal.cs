using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FeedingAnimal : IFlatbufferObject
{
	private Table __p;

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

	public int ItemIdsLength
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

	public int GameplayTagsLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static FeedingAnimal GetRootAsFeedingAnimal(ByteBuffer _bb)
	{
		return GetRootAsFeedingAnimal(_bb, default);
	}

	public static FeedingAnimal GetRootAsFeedingAnimal(ByteBuffer _bb, FeedingAnimal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FeedingAnimal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ItemIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetItemIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public string GameplayTags(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] GameplayTags()
	{
		return GameplayTagsIter().ToArray();
	}

	public IEnumerable<string> GameplayTagsIter()
	{
		int length = GameplayTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = GameplayTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ItemIds()
	{
		return GetItemIdsArray();
	}

	public IEnumerable<int> ItemIdsIter()
	{
		int length = ItemIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemIds(i);
		}
	}
}
