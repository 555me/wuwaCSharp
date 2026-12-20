using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDoCalculate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarValue Var1Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Op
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

	public TVarValue Var2Type
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Result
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

	public static IDoCalculate GetRootAsIDoCalculate(ByteBuffer _bb)
	{
		return GetRootAsIDoCalculate(_bb, default);
	}

	public static IDoCalculate GetRootAsIDoCalculate(ByteBuffer _bb, IDoCalculate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoCalculate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue Var1AsBooleanValue()
	{
		return this.Var1<BooleanValue>().Value;
	}

	public IntValue Var1AsIntValue()
	{
		return this.Var1<IntValue>().Value;
	}

	public FloatValue Var1AsFloatValue()
	{
		return this.Var1<FloatValue>().Value;
	}

	public StringValue Var1AsStringValue()
	{
		return this.Var1<StringValue>().Value;
	}

	public QuestStateValue Var1AsQuestStateValue()
	{
		return this.Var1<QuestStateValue>().Value;
	}

	public EntityValue Var1AsEntityValue()
	{
		return this.Var1<EntityValue>().Value;
	}

	public QuestValue Var1AsQuestValue()
	{
		return this.Var1<QuestValue>().Value;
	}

	public PrefabValue Var1AsPrefabValue()
	{
		return this.Var1<PrefabValue>().Value;
	}

	public TransformValue Var1AsTransformValue()
	{
		return this.Var1<TransformValue>().Value;
	}

	public TTable? Var2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue Var2AsBooleanValue()
	{
		return this.Var2<BooleanValue>().Value;
	}

	public IntValue Var2AsIntValue()
	{
		return this.Var2<IntValue>().Value;
	}

	public FloatValue Var2AsFloatValue()
	{
		return this.Var2<FloatValue>().Value;
	}

	public StringValue Var2AsStringValue()
	{
		return this.Var2<StringValue>().Value;
	}

	public QuestStateValue Var2AsQuestStateValue()
	{
		return this.Var2<QuestStateValue>().Value;
	}

	public EntityValue Var2AsEntityValue()
	{
		return this.Var2<EntityValue>().Value;
	}

	public QuestValue Var2AsQuestValue()
	{
		return this.Var2<QuestValue>().Value;
	}

	public PrefabValue Var2AsPrefabValue()
	{
		return this.Var2<PrefabValue>().Value;
	}

	public TransformValue Var2AsTransformValue()
	{
		return this.Var2<TransformValue>().Value;
	}
}
