using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MonsterExplicitAttr : IFlatbufferObject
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

	public int AttrId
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

	public int LowerAttrListLength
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

	public int PathLength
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

	public int IconType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MonsterExplicitAttr GetRootAsMonsterExplicitAttr(ByteBuffer _bb)
	{
		return GetRootAsMonsterExplicitAttr(_bb, default);
	}

	public static MonsterExplicitAttr GetRootAsMonsterExplicitAttr(ByteBuffer _bb, MonsterExplicitAttr obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MonsterExplicitAttr __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LowerAttrList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLowerAttrListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLowerAttrListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public string Path(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] LowerAttrList()
	{
		return GetLowerAttrListArray();
	}

	public IEnumerable<int> LowerAttrListIter()
	{
		int length = LowerAttrListLength;
		for (int i = 0; i < length; i++)
		{
			yield return LowerAttrList(i);
		}
	}

	public string[] Path()
	{
		return PathIter().ToArray();
	}

	public IEnumerable<string> PathIter()
	{
		int length = PathLength;
		for (int i = 0; i < length; i++)
		{
			string text = Path(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
