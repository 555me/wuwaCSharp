using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraOperationType_UnionUnion
{
	public ICameraOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public ICameraOperationType_UnionUnion()
	{
		Type = ICameraOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICameraOperationTypeT AsICameraOperationType()
	{
		return As<ICameraOperationTypeT>();
	}

	public static ICameraOperationType_UnionUnion FromICameraOperationType(ICameraOperationTypeT _icameraoperationtype)
	{
		return new ICameraOperationType_UnionUnion
		{
			Type = ICameraOperationType_Union.ICameraOperationType,
			Value = _icameraoperationtype
		};
	}

	public IEnableCameraOperationT AsIEnableCameraOperation()
	{
		return As<IEnableCameraOperationT>();
	}

	public static ICameraOperationType_UnionUnion FromIEnableCameraOperation(IEnableCameraOperationT _ienablecameraoperation)
	{
		return new ICameraOperationType_UnionUnion
		{
			Type = ICameraOperationType_Union.IEnableCameraOperation,
			Value = _ienablecameraoperation
		};
	}

	public IEnableSectionalCameraOperationT AsIEnableSectionalCameraOperation()
	{
		return As<IEnableSectionalCameraOperationT>();
	}

	public static ICameraOperationType_UnionUnion FromIEnableSectionalCameraOperation(IEnableSectionalCameraOperationT _ienablesectionalcameraoperation)
	{
		return new ICameraOperationType_UnionUnion
		{
			Type = ICameraOperationType_Union.IEnableSectionalCameraOperation,
			Value = _ienablesectionalcameraoperation
		};
	}

	public IDisableCameraOperationT AsIDisableCameraOperation()
	{
		return As<IDisableCameraOperationT>();
	}

	public static ICameraOperationType_UnionUnion FromIDisableCameraOperation(IDisableCameraOperationT _idisablecameraoperation)
	{
		return new ICameraOperationType_UnionUnion
		{
			Type = ICameraOperationType_Union.IDisableCameraOperation,
			Value = _idisablecameraoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICameraOperationType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICameraOperationType_Union.ICameraOperationType => ICameraOperationType.Pack(builder, _o.AsICameraOperationType()).Value, 
			ICameraOperationType_Union.IEnableCameraOperation => IEnableCameraOperation.Pack(builder, _o.AsIEnableCameraOperation()).Value, 
			ICameraOperationType_Union.IEnableSectionalCameraOperation => IEnableSectionalCameraOperation.Pack(builder, _o.AsIEnableSectionalCameraOperation()).Value, 
			ICameraOperationType_Union.IDisableCameraOperation => IDisableCameraOperation.Pack(builder, _o.AsIDisableCameraOperation()).Value, 
			_ => 0, 
		};
	}
}
