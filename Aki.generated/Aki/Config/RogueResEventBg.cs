using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResEventBg : IFlatbufferObject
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

	public string BgName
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

	public string BgPath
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

	public string BgFemalePath
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HandBookBgPath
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

	public string HandBookBgFemalePath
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

	public string BgSpineAtlasPath
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgSpineSkeletonPath
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgSpineAtlasFemalePath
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

	public string BgSpineSkeletonFemalePath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResEventBg GetRootAsRogueResEventBg(ByteBuffer _bb)
	{
		return GetRootAsRogueResEventBg(_bb, default);
	}

	public static RogueResEventBg GetRootAsRogueResEventBg(ByteBuffer _bb, RogueResEventBg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResEventBg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBgNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBgPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgFemalePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBgFemalePathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHandBookBgPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetHandBookBgPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHandBookBgFemalePathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetHandBookBgFemalePathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBgSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgSpineSkeletonPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBgSpineSkeletonPathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgSpineAtlasFemalePathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBgSpineAtlasFemalePathArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgSpineSkeletonFemalePathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetBgSpineSkeletonFemalePathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}
}
