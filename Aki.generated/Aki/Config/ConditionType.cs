using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ConditionType : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? Param1Cache;

	private FrozenDictionary<string, string>? Param10Cache;

	private FrozenDictionary<string, string>? Param11Cache;

	private FrozenDictionary<string, string>? Param12Cache;

	private FrozenDictionary<string, string>? Param13Cache;

	private FrozenDictionary<string, string>? Param14Cache;

	private FrozenDictionary<string, string>? Param15Cache;

	private FrozenDictionary<string, string>? Param16Cache;

	private FrozenDictionary<string, string>? Param2Cache;

	private FrozenDictionary<string, string>? Param3Cache;

	private FrozenDictionary<string, string>? Param4Cache;

	private FrozenDictionary<string, string>? Param5Cache;

	private FrozenDictionary<string, string>? Param6Cache;

	private FrozenDictionary<string, string>? Param7Cache;

	private FrozenDictionary<string, string>? Param8Cache;

	private FrozenDictionary<string, string>? Param9Cache;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsClientTrigger
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SubType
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

	public int RegisterPlacesLength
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

	public int Param1Length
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

	public string DefaultParam1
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

	public int Param2Length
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

	public string DefaultParam2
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

	public int Param3Length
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

	public string DefaultParam3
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

	public int Param4Length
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

	public string DefaultParam4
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

	public int Param5Length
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

	public string DefaultParam5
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

	public int Param6Length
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

	public string DefaultParam6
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

	public int Param7Length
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

	public string DefaultParam7
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param8Length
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

	public string DefaultParam8
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param9Length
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

	public string DefaultParam9
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param10Length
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

	public string DefaultParam10
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param11Length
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

	public string DefaultParam11
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param12Length
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DefaultParam12
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param13Length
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

	public string DefaultParam13
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param14Length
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

	public string DefaultParam14
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param15Length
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

	public string DefaultParam15
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Param16Length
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

	public string DefaultParam16
	{
		get
		{
			int num = __p.__offset(74);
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

	public static ConditionType GetRootAsConditionType(ByteBuffer _bb)
	{
		return GetRootAsConditionType(_bb, default);
	}

	public static ConditionType GetRootAsConditionType(ByteBuffer _bb, ConditionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ConditionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public int RegisterPlaces(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRegisterPlacesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRegisterPlacesArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public DicStringString? Param1(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam1Bytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDefaultParam1Array()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public DicStringString? Param2(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam2Bytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDefaultParam2Array()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public DicStringString? Param3(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam3Bytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDefaultParam3Array()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public DicStringString? Param4(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam4Bytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetDefaultParam4Array()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public DicStringString? Param5(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam5Bytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetDefaultParam5Array()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public DicStringString? Param6(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam6Bytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetDefaultParam6Array()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public DicStringString? Param7(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam7Bytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetDefaultParam7Array()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public DicStringString? Param8(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam8Bytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetDefaultParam8Array()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public DicStringString? Param9(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam9Bytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetDefaultParam9Array()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public DicStringString? Param10(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam10Bytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetDefaultParam10Array()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public DicStringString? Param11(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam11Bytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetDefaultParam11Array()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public DicStringString? Param12(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam12Bytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetDefaultParam12Array()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public DicStringString? Param13(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam13Bytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetDefaultParam13Array()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public DicStringString? Param14(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam14Bytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetDefaultParam14Array()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public DicStringString? Param15(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam15Bytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetDefaultParam15Array()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public DicStringString? Param16(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultParam16Bytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetDefaultParam16Array()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Dictionary<string, string> Param1()
	{
		return Param1Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param1Iter()
	{
		int length = Param1Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param1(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param10()
	{
		return Param10Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param10Iter()
	{
		int length = Param10Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param10(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param11()
	{
		return Param11Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param11Iter()
	{
		int length = Param11Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param11(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param12()
	{
		return Param12Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param12Iter()
	{
		int length = Param12Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param12(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param13()
	{
		return Param13Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param13Iter()
	{
		int length = Param13Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param13(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param14()
	{
		return Param14Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param14Iter()
	{
		int length = Param14Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param14(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param15()
	{
		return Param15Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param15Iter()
	{
		int length = Param15Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param15(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param16()
	{
		return Param16Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param16Iter()
	{
		int length = Param16Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param16(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param2()
	{
		return Param2Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param2Iter()
	{
		int length = Param2Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param2(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param3()
	{
		return Param3Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param3Iter()
	{
		int length = Param3Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param3(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param4()
	{
		return Param4Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param4Iter()
	{
		int length = Param4Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param4(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param5()
	{
		return Param5Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param5Iter()
	{
		int length = Param5Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param5(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param6()
	{
		return Param6Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param6Iter()
	{
		int length = Param6Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param6(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param7()
	{
		return Param7Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param7Iter()
	{
		int length = Param7Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param7(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param8()
	{
		return Param8Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param8Iter()
	{
		int length = Param8Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param8(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param9()
	{
		return Param9Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param9Iter()
	{
		int length = Param9Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param9(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public int[] RegisterPlaces()
	{
		return GetRegisterPlacesArray();
	}

	public IEnumerable<int> RegisterPlacesIter()
	{
		int length = RegisterPlacesLength;
		for (int i = 0; i < length; i++)
		{
			yield return RegisterPlaces(i);
		}
	}

	public string? GetParam1(string key)
	{
		EnsureParam1CacheIfNeeded();
		if (!Param1Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam10(string key)
	{
		EnsureParam10CacheIfNeeded();
		if (!Param10Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam11(string key)
	{
		EnsureParam11CacheIfNeeded();
		if (!Param11Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam12(string key)
	{
		EnsureParam12CacheIfNeeded();
		if (!Param12Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam13(string key)
	{
		EnsureParam13CacheIfNeeded();
		if (!Param13Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam14(string key)
	{
		EnsureParam14CacheIfNeeded();
		if (!Param14Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam15(string key)
	{
		EnsureParam15CacheIfNeeded();
		if (!Param15Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam16(string key)
	{
		EnsureParam16CacheIfNeeded();
		if (!Param16Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam2(string key)
	{
		EnsureParam2CacheIfNeeded();
		if (!Param2Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam3(string key)
	{
		EnsureParam3CacheIfNeeded();
		if (!Param3Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam4(string key)
	{
		EnsureParam4CacheIfNeeded();
		if (!Param4Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam5(string key)
	{
		EnsureParam5CacheIfNeeded();
		if (!Param5Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam6(string key)
	{
		EnsureParam6CacheIfNeeded();
		if (!Param6Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam7(string key)
	{
		EnsureParam7CacheIfNeeded();
		if (!Param7Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam8(string key)
	{
		EnsureParam8CacheIfNeeded();
		if (!Param8Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam9(string key)
	{
		EnsureParam9CacheIfNeeded();
		if (!Param9Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureParam1CacheIfNeeded()
	{
		if (Param1Cache == null)
		{
			Param1Cache = Param1Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam10CacheIfNeeded()
	{
		if (Param10Cache == null)
		{
			Param10Cache = Param10Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam11CacheIfNeeded()
	{
		if (Param11Cache == null)
		{
			Param11Cache = Param11Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam12CacheIfNeeded()
	{
		if (Param12Cache == null)
		{
			Param12Cache = Param12Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam13CacheIfNeeded()
	{
		if (Param13Cache == null)
		{
			Param13Cache = Param13Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam14CacheIfNeeded()
	{
		if (Param14Cache == null)
		{
			Param14Cache = Param14Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam15CacheIfNeeded()
	{
		if (Param15Cache == null)
		{
			Param15Cache = Param15Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam16CacheIfNeeded()
	{
		if (Param16Cache == null)
		{
			Param16Cache = Param16Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam2CacheIfNeeded()
	{
		if (Param2Cache == null)
		{
			Param2Cache = Param2Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam3CacheIfNeeded()
	{
		if (Param3Cache == null)
		{
			Param3Cache = Param3Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam4CacheIfNeeded()
	{
		if (Param4Cache == null)
		{
			Param4Cache = Param4Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam5CacheIfNeeded()
	{
		if (Param5Cache == null)
		{
			Param5Cache = Param5Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam6CacheIfNeeded()
	{
		if (Param6Cache == null)
		{
			Param6Cache = Param6Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam7CacheIfNeeded()
	{
		if (Param7Cache == null)
		{
			Param7Cache = Param7Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam8CacheIfNeeded()
	{
		if (Param8Cache == null)
		{
			Param8Cache = Param8Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam9CacheIfNeeded()
	{
		if (Param9Cache == null)
		{
			Param9Cache = Param9Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetParam1FrozenDict()
	{
		EnsureParam1CacheIfNeeded();
		return Param1Cache;
	}

	public FrozenDictionary<string, string> GetParam10FrozenDict()
	{
		EnsureParam10CacheIfNeeded();
		return Param10Cache;
	}

	public FrozenDictionary<string, string> GetParam11FrozenDict()
	{
		EnsureParam11CacheIfNeeded();
		return Param11Cache;
	}

	public FrozenDictionary<string, string> GetParam12FrozenDict()
	{
		EnsureParam12CacheIfNeeded();
		return Param12Cache;
	}

	public FrozenDictionary<string, string> GetParam13FrozenDict()
	{
		EnsureParam13CacheIfNeeded();
		return Param13Cache;
	}

	public FrozenDictionary<string, string> GetParam14FrozenDict()
	{
		EnsureParam14CacheIfNeeded();
		return Param14Cache;
	}

	public FrozenDictionary<string, string> GetParam15FrozenDict()
	{
		EnsureParam15CacheIfNeeded();
		return Param15Cache;
	}

	public FrozenDictionary<string, string> GetParam16FrozenDict()
	{
		EnsureParam16CacheIfNeeded();
		return Param16Cache;
	}

	public FrozenDictionary<string, string> GetParam2FrozenDict()
	{
		EnsureParam2CacheIfNeeded();
		return Param2Cache;
	}

	public FrozenDictionary<string, string> GetParam3FrozenDict()
	{
		EnsureParam3CacheIfNeeded();
		return Param3Cache;
	}

	public FrozenDictionary<string, string> GetParam4FrozenDict()
	{
		EnsureParam4CacheIfNeeded();
		return Param4Cache;
	}

	public FrozenDictionary<string, string> GetParam5FrozenDict()
	{
		EnsureParam5CacheIfNeeded();
		return Param5Cache;
	}

	public FrozenDictionary<string, string> GetParam6FrozenDict()
	{
		EnsureParam6CacheIfNeeded();
		return Param6Cache;
	}

	public FrozenDictionary<string, string> GetParam7FrozenDict()
	{
		EnsureParam7CacheIfNeeded();
		return Param7Cache;
	}

	public FrozenDictionary<string, string> GetParam8FrozenDict()
	{
		EnsureParam8CacheIfNeeded();
		return Param8Cache;
	}

	public FrozenDictionary<string, string> GetParam9FrozenDict()
	{
		EnsureParam9CacheIfNeeded();
		return Param9Cache;
	}
}
