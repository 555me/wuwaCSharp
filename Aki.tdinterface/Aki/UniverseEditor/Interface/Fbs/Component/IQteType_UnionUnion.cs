using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQteType_UnionUnion
{
	public IQteType_Union Type { get; set; }

	public object Value { get; set; }

	public IQteType_UnionUnion()
	{
		Type = IQteType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQteTypeT AsIQteType()
	{
		return As<IQteTypeT>();
	}

	public static IQteType_UnionUnion FromIQteType(IQteTypeT _iqtetype)
	{
		return new IQteType_UnionUnion
		{
			Type = IQteType_Union.IQteType,
			Value = _iqtetype
		};
	}

	public ISingleBtnQteT AsISingleBtnQte()
	{
		return As<ISingleBtnQteT>();
	}

	public static IQteType_UnionUnion FromISingleBtnQte(ISingleBtnQteT _isinglebtnqte)
	{
		return new IQteType_UnionUnion
		{
			Type = IQteType_Union.ISingleBtnQte,
			Value = _isinglebtnqte
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQteType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQteType_Union.IQteType => IQteType.Pack(builder, _o.AsIQteType()).Value, 
			IQteType_Union.ISingleBtnQte => ISingleBtnQte.Pack(builder, _o.AsISingleBtnQte()).Value, 
			_ => 0, 
		};
	}
}
