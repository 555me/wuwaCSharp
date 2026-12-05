using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActivitySign : IFlatbufferObject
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

	public int Type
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

	public string PrefabResource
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

	public int SignRewardsLength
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

	public int ImportantRewardIndex
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ImportantRewardIcon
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

	public int ImportantRewardType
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

	public int PreviewListLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FreeDropId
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

	public int GrandRewardIdLength
	{
		get
		{
			int num = __p.__offset(22);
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

	public static ActivitySign GetRootAsActivitySign(ByteBuffer _bb)
	{
		return GetRootAsActivitySign(_bb, default);
	}

	public static ActivitySign GetRootAsActivitySign(ByteBuffer _bb, ActivitySign obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActivitySign __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPrefabResourceBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPrefabResourceArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public OneItemConfig? SignRewards(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(OneItemConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetImportantRewardIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetImportantRewardIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int PreviewList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreviewListBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetPreviewListArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int GrandRewardId(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGrandRewardIdBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetGrandRewardIdArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int[] GrandRewardId()
	{
		return GetGrandRewardIdArray();
	}

	public IEnumerable<int> GrandRewardIdIter()
	{
		int length = GrandRewardIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return GrandRewardId(i);
		}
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

	public OneItemConfig[] SignRewards()
	{
		return SignRewardsIter().ToArray();
	}

	public IEnumerable<OneItemConfig> SignRewardsIter()
	{
		int length = SignRewardsLength;
		for (int i = 0; i < length; i++)
		{
			OneItemConfig? oneItemConfig = SignRewards(i);
			if (oneItemConfig.HasValue)
			{
				yield return oneItemConfig.Value;
			}
		}
	}
}
