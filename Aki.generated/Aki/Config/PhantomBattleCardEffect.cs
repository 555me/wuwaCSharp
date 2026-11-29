using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleCardEffect : IFlatbufferObject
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

	public string BaseColor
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

	public string BackGroundColor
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

	public string FieldIcon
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

	public string FieldRing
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

	public string FieldActivateIcon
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

	public string FieldActivateRing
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

	public string FieldButtonColor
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

	public string FieldNorColor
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

	public string FieldActivateColor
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

	public string FieldLightColor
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

	public string FieldReleaseColor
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

	public string FieldSkillTexRelease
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

	public string FieldSkillTexBg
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

	public string FieldSkillTexIcon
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

	public string FieldTexSmokeColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleCardEffect GetRootAsPhantomBattleCardEffect(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleCardEffect(_bb, default);
	}

	public static PhantomBattleCardEffect GetRootAsPhantomBattleCardEffect(ByteBuffer _bb, PhantomBattleCardEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleCardEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBaseColorBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBaseColorArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBackGroundColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBackGroundColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetFieldIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldRingBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFieldRingArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetFieldActivateIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateRingBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetFieldActivateRingArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldButtonColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetFieldButtonColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldNorColorBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetFieldNorColorArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateColorBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetFieldActivateColorArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldLightColorBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetFieldLightColorArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldReleaseColorBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetFieldReleaseColorArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldSkillTexReleaseBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetFieldSkillTexReleaseArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldSkillTexBgBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetFieldSkillTexBgArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldSkillTexIconBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetFieldSkillTexIconArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldTexSmokeColorBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetFieldTexSmokeColorArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}
}
