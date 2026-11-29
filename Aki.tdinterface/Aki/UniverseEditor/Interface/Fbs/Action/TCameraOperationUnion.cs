using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCameraOperationUnion
{
	public TCameraOperation Type { get; set; }

	public object Value { get; set; }

	public TCameraOperationUnion()
	{
		Type = TCameraOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableCameraOperationT AsIDisableCameraOperation()
	{
		return As<IDisableCameraOperationT>();
	}

	public static TCameraOperationUnion FromIDisableCameraOperation(IDisableCameraOperationT _idisablecameraoperation)
	{
		return new TCameraOperationUnion
		{
			Type = TCameraOperation.IDisableCameraOperation,
			Value = _idisablecameraoperation
		};
	}

	public IEnableCameraOperationT AsIEnableCameraOperation()
	{
		return As<IEnableCameraOperationT>();
	}

	public static TCameraOperationUnion FromIEnableCameraOperation(IEnableCameraOperationT _ienablecameraoperation)
	{
		return new TCameraOperationUnion
		{
			Type = TCameraOperation.IEnableCameraOperation,
			Value = _ienablecameraoperation
		};
	}

	public IEnableSectionalCameraOperationT AsIEnableSectionalCameraOperation()
	{
		return As<IEnableSectionalCameraOperationT>();
	}

	public static TCameraOperationUnion FromIEnableSectionalCameraOperation(IEnableSectionalCameraOperationT _ienablesectionalcameraoperation)
	{
		return new TCameraOperationUnion
		{
			Type = TCameraOperation.IEnableSectionalCameraOperation,
			Value = _ienablesectionalcameraoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCameraOperationUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCameraOperation.IDisableCameraOperation => IDisableCameraOperation.Pack(builder, _o.AsIDisableCameraOperation()).Value, 
			TCameraOperation.IEnableCameraOperation => IEnableCameraOperation.Pack(builder, _o.AsIEnableCameraOperation()).Value, 
			TCameraOperation.IEnableSectionalCameraOperation => IEnableSectionalCameraOperation.Pack(builder, _o.AsIEnableSectionalCameraOperation()).Value, 
			_ => 0, 
		};
	}
}
