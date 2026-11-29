using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IItemFoundationType_UnionUnion
{
	public IItemFoundationType_Union Type { get; set; }

	public object Value { get; set; }

	public IItemFoundationType_UnionUnion()
	{
		Type = IItemFoundationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IItemFoundationTypeT AsIItemFoundationType()
	{
		return As<IItemFoundationTypeT>();
	}

	public static IItemFoundationType_UnionUnion FromIItemFoundationType(IItemFoundationTypeT _iitemfoundationtype)
	{
		return new IItemFoundationType_UnionUnion
		{
			Type = IItemFoundationType_Union.IItemFoundationType,
			Value = _iitemfoundationtype
		};
	}

	public ICategoryMatchingFoundationT AsICategoryMatchingFoundation()
	{
		return As<ICategoryMatchingFoundationT>();
	}

	public static IItemFoundationType_UnionUnion FromICategoryMatchingFoundation(ICategoryMatchingFoundationT _icategorymatchingfoundation)
	{
		return new IItemFoundationType_UnionUnion
		{
			Type = IItemFoundationType_Union.ICategoryMatchingFoundation,
			Value = _icategorymatchingfoundation
		};
	}

	public IBuildingBlockFoundationT AsIBuildingBlockFoundation()
	{
		return As<IBuildingBlockFoundationT>();
	}

	public static IItemFoundationType_UnionUnion FromIBuildingBlockFoundation(IBuildingBlockFoundationT _ibuildingblockfoundation)
	{
		return new IItemFoundationType_UnionUnion
		{
			Type = IItemFoundationType_Union.IBuildingBlockFoundation,
			Value = _ibuildingblockfoundation
		};
	}

	public IPulseDeviceFoundationT AsIPulseDeviceFoundation()
	{
		return As<IPulseDeviceFoundationT>();
	}

	public static IItemFoundationType_UnionUnion FromIPulseDeviceFoundation(IPulseDeviceFoundationT _ipulsedevicefoundation)
	{
		return new IItemFoundationType_UnionUnion
		{
			Type = IItemFoundationType_Union.IPulseDeviceFoundation,
			Value = _ipulsedevicefoundation
		};
	}

	public IRangeAdsorptionFoundationT AsIRangeAdsorptionFoundation()
	{
		return As<IRangeAdsorptionFoundationT>();
	}

	public static IItemFoundationType_UnionUnion FromIRangeAdsorptionFoundation(IRangeAdsorptionFoundationT _irangeadsorptionfoundation)
	{
		return new IItemFoundationType_UnionUnion
		{
			Type = IItemFoundationType_Union.IRangeAdsorptionFoundation,
			Value = _irangeadsorptionfoundation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IItemFoundationType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IItemFoundationType_Union.IItemFoundationType => IItemFoundationType.Pack(builder, _o.AsIItemFoundationType()).Value, 
			IItemFoundationType_Union.ICategoryMatchingFoundation => ICategoryMatchingFoundation.Pack(builder, _o.AsICategoryMatchingFoundation()).Value, 
			IItemFoundationType_Union.IBuildingBlockFoundation => IBuildingBlockFoundation.Pack(builder, _o.AsIBuildingBlockFoundation()).Value, 
			IItemFoundationType_Union.IPulseDeviceFoundation => IPulseDeviceFoundation.Pack(builder, _o.AsIPulseDeviceFoundation()).Value, 
			IItemFoundationType_Union.IRangeAdsorptionFoundation => IRangeAdsorptionFoundation.Pack(builder, _o.AsIRangeAdsorptionFoundation()).Value, 
			_ => 0, 
		};
	}
}
