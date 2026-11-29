using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleFactor : IFlatbufferObject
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

	public int PhantomBattleEffectIdLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsBeforeBattle
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Tag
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

	public int Sort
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

	public string Name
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

	public string Description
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

	public int DescriptionParamsLength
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

	public string DeActiveDescription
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

	public int DeActiveDescriptionParamsLength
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

	public int EntryId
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

	public int SlotTendency
	{
		get
		{
			int num = __p.__offset(26);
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

	public static PhantomBattleFactor GetRootAsPhantomBattleFactor(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleFactor(_bb, default);
	}

	public static PhantomBattleFactor GetRootAsPhantomBattleFactor(ByteBuffer _bb, PhantomBattleFactor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleFactor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PhantomBattleEffectId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomBattleEffectIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPhantomBattleEffectIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string DescriptionParams(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDeActiveDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDeActiveDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public string DeActiveDescriptionParams(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] DeActiveDescriptionParams()
	{
		return DeActiveDescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> DeActiveDescriptionParamsIter()
	{
		int length = DeActiveDescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DeActiveDescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DescriptionParams()
	{
		return DescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> DescriptionParamsIter()
	{
		int length = DescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] PhantomBattleEffectId()
	{
		return GetPhantomBattleEffectIdArray();
	}

	public IEnumerable<int> PhantomBattleEffectIdIter()
	{
		int length = PhantomBattleEffectIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomBattleEffectId(i);
		}
	}
}
