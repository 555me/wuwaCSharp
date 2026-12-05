using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SetAccount : IFlatbufferObject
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

	public int PackageType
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

	public int LanguageLength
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

	public int PackageIdLength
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

	public int ChannelLength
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

	public string Adress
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

	public static SetAccount GetRootAsSetAccount(ByteBuffer _bb)
	{
		return GetRootAsSetAccount(_bb, default);
	}

	public static SetAccount GetRootAsSetAccount(ByteBuffer _bb, SetAccount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SetAccount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Language(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string PackageId(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int Channel(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChannelBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetChannelArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetAdressBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetAdressArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int[] Channel()
	{
		return GetChannelArray();
	}

	public IEnumerable<int> ChannelIter()
	{
		int length = ChannelLength;
		for (int i = 0; i < length; i++)
		{
			yield return Channel(i);
		}
	}

	public string[] Language()
	{
		return LanguageIter().ToArray();
	}

	public IEnumerable<string> LanguageIter()
	{
		int length = LanguageLength;
		for (int i = 0; i < length; i++)
		{
			string text = Language(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] PackageId()
	{
		return PackageIdIter().ToArray();
	}

	public IEnumerable<string> PackageIdIter()
	{
		int length = PackageIdLength;
		for (int i = 0; i < length; i++)
		{
			string text = PackageId(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
