using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTip2Type_UnionUnion
{
	public ICommonTip2Type_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonTip2Type_UnionUnion()
	{
		Type = ICommonTip2Type_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonTip2TypeT AsICommonTip2Type()
	{
		return As<ICommonTip2TypeT>();
	}

	public static ICommonTip2Type_UnionUnion FromICommonTip2Type(ICommonTip2TypeT _icommontip2type)
	{
		return new ICommonTip2Type_UnionUnion
		{
			Type = ICommonTip2Type_Union.ICommonTip2Type,
			Value = _icommontip2type
		};
	}

	public ICommonTip2PrepareCountdownT AsICommonTip2PrepareCountdown()
	{
		return As<ICommonTip2PrepareCountdownT>();
	}

	public static ICommonTip2Type_UnionUnion FromICommonTip2PrepareCountdown(ICommonTip2PrepareCountdownT _icommontip2preparecountdown)
	{
		return new ICommonTip2Type_UnionUnion
		{
			Type = ICommonTip2Type_Union.ICommonTip2PrepareCountdown,
			Value = _icommontip2preparecountdown
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonTip2Type_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonTip2Type_Union.ICommonTip2Type => ICommonTip2Type.Pack(builder, _o.AsICommonTip2Type()).Value, 
			ICommonTip2Type_Union.ICommonTip2PrepareCountdown => ICommonTip2PrepareCountdown.Pack(builder, _o.AsICommonTip2PrepareCountdown()).Value, 
			_ => 0, 
		};
	}
}
