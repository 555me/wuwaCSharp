using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct VideoData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CgId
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

	public int BelongBranch
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CgName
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

	public int GirlOrBoy
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CgFile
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

	public bool CanSkip
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Aspect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 2.38f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static VideoData GetRootAsVideoData(ByteBuffer _bb)
	{
		return GetRootAsVideoData(_bb, default);
	}

	public static VideoData GetRootAsVideoData(ByteBuffer _bb, VideoData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public VideoData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCgNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCgNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCgFileBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCgFileArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}
}
