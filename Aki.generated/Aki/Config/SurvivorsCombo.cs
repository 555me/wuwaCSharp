using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsCombo : IFlatbufferObject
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

	public int ComboNumLength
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

	public int ComboDurationLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PlayerBuffIdsLength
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

	public int WeaponBuffIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SurvivorsCombo GetRootAsSurvivorsCombo(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsCombo(_bb, default);
	}

	public static SurvivorsCombo GetRootAsSurvivorsCombo(ByteBuffer _bb, SurvivorsCombo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsCombo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ComboNum(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetComboNumBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetComboNumArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int ComboDuration(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetComboDurationBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetComboDurationArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int PlayerBuffIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlayerBuffIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPlayerBuffIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int WeaponBuffIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeaponBuffIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetWeaponBuffIdsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] ComboDuration()
	{
		return GetComboDurationArray();
	}

	public IEnumerable<int> ComboDurationIter()
	{
		int length = ComboDurationLength;
		for (int i = 0; i < length; i++)
		{
			yield return ComboDuration(i);
		}
	}

	public int[] ComboNum()
	{
		return GetComboNumArray();
	}

	public IEnumerable<int> ComboNumIter()
	{
		int length = ComboNumLength;
		for (int i = 0; i < length; i++)
		{
			yield return ComboNum(i);
		}
	}

	public int[] PlayerBuffIds()
	{
		return GetPlayerBuffIdsArray();
	}

	public IEnumerable<int> PlayerBuffIdsIter()
	{
		int length = PlayerBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PlayerBuffIds(i);
		}
	}

	public int[] WeaponBuffIds()
	{
		return GetWeaponBuffIdsArray();
	}

	public IEnumerable<int> WeaponBuffIdsIter()
	{
		int length = WeaponBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponBuffIds(i);
		}
	}
}
