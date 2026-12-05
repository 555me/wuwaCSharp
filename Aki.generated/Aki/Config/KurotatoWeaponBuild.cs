using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoWeaponBuild : IFlatbufferObject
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

	public string Desc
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

	public string Icon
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

	public int OneEffectsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TwoEffectsLength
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

	public int ThreeEffectLength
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

	public int FourEffectLength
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

	public int FiveEffectLength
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

	public int SixEffectLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoWeaponBuild GetRootAsKurotatoWeaponBuild(ByteBuffer _bb)
	{
		return GetRootAsKurotatoWeaponBuild(_bb, default);
	}

	public static KurotatoWeaponBuild GetRootAsKurotatoWeaponBuild(ByteBuffer _bb, KurotatoWeaponBuild obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoWeaponBuild __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int OneEffects(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOneEffectsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetOneEffectsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int TwoEffects(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTwoEffectsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetTwoEffectsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int ThreeEffect(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetThreeEffectBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetThreeEffectArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int FourEffect(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFourEffectBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetFourEffectArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int FiveEffect(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFiveEffectBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetFiveEffectArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int SixEffect(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSixEffectBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetSixEffectArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int[] FiveEffect()
	{
		return GetFiveEffectArray();
	}

	public IEnumerable<int> FiveEffectIter()
	{
		int length = FiveEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return FiveEffect(i);
		}
	}

	public int[] FourEffect()
	{
		return GetFourEffectArray();
	}

	public IEnumerable<int> FourEffectIter()
	{
		int length = FourEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return FourEffect(i);
		}
	}

	public int[] OneEffects()
	{
		return GetOneEffectsArray();
	}

	public IEnumerable<int> OneEffectsIter()
	{
		int length = OneEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return OneEffects(i);
		}
	}

	public int[] SixEffect()
	{
		return GetSixEffectArray();
	}

	public IEnumerable<int> SixEffectIter()
	{
		int length = SixEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return SixEffect(i);
		}
	}

	public int[] ThreeEffect()
	{
		return GetThreeEffectArray();
	}

	public IEnumerable<int> ThreeEffectIter()
	{
		int length = ThreeEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return ThreeEffect(i);
		}
	}

	public int[] TwoEffects()
	{
		return GetTwoEffectsArray();
	}

	public IEnumerable<int> TwoEffectsIter()
	{
		int length = TwoEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TwoEffects(i);
		}
	}
}
