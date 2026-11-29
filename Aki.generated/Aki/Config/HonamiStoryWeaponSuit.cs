using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct HonamiStoryWeaponSuit : IFlatbufferObject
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

	public int WeaponPluginType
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

	public int NeedNum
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

	public int BuffTempIdLength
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

	public int EnhanceLevel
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

	public string Name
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DescArgsLength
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

	public string DescSimple
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DescSimpleArgsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static HonamiStoryWeaponSuit GetRootAsHonamiStoryWeaponSuit(ByteBuffer _bb)
	{
		return GetRootAsHonamiStoryWeaponSuit(_bb, default);
	}

	public static HonamiStoryWeaponSuit GetRootAsHonamiStoryWeaponSuit(ByteBuffer _bb, HonamiStoryWeaponSuit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public HonamiStoryWeaponSuit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffTempId(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffTempIdBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetBuffTempIdArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string DescArgs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescSimpleBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescSimpleArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public string DescSimpleArgs(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] BuffTempId()
	{
		return GetBuffTempIdArray();
	}

	public IEnumerable<int> BuffTempIdIter()
	{
		int length = BuffTempIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffTempId(i);
		}
	}

	public string[] DescArgs()
	{
		return DescArgsIter().ToArray();
	}

	public IEnumerable<string> DescArgsIter()
	{
		int length = DescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DescSimpleArgs()
	{
		return DescSimpleArgsIter().ToArray();
	}

	public IEnumerable<string> DescSimpleArgsIter()
	{
		int length = DescSimpleArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescSimpleArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
