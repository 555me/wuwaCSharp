using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ComboTeaching : IFlatbufferObject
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

	public int NextRoleGuideID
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

	public int KeyIDLength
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

	public int SpecialIconIDLength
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

	public int IconTextLength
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

	public int IconTagTextLength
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

	public string DescriptionTitle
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

	public string DescriptionContent
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CommandIDLength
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

	public int GuideIDLength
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

	public int InputEnumsLength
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

	public int AddBuffIDLength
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

	public static ComboTeaching GetRootAsComboTeaching(ByteBuffer _bb)
	{
		return GetRootAsComboTeaching(_bb, default);
	}

	public static ComboTeaching GetRootAsComboTeaching(ByteBuffer _bb, ComboTeaching obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ComboTeaching __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string KeyID(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SpecialIconID(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string IconText(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string IconTagText(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescriptionTitleBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionTitleArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionContentBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDescriptionContentArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int CommandID(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCommandIDBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetCommandIDArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int GuideID(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGuideIDBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetGuideIDArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public string InputEnums(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long AddBuffID(int j)
	{
		int num = __p.__offset(26);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAddBuffIDBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(26, 8));
	}

	public long[] GetAddBuffIDArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(26) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long[] AddBuffID()
	{
		return GetAddBuffIDArray();
	}

	public IEnumerable<long> AddBuffIDIter()
	{
		int length = AddBuffIDLength;
		for (int i = 0; i < length; i++)
		{
			yield return AddBuffID(i);
		}
	}

	public int[] CommandID()
	{
		return GetCommandIDArray();
	}

	public IEnumerable<int> CommandIDIter()
	{
		int length = CommandIDLength;
		for (int i = 0; i < length; i++)
		{
			yield return CommandID(i);
		}
	}

	public int[] GuideID()
	{
		return GetGuideIDArray();
	}

	public IEnumerable<int> GuideIDIter()
	{
		int length = GuideIDLength;
		for (int i = 0; i < length; i++)
		{
			yield return GuideID(i);
		}
	}

	public string[] IconTagText()
	{
		return IconTagTextIter().ToArray();
	}

	public IEnumerable<string> IconTagTextIter()
	{
		int length = IconTagTextLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconTagText(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] IconText()
	{
		return IconTextIter().ToArray();
	}

	public IEnumerable<string> IconTextIter()
	{
		int length = IconTextLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconText(i);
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

	public string[] KeyID()
	{
		return KeyIDIter().ToArray();
	}

	public IEnumerable<string> KeyIDIter()
	{
		int length = KeyIDLength;
		for (int i = 0; i < length; i++)
		{
			string text = KeyID(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpecialIconID()
	{
		return SpecialIconIDIter().ToArray();
	}

	public IEnumerable<string> SpecialIconIDIter()
	{
		int length = SpecialIconIDLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpecialIconID(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
