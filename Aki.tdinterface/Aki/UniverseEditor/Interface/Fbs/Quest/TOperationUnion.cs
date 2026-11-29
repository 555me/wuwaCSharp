using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TOperationUnion
{
	public TOperation Type { get; set; }

	public object Value { get; set; }

	public TOperationUnion()
	{
		Type = TOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssignLoadingBackgroundT AsIAssignLoadingBackground()
	{
		return As<IAssignLoadingBackgroundT>();
	}

	public static TOperationUnion FromIAssignLoadingBackground(IAssignLoadingBackgroundT _iassignloadingbackground)
	{
		return new TOperationUnion
		{
			Type = TOperation.IAssignLoadingBackground,
			Value = _iassignloadingbackground
		};
	}

	public IDisableHLODT AsIDisableHLOD()
	{
		return As<IDisableHLODT>();
	}

	public static TOperationUnion FromIDisableHLOD(IDisableHLODT _idisablehlod)
	{
		return new TOperationUnion
		{
			Type = TOperation.IDisableHLOD,
			Value = _idisablehlod
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOperationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TOperation.IAssignLoadingBackground => IAssignLoadingBackground.Pack(builder, _o.AsIAssignLoadingBackground()).Value, 
			TOperation.IDisableHLOD => IDisableHLOD.Pack(builder, _o.AsIDisableHLOD()).Value, 
			_ => 0, 
		};
	}
}
