using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILogicProgramSpecialProcessOperation_UnionUnion
{
	public ILogicProgramSpecialProcessOperation_Union Type { get; set; }

	public object Value { get; set; }

	public ILogicProgramSpecialProcessOperation_UnionUnion()
	{
		Type = ILogicProgramSpecialProcessOperation_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILogicProgramSpecialProcessOperationT AsILogicProgramSpecialProcessOperation()
	{
		return As<ILogicProgramSpecialProcessOperationT>();
	}

	public static ILogicProgramSpecialProcessOperation_UnionUnion FromILogicProgramSpecialProcessOperation(ILogicProgramSpecialProcessOperationT _ilogicprogramspecialprocessoperation)
	{
		return new ILogicProgramSpecialProcessOperation_UnionUnion
		{
			Type = ILogicProgramSpecialProcessOperation_Union.ILogicProgramSpecialProcessOperation,
			Value = _ilogicprogramspecialprocessoperation
		};
	}

	public IDisableUroT AsIDisableUro()
	{
		return As<IDisableUroT>();
	}

	public static ILogicProgramSpecialProcessOperation_UnionUnion FromIDisableUro(IDisableUroT _idisableuro)
	{
		return new ILogicProgramSpecialProcessOperation_UnionUnion
		{
			Type = ILogicProgramSpecialProcessOperation_Union.IDisableUro,
			Value = _idisableuro
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILogicProgramSpecialProcessOperation_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILogicProgramSpecialProcessOperation_Union.ILogicProgramSpecialProcessOperation => ILogicProgramSpecialProcessOperation.Pack(builder, _o.AsILogicProgramSpecialProcessOperation()).Value, 
			ILogicProgramSpecialProcessOperation_Union.IDisableUro => IDisableUro.Pack(builder, _o.AsIDisableUro()).Value, 
			_ => 0, 
		};
	}
}
