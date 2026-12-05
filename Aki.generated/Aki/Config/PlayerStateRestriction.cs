using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PlayerStateRestriction : IFlatbufferObject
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

	public string Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int IncludedTagsLength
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

	public int ExcludedTagsLength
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

	public int CreatorId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Remark
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PlayerStateRestriction GetRootAsPlayerStateRestriction(ByteBuffer _bb)
	{
		return GetRootAsPlayerStateRestriction(_bb, default);
	}

	public static PlayerStateRestriction GetRootAsPlayerStateRestriction(ByteBuffer _bb, PlayerStateRestriction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PlayerStateRestriction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string IncludedTags(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExcludedTags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetRemarkBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRemarkArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public string[] ExcludedTags()
	{
		return ExcludedTagsIter().ToArray();
	}

	public IEnumerable<string> ExcludedTagsIter()
	{
		int length = ExcludedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExcludedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] IncludedTags()
	{
		return IncludedTagsIter().ToArray();
	}

	public IEnumerable<string> IncludedTagsIter()
	{
		int length = IncludedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = IncludedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
