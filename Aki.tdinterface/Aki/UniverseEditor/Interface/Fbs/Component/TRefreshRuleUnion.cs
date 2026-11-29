using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TRefreshRuleUnion
{
	public TRefreshRule Type { get; set; }

	public object Value { get; set; }

	public TRefreshRuleUnion()
	{
		Type = TRefreshRule.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICdRefreshRuleT AsICdRefreshRule()
	{
		return As<ICdRefreshRuleT>();
	}

	public static TRefreshRuleUnion FromICdRefreshRule(ICdRefreshRuleT _icdrefreshrule)
	{
		return new TRefreshRuleUnion
		{
			Type = TRefreshRule.ICdRefreshRule,
			Value = _icdrefreshrule
		};
	}

	public IFixedDateTimeRefreshRuleT AsIFixedDateTimeRefreshRule()
	{
		return As<IFixedDateTimeRefreshRuleT>();
	}

	public static TRefreshRuleUnion FromIFixedDateTimeRefreshRule(IFixedDateTimeRefreshRuleT _ifixeddatetimerefreshrule)
	{
		return new TRefreshRuleUnion
		{
			Type = TRefreshRule.IFixedDateTimeRefreshRule,
			Value = _ifixeddatetimerefreshrule
		};
	}

	public IRandomNpcRuleT AsIRandomNpcRule()
	{
		return As<IRandomNpcRuleT>();
	}

	public static TRefreshRuleUnion FromIRandomNpcRule(IRandomNpcRuleT _irandomnpcrule)
	{
		return new TRefreshRuleUnion
		{
			Type = TRefreshRule.IRandomNpcRule,
			Value = _irandomnpcrule
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRefreshRuleUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRefreshRule.ICdRefreshRule => ICdRefreshRule.Pack(builder, _o.AsICdRefreshRule()).Value, 
			TRefreshRule.IFixedDateTimeRefreshRule => IFixedDateTimeRefreshRule.Pack(builder, _o.AsIFixedDateTimeRefreshRule()).Value, 
			TRefreshRule.IRandomNpcRule => IRandomNpcRule.Pack(builder, _o.AsIRandomNpcRule()).Value, 
			_ => 0, 
		};
	}
}
