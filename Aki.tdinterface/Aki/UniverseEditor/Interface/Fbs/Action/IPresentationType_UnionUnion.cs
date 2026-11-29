using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPresentationType_UnionUnion
{
	public IPresentationType_Union Type { get; set; }

	public object Value { get; set; }

	public IPresentationType_UnionUnion()
	{
		Type = IPresentationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPresentationTypeT AsIPresentationType()
	{
		return As<IPresentationTypeT>();
	}

	public static IPresentationType_UnionUnion FromIPresentationType(IPresentationTypeT _ipresentationtype)
	{
		return new IPresentationType_UnionUnion
		{
			Type = IPresentationType_Union.IPresentationType,
			Value = _ipresentationtype
		};
	}

	public IResetPresentationFailureT AsIResetPresentationFailure()
	{
		return As<IResetPresentationFailureT>();
	}

	public static IPresentationType_UnionUnion FromIResetPresentationFailure(IResetPresentationFailureT _iresetpresentationfailure)
	{
		return new IPresentationType_UnionUnion
		{
			Type = IPresentationType_Union.IResetPresentationFailure,
			Value = _iresetpresentationfailure
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPresentationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPresentationType_Union.IPresentationType => IPresentationType.Pack(builder, _o.AsIPresentationType()).Value, 
			IPresentationType_Union.IResetPresentationFailure => IResetPresentationFailure.Pack(builder, _o.AsIResetPresentationFailure()).Value, 
			_ => 0, 
		};
	}
}
