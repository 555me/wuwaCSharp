using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DropCatchRole : IFlatbufferObject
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

	public float MoveSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EnergyGetRate
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EnergySelfRecover
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxEnergy
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RoleSizeLength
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

	public int RoleSizeBiasNewLength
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

	public float RoleSizeBias
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int BowlSizeLength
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

	public int BowlSizeBiasNewLength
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

	public float BowlSizeBias
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BowlSpineScaleX
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Name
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

	public string Desc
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

	public float SkillReduceEnergy
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SkillReduceEnergyRateInterval
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SkillReduceEnergyRate
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ReceiveRange
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float GuideMoveSpeed
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float GuideEnergyGetRate
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string SilhouettePath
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

	public string RoleTexturePath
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

	public string SpineAtlasPath
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineSkeletonDataPath
	{
		get
		{
			int num = __p.__offset(50);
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

	public static DropCatchRole GetRootAsDropCatchRole(ByteBuffer _bb)
	{
		return GetRootAsDropCatchRole(_bb, default);
	}

	public static DropCatchRole GetRootAsDropCatchRole(ByteBuffer _bb, DropCatchRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DropCatchRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float RoleSize(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRoleSizeBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetRoleSizeArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public float RoleSizeBiasNew(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRoleSizeBiasNewBytes()
	{
		return __p.__vector_as_span<float>(16, 4);
	}

	public float[] GetRoleSizeBiasNewArray()
	{
		return __p.__vector_as_array<float>(16) ?? Array.Empty<float>();
	}

	public float BowlSize(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetBowlSizeBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetBowlSizeArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public float BowlSizeBiasNew(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetBowlSizeBiasNewBytes()
	{
		return __p.__vector_as_span<float>(22, 4);
	}

	public float[] GetBowlSizeBiasNewArray()
	{
		return __p.__vector_as_array<float>(22) ?? Array.Empty<float>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSilhouettePathBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetSilhouettePathArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetRoleTexturePathArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataPathBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetSpineSkeletonDataPathArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public float[] BowlSize()
	{
		return GetBowlSizeArray();
	}

	public IEnumerable<float> BowlSizeIter()
	{
		int length = BowlSizeLength;
		for (int i = 0; i < length; i++)
		{
			yield return BowlSize(i);
		}
	}

	public float[] BowlSizeBiasNew()
	{
		return GetBowlSizeBiasNewArray();
	}

	public IEnumerable<float> BowlSizeBiasNewIter()
	{
		int length = BowlSizeBiasNewLength;
		for (int i = 0; i < length; i++)
		{
			yield return BowlSizeBiasNew(i);
		}
	}

	public float[] RoleSize()
	{
		return GetRoleSizeArray();
	}

	public IEnumerable<float> RoleSizeIter()
	{
		int length = RoleSizeLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleSize(i);
		}
	}

	public float[] RoleSizeBiasNew()
	{
		return GetRoleSizeBiasNewArray();
	}

	public IEnumerable<float> RoleSizeBiasNewIter()
	{
		int length = RoleSizeBiasNewLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleSizeBiasNew(i);
		}
	}
}
