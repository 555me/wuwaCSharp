using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SpecialItem : IFlatbufferObject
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

	public int UseButtonAdditionParamLength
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

	public int SpecialItemType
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

	public int ParametersLength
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

	public bool UseInMultiMode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseInstance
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

	public int BanTagsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AllowTagsLength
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

	public int SummonConfigId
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

	public bool NeedShowNum
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PreviewModelId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PreviewMontage
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ExploreRouletteTypesToShowLength
	{
		get
		{
			int num = __p.__offset(28);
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

	public static SpecialItem GetRootAsSpecialItem(ByteBuffer _bb)
	{
		return GetRootAsSpecialItem(_bb, default);
	}

	public static SpecialItem GetRootAsSpecialItem(ByteBuffer _bb, SpecialItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SpecialItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int UseButtonAdditionParam(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUseButtonAdditionParamBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetUseButtonAdditionParamArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public string Parameters(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string BanTags(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string AllowTags(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetPreviewMontageBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetPreviewMontageArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int ExploreRouletteTypesToShow(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExploreRouletteTypesToShowBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetExploreRouletteTypesToShowArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public string[] AllowTags()
	{
		return AllowTagsIter().ToArray();
	}

	public IEnumerable<string> AllowTagsIter()
	{
		int length = AllowTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = AllowTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] BanTags()
	{
		return BanTagsIter().ToArray();
	}

	public IEnumerable<string> BanTagsIter()
	{
		int length = BanTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = BanTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExploreRouletteTypesToShow()
	{
		return GetExploreRouletteTypesToShowArray();
	}

	public IEnumerable<int> ExploreRouletteTypesToShowIter()
	{
		int length = ExploreRouletteTypesToShowLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExploreRouletteTypesToShow(i);
		}
	}

	public string[] Parameters()
	{
		return ParametersIter().ToArray();
	}

	public IEnumerable<string> ParametersIter()
	{
		int length = ParametersLength;
		for (int i = 0; i < length; i++)
		{
			string text = Parameters(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] UseButtonAdditionParam()
	{
		return GetUseButtonAdditionParamArray();
	}

	public IEnumerable<int> UseButtonAdditionParamIter()
	{
		int length = UseButtonAdditionParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return UseButtonAdditionParam(i);
		}
	}
}
