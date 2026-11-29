using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorTech : IFlatbufferObject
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

	public int TreeType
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

	public int GeneralNodeSortOrder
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

	public int ExclusiveNodeSortOrderLength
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

	public int DetailOrder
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

	public int ShowStyle
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VideoName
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

	public string Video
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

	public string VideoFemale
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

	public string Title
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

	public string DescSimple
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

	public int TagId
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PreNodeLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TechLvLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitLevel
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockCondition
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UnlockConditionDesc
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NotActivatedPreviewDesc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorTech GetRootAsMotorTech(ByteBuffer _bb)
	{
		return GetRootAsMotorTech(_bb, default);
	}

	public static MotorTech GetRootAsMotorTech(ByteBuffer _bb, MotorTech obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorTech __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExclusiveNodeSortOrder(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExclusiveNodeSortOrderBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetExclusiveNodeSortOrderArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetVideoNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetVideoArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoFemaleBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetVideoFemaleArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescSimpleBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetDescSimpleArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int PreNode(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreNodeBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetPreNodeArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int TechLv(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTechLvBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetTechLvArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public Span<byte> GetUnlockConditionDescBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetUnlockConditionDescArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNotActivatedPreviewDescBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetNotActivatedPreviewDescArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public int[] ExclusiveNodeSortOrder()
	{
		return GetExclusiveNodeSortOrderArray();
	}

	public IEnumerable<int> ExclusiveNodeSortOrderIter()
	{
		int length = ExclusiveNodeSortOrderLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExclusiveNodeSortOrder(i);
		}
	}

	public int[] PreNode()
	{
		return GetPreNodeArray();
	}

	public IEnumerable<int> PreNodeIter()
	{
		int length = PreNodeLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreNode(i);
		}
	}

	public int[] TechLv()
	{
		return GetTechLvArray();
	}

	public IEnumerable<int> TechLvIter()
	{
		int length = TechLvLength;
		for (int i = 0; i < length; i++)
		{
			yield return TechLv(i);
		}
	}
}
