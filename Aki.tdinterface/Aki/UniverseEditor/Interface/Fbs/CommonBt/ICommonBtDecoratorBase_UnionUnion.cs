using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtDecoratorBase_UnionUnion
{
	public ICommonBtDecoratorBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonBtDecoratorBase_UnionUnion()
	{
		Type = ICommonBtDecoratorBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtDecoratorBaseT AsICommonBtDecoratorBase()
	{
		return As<ICommonBtDecoratorBaseT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtDecoratorBase(ICommonBtDecoratorBaseT _icommonbtdecoratorbase)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtDecoratorBase,
			Value = _icommonbtdecoratorbase
		};
	}

	public ICommonBtConditionDecoratorT AsICommonBtConditionDecorator()
	{
		return As<ICommonBtConditionDecoratorT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtConditionDecorator(ICommonBtConditionDecoratorT _icommonbtconditiondecorator)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtConditionDecorator,
			Value = _icommonbtconditiondecorator
		};
	}

	public ICommonBtAlwaysFalseDecoratorT AsICommonBtAlwaysFalseDecorator()
	{
		return As<ICommonBtAlwaysFalseDecoratorT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtAlwaysFalseDecorator(ICommonBtAlwaysFalseDecoratorT _icommonbtalwaysfalsedecorator)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtAlwaysFalseDecorator,
			Value = _icommonbtalwaysfalsedecorator
		};
	}

	public ICommonBtAlwaysTrueDecoratorT AsICommonBtAlwaysTrueDecorator()
	{
		return As<ICommonBtAlwaysTrueDecoratorT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtAlwaysTrueDecorator(ICommonBtAlwaysTrueDecoratorT _icommonbtalwaystruedecorator)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtAlwaysTrueDecorator,
			Value = _icommonbtalwaystruedecorator
		};
	}

	public ICommonBtDoOnceDecoratorT AsICommonBtDoOnceDecorator()
	{
		return As<ICommonBtDoOnceDecoratorT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtDoOnceDecorator(ICommonBtDoOnceDecoratorT _icommonbtdooncedecorator)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtDoOnceDecorator,
			Value = _icommonbtdooncedecorator
		};
	}

	public ICommonBtCoolDownDecoratorT AsICommonBtCoolDownDecorator()
	{
		return As<ICommonBtCoolDownDecoratorT>();
	}

	public static ICommonBtDecoratorBase_UnionUnion FromICommonBtCoolDownDecorator(ICommonBtCoolDownDecoratorT _icommonbtcooldowndecorator)
	{
		return new ICommonBtDecoratorBase_UnionUnion
		{
			Type = ICommonBtDecoratorBase_Union.ICommonBtCoolDownDecorator,
			Value = _icommonbtcooldowndecorator
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonBtDecoratorBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonBtDecoratorBase_Union.ICommonBtDecoratorBase => ICommonBtDecoratorBase.Pack(builder, _o.AsICommonBtDecoratorBase()).Value, 
			ICommonBtDecoratorBase_Union.ICommonBtConditionDecorator => ICommonBtConditionDecorator.Pack(builder, _o.AsICommonBtConditionDecorator()).Value, 
			ICommonBtDecoratorBase_Union.ICommonBtAlwaysFalseDecorator => ICommonBtAlwaysFalseDecorator.Pack(builder, _o.AsICommonBtAlwaysFalseDecorator()).Value, 
			ICommonBtDecoratorBase_Union.ICommonBtAlwaysTrueDecorator => ICommonBtAlwaysTrueDecorator.Pack(builder, _o.AsICommonBtAlwaysTrueDecorator()).Value, 
			ICommonBtDecoratorBase_Union.ICommonBtDoOnceDecorator => ICommonBtDoOnceDecorator.Pack(builder, _o.AsICommonBtDoOnceDecorator()).Value, 
			ICommonBtDecoratorBase_Union.ICommonBtCoolDownDecorator => ICommonBtCoolDownDecorator.Pack(builder, _o.AsICommonBtCoolDownDecorator()).Value, 
			_ => 0, 
		};
	}
}
