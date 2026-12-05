using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LifeMaxCustomization : IFlatbufferObject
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

	public int LifeCustomType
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

	public int SingleTubeLife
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

	public int LifeCount
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RageMaxCustom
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

	public int InitLifeCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SingleTubeLifeArrLength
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

	public int LifeCountAttrLength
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

	public int RageMaxCustomArrLength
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

	public int InitLifeCountAttrLength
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

	public int CustomColorSetLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LifeMaxCustomization GetRootAsLifeMaxCustomization(ByteBuffer _bb)
	{
		return GetRootAsLifeMaxCustomization(_bb, default);
	}

	public static LifeMaxCustomization GetRootAsLifeMaxCustomization(ByteBuffer _bb, LifeMaxCustomization obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LifeMaxCustomization __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SingleTubeLifeArr(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSingleTubeLifeArrBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetSingleTubeLifeArrArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int LifeCountAttr(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLifeCountAttrBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetLifeCountAttrArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int RageMaxCustomArr(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRageMaxCustomArrBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetRageMaxCustomArrArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int InitLifeCountAttr(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitLifeCountAttrBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetInitLifeCountAttrArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public string CustomColorSet(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] CustomColorSet()
	{
		return CustomColorSetIter().ToArray();
	}

	public IEnumerable<string> CustomColorSetIter()
	{
		int length = CustomColorSetLength;
		for (int i = 0; i < length; i++)
		{
			string text = CustomColorSet(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] InitLifeCountAttr()
	{
		return GetInitLifeCountAttrArray();
	}

	public IEnumerable<int> InitLifeCountAttrIter()
	{
		int length = InitLifeCountAttrLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitLifeCountAttr(i);
		}
	}

	public int[] LifeCountAttr()
	{
		return GetLifeCountAttrArray();
	}

	public IEnumerable<int> LifeCountAttrIter()
	{
		int length = LifeCountAttrLength;
		for (int i = 0; i < length; i++)
		{
			yield return LifeCountAttr(i);
		}
	}

	public int[] RageMaxCustomArr()
	{
		return GetRageMaxCustomArrArray();
	}

	public IEnumerable<int> RageMaxCustomArrIter()
	{
		int length = RageMaxCustomArrLength;
		for (int i = 0; i < length; i++)
		{
			yield return RageMaxCustomArr(i);
		}
	}

	public int[] SingleTubeLifeArr()
	{
		return GetSingleTubeLifeArrArray();
	}

	public IEnumerable<int> SingleTubeLifeArrIter()
	{
		int length = SingleTubeLifeArrLength;
		for (int i = 0; i < length; i++)
		{
			yield return SingleTubeLifeArr(i);
		}
	}
}
