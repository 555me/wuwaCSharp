using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResInstGrid : IFlatbufferObject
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

	public int SubLevelArrayLength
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

	public string Title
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

	public int MapScaleMin
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapScaleMax
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 2000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapInitScale
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapHeight
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 6000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapWidth
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 6000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string MapBackground
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MapMusicState
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LoseTitle
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LoseDesc
	{
		get
		{
			int num = __p.__offset(26);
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

	public static RogueResInstGrid GetRootAsRogueResInstGrid(ByteBuffer _bb)
	{
		return GetRootAsRogueResInstGrid(_bb, default);
	}

	public static RogueResInstGrid GetRootAsRogueResInstGrid(ByteBuffer _bb, RogueResInstGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResInstGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string SubLevelArray(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapBackgroundBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetMapBackgroundArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapMusicStateBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetMapMusicStateArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLoseTitleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetLoseTitleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLoseDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLoseDescArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string[] SubLevelArray()
	{
		return SubLevelArrayIter().ToArray();
	}

	public IEnumerable<string> SubLevelArrayIter()
	{
		int length = SubLevelArrayLength;
		for (int i = 0; i < length; i++)
		{
			string text = SubLevelArray(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
