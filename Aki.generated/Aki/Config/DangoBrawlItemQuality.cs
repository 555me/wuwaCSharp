using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlItemQuality : IFlatbufferObject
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

	public string HandBookItemIcon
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

	public string HandBookSmallItemIcon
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

	public string HandBookBgIcon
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

	public string TipsBgIcon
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

	public string ShopItemIcon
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

	public string CombineBgIcon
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

	public string CombineAchievementBgIcon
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

	public string ShopBackgroundColor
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

	public string UINiagaraPath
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

	public int UINiagaraSize
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UINiagaraColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlItemQuality GetRootAsDangoBrawlItemQuality(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlItemQuality(_bb, default);
	}

	public static DangoBrawlItemQuality GetRootAsDangoBrawlItemQuality(ByteBuffer _bb, DangoBrawlItemQuality obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlItemQuality __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHandBookItemIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetHandBookItemIconArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHandBookSmallItemIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetHandBookSmallItemIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHandBookBgIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetHandBookBgIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsBgIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTipsBgIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShopItemIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetShopItemIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCombineBgIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCombineBgIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCombineAchievementBgIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetCombineAchievementBgIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShopBackgroundColorBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetShopBackgroundColorArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUINiagaraPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetUINiagaraPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUINiagaraColorBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetUINiagaraColorArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}
}
