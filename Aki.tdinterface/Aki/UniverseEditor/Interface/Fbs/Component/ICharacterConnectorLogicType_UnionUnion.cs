using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICharacterConnectorLogicType_UnionUnion
{
	public ICharacterConnectorLogicType_Union Type { get; set; }

	public object Value { get; set; }

	public ICharacterConnectorLogicType_UnionUnion()
	{
		Type = ICharacterConnectorLogicType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICharacterConnectorLogicTypeT AsICharacterConnectorLogicType()
	{
		return As<ICharacterConnectorLogicTypeT>();
	}

	public static ICharacterConnectorLogicType_UnionUnion FromICharacterConnectorLogicType(ICharacterConnectorLogicTypeT _icharacterconnectorlogictype)
	{
		return new ICharacterConnectorLogicType_UnionUnion
		{
			Type = ICharacterConnectorLogicType_Union.ICharacterConnectorLogicType,
			Value = _icharacterconnectorlogictype
		};
	}

	public ICharacterConnectorRangeT AsICharacterConnectorRange()
	{
		return As<ICharacterConnectorRangeT>();
	}

	public static ICharacterConnectorLogicType_UnionUnion FromICharacterConnectorRange(ICharacterConnectorRangeT _icharacterconnectorrange)
	{
		return new ICharacterConnectorLogicType_UnionUnion
		{
			Type = ICharacterConnectorLogicType_Union.ICharacterConnectorRange,
			Value = _icharacterconnectorrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICharacterConnectorLogicType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICharacterConnectorLogicType_Union.ICharacterConnectorLogicType => ICharacterConnectorLogicType.Pack(builder, _o.AsICharacterConnectorLogicType()).Value, 
			ICharacterConnectorLogicType_Union.ICharacterConnectorRange => ICharacterConnectorRange.Pack(builder, _o.AsICharacterConnectorRange()).Value, 
			_ => 0, 
		};
	}
}
