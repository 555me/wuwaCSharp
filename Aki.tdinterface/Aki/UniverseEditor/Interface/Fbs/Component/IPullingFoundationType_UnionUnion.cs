using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPullingFoundationType_UnionUnion
{
	public IPullingFoundationType_Union Type { get; set; }

	public object Value { get; set; }

	public IPullingFoundationType_UnionUnion()
	{
		Type = IPullingFoundationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPullingFoundationTypeT AsIPullingFoundationType()
	{
		return As<IPullingFoundationTypeT>();
	}

	public static IPullingFoundationType_UnionUnion FromIPullingFoundationType(IPullingFoundationTypeT _ipullingfoundationtype)
	{
		return new IPullingFoundationType_UnionUnion
		{
			Type = IPullingFoundationType_Union.IPullingFoundationType,
			Value = _ipullingfoundationtype
		};
	}

	public IPullingCategoryMatchingFoundationT AsIPullingCategoryMatchingFoundation()
	{
		return As<IPullingCategoryMatchingFoundationT>();
	}

	public static IPullingFoundationType_UnionUnion FromIPullingCategoryMatchingFoundation(IPullingCategoryMatchingFoundationT _ipullingcategorymatchingfoundation)
	{
		return new IPullingFoundationType_UnionUnion
		{
			Type = IPullingFoundationType_Union.IPullingCategoryMatchingFoundation,
			Value = _ipullingcategorymatchingfoundation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPullingFoundationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPullingFoundationType_Union.IPullingFoundationType => IPullingFoundationType.Pack(builder, _o.AsIPullingFoundationType()).Value, 
			IPullingFoundationType_Union.IPullingCategoryMatchingFoundation => IPullingCategoryMatchingFoundation.Pack(builder, _o.AsIPullingCategoryMatchingFoundation()).Value, 
			_ => 0, 
		};
	}
}
