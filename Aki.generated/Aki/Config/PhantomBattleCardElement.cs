using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleCardElement : IFlatbufferObject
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

	public string Name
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

	public string TabIcon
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

	public string TabElementColor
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

	public string CardElementIcon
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

	public string DeleteFilterIcon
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

	public string QuicklyBuildFilterIcon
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

	public string FieldActivateUi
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

	public string FieldActivateMaterial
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

	public string FieldElementNiagara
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

	public string FieldActivateElementNiagara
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

	public string FieldCardElementInDeck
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

	public string FieldAudio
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleCardElement GetRootAsPhantomBattleCardElement(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleCardElement(_bb, default);
	}

	public static PhantomBattleCardElement GetRootAsPhantomBattleCardElement(ByteBuffer _bb, PhantomBattleCardElement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleCardElement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTabIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabElementColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTabElementColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCardElementIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCardElementIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDeleteFilterIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDeleteFilterIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQuicklyBuildFilterIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetQuicklyBuildFilterIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateUiBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetFieldActivateUiArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateMaterialBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetFieldActivateMaterialArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldElementNiagaraBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetFieldElementNiagaraArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldActivateElementNiagaraBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetFieldActivateElementNiagaraArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldCardElementInDeckBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetFieldCardElementInDeckArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldAudioBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetFieldAudioArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}
}
