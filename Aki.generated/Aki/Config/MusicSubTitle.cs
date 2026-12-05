using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MusicSubTitle : IFlatbufferObject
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

	public string SubtitleGroupTag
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

	public float AppearTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EndTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MusicSubTitle GetRootAsMusicSubTitle(ByteBuffer _bb)
	{
		return GetRootAsMusicSubTitle(_bb, default);
	}

	public static MusicSubTitle GetRootAsMusicSubTitle(ByteBuffer _bb, MusicSubTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MusicSubTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubtitleGroupTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubtitleGroupTagArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}
}
