using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneInteractionOperationType_UnionUnion
{
	public ISceneInteractionOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneInteractionOperationType_UnionUnion()
	{
		Type = ISceneInteractionOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneInteractionOperationTypeT AsISceneInteractionOperationType()
	{
		return As<ISceneInteractionOperationTypeT>();
	}

	public static ISceneInteractionOperationType_UnionUnion FromISceneInteractionOperationType(ISceneInteractionOperationTypeT _isceneinteractionoperationtype)
	{
		return new ISceneInteractionOperationType_UnionUnion
		{
			Type = ISceneInteractionOperationType_Union.ISceneInteractionOperationType,
			Value = _isceneinteractionoperationtype
		};
	}

	public IEnableSceneInteractionOperationT AsIEnableSceneInteractionOperation()
	{
		return As<IEnableSceneInteractionOperationT>();
	}

	public static ISceneInteractionOperationType_UnionUnion FromIEnableSceneInteractionOperation(IEnableSceneInteractionOperationT _ienablesceneinteractionoperation)
	{
		return new ISceneInteractionOperationType_UnionUnion
		{
			Type = ISceneInteractionOperationType_Union.IEnableSceneInteractionOperation,
			Value = _ienablesceneinteractionoperation
		};
	}

	public IDisableSceneInteractionOperationT AsIDisableSceneInteractionOperation()
	{
		return As<IDisableSceneInteractionOperationT>();
	}

	public static ISceneInteractionOperationType_UnionUnion FromIDisableSceneInteractionOperation(IDisableSceneInteractionOperationT _idisablesceneinteractionoperation)
	{
		return new ISceneInteractionOperationType_UnionUnion
		{
			Type = ISceneInteractionOperationType_Union.IDisableSceneInteractionOperation,
			Value = _idisablesceneinteractionoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneInteractionOperationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneInteractionOperationType_Union.ISceneInteractionOperationType => ISceneInteractionOperationType.Pack(builder, _o.AsISceneInteractionOperationType()).Value, 
			ISceneInteractionOperationType_Union.IEnableSceneInteractionOperation => IEnableSceneInteractionOperation.Pack(builder, _o.AsIEnableSceneInteractionOperation()).Value, 
			ISceneInteractionOperationType_Union.IDisableSceneInteractionOperation => IDisableSceneInteractionOperation.Pack(builder, _o.AsIDisableSceneInteractionOperation()).Value, 
			_ => 0, 
		};
	}
}
