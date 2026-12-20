using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtAlwaysFalseDecorator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtDecoratorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtDecoratorType.Condition;
			}
			return (ECommonBtDecoratorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICommonBtAlwaysFalseDecorator GetRootAsICommonBtAlwaysFalseDecorator(ByteBuffer _bb)
	{
		return GetRootAsICommonBtAlwaysFalseDecorator(_bb, default);
	}

	public static ICommonBtAlwaysFalseDecorator GetRootAsICommonBtAlwaysFalseDecorator(ByteBuffer _bb, ICommonBtAlwaysFalseDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtAlwaysFalseDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
