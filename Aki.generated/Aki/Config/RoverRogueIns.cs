using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueIns : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InstId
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

	public int RoadTypeListLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RoverListLength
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

	public int MaxLootNum
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BlessGroupNum
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BlessGroupTargetBlessRoleIdLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Name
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

	public int Difficulty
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

	public int SortId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string IconPath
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

	public string LevelName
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

	public string LevelDesc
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

	public string LevelRoomNumDesc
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

	public int LevelRoomNumParamLength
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

	public string LevelMonsterRateDesc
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

	public int LevelMonsterRateParamLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LevelRewardRateDesc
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

	public int LevelRewardRateParamLength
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

	public int LevelDetailDescLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LevelDetailParamLength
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

	public static RoverRogueIns GetRootAsRoverRogueIns(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueIns(_bb, default);
	}

	public static RoverRogueIns GetRootAsRoverRogueIns(ByteBuffer _bb, RoverRogueIns obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueIns __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RoadTypeList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoadTypeListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRoadTypeListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int RoverList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoverListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRoverListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int BlessGroupTargetBlessRoleId(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBlessGroupTargetBlessRoleIdBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetBlessGroupTargetBlessRoleIdArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetIconPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDescBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetLevelDescArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelRoomNumDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetLevelRoomNumDescArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int LevelRoomNumParam(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelRoomNumParamBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetLevelRoomNumParamArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelMonsterRateDescBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetLevelMonsterRateDescArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public int LevelMonsterRateParam(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelMonsterRateParamBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetLevelMonsterRateParamArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelRewardRateDescBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetLevelRewardRateDescArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int LevelRewardRateParam(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelRewardRateParamBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetLevelRewardRateParamArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public string LevelDetailDesc(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IntArray? LevelDetailParam(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] BlessGroupTargetBlessRoleId()
	{
		return GetBlessGroupTargetBlessRoleIdArray();
	}

	public IEnumerable<int> BlessGroupTargetBlessRoleIdIter()
	{
		int length = BlessGroupTargetBlessRoleIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BlessGroupTargetBlessRoleId(i);
		}
	}

	public string[] LevelDetailDesc()
	{
		return LevelDetailDescIter().ToArray();
	}

	public IEnumerable<string> LevelDetailDescIter()
	{
		int length = LevelDetailDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = LevelDetailDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public IntArray[] LevelDetailParam()
	{
		return LevelDetailParamIter().ToArray();
	}

	public IEnumerable<IntArray> LevelDetailParamIter()
	{
		int length = LevelDetailParamLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = LevelDetailParam(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] LevelMonsterRateParam()
	{
		return GetLevelMonsterRateParamArray();
	}

	public IEnumerable<int> LevelMonsterRateParamIter()
	{
		int length = LevelMonsterRateParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelMonsterRateParam(i);
		}
	}

	public int[] LevelRewardRateParam()
	{
		return GetLevelRewardRateParamArray();
	}

	public IEnumerable<int> LevelRewardRateParamIter()
	{
		int length = LevelRewardRateParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelRewardRateParam(i);
		}
	}

	public int[] LevelRoomNumParam()
	{
		return GetLevelRoomNumParamArray();
	}

	public IEnumerable<int> LevelRoomNumParamIter()
	{
		int length = LevelRoomNumParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelRoomNumParam(i);
		}
	}

	public int[] RoadTypeList()
	{
		return GetRoadTypeListArray();
	}

	public IEnumerable<int> RoadTypeListIter()
	{
		int length = RoadTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoadTypeList(i);
		}
	}

	public int[] RoverList()
	{
		return GetRoverListArray();
	}

	public IEnumerable<int> RoverListIter()
	{
		int length = RoverListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoverList(i);
		}
	}
}
