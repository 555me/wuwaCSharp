using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewTowerBossBuff : IFlatbufferObject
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

	public string SkillBgQuality
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillIconBgQuality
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

	public string DetailTipBgQuality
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

	public string BuffColor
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

	public string SkillIcon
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

	public string SmallIcon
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

	public string SkillTitle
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

	public string SkillDesc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static NewTowerBossBuff GetRootAsNewTowerBossBuff(ByteBuffer _bb)
	{
		return GetRootAsNewTowerBossBuff(_bb, default);
	}

	public static NewTowerBossBuff GetRootAsNewTowerBossBuff(ByteBuffer _bb, NewTowerBossBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewTowerBossBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillBgQualityBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSkillBgQualityArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillIconBgQualityBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSkillIconBgQualityArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailTipBgQualityBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDetailTipBgQualityArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBuffColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSkillIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSmallIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillTitleBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSkillTitleArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetSkillDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}
}
