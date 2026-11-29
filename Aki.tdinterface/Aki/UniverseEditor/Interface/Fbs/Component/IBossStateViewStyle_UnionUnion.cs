using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBossStateViewStyle_UnionUnion
{
	public IBossStateViewStyle_Union Type { get; set; }

	public object Value { get; set; }

	public IBossStateViewStyle_UnionUnion()
	{
		Type = IBossStateViewStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBossStateViewStyleT AsIBossStateViewStyle()
	{
		return As<IBossStateViewStyleT>();
	}

	public static IBossStateViewStyle_UnionUnion FromIBossStateViewStyle(IBossStateViewStyleT _ibossstateviewstyle)
	{
		return new IBossStateViewStyle_UnionUnion
		{
			Type = IBossStateViewStyle_Union.IBossStateViewStyle,
			Value = _ibossstateviewstyle
		};
	}

	public IDoubleViewBossStateViewStyleT AsIDoubleViewBossStateViewStyle()
	{
		return As<IDoubleViewBossStateViewStyleT>();
	}

	public static IBossStateViewStyle_UnionUnion FromIDoubleViewBossStateViewStyle(IDoubleViewBossStateViewStyleT _idoubleviewbossstateviewstyle)
	{
		return new IBossStateViewStyle_UnionUnion
		{
			Type = IBossStateViewStyle_Union.IDoubleViewBossStateViewStyle,
			Value = _idoubleviewbossstateviewstyle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBossStateViewStyle_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBossStateViewStyle_Union.IBossStateViewStyle => IBossStateViewStyle.Pack(builder, _o.AsIBossStateViewStyle()).Value, 
			IBossStateViewStyle_Union.IDoubleViewBossStateViewStyle => IDoubleViewBossStateViewStyle.Pack(builder, _o.AsIDoubleViewBossStateViewStyle()).Value, 
			_ => 0, 
		};
	}
}
