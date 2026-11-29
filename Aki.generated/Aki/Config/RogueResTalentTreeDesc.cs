using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResTalentTreeDesc : IFlatbufferObject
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

	public string TalentName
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

	public string TalentDesc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ArgsLength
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

	public string TalentIcon
	{
		get
		{
			int num = __p.__offset(12);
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

	public static RogueResTalentTreeDesc GetRootAsRogueResTalentTreeDesc(ByteBuffer _bb)
	{
		return GetRootAsRogueResTalentTreeDesc(_bb, default);
	}

	public static RogueResTalentTreeDesc GetRootAsRogueResTalentTreeDesc(ByteBuffer _bb, RogueResTalentTreeDesc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResTalentTreeDesc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTalentNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTalentNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTalentDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTalentDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string Args(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTalentIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTalentIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public string[] Args()
	{
		return ArgsIter().ToArray();
	}

	public IEnumerable<string> ArgsIter()
	{
		int length = ArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Args(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
