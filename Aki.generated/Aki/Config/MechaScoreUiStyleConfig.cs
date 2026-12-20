using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaScoreUiStyleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int UiStyleType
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

	public string Tid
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

	public int ScoreItemStyleType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StyleUpgradeThresholdLength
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

	public static MechaScoreUiStyleConfig GetRootAsMechaScoreUiStyleConfig(ByteBuffer _bb)
	{
		return GetRootAsMechaScoreUiStyleConfig(_bb, default);
	}

	public static MechaScoreUiStyleConfig GetRootAsMechaScoreUiStyleConfig(ByteBuffer _bb, MechaScoreUiStyleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaScoreUiStyleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWwiseEventNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetWwiseEventNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int StyleUpgradeThreshold(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStyleUpgradeThresholdBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetStyleUpgradeThresholdArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] StyleUpgradeThreshold()
	{
		return GetStyleUpgradeThresholdArray();
	}

	public IEnumerable<int> StyleUpgradeThresholdIter()
	{
		int length = StyleUpgradeThresholdLength;
		for (int i = 0; i < length; i++)
		{
			yield return StyleUpgradeThreshold(i);
		}
	}
}
