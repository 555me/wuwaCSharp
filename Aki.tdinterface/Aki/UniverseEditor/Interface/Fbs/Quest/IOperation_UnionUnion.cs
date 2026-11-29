using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IOperation_UnionUnion
{
	public IOperation_Union Type { get; set; }

	public object Value { get; set; }

	public IOperation_UnionUnion()
	{
		Type = IOperation_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOperationT AsIOperation()
	{
		return As<IOperationT>();
	}

	public static IOperation_UnionUnion FromIOperation(IOperationT _ioperation)
	{
		return new IOperation_UnionUnion
		{
			Type = IOperation_Union.IOperation,
			Value = _ioperation
		};
	}

	public IDisableHLODT AsIDisableHLOD()
	{
		return As<IDisableHLODT>();
	}

	public static IOperation_UnionUnion FromIDisableHLOD(IDisableHLODT _idisablehlod)
	{
		return new IOperation_UnionUnion
		{
			Type = IOperation_Union.IDisableHLOD,
			Value = _idisablehlod
		};
	}

	public IAssignLoadingBackgroundT AsIAssignLoadingBackground()
	{
		return As<IAssignLoadingBackgroundT>();
	}

	public static IOperation_UnionUnion FromIAssignLoadingBackground(IAssignLoadingBackgroundT _iassignloadingbackground)
	{
		return new IOperation_UnionUnion
		{
			Type = IOperation_Union.IAssignLoadingBackground,
			Value = _iassignloadingbackground
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOperation_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOperation_Union.IOperation => IOperation.Pack(builder, _o.AsIOperation()).Value, 
			IOperation_Union.IDisableHLOD => IDisableHLOD.Pack(builder, _o.AsIDisableHLOD()).Value, 
			IOperation_Union.IAssignLoadingBackground => IAssignLoadingBackground.Pack(builder, _o.AsIAssignLoadingBackground()).Value, 
			_ => 0, 
		};
	}
}
