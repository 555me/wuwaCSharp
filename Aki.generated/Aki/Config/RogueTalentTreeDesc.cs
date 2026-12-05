using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueTalentTreeDesc : IFlatbufferObject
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

	public string BaseDesc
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

	public int ArgsLength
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

	public int ParamsLength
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

	public string TalentIcon
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TalentName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueTalentTreeDesc GetRootAsRogueTalentTreeDesc(ByteBuffer _bb)
	{
		return GetRootAsRogueTalentTreeDesc(_bb, default);
	}

	public static RogueTalentTreeDesc GetRootAsRogueTalentTreeDesc(ByteBuffer _bb, RogueTalentTreeDesc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueTalentTreeDesc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBaseDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBaseDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public IntArray? Args(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string Params(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTalentIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTalentIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTalentNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTalentNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public IntArray[] Args()
	{
		return ArgsIter().ToArray();
	}

	public IEnumerable<IntArray> ArgsIter()
	{
		int length = ArgsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = Args(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public string[] Params()
	{
		return ParamsIter().ToArray();
	}

	public IEnumerable<string> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Params(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
