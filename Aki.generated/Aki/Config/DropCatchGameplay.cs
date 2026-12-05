using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DropCatchGameplay : IFlatbufferObject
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

	public int OpenDay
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

	public int RewardIdsLength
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

	public int RoleId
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

	public int GameplayTime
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

	public int DropPoolListLength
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

	public int DropItemListLength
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

	public int AreaLength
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

	public int RoleBornPosLength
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

	public string GameplayTimeCommands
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

	public string RemainingTimeCommands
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

	public string SkillCommands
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

	public int NextGameplayId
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

	public string Name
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

	public string Desc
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

	public bool IsSpecial
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsNeedSettle
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BgRoleId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DropCatchGameplay GetRootAsDropCatchGameplay(ByteBuffer _bb)
	{
		return GetRootAsDropCatchGameplay(_bb, default);
	}

	public static DropCatchGameplay GetRootAsDropCatchGameplay(ByteBuffer _bb, DropCatchGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DropCatchGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRewardIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int DropPoolList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDropPoolListBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetDropPoolListArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int DropItemList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDropItemListBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetDropItemListArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public float Area(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetAreaBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetAreaArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public float RoleBornPos(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRoleBornPosBytes()
	{
		return __p.__vector_as_span<float>(22, 4);
	}

	public float[] GetRoleBornPosArray()
	{
		return __p.__vector_as_array<float>(22) ?? Array.Empty<float>();
	}

	public Span<byte> GetGameplayTimeCommandsBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetGameplayTimeCommandsArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRemainingTimeCommandsBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetRemainingTimeCommandsArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillCommandsBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetSkillCommandsArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public float[] Area()
	{
		return GetAreaArray();
	}

	public IEnumerable<float> AreaIter()
	{
		int length = AreaLength;
		for (int i = 0; i < length; i++)
		{
			yield return Area(i);
		}
	}

	public int[] DropItemList()
	{
		return GetDropItemListArray();
	}

	public IEnumerable<int> DropItemListIter()
	{
		int length = DropItemListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DropItemList(i);
		}
	}

	public int[] DropPoolList()
	{
		return GetDropPoolListArray();
	}

	public IEnumerable<int> DropPoolListIter()
	{
		int length = DropPoolListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DropPoolList(i);
		}
	}

	public int[] RewardIds()
	{
		return GetRewardIdsArray();
	}

	public IEnumerable<int> RewardIdsIter()
	{
		int length = RewardIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardIds(i);
		}
	}

	public float[] RoleBornPos()
	{
		return GetRoleBornPosArray();
	}

	public IEnumerable<float> RoleBornPosIter()
	{
		int length = RoleBornPosLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleBornPos(i);
		}
	}
}
