using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuideTips : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GuideId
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

	public string Content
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

	public int ButtonLength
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

	public int InputEnumsLength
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

	public int LimitInputEnumsLength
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

	public bool UseLoopAnim
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int UseMask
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GuideTips GetRootAsGuideTips(ByteBuffer _bb)
	{
		return GetRootAsGuideTips(_bb, default);
	}

	public static GuideTips GetRootAsGuideTips(ByteBuffer _bb, GuideTips obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuideTips __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string Button(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string InputEnums(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string LimitInputEnums(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] Button()
	{
		return ButtonIter().ToArray();
	}

	public IEnumerable<string> ButtonIter()
	{
		int length = ButtonLength;
		for (int i = 0; i < length; i++)
		{
			string text = Button(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] InputEnums()
	{
		return InputEnumsIter().ToArray();
	}

	public IEnumerable<string> InputEnumsIter()
	{
		int length = InputEnumsLength;
		for (int i = 0; i < length; i++)
		{
			string text = InputEnums(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] LimitInputEnums()
	{
		return LimitInputEnumsIter().ToArray();
	}

	public IEnumerable<string> LimitInputEnumsIter()
	{
		int length = LimitInputEnumsLength;
		for (int i = 0; i < length; i++)
		{
			string text = LimitInputEnums(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
