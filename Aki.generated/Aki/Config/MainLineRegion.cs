using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MainLineRegion : IFlatbufferObject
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

	public string Icon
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

	public string CrystalIconNor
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

	public string CrystalIconFinish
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

	public string RegionName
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

	public string BadgeName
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

	public string BadgeBg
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

	public string BadgeIcon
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

	public string BadgeDesc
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

	public string BadgeLockDesc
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

	public string NotFinalBadgeHint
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

	public string FinalBadgeHint
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NotFinalBadgeDetailHint
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FinalBadgeDetailHint
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FutureLockHint
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SummaryIcon
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SummaryTipsTitle
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Order
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsFinalRegion
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BadgeChapterIdsLength
	{
		get
		{
			int num = __p.__offset(44);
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

	public static MainLineRegion GetRootAsMainLineRegion(ByteBuffer _bb)
	{
		return GetRootAsMainLineRegion(_bb, default);
	}

	public static MainLineRegion GetRootAsMainLineRegion(ByteBuffer _bb, MainLineRegion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MainLineRegion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCrystalIconNorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCrystalIconNorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCrystalIconFinishBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCrystalIconFinishArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRegionNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRegionNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBadgeNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeBgBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBadgeBgArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBadgeIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeDescBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetBadgeDescArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeLockDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBadgeLockDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNotFinalBadgeHintBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetNotFinalBadgeHintArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinalBadgeHintBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetFinalBadgeHintArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNotFinalBadgeDetailHintBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetNotFinalBadgeDetailHintArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinalBadgeDetailHintBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetFinalBadgeDetailHintArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFutureLockHintBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetFutureLockHintArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSummaryIconBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSummaryIconArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSummaryTipsTitleBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSummaryTipsTitleArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int BadgeChapterIds(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBadgeChapterIdsBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetBadgeChapterIdsArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int[] BadgeChapterIds()
	{
		return GetBadgeChapterIdsArray();
	}

	public IEnumerable<int> BadgeChapterIdsIter()
	{
		int length = BadgeChapterIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BadgeChapterIds(i);
		}
	}
}
