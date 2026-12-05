using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITimeLimitOptionGroupBaseStyle_UnionUnion
{
	public ITimeLimitOptionGroupBaseStyle_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeLimitOptionGroupBaseStyle_UnionUnion()
	{
		Type = ITimeLimitOptionGroupBaseStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeLimitOptionGroupBaseStyleT AsITimeLimitOptionGroupBaseStyle()
	{
		return As<ITimeLimitOptionGroupBaseStyleT>();
	}

	public static ITimeLimitOptionGroupBaseStyle_UnionUnion FromITimeLimitOptionGroupBaseStyle(ITimeLimitOptionGroupBaseStyleT _itimelimitoptiongroupbasestyle)
	{
		return new ITimeLimitOptionGroupBaseStyle_UnionUnion
		{
			Type = ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupBaseStyle,
			Value = _itimelimitoptiongroupbasestyle
		};
	}

	public ITimeLimitOptionGroupDefaultT AsITimeLimitOptionGroupDefault()
	{
		return As<ITimeLimitOptionGroupDefaultT>();
	}

	public static ITimeLimitOptionGroupBaseStyle_UnionUnion FromITimeLimitOptionGroupDefault(ITimeLimitOptionGroupDefaultT _itimelimitoptiongroupdefault)
	{
		return new ITimeLimitOptionGroupBaseStyle_UnionUnion
		{
			Type = ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupDefault,
			Value = _itimelimitoptiongroupdefault
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeLimitOptionGroupBaseStyle_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupBaseStyle => ITimeLimitOptionGroupBaseStyle.Pack(builder, _o.AsITimeLimitOptionGroupBaseStyle()).Value, 
			ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupDefault => ITimeLimitOptionGroupDefault.Pack(builder, _o.AsITimeLimitOptionGroupDefault()).Value, 
			_ => 0, 
		};
	}
}
