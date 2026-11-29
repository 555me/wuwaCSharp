using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshRule_UnionUnion
{
	public IRefreshRule_Union Type { get; set; }

	public object Value { get; set; }

	public IRefreshRule_UnionUnion()
	{
		Type = IRefreshRule_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRefreshRuleT AsIRefreshRule()
	{
		return As<IRefreshRuleT>();
	}

	public static IRefreshRule_UnionUnion FromIRefreshRule(IRefreshRuleT _irefreshrule)
	{
		return new IRefreshRule_UnionUnion
		{
			Type = IRefreshRule_Union.IRefreshRule,
			Value = _irefreshrule
		};
	}

	public ICdRefreshRuleT AsICdRefreshRule()
	{
		return As<ICdRefreshRuleT>();
	}

	public static IRefreshRule_UnionUnion FromICdRefreshRule(ICdRefreshRuleT _icdrefreshrule)
	{
		return new IRefreshRule_UnionUnion
		{
			Type = IRefreshRule_Union.ICdRefreshRule,
			Value = _icdrefreshrule
		};
	}

	public IFixedDateTimeRefreshRuleT AsIFixedDateTimeRefreshRule()
	{
		return As<IFixedDateTimeRefreshRuleT>();
	}

	public static IRefreshRule_UnionUnion FromIFixedDateTimeRefreshRule(IFixedDateTimeRefreshRuleT _ifixeddatetimerefreshrule)
	{
		return new IRefreshRule_UnionUnion
		{
			Type = IRefreshRule_Union.IFixedDateTimeRefreshRule,
			Value = _ifixeddatetimerefreshrule
		};
	}

	public IRandomNpcRuleT AsIRandomNpcRule()
	{
		return As<IRandomNpcRuleT>();
	}

	public static IRefreshRule_UnionUnion FromIRandomNpcRule(IRandomNpcRuleT _irandomnpcrule)
	{
		return new IRefreshRule_UnionUnion
		{
			Type = IRefreshRule_Union.IRandomNpcRule,
			Value = _irandomnpcrule
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRefreshRule_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRefreshRule_Union.IRefreshRule => IRefreshRule.Pack(builder, _o.AsIRefreshRule()).Value, 
			IRefreshRule_Union.ICdRefreshRule => ICdRefreshRule.Pack(builder, _o.AsICdRefreshRule()).Value, 
			IRefreshRule_Union.IFixedDateTimeRefreshRule => IFixedDateTimeRefreshRule.Pack(builder, _o.AsIFixedDateTimeRefreshRule()).Value, 
			IRefreshRule_Union.IRandomNpcRule => IRandomNpcRule.Pack(builder, _o.AsIRandomNpcRule()).Value, 
			_ => 0, 
		};
	}
}
