using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiNodeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiNodeType.Start;
			}
			return (EPerformerAiNodeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DecoratorsTypeLength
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

	public int DecoratorsLength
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

	public bool _FoldedForTree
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

	public TPerformerAiNode ChildType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TPerformerAiNode.NONE;
			}
			return (TPerformerAiNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPerformerAiStart GetRootAsIPerformerAiStart(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiStart(_bb, default);
	}

	public static IPerformerAiStart GetRootAsIPerformerAiStart(ByteBuffer _bb, IPerformerAiStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPerformerAiDecorator DecoratorsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TPerformerAiDecorator.NONE;
		}
		return (TPerformerAiDecorator)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Decorators<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? Child<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPerformerAiProbability ChildAsIPerformerAiProbability()
	{
		return this.Child<IPerformerAiProbability>().Value;
	}

	public IPerformerAiSelector ChildAsIPerformerAiSelector()
	{
		return this.Child<IPerformerAiSelector>().Value;
	}

	public IPerformerAiSequence ChildAsIPerformerAiSequence()
	{
		return this.Child<IPerformerAiSequence>().Value;
	}

	public IPerformerAiStart ChildAsIPerformerAiStart()
	{
		return this.Child<IPerformerAiStart>().Value;
	}

	public IPerformerAiTask ChildAsIPerformerAiTask()
	{
		return this.Child<IPerformerAiTask>().Value;
	}
}
