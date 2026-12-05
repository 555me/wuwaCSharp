using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiDecoratorBase_UnionUnion
{
	public IPerformerAiDecoratorBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPerformerAiDecoratorBase_UnionUnion()
	{
		Type = IPerformerAiDecoratorBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiDecoratorBaseT AsIPerformerAiDecoratorBase()
	{
		return As<IPerformerAiDecoratorBaseT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiDecoratorBase(IPerformerAiDecoratorBaseT _iperformeraidecoratorbase)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiDecoratorBase,
			Value = _iperformeraidecoratorbase
		};
	}

	public IPerformerAiConditionDecoratorT AsIPerformerAiConditionDecorator()
	{
		return As<IPerformerAiConditionDecoratorT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiConditionDecorator(IPerformerAiConditionDecoratorT _iperformeraiconditiondecorator)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiConditionDecorator,
			Value = _iperformeraiconditiondecorator
		};
	}

	public IPerformerAiAlwaysFalseDecoratorT AsIPerformerAiAlwaysFalseDecorator()
	{
		return As<IPerformerAiAlwaysFalseDecoratorT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiAlwaysFalseDecorator(IPerformerAiAlwaysFalseDecoratorT _iperformeraialwaysfalsedecorator)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysFalseDecorator,
			Value = _iperformeraialwaysfalsedecorator
		};
	}

	public IPerformerAiAlwaysTrueDecoratorT AsIPerformerAiAlwaysTrueDecorator()
	{
		return As<IPerformerAiAlwaysTrueDecoratorT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiAlwaysTrueDecorator(IPerformerAiAlwaysTrueDecoratorT _iperformeraialwaystruedecorator)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysTrueDecorator,
			Value = _iperformeraialwaystruedecorator
		};
	}

	public IPerformerAiDoOnceDecoratorT AsIPerformerAiDoOnceDecorator()
	{
		return As<IPerformerAiDoOnceDecoratorT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiDoOnceDecorator(IPerformerAiDoOnceDecoratorT _iperformeraidooncedecorator)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiDoOnceDecorator,
			Value = _iperformeraidooncedecorator
		};
	}

	public IPerformerAiCoolDownDecoratorT AsIPerformerAiCoolDownDecorator()
	{
		return As<IPerformerAiCoolDownDecoratorT>();
	}

	public static IPerformerAiDecoratorBase_UnionUnion FromIPerformerAiCoolDownDecorator(IPerformerAiCoolDownDecoratorT _iperformeraicooldowndecorator)
	{
		return new IPerformerAiDecoratorBase_UnionUnion
		{
			Type = IPerformerAiDecoratorBase_Union.IPerformerAiCoolDownDecorator,
			Value = _iperformeraicooldowndecorator
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPerformerAiDecoratorBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPerformerAiDecoratorBase_Union.IPerformerAiDecoratorBase => IPerformerAiDecoratorBase.Pack(builder, _o.AsIPerformerAiDecoratorBase()).Value, 
			IPerformerAiDecoratorBase_Union.IPerformerAiConditionDecorator => IPerformerAiConditionDecorator.Pack(builder, _o.AsIPerformerAiConditionDecorator()).Value, 
			IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysFalseDecorator => IPerformerAiAlwaysFalseDecorator.Pack(builder, _o.AsIPerformerAiAlwaysFalseDecorator()).Value, 
			IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysTrueDecorator => IPerformerAiAlwaysTrueDecorator.Pack(builder, _o.AsIPerformerAiAlwaysTrueDecorator()).Value, 
			IPerformerAiDecoratorBase_Union.IPerformerAiDoOnceDecorator => IPerformerAiDoOnceDecorator.Pack(builder, _o.AsIPerformerAiDoOnceDecorator()).Value, 
			IPerformerAiDecoratorBase_Union.IPerformerAiCoolDownDecorator => IPerformerAiCoolDownDecorator.Pack(builder, _o.AsIPerformerAiCoolDownDecorator()).Value, 
			_ => 0, 
		};
	}
}
