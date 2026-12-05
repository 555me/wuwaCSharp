using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolLetterPage : IFlatbufferObject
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

	public int ParagraphLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static SolarSchoolLetterPage GetRootAsSolarSchoolLetterPage(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolLetterPage(_bb, default);
	}

	public static SolarSchoolLetterPage GetRootAsSolarSchoolLetterPage(ByteBuffer _bb, SolarSchoolLetterPage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolLetterPage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Paragraph(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] Paragraph()
	{
		return ParagraphIter().ToArray();
	}

	public IEnumerable<string> ParagraphIter()
	{
		int length = ParagraphLength;
		for (int i = 0; i < length; i++)
		{
			string text = Paragraph(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
