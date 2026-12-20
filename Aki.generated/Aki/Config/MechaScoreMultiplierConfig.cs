using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaScoreMultiplierConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TagName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float ScoreMultiplier
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string WwiseEventName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaScoreMultiplierConfig GetRootAsMechaScoreMultiplierConfig(ByteBuffer _bb)
	{
		return GetRootAsMechaScoreMultiplierConfig(_bb, default);
	}

	public static MechaScoreMultiplierConfig GetRootAsMechaScoreMultiplierConfig(ByteBuffer _bb, MechaScoreMultiplierConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaScoreMultiplierConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTagNameArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWwiseEventNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetWwiseEventNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}
}
