using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActivitySignGrandReward : IFlatbufferObject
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

	public int GrandRewardIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string GrandSourcePath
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

	public int PreviewType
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

	public int PreviewListLength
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

	public string GrandTitle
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

	public string GrandDesc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActivitySignGrandReward GetRootAsActivitySignGrandReward(ByteBuffer _bb)
	{
		return GetRootAsActivitySignGrandReward(_bb, default);
	}

	public static ActivitySignGrandReward GetRootAsActivitySignGrandReward(ByteBuffer _bb, ActivitySignGrandReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActivitySignGrandReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGrandSourcePathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetGrandSourcePathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int PreviewList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreviewListBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetPreviewListArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetGrandTitleBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetGrandTitleArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGrandDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetGrandDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int[] PreviewList()
	{
		return GetPreviewListArray();
	}

	public IEnumerable<int> PreviewListIter()
	{
		int length = PreviewListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreviewList(i);
		}
	}
}
