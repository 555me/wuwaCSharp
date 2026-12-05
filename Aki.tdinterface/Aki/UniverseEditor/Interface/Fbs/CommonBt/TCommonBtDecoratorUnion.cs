using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class TCommonBtDecoratorUnion
{
	public TCommonBtDecorator Type { get; set; }

	public object Value { get; set; }

	public TCommonBtDecoratorUnion()
	{
		Type = TCommonBtDecorator.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtAlwaysFalseDecoratorT AsICommonBtAlwaysFalseDecorator()
	{
		return As<ICommonBtAlwaysFalseDecoratorT>();
	}

	public static TCommonBtDecoratorUnion FromICommonBtAlwaysFalseDecorator(ICommonBtAlwaysFalseDecoratorT _icommonbtalwaysfalsedecorator)
	{
		return new TCommonBtDecoratorUnion
		{
			Type = TCommonBtDecorator.ICommonBtAlwaysFalseDecorator,
			Value = _icommonbtalwaysfalsedecorator
		};
	}

	public ICommonBtAlwaysTrueDecoratorT AsICommonBtAlwaysTrueDecorator()
	{
		return As<ICommonBtAlwaysTrueDecoratorT>();
	}

	public static TCommonBtDecoratorUnion FromICommonBtAlwaysTrueDecorator(ICommonBtAlwaysTrueDecoratorT _icommonbtalwaystruedecorator)
	{
		return new TCommonBtDecoratorUnion
		{
			Type = TCommonBtDecorator.ICommonBtAlwaysTrueDecorator,
			Value = _icommonbtalwaystruedecorator
		};
	}

	public ICommonBtConditionDecoratorT AsICommonBtConditionDecorator()
	{
		return As<ICommonBtConditionDecoratorT>();
	}

	public static TCommonBtDecoratorUnion FromICommonBtConditionDecorator(ICommonBtConditionDecoratorT _icommonbtconditiondecorator)
	{
		return new TCommonBtDecoratorUnion
		{
			Type = TCommonBtDecorator.ICommonBtConditionDecorator,
			Value = _icommonbtconditiondecorator
		};
	}

	public ICommonBtCoolDownDecoratorT AsICommonBtCoolDownDecorator()
	{
		return As<ICommonBtCoolDownDecoratorT>();
	}

	public static TCommonBtDecoratorUnion FromICommonBtCoolDownDecorator(ICommonBtCoolDownDecoratorT _icommonbtcooldowndecorator)
	{
		return new TCommonBtDecoratorUnion
		{
			Type = TCommonBtDecorator.ICommonBtCoolDownDecorator,
			Value = _icommonbtcooldowndecorator
		};
	}

	public ICommonBtDoOnceDecoratorT AsICommonBtDoOnceDecorator()
	{
		return As<ICommonBtDoOnceDecoratorT>();
	}

	public static TCommonBtDecoratorUnion FromICommonBtDoOnceDecorator(ICommonBtDoOnceDecoratorT _icommonbtdooncedecorator)
	{
		return new TCommonBtDecoratorUnion
		{
			Type = TCommonBtDecorator.ICommonBtDoOnceDecorator,
			Value = _icommonbtdooncedecorator
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonBtDecoratorUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonBtDecorator.ICommonBtAlwaysFalseDecorator => ICommonBtAlwaysFalseDecorator.Pack(builder, _o.AsICommonBtAlwaysFalseDecorator()).Value, 
			TCommonBtDecorator.ICommonBtAlwaysTrueDecorator => ICommonBtAlwaysTrueDecorator.Pack(builder, _o.AsICommonBtAlwaysTrueDecorator()).Value, 
			TCommonBtDecorator.ICommonBtConditionDecorator => ICommonBtConditionDecorator.Pack(builder, _o.AsICommonBtConditionDecorator()).Value, 
			TCommonBtDecorator.ICommonBtCoolDownDecorator => ICommonBtCoolDownDecorator.Pack(builder, _o.AsICommonBtCoolDownDecorator()).Value, 
			TCommonBtDecorator.ICommonBtDoOnceDecorator => ICommonBtDoOnceDecorator.Pack(builder, _o.AsICommonBtDoOnceDecorator()).Value, 
			_ => 0, 
		};
	}
}
