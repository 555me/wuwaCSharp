using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct HardnessMode : IFlatbufferObject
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

	public int ReductionDataLength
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

	public int AttackTypeDataLength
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

	public int CorrectDataLength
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

	public int WeaponReductionLength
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

	public int SkillTypeParamLength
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

	public int Percent
	{
		get
		{
			int num = __p.__offset(16);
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

	public static HardnessMode GetRootAsHardnessMode(ByteBuffer _bb)
	{
		return GetRootAsHardnessMode(_bb, default);
	}

	public static HardnessMode GetRootAsHardnessMode(ByteBuffer _bb, HardnessMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public HardnessMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float ReductionData(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetReductionDataBytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetReductionDataArray()
	{
		return __p.__vector_as_array<float>(6) ?? Array.Empty<float>();
	}

	public float AttackTypeData(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetAttackTypeDataBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetAttackTypeDataArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float CorrectData(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCorrectDataBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetCorrectDataArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float WeaponReduction(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetWeaponReductionBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetWeaponReductionArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public float SkillTypeParam(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetSkillTypeParamBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetSkillTypeParamArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public float[] AttackTypeData()
	{
		return GetAttackTypeDataArray();
	}

	public IEnumerable<float> AttackTypeDataIter()
	{
		int length = AttackTypeDataLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttackTypeData(i);
		}
	}

	public float[] CorrectData()
	{
		return GetCorrectDataArray();
	}

	public IEnumerable<float> CorrectDataIter()
	{
		int length = CorrectDataLength;
		for (int i = 0; i < length; i++)
		{
			yield return CorrectData(i);
		}
	}

	public float[] ReductionData()
	{
		return GetReductionDataArray();
	}

	public IEnumerable<float> ReductionDataIter()
	{
		int length = ReductionDataLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReductionData(i);
		}
	}

	public float[] SkillTypeParam()
	{
		return GetSkillTypeParamArray();
	}

	public IEnumerable<float> SkillTypeParamIter()
	{
		int length = SkillTypeParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillTypeParam(i);
		}
	}

	public float[] WeaponReduction()
	{
		return GetWeaponReductionArray();
	}

	public IEnumerable<float> WeaponReductionIter()
	{
		int length = WeaponReductionLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponReduction(i);
		}
	}
}
