using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TotalTopUpReward : IFlatbufferObject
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

	public int ActivityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PreviewFunction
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

	public bool ShowPreviewIcon
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ShowRewardCount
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

	public int PreviewButtonRegistryLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MotorPreviewId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PreviewContentId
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

	public int ClaimFunction
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TotalTopUpReward GetRootAsTotalTopUpReward(ByteBuffer _bb)
	{
		return GetRootAsTotalTopUpReward(_bb, default);
	}

	public static TotalTopUpReward GetRootAsTotalTopUpReward(ByteBuffer _bb, TotalTopUpReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TotalTopUpReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PreviewButtonRegistry(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreviewButtonRegistryBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPreviewButtonRegistryArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public Span<byte> GetPreviewContentIdBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetPreviewContentIdArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int[] PreviewButtonRegistry()
	{
		return GetPreviewButtonRegistryArray();
	}

	public IEnumerable<int> PreviewButtonRegistryIter()
	{
		int length = PreviewButtonRegistryLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreviewButtonRegistry(i);
		}
	}
}
