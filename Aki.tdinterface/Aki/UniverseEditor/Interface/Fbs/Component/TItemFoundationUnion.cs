using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TItemFoundationUnion
{
	public TItemFoundation Type { get; set; }

	public object Value { get; set; }

	public TItemFoundationUnion()
	{
		Type = TItemFoundation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBuildingBlockFoundationT AsIBuildingBlockFoundation()
	{
		return As<IBuildingBlockFoundationT>();
	}

	public static TItemFoundationUnion FromIBuildingBlockFoundation(IBuildingBlockFoundationT _ibuildingblockfoundation)
	{
		return new TItemFoundationUnion
		{
			Type = TItemFoundation.IBuildingBlockFoundation,
			Value = _ibuildingblockfoundation
		};
	}

	public ICategoryMatchingFoundationT AsICategoryMatchingFoundation()
	{
		return As<ICategoryMatchingFoundationT>();
	}

	public static TItemFoundationUnion FromICategoryMatchingFoundation(ICategoryMatchingFoundationT _icategorymatchingfoundation)
	{
		return new TItemFoundationUnion
		{
			Type = TItemFoundation.ICategoryMatchingFoundation,
			Value = _icategorymatchingfoundation
		};
	}

	public IPulseDeviceFoundationT AsIPulseDeviceFoundation()
	{
		return As<IPulseDeviceFoundationT>();
	}

	public static TItemFoundationUnion FromIPulseDeviceFoundation(IPulseDeviceFoundationT _ipulsedevicefoundation)
	{
		return new TItemFoundationUnion
		{
			Type = TItemFoundation.IPulseDeviceFoundation,
			Value = _ipulsedevicefoundation
		};
	}

	public IRangeAdsorptionFoundationT AsIRangeAdsorptionFoundation()
	{
		return As<IRangeAdsorptionFoundationT>();
	}

	public static TItemFoundationUnion FromIRangeAdsorptionFoundation(IRangeAdsorptionFoundationT _irangeadsorptionfoundation)
	{
		return new TItemFoundationUnion
		{
			Type = TItemFoundation.IRangeAdsorptionFoundation,
			Value = _irangeadsorptionfoundation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TItemFoundationUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TItemFoundation.IBuildingBlockFoundation => IBuildingBlockFoundation.Pack(builder, _o.AsIBuildingBlockFoundation()).Value, 
			TItemFoundation.ICategoryMatchingFoundation => ICategoryMatchingFoundation.Pack(builder, _o.AsICategoryMatchingFoundation()).Value, 
			TItemFoundation.IPulseDeviceFoundation => IPulseDeviceFoundation.Pack(builder, _o.AsIPulseDeviceFoundation()).Value, 
			TItemFoundation.IRangeAdsorptionFoundation => IRangeAdsorptionFoundation.Pack(builder, _o.AsIRangeAdsorptionFoundation()).Value, 
			_ => 0, 
		};
	}
}
