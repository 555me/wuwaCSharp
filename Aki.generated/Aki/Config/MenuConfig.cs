using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MenuConfig : IFlatbufferObject
{
	private Table __p;

	private Dictionary<int, int>? AffectedFunctionCache;

	private Dictionary<int, int>? ClickedTipsMapCache;

	private Dictionary<int, string>? DisableOverrideTextCache;

	private Dictionary<int, StringArray>? OptionsNameOverrideMapCache;

	private Dictionary<int, string>? ValueTipsMapCache;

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

	public int FunctionId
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

	public float SliderDefault
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int OptionsDefault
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

	public int MainType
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

	public string SubName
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

	public int SubType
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

	public bool NeedScale
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SubSort
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SubImage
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

	public string Name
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

	public int Platform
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

	public string Device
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

	public int FunctionSort
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FunctionImage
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

	public int SetType
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsDataCache
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SliderRangeLength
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

	public int SliderRangeDisplayLength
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

	public int Digits
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OptionsNameLength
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

	public int OptionsValueLength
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

	public string KeyMap
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ButtonText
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

	public string BtnDisableTips
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool BtnDisableTipsEnable
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string OpenView
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RelationFunctionLength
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

	public int DisableValueLength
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

	public int DisableFunctionLength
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

	public int DisableOverrideTextLength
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

	public int OptionsNameSourceFunctionId
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OptionsNameOverrideMapLength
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

	public int AffectedValueLength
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

	public int AffectedFunctionLength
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

	public int ValueTipsMapLength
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

	public int ClickedTipsMapLength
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

	public string ClickedTips
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool BlockOnIosCheckServer
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string DetailText
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DetailPop
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool CanDisableDetailShow
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ConditionGroup
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Ps5Hide
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool CanShowInLogin
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int XboxHide
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WinGDKHide
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpecifyHideConsolesLength
	{
		get
		{
			int num = __p.__offset(98);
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

	public static MenuConfig GetRootAsMenuConfig(ByteBuffer _bb)
	{
		return GetRootAsMenuConfig(_bb, default);
	}

	public static MenuConfig GetRootAsMenuConfig(ByteBuffer _bb, MenuConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MenuConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSubNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubImageBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSubImageArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDeviceBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDeviceArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFunctionImageBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetFunctionImageArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public float SliderRange(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetSliderRangeBytes()
	{
		return __p.__vector_as_span<float>(38, 4);
	}

	public float[] GetSliderRangeArray()
	{
		return __p.__vector_as_array<float>(38) ?? Array.Empty<float>();
	}

	public float SliderRangeDisplay(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetSliderRangeDisplayBytes()
	{
		return __p.__vector_as_span<float>(40, 4);
	}

	public float[] GetSliderRangeDisplayArray()
	{
		return __p.__vector_as_array<float>(40) ?? Array.Empty<float>();
	}

	public string OptionsName(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int OptionsValue(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOptionsValueBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetOptionsValueArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public Span<byte> GetKeyMapBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetKeyMapArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetButtonTextBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetButtonTextArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBtnDisableTipsBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetBtnDisableTipsArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOpenViewBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetOpenViewArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public int RelationFunction(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRelationFunctionBytes()
	{
		return __p.__vector_as_span<int>(58, 4);
	}

	public int[] GetRelationFunctionArray()
	{
		return __p.__vector_as_array<int>(58) ?? Array.Empty<int>();
	}

	public int DisableValue(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisableValueBytes()
	{
		return __p.__vector_as_span<int>(60, 4);
	}

	public int[] GetDisableValueArray()
	{
		return __p.__vector_as_array<int>(60) ?? Array.Empty<int>();
	}

	public int DisableFunction(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisableFunctionBytes()
	{
		return __p.__vector_as_span<int>(62, 4);
	}

	public int[] GetDisableFunctionArray()
	{
		return __p.__vector_as_array<int>(62) ?? Array.Empty<int>();
	}

	public DicIntString? DisableOverrideText(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntStringArray? OptionsNameOverrideMap(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntStringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int AffectedValue(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAffectedValueBytes()
	{
		return __p.__vector_as_span<int>(70, 4);
	}

	public int[] GetAffectedValueArray()
	{
		return __p.__vector_as_array<int>(70) ?? Array.Empty<int>();
	}

	public DicIntInt? AffectedFunction(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? ValueTipsMap(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ClickedTipsMap(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetClickedTipsBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetClickedTipsArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailTextBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetDetailTextArray()
	{
		return __p.__vector_as_array<byte>(82) ?? Array.Empty<byte>();
	}

	public string SpecifyHideConsoles(int j)
	{
		int num = __p.__offset(98);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Dictionary<int, int> AffectedFunction()
	{
		return AffectedFunctionIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AffectedFunctionIter()
	{
		int length = AffectedFunctionLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AffectedFunction(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] AffectedValue()
	{
		return GetAffectedValueArray();
	}

	public IEnumerable<int> AffectedValueIter()
	{
		int length = AffectedValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return AffectedValue(i);
		}
	}

	public Dictionary<int, int> ClickedTipsMap()
	{
		return ClickedTipsMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ClickedTipsMapIter()
	{
		int length = ClickedTipsMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ClickedTipsMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] DisableFunction()
	{
		return GetDisableFunctionArray();
	}

	public IEnumerable<int> DisableFunctionIter()
	{
		int length = DisableFunctionLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisableFunction(i);
		}
	}

	public Dictionary<int, string> DisableOverrideText()
	{
		return DisableOverrideTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> DisableOverrideTextIter()
	{
		int length = DisableOverrideTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = DisableOverrideText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] DisableValue()
	{
		return GetDisableValueArray();
	}

	public IEnumerable<int> DisableValueIter()
	{
		int length = DisableValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisableValue(i);
		}
	}

	public string[] OptionsName()
	{
		return OptionsNameIter().ToArray();
	}

	public IEnumerable<string> OptionsNameIter()
	{
		int length = OptionsNameLength;
		for (int i = 0; i < length; i++)
		{
			string text = OptionsName(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, StringArray> OptionsNameOverrideMap()
	{
		return OptionsNameOverrideMapIter().ToDictionary((DicIntStringArray element) => element.Key, (DicIntStringArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntStringArray> OptionsNameOverrideMapIter()
	{
		int length = OptionsNameOverrideMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntStringArray? dicIntStringArray = OptionsNameOverrideMap(i);
			if (dicIntStringArray.HasValue)
			{
				yield return dicIntStringArray.Value;
			}
		}
	}

	public int[] OptionsValue()
	{
		return GetOptionsValueArray();
	}

	public IEnumerable<int> OptionsValueIter()
	{
		int length = OptionsValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return OptionsValue(i);
		}
	}

	public int[] RelationFunction()
	{
		return GetRelationFunctionArray();
	}

	public IEnumerable<int> RelationFunctionIter()
	{
		int length = RelationFunctionLength;
		for (int i = 0; i < length; i++)
		{
			yield return RelationFunction(i);
		}
	}

	public float[] SliderRange()
	{
		return GetSliderRangeArray();
	}

	public IEnumerable<float> SliderRangeIter()
	{
		int length = SliderRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return SliderRange(i);
		}
	}

	public float[] SliderRangeDisplay()
	{
		return GetSliderRangeDisplayArray();
	}

	public IEnumerable<float> SliderRangeDisplayIter()
	{
		int length = SliderRangeDisplayLength;
		for (int i = 0; i < length; i++)
		{
			yield return SliderRangeDisplay(i);
		}
	}

	public string[] SpecifyHideConsoles()
	{
		return SpecifyHideConsolesIter().ToArray();
	}

	public IEnumerable<string> SpecifyHideConsolesIter()
	{
		int length = SpecifyHideConsolesLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpecifyHideConsoles(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, string> ValueTipsMap()
	{
		return ValueTipsMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> ValueTipsMapIter()
	{
		int length = ValueTipsMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = ValueTipsMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int? GetAffectedFunction(int key)
	{
		EnsureAffectedFunctionCacheIfNeeded();
		if (!AffectedFunctionCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetClickedTipsMap(int key)
	{
		EnsureClickedTipsMapCacheIfNeeded();
		if (!ClickedTipsMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetDisableOverrideText(int key)
	{
		EnsureDisableOverrideTextCacheIfNeeded();
		if (!DisableOverrideTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public StringArray? GetOptionsNameOverrideMap(int key)
	{
		EnsureOptionsNameOverrideMapCacheIfNeeded();
		if (!OptionsNameOverrideMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetValueTipsMap(int key)
	{
		EnsureValueTipsMapCacheIfNeeded();
		if (!ValueTipsMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAffectedFunctionCacheIfNeeded()
	{
		if (AffectedFunctionCache == null)
		{
			AffectedFunctionCache = AffectedFunctionIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureClickedTipsMapCacheIfNeeded()
	{
		if (ClickedTipsMapCache == null)
		{
			ClickedTipsMapCache = ClickedTipsMapIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureDisableOverrideTextCacheIfNeeded()
	{
		if (DisableOverrideTextCache == null)
		{
			DisableOverrideTextCache = DisableOverrideTextIter().ToDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureOptionsNameOverrideMapCacheIfNeeded()
	{
		if (OptionsNameOverrideMapCache == null)
		{
			OptionsNameOverrideMapCache = OptionsNameOverrideMapIter().ToDictionary((DicIntStringArray kvp) => kvp.Key, (DicIntStringArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureValueTipsMapCacheIfNeeded()
	{
		if (ValueTipsMapCache == null)
		{
			ValueTipsMapCache = ValueTipsMapIter().ToDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}
}
