using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorComponentGroup : IFlatbufferObject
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

	public string Desc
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

	public int ConflictGroupLength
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

	public int RegionLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorComponentGroup GetRootAsMotorComponentGroup(ByteBuffer _bb)
	{
		return GetRootAsMotorComponentGroup(_bb, default);
	}

	public static MotorComponentGroup GetRootAsMotorComponentGroup(ByteBuffer _bb, MotorComponentGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorComponentGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int ConflictGroup(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConflictGroupBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetConflictGroupArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public string Region(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] ConflictGroup()
	{
		return GetConflictGroupArray();
	}

	public IEnumerable<int> ConflictGroupIter()
	{
		int length = ConflictGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConflictGroup(i);
		}
	}

	public string[] Region()
	{
		return RegionIter().ToArray();
	}

	public IEnumerable<string> RegionIter()
	{
		int length = RegionLength;
		for (int i = 0; i < length; i++)
		{
			string text = Region(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
