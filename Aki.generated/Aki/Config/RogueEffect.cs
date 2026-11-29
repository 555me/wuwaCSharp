using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueEffect : IFlatbufferObject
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

	public int MainEffectType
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

	public int Condition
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

	public int ConditionArgsLength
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

	public int Count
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

	public int RoomCount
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

	public int BuffArray1Length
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

	public int ExtraEffectTypeArray1Length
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

	public int ExtraEffectTypeArgsArray1Length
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

	public int BuffArray2Length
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

	public int ExtraEffectTypeArray2Length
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

	public int ExtraEffectTypeArgsArray2Length
	{
		get
		{
			int num = __p.__offset(26);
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

	public static RogueEffect GetRootAsRogueEffect(ByteBuffer _bb)
	{
		return GetRootAsRogueEffect(_bb, default);
	}

	public static RogueEffect GetRootAsRogueEffect(ByteBuffer _bb, RogueEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ConditionArgs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConditionArgsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetConditionArgsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public long BuffArray1(int j)
	{
		int num = __p.__offset(16);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffArray1Bytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(16, 8));
	}

	public long[] GetBuffArray1Array()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(16) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string ExtraEffectTypeArray1(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExtraEffectTypeArgsArray1(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long BuffArray2(int j)
	{
		int num = __p.__offset(22);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffArray2Bytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(22, 8));
	}

	public long[] GetBuffArray2Array()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(22) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string ExtraEffectTypeArray2(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExtraEffectTypeArgsArray2(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long[] BuffArray1()
	{
		return GetBuffArray1Array();
	}

	public IEnumerable<long> BuffArray1Iter()
	{
		int length = BuffArray1Length;
		for (int i = 0; i < length; i++)
		{
			yield return BuffArray1(i);
		}
	}

	public long[] BuffArray2()
	{
		return GetBuffArray2Array();
	}

	public IEnumerable<long> BuffArray2Iter()
	{
		int length = BuffArray2Length;
		for (int i = 0; i < length; i++)
		{
			yield return BuffArray2(i);
		}
	}

	public int[] ConditionArgs()
	{
		return GetConditionArgsArray();
	}

	public IEnumerable<int> ConditionArgsIter()
	{
		int length = ConditionArgsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConditionArgs(i);
		}
	}

	public string[] ExtraEffectTypeArgsArray1()
	{
		return ExtraEffectTypeArgsArray1Iter().ToArray();
	}

	public IEnumerable<string> ExtraEffectTypeArgsArray1Iter()
	{
		int length = ExtraEffectTypeArgsArray1Length;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectTypeArgsArray1(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ExtraEffectTypeArgsArray2()
	{
		return ExtraEffectTypeArgsArray2Iter().ToArray();
	}

	public IEnumerable<string> ExtraEffectTypeArgsArray2Iter()
	{
		int length = ExtraEffectTypeArgsArray2Length;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectTypeArgsArray2(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ExtraEffectTypeArray1()
	{
		return ExtraEffectTypeArray1Iter().ToArray();
	}

	public IEnumerable<string> ExtraEffectTypeArray1Iter()
	{
		int length = ExtraEffectTypeArray1Length;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectTypeArray1(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ExtraEffectTypeArray2()
	{
		return ExtraEffectTypeArray2Iter().ToArray();
	}

	public IEnumerable<string> ExtraEffectTypeArray2Iter()
	{
		int length = ExtraEffectTypeArray2Length;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectTypeArray2(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
