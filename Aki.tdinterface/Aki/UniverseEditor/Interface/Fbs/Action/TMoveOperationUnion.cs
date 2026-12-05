using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMoveOperationUnion
{
	public TMoveOperation Type { get; set; }

	public object Value { get; set; }

	public TMoveOperationUnion()
	{
		Type = TMoveOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableMoveOperationT AsIDisableMoveOperation()
	{
		return As<IDisableMoveOperationT>();
	}

	public static TMoveOperationUnion FromIDisableMoveOperation(IDisableMoveOperationT _idisablemoveoperation)
	{
		return new TMoveOperationUnion
		{
			Type = TMoveOperation.IDisableMoveOperation,
			Value = _idisablemoveoperation
		};
	}

	public IEnableMoveOperationT AsIEnableMoveOperation()
	{
		return As<IEnableMoveOperationT>();
	}

	public static TMoveOperationUnion FromIEnableMoveOperation(IEnableMoveOperationT _ienablemoveoperation)
	{
		return new TMoveOperationUnion
		{
			Type = TMoveOperation.IEnableMoveOperation,
			Value = _ienablemoveoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMoveOperationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMoveOperation.IDisableMoveOperation => IDisableMoveOperation.Pack(builder, _o.AsIDisableMoveOperation()).Value, 
			TMoveOperation.IEnableMoveOperation => IEnableMoveOperation.Pack(builder, _o.AsIEnableMoveOperation()).Value, 
			_ => 0, 
		};
	}
}
