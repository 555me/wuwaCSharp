using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MoraleFlagType : IFlatbufferObject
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

	public int TypeId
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

	public int ShowUiMap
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

	public int IconPathNormalLength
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

	public int IconPathActiveLength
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

	public string ResId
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

	public string DescLightPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MoraleFlagType GetRootAsMoraleFlagType(ByteBuffer _bb)
	{
		return GetRootAsMoraleFlagType(_bb, default);
	}

	public static MoraleFlagType GetRootAsMoraleFlagType(ByteBuffer _bb, MoraleFlagType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MoraleFlagType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string IconPathNormal(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string IconPathActive(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetResIdBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetResIdArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescLightPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescLightPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string[] IconPathActive()
	{
		return IconPathActiveIter().ToArray();
	}

	public IEnumerable<string> IconPathActiveIter()
	{
		int length = IconPathActiveLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconPathActive(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] IconPathNormal()
	{
		return IconPathNormalIter().ToArray();
	}

	public IEnumerable<string> IconPathNormalIter()
	{
		int length = IconPathNormalLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconPathNormal(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
