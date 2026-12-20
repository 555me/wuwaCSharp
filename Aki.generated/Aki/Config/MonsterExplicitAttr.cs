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

	public int AttrRangeListLength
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

	public IntArray? AttrRangeList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public IntArray[] AttrRangeList()
	{
		return AttrRangeListIter().ToArray();
	}

	public IEnumerable<IntArray> AttrRangeListIter()
	{
		int length = AttrRangeListLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = AttrRangeList(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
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
