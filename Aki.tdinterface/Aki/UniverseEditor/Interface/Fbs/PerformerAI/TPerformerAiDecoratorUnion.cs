using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class TPerformerAiDecoratorUnion
{
	public TPerformerAiDecorator Type { get; set; }

	public object Value { get; set; }

	public TPerformerAiDecoratorUnion()
	{
		Type = TPerformerAiDecorator.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiAlwaysFalseDecoratorT AsIPerformerAiAlwaysFalseDecorator()
	{
		return As<IPerformerAiAlwaysFalseDecoratorT>();
	}

	public static TPerformerAiDecoratorUnion FromIPerformerAiAlwaysFalseDecorator(IPerformerAiAlwaysFalseDecoratorT _iperformeraialwaysfalsedecorator)
	{
		return new TPerformerAiDecoratorUnion
		{
			Type = TPerformerAiDecorator.IPerformerAiAlwaysFalseDecorator,
			Value = _iperformeraialwaysfalsedecorator
		};
	}

	public IPerformerAiAlwaysTrueDecoratorT AsIPerformerAiAlwaysTrueDecorator()
	{
		return As<IPerformerAiAlwaysTrueDecoratorT>();
	}

	public static TPerformerAiDecoratorUnion FromIPerformerAiAlwaysTrueDecorator(IPerformerAiAlwaysTrueDecoratorT _iperformeraialwaystruedecorator)
	{
		return new TPerformerAiDecoratorUnion
		{
			Type = TPerformerAiDecorator.IPerformerAiAlwaysTrueDecorator,
			Value = _iperformeraialwaystruedecorator
		};
	}

	public IPerformerAiConditionDecoratorT AsIPerformerAiConditionDecorator()
	{
		return As<IPerformerAiConditionDecoratorT>();
	}

	public static TPerformerAiDecoratorUnion FromIPerformerAiConditionDecorator(IPerformerAiConditionDecoratorT _iperformeraiconditiondecorator)
	{
		return new TPerformerAiDecoratorUnion
		{
			Type = TPerformerAiDecorator.IPerformerAiConditionDecorator,
			Value = _iperformeraiconditiondecorator
		};
	}

	public IPerformerAiCoolDownDecoratorT AsIPerformerAiCoolDownDecorator()
	{
		return As<IPerformerAiCoolDownDecoratorT>();
	}

	public static TPerformerAiDecoratorUnion FromIPerformerAiCoolDownDecorator(IPerformerAiCoolDownDecoratorT _iperformeraicooldowndecorator)
	{
		return new TPerformerAiDecoratorUnion
		{
			Type = TPerformerAiDecorator.IPerformerAiCoolDownDecorator,
			Value = _iperformeraicooldowndecorator
		};
	}

	public IPerformerAiDoOnceDecoratorT AsIPerformerAiDoOnceDecorator()
	{
		return As<IPerformerAiDoOnceDecoratorT>();
	}

	public static TPerformerAiDecoratorUnion FromIPerformerAiDoOnceDecorator(IPerformerAiDoOnceDecoratorT _iperformeraidooncedecorator)
	{
		return new TPerformerAiDecoratorUnion
		{
			Type = TPerformerAiDecorator.IPerformerAiDoOnceDecorator,
			Value = _iperformeraidooncedecorator
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPerformerAiDecoratorUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPerformerAiDecorator.IPerformerAiAlwaysFalseDecorator => IPerformerAiAlwaysFalseDecorator.Pack(builder, _o.AsIPerformerAiAlwaysFalseDecorator()).Value, 
			TPerformerAiDecorator.IPerformerAiAlwaysTrueDecorator => IPerformerAiAlwaysTrueDecorator.Pack(builder, _o.AsIPerformerAiAlwaysTrueDecorator()).Value, 
			TPerformerAiDecorator.IPerformerAiConditionDecorator => IPerformerAiConditionDecorator.Pack(builder, _o.AsIPerformerAiConditionDecorator()).Value, 
			TPerformerAiDecorator.IPerformerAiCoolDownDecorator => IPerformerAiCoolDownDecorator.Pack(builder, _o.AsIPerformerAiCoolDownDecorator()).Value, 
			TPerformerAiDecorator.IPerformerAiDoOnceDecorator => IPerformerAiDoOnceDecorator.Pack(builder, _o.AsIPerformerAiDoOnceDecorator()).Value, 
			_ => 0, 
		};
	}
}
