using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IConstVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarValue ValueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IConstVarRef GetRootAsIConstVarRef(ByteBuffer _bb)
	{
		return GetRootAsIConstVarRef(_bb, default);
	}

	public static IConstVarRef GetRootAsIConstVarRef(ByteBuffer _bb, IConstVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue ValueAsBooleanValue()
	{
		return this.Value<BooleanValue>().Value;
	}

	public IntValue ValueAsIntValue()
	{
		return this.Value<IntValue>().Value;
	}

	public FloatValue ValueAsFloatValue()
	{
		return this.Value<FloatValue>().Value;
	}

	public StringValue ValueAsStringValue()
	{
		return this.Value<StringValue>().Value;
	}

	public QuestStateValue ValueAsQuestStateValue()
	{
		return this.Value<QuestStateValue>().Value;
	}

	public EntityValue ValueAsEntityValue()
	{
		return this.Value<EntityValue>().Value;
	}

	public QuestValue ValueAsQuestValue()
	{
		return this.Value<QuestValue>().Value;
	}

	public PrefabValue ValueAsPrefabValue()
	{
		return this.Value<PrefabValue>().Value;
	}

	public TransformValue ValueAsTransformValue()
	{
		return this.Value<TransformValue>().Value;
	}
}
