using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DiceGameActivity : IFlatbufferObject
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

	public int UniqueId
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

	public int BpExpItemId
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

	public int UnlockAccountLevel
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

	public int GuideNpcId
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

	public int DiceEquipMaxCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 6;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RedDiceEquipMaxCount
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CoreBadgeEquipMaxCount
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BadgeEquipMaxCount
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PlanNameMaxLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 12;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxPlanCount
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DefaultPreset
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitItemDrop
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

	public string PlayerFemaleStand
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

	public string PlayerMaleStand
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

	public string EmptyDiceBp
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

	public string MaleSpineAtlas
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

	public string MaleSpineSkeletonData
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

	public string FemaleSpineAtlas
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

	public string FemaleSpineSkeletonData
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

	public string DiceAssemblyIcon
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

	public string BadgeAssemblyIcon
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DiceGameActivity GetRootAsDiceGameActivity(ByteBuffer _bb)
	{
		return GetRootAsDiceGameActivity(_bb, default);
	}

	public static DiceGameActivity GetRootAsDiceGameActivity(ByteBuffer _bb, DiceGameActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DiceGameActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPlayerFemaleStandBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetPlayerFemaleStandArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPlayerMaleStandBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetPlayerMaleStandArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEmptyDiceBpBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetEmptyDiceBpArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMaleSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetMaleSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMaleSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetMaleSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFemaleSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetFemaleSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFemaleSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetFemaleSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceAssemblyIconBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetDiceAssemblyIconArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBadgeAssemblyIconBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetBadgeAssemblyIconArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}
}
