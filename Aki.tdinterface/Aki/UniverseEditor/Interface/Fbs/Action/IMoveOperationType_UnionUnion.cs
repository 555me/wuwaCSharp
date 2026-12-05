using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveOperationType_UnionUnion
{
	public IMoveOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public IMoveOperationType_UnionUnion()
	{
		Type = IMoveOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMoveOperationTypeT AsIMoveOperationType()
	{
		return As<IMoveOperationTypeT>();
	}

	public static IMoveOperationType_UnionUnion FromIMoveOperationType(IMoveOperationTypeT _imoveoperationtype)
	{
		return new IMoveOperationType_UnionUnion
		{
			Type = IMoveOperationType_Union.IMoveOperationType,
			Value = _imoveoperationtype
		};
	}

	public IEnableMoveOperationT AsIEnableMoveOperation()
	{
		return As<IEnableMoveOperationT>();
	}

	public static IMoveOperationType_UnionUnion FromIEnableMoveOperation(IEnableMoveOperationT _ienablemoveoperation)
	{
		return new IMoveOperationType_UnionUnion
		{
			Type = IMoveOperationType_Union.IEnableMoveOperation,
			Value = _ienablemoveoperation
		};
	}

	public IDisableMoveOperationT AsIDisableMoveOperation()
	{
		return As<IDisableMoveOperationT>();
	}

	public static IMoveOperationType_UnionUnion FromIDisableMoveOperation(IDisableMoveOperationT _idisablemoveoperation)
	{
		return new IMoveOperationType_UnionUnion
		{
			Type = IMoveOperationType_Union.IDisableMoveOperation,
			Value = _idisablemoveoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMoveOperationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMoveOperationType_Union.IMoveOperationType => IMoveOperationType.Pack(builder, _o.AsIMoveOperationType()).Value, 
			IMoveOperationType_Union.IEnableMoveOperation => IEnableMoveOperation.Pack(builder, _o.AsIEnableMoveOperation()).Value, 
			IMoveOperationType_Union.IDisableMoveOperation => IDisableMoveOperation.Pack(builder, _o.AsIDisableMoveOperation()).Value, 
			_ => 0, 
		};
	}
}
