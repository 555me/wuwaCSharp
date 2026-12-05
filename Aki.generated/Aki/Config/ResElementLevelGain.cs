using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ResElementLevelGain : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetType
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

	public long BuffId
	{
		get
		{
			int num = __p.__offset(6);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public int AddBuffsLength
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

	public string TextId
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

	public int TextIdArgsLength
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

	public static ResElementLevelGain GetRootAsResElementLevelGain(ByteBuffer _bb)
	{
		return GetRootAsResElementLevelGain(_bb, default);
	}

	public static ResElementLevelGain GetRootAsResElementLevelGain(ByteBuffer _bb, ResElementLevelGain obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ResElementLevelGain __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long AddBuffs(int j)
	{
		int num = __p.__offset(8);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAddBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(8, 8));
	}

	public long[] GetAddBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(8) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetTextIdBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTextIdArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string TextIdArgs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long[] AddBuffs()
	{
		return GetAddBuffsArray();
	}

	public IEnumerable<long> AddBuffsIter()
	{
		int length = AddBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AddBuffs(i);
		}
	}

	public string[] TextIdArgs()
	{
		return TextIdArgsIter().ToArray();
	}

	public IEnumerable<string> TextIdArgsIter()
	{
		int length = TextIdArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = TextIdArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
