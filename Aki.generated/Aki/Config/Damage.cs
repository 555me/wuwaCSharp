using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Damage : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? ConstVariablesCache;

	private FrozenDictionary<int, int>? WeaknessRatioCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public long Id
	{
		get
		{
			int num = __p.__offset(4);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public string Condition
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

	public int ConstVariablesLength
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

	public int ExecutionTiming
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CalculateType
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

	public int Element
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageTextType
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

	public int DamageTextAreaId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public long PayloadId
	{
		get
		{
			int num = __p.__offset(20);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public int Type
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubTypeLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SmashType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CureBaseValueLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RelatedProperty
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 7;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RateLvLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HardnessLvLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ToughLvLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnergyLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialEnergy1Length
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialEnergy2Length
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialEnergy3Length
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialEnergy4Length
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialEnergy5Length
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ElementPowerType
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ElementPowerLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DyingLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaType
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FormulaParam1Length
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam2Length
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam3Length
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam4Length
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam5Length
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam6Length
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam7Length
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam8Length
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam9Length
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FormulaParam10Length
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ImmuneType
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Percent0Length
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Percent1Length
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FluctuationLowerLength
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FluctuationUpperLength
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int WeaknessLvlLength
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int WeaknessRatioLength
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialWeaknessDamageRatio
	{
		get
		{
			int num = __p.__offset(92);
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

	public static Damage GetRootAsDamage(ByteBuffer _bb)
	{
		return GetRootAsDamage(_bb, default);
	}

	public static Damage GetRootAsDamage(ByteBuffer _bb, Damage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Damage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConditionBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetConditionArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicStringString? ConstVariables(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int SubType(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSubTypeBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSubTypeArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int CureBaseValue(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCureBaseValueBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetCureBaseValueArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int RateLv(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRateLvBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetRateLvArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int HardnessLv(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHardnessLvBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetHardnessLvArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int ToughLv(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetToughLvBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetToughLvArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public int Energy(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnergyBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetEnergyArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public int SpecialEnergy1(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialEnergy1Bytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetSpecialEnergy1Array()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int SpecialEnergy2(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialEnergy2Bytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetSpecialEnergy2Array()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int SpecialEnergy3(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialEnergy3Bytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetSpecialEnergy3Array()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int SpecialEnergy4(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialEnergy4Bytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetSpecialEnergy4Array()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public int SpecialEnergy5(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialEnergy5Bytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetSpecialEnergy5Array()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public int ElementPower(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetElementPowerBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetElementPowerArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public int Dying(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDyingBytes()
	{
		return __p.__vector_as_span<int>(54, 4);
	}

	public int[] GetDyingArray()
	{
		return __p.__vector_as_array<int>(54) ?? Array.Empty<int>();
	}

	public int FormulaParam1(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam1Bytes()
	{
		return __p.__vector_as_span<int>(58, 4);
	}

	public int[] GetFormulaParam1Array()
	{
		return __p.__vector_as_array<int>(58) ?? Array.Empty<int>();
	}

	public int FormulaParam2(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam2Bytes()
	{
		return __p.__vector_as_span<int>(60, 4);
	}

	public int[] GetFormulaParam2Array()
	{
		return __p.__vector_as_array<int>(60) ?? Array.Empty<int>();
	}

	public int FormulaParam3(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam3Bytes()
	{
		return __p.__vector_as_span<int>(62, 4);
	}

	public int[] GetFormulaParam3Array()
	{
		return __p.__vector_as_array<int>(62) ?? Array.Empty<int>();
	}

	public int FormulaParam4(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam4Bytes()
	{
		return __p.__vector_as_span<int>(64, 4);
	}

	public int[] GetFormulaParam4Array()
	{
		return __p.__vector_as_array<int>(64) ?? Array.Empty<int>();
	}

	public int FormulaParam5(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam5Bytes()
	{
		return __p.__vector_as_span<int>(66, 4);
	}

	public int[] GetFormulaParam5Array()
	{
		return __p.__vector_as_array<int>(66) ?? Array.Empty<int>();
	}

	public int FormulaParam6(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam6Bytes()
	{
		return __p.__vector_as_span<int>(68, 4);
	}

	public int[] GetFormulaParam6Array()
	{
		return __p.__vector_as_array<int>(68) ?? Array.Empty<int>();
	}

	public int FormulaParam7(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam7Bytes()
	{
		return __p.__vector_as_span<int>(70, 4);
	}

	public int[] GetFormulaParam7Array()
	{
		return __p.__vector_as_array<int>(70) ?? Array.Empty<int>();
	}

	public int FormulaParam8(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam8Bytes()
	{
		return __p.__vector_as_span<int>(72, 4);
	}

	public int[] GetFormulaParam8Array()
	{
		return __p.__vector_as_array<int>(72) ?? Array.Empty<int>();
	}

	public int FormulaParam9(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam9Bytes()
	{
		return __p.__vector_as_span<int>(74, 4);
	}

	public int[] GetFormulaParam9Array()
	{
		return __p.__vector_as_array<int>(74) ?? Array.Empty<int>();
	}

	public int FormulaParam10(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormulaParam10Bytes()
	{
		return __p.__vector_as_span<int>(76, 4);
	}

	public int[] GetFormulaParam10Array()
	{
		return __p.__vector_as_array<int>(76) ?? Array.Empty<int>();
	}

	public int Percent0(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPercent0Bytes()
	{
		return __p.__vector_as_span<int>(80, 4);
	}

	public int[] GetPercent0Array()
	{
		return __p.__vector_as_array<int>(80) ?? Array.Empty<int>();
	}

	public int Percent1(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPercent1Bytes()
	{
		return __p.__vector_as_span<int>(82, 4);
	}

	public int[] GetPercent1Array()
	{
		return __p.__vector_as_array<int>(82) ?? Array.Empty<int>();
	}

	public int FluctuationLower(int j)
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFluctuationLowerBytes()
	{
		return __p.__vector_as_span<int>(84, 4);
	}

	public int[] GetFluctuationLowerArray()
	{
		return __p.__vector_as_array<int>(84) ?? Array.Empty<int>();
	}

	public int FluctuationUpper(int j)
	{
		int num = __p.__offset(86);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFluctuationUpperBytes()
	{
		return __p.__vector_as_span<int>(86, 4);
	}

	public int[] GetFluctuationUpperArray()
	{
		return __p.__vector_as_array<int>(86) ?? Array.Empty<int>();
	}

	public int WeaknessLvl(int j)
	{
		int num = __p.__offset(88);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeaknessLvlBytes()
	{
		return __p.__vector_as_span<int>(88, 4);
	}

	public int[] GetWeaknessLvlArray()
	{
		return __p.__vector_as_array<int>(88) ?? Array.Empty<int>();
	}

	public DicIntInt? WeaknessRatio(int j)
	{
		int num = __p.__offset(90);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> ConstVariables()
	{
		return ConstVariablesIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> ConstVariablesIter()
	{
		int length = ConstVariablesLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = ConstVariables(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public int[] CureBaseValue()
	{
		return GetCureBaseValueArray();
	}

	public IEnumerable<int> CureBaseValueIter()
	{
		int length = CureBaseValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return CureBaseValue(i);
		}
	}

	public int[] Dying()
	{
		return GetDyingArray();
	}

	public IEnumerable<int> DyingIter()
	{
		int length = DyingLength;
		for (int i = 0; i < length; i++)
		{
			yield return Dying(i);
		}
	}

	public int[] ElementPower()
	{
		return GetElementPowerArray();
	}

	public IEnumerable<int> ElementPowerIter()
	{
		int length = ElementPowerLength;
		for (int i = 0; i < length; i++)
		{
			yield return ElementPower(i);
		}
	}

	public int[] Energy()
	{
		return GetEnergyArray();
	}

	public IEnumerable<int> EnergyIter()
	{
		int length = EnergyLength;
		for (int i = 0; i < length; i++)
		{
			yield return Energy(i);
		}
	}

	public int[] FluctuationLower()
	{
		return GetFluctuationLowerArray();
	}

	public IEnumerable<int> FluctuationLowerIter()
	{
		int length = FluctuationLowerLength;
		for (int i = 0; i < length; i++)
		{
			yield return FluctuationLower(i);
		}
	}

	public int[] FluctuationUpper()
	{
		return GetFluctuationUpperArray();
	}

	public IEnumerable<int> FluctuationUpperIter()
	{
		int length = FluctuationUpperLength;
		for (int i = 0; i < length; i++)
		{
			yield return FluctuationUpper(i);
		}
	}

	public int[] FormulaParam1()
	{
		return GetFormulaParam1Array();
	}

	public IEnumerable<int> FormulaParam1Iter()
	{
		int length = FormulaParam1Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam1(i);
		}
	}

	public int[] FormulaParam10()
	{
		return GetFormulaParam10Array();
	}

	public IEnumerable<int> FormulaParam10Iter()
	{
		int length = FormulaParam10Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam10(i);
		}
	}

	public int[] FormulaParam2()
	{
		return GetFormulaParam2Array();
	}

	public IEnumerable<int> FormulaParam2Iter()
	{
		int length = FormulaParam2Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam2(i);
		}
	}

	public int[] FormulaParam3()
	{
		return GetFormulaParam3Array();
	}

	public IEnumerable<int> FormulaParam3Iter()
	{
		int length = FormulaParam3Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam3(i);
		}
	}

	public int[] FormulaParam4()
	{
		return GetFormulaParam4Array();
	}

	public IEnumerable<int> FormulaParam4Iter()
	{
		int length = FormulaParam4Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam4(i);
		}
	}

	public int[] FormulaParam5()
	{
		return GetFormulaParam5Array();
	}

	public IEnumerable<int> FormulaParam5Iter()
	{
		int length = FormulaParam5Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam5(i);
		}
	}

	public int[] FormulaParam6()
	{
		return GetFormulaParam6Array();
	}

	public IEnumerable<int> FormulaParam6Iter()
	{
		int length = FormulaParam6Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam6(i);
		}
	}

	public int[] FormulaParam7()
	{
		return GetFormulaParam7Array();
	}

	public IEnumerable<int> FormulaParam7Iter()
	{
		int length = FormulaParam7Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam7(i);
		}
	}

	public int[] FormulaParam8()
	{
		return GetFormulaParam8Array();
	}

	public IEnumerable<int> FormulaParam8Iter()
	{
		int length = FormulaParam8Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam8(i);
		}
	}

	public int[] FormulaParam9()
	{
		return GetFormulaParam9Array();
	}

	public IEnumerable<int> FormulaParam9Iter()
	{
		int length = FormulaParam9Length;
		for (int i = 0; i < length; i++)
		{
			yield return FormulaParam9(i);
		}
	}

	public int[] HardnessLv()
	{
		return GetHardnessLvArray();
	}

	public IEnumerable<int> HardnessLvIter()
	{
		int length = HardnessLvLength;
		for (int i = 0; i < length; i++)
		{
			yield return HardnessLv(i);
		}
	}

	public int[] Percent0()
	{
		return GetPercent0Array();
	}

	public IEnumerable<int> Percent0Iter()
	{
		int length = Percent0Length;
		for (int i = 0; i < length; i++)
		{
			yield return Percent0(i);
		}
	}

	public int[] Percent1()
	{
		return GetPercent1Array();
	}

	public IEnumerable<int> Percent1Iter()
	{
		int length = Percent1Length;
		for (int i = 0; i < length; i++)
		{
			yield return Percent1(i);
		}
	}

	public int[] RateLv()
	{
		return GetRateLvArray();
	}

	public IEnumerable<int> RateLvIter()
	{
		int length = RateLvLength;
		for (int i = 0; i < length; i++)
		{
			yield return RateLv(i);
		}
	}

	public int[] SpecialEnergy1()
	{
		return GetSpecialEnergy1Array();
	}

	public IEnumerable<int> SpecialEnergy1Iter()
	{
		int length = SpecialEnergy1Length;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialEnergy1(i);
		}
	}

	public int[] SpecialEnergy2()
	{
		return GetSpecialEnergy2Array();
	}

	public IEnumerable<int> SpecialEnergy2Iter()
	{
		int length = SpecialEnergy2Length;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialEnergy2(i);
		}
	}

	public int[] SpecialEnergy3()
	{
		return GetSpecialEnergy3Array();
	}

	public IEnumerable<int> SpecialEnergy3Iter()
	{
		int length = SpecialEnergy3Length;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialEnergy3(i);
		}
	}

	public int[] SpecialEnergy4()
	{
		return GetSpecialEnergy4Array();
	}

	public IEnumerable<int> SpecialEnergy4Iter()
	{
		int length = SpecialEnergy4Length;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialEnergy4(i);
		}
	}

	public int[] SpecialEnergy5()
	{
		return GetSpecialEnergy5Array();
	}

	public IEnumerable<int> SpecialEnergy5Iter()
	{
		int length = SpecialEnergy5Length;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialEnergy5(i);
		}
	}

	public int[] SubType()
	{
		return GetSubTypeArray();
	}

	public IEnumerable<int> SubTypeIter()
	{
		int length = SubTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubType(i);
		}
	}

	public int[] ToughLv()
	{
		return GetToughLvArray();
	}

	public IEnumerable<int> ToughLvIter()
	{
		int length = ToughLvLength;
		for (int i = 0; i < length; i++)
		{
			yield return ToughLv(i);
		}
	}

	public int[] WeaknessLvl()
	{
		return GetWeaknessLvlArray();
	}

	public IEnumerable<int> WeaknessLvlIter()
	{
		int length = WeaknessLvlLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaknessLvl(i);
		}
	}

	public Dictionary<int, int> WeaknessRatio()
	{
		return WeaknessRatioIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WeaknessRatioIter()
	{
		int length = WeaknessRatioLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WeaknessRatio(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string? GetConstVariables(string key)
	{
		EnsureConstVariablesCacheIfNeeded();
		if (!ConstVariablesCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetWeaknessRatio(int key)
	{
		EnsureWeaknessRatioCacheIfNeeded();
		if (!WeaknessRatioCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConstVariablesCacheIfNeeded()
	{
		if (ConstVariablesCache == null)
		{
			ConstVariablesCache = ConstVariablesIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureWeaknessRatioCacheIfNeeded()
	{
		if (WeaknessRatioCache == null)
		{
			WeaknessRatioCache = WeaknessRatioIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetConstVariablesFrozenDict()
	{
		EnsureConstVariablesCacheIfNeeded();
		return ConstVariablesCache;
	}

	public FrozenDictionary<int, int> GetWeaknessRatioFrozenDict()
	{
		EnsureWeaknessRatioCacheIfNeeded();
		return WeaknessRatioCache;
	}
}
