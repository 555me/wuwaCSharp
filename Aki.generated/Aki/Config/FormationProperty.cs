using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FormationProperty : IFlatbufferObject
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

	public int InitValue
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

	public int InitRecoveryRate
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return -500;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitMax
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 10000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MarkTagLength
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

	public int ResistTagLength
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

	public FloatRange? TriggerRange1
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerType1
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TriggerEffect1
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

	public int TriggerEffectParams1Length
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

	public FloatRange? TriggerRange2
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerType2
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

	public int TriggerEffect2
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TriggerEffectParams2Length
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public FloatRange? TriggerRange3
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerType3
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

	public int TriggerEffect3
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TriggerEffectParams3Length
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

	public int Condition
	{
		get
		{
			int num = __p.__offset(40);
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
			int num = __p.__offset(42);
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
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Dec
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

	public int Priority
	{
		get
		{
			int num = __p.__offset(48);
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

	public static FormationProperty GetRootAsFormationProperty(ByteBuffer _bb)
	{
		return GetRootAsFormationProperty(_bb, default);
	}

	public static FormationProperty GetRootAsFormationProperty(ByteBuffer _bb, FormationProperty obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FormationProperty __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string MarkTag(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ResistTag(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long TriggerEffectParams1(int j)
	{
		int num = __p.__offset(22);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetTriggerEffectParams1Bytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(22, 8));
	}

	public long[] GetTriggerEffectParams1Array()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(22) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long TriggerEffectParams2(int j)
	{
		int num = __p.__offset(30);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetTriggerEffectParams2Bytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(30, 8));
	}

	public long[] GetTriggerEffectParams2Array()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(30) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long TriggerEffectParams3(int j)
	{
		int num = __p.__offset(38);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetTriggerEffectParams3Bytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(38, 8));
	}

	public long[] GetTriggerEffectParams3Array()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(38) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDecBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetDecArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public string[] MarkTag()
	{
		return MarkTagIter().ToArray();
	}

	public IEnumerable<string> MarkTagIter()
	{
		int length = MarkTagLength;
		for (int i = 0; i < length; i++)
		{
			string text = MarkTag(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ResistTag()
	{
		return ResistTagIter().ToArray();
	}

	public IEnumerable<string> ResistTagIter()
	{
		int length = ResistTagLength;
		for (int i = 0; i < length; i++)
		{
			string text = ResistTag(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] TriggerEffectParams1()
	{
		return GetTriggerEffectParams1Array();
	}

	public IEnumerable<long> TriggerEffectParams1Iter()
	{
		int length = TriggerEffectParams1Length;
		for (int i = 0; i < length; i++)
		{
			yield return TriggerEffectParams1(i);
		}
	}

	public long[] TriggerEffectParams2()
	{
		return GetTriggerEffectParams2Array();
	}

	public IEnumerable<long> TriggerEffectParams2Iter()
	{
		int length = TriggerEffectParams2Length;
		for (int i = 0; i < length; i++)
		{
			yield return TriggerEffectParams2(i);
		}
	}

	public long[] TriggerEffectParams3()
	{
		return GetTriggerEffectParams3Array();
	}

	public IEnumerable<long> TriggerEffectParams3Iter()
	{
		int length = TriggerEffectParams3Length;
		for (int i = 0; i < length; i++)
		{
			yield return TriggerEffectParams3(i);
		}
	}
}
