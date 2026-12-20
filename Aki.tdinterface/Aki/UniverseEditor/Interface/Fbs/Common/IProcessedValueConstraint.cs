using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IProcessedValueConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProcessedValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProcessedValueType.Constant;
			}
			return (EProcessedValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TConstraintValue ValueType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TConstraintValue.NONE;
			}
			return (TConstraintValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IProcessedValueConstraint GetRootAsIProcessedValueConstraint(ByteBuffer _bb)
	{
		return GetRootAsIProcessedValueConstraint(_bb, default);
	}

	public static IProcessedValueConstraint GetRootAsIProcessedValueConstraint(ByteBuffer _bb, IProcessedValueConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProcessedValueConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstraintValueClamp ValueAsIConstraintValueClamp()
	{
		return this.Value<IConstraintValueClamp>().Value;
	}

	public IConstraintValueMax ValueAsIConstraintValueMax()
	{
		return this.Value<IConstraintValueMax>().Value;
	}

	public IConstraintValueMin ValueAsIConstraintValueMin()
	{
		return this.Value<IConstraintValueMin>().Value;
	}
}
