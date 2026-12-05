using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DirectTrainActivity : IFlatbufferObject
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

	public int SkipQuestId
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

	public bool IsForceRemind
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ForceRemindCond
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

	public int SkipQuestCondition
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

	public string SkipButton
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

	public string SkipTipTitle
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

	public string SkipTipContent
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

	public int LimitInstanceIdLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LimitInstanceText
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

	public bool OpenQuestViewOnConfirm
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string VersionTitle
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

	public bool ShowRecommend
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string EntryPicMale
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

	public string EntryPicFemale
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

	public string BgPicMale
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

	public string BgPicFemale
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

	public string SubTitle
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

	public int HighlightListLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LockHint
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ButtonText
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabResource
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RecommendQuestId
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RecommendQuestLinkListLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RecommendQuestLabel
	{
		get
		{
			int num = __p.__offset(52);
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

	public static DirectTrainActivity GetRootAsDirectTrainActivity(ByteBuffer _bb)
	{
		return GetRootAsDirectTrainActivity(_bb, default);
	}

	public static DirectTrainActivity GetRootAsDirectTrainActivity(ByteBuffer _bb, DirectTrainActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DirectTrainActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkipButtonBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSkipButtonArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkipTipTitleBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSkipTipTitleArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkipTipContentBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSkipTipContentArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int LimitInstanceId(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitInstanceIdBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetLimitInstanceIdArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetLimitInstanceTextBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLimitInstanceTextArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVersionTitleBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetVersionTitleArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntryPicMaleBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetEntryPicMaleArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntryPicFemaleBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetEntryPicFemaleArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgPicMaleBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetBgPicMaleArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgPicFemaleBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetBgPicFemaleArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSubTitleArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int HighlightList(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHighlightListBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetHighlightListArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public Span<byte> GetLockHintBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetLockHintArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetButtonTextBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetButtonTextArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabResourceBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetPrefabResourceArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public int RecommendQuestLinkList(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendQuestLinkListBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetRecommendQuestLinkListArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public Span<byte> GetRecommendQuestLabelBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetRecommendQuestLabelArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public int[] HighlightList()
	{
		return GetHighlightListArray();
	}

	public IEnumerable<int> HighlightListIter()
	{
		int length = HighlightListLength;
		for (int i = 0; i < length; i++)
		{
			yield return HighlightList(i);
		}
	}

	public int[] LimitInstanceId()
	{
		return GetLimitInstanceIdArray();
	}

	public IEnumerable<int> LimitInstanceIdIter()
	{
		int length = LimitInstanceIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitInstanceId(i);
		}
	}

	public int[] RecommendQuestLinkList()
	{
		return GetRecommendQuestLinkListArray();
	}

	public IEnumerable<int> RecommendQuestLinkListIter()
	{
		int length = RecommendQuestLinkListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendQuestLinkList(i);
		}
	}
}
