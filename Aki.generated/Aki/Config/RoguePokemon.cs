using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoguePokemon : IFlatbufferObject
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

	public int PhantomItem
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

	public int UnlockInst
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

	public string UnlockTips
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

	public int Quality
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

	public string PokemonIcon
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

	public string PokemonName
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

	public string PokemonSettleIcon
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

	public string PokemonSkillDesc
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

	public static RoguePokemon GetRootAsRoguePokemon(ByteBuffer _bb)
	{
		return GetRootAsRoguePokemon(_bb, default);
	}

	public static RoguePokemon GetRootAsRoguePokemon(ByteBuffer _bb, RoguePokemon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoguePokemon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUnlockTipsBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetUnlockTipsArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPokemonIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetPokemonIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPokemonNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetPokemonNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPokemonSettleIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetPokemonSettleIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPokemonSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetPokemonSkillDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}
}
