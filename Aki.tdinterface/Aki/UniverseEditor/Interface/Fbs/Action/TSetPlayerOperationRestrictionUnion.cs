using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetPlayerOperationRestrictionUnion
{
	public TSetPlayerOperationRestriction Type { get; set; }

	public object Value { get; set; }

	public TSetPlayerOperationRestrictionUnion()
	{
		Type = TSetPlayerOperationRestriction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableAllPlayerOperationT AsIDisableAllPlayerOperation()
	{
		return As<IDisableAllPlayerOperationT>();
	}

	public static TSetPlayerOperationRestrictionUnion FromIDisableAllPlayerOperation(IDisableAllPlayerOperationT _idisableallplayeroperation)
	{
		return new TSetPlayerOperationRestrictionUnion
		{
			Type = TSetPlayerOperationRestriction.IDisableAllPlayerOperation,
			Value = _idisableallplayeroperation
		};
	}

	public IDisableModulePlayerOperationT AsIDisableModulePlayerOperation()
	{
		return As<IDisableModulePlayerOperationT>();
	}

	public static TSetPlayerOperationRestrictionUnion FromIDisableModulePlayerOperation(IDisableModulePlayerOperationT _idisablemoduleplayeroperation)
	{
		return new TSetPlayerOperationRestrictionUnion
		{
			Type = TSetPlayerOperationRestriction.IDisableModulePlayerOperation,
			Value = _idisablemoduleplayeroperation
		};
	}

	public IEnableAllPlayerOperationT AsIEnableAllPlayerOperation()
	{
		return As<IEnableAllPlayerOperationT>();
	}

	public static TSetPlayerOperationRestrictionUnion FromIEnableAllPlayerOperation(IEnableAllPlayerOperationT _ienableallplayeroperation)
	{
		return new TSetPlayerOperationRestrictionUnion
		{
			Type = TSetPlayerOperationRestriction.IEnableAllPlayerOperation,
			Value = _ienableallplayeroperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetPlayerOperationRestrictionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetPlayerOperationRestriction.IDisableAllPlayerOperation => IDisableAllPlayerOperation.Pack(builder, _o.AsIDisableAllPlayerOperation()).Value, 
			TSetPlayerOperationRestriction.IDisableModulePlayerOperation => IDisableModulePlayerOperation.Pack(builder, _o.AsIDisableModulePlayerOperation()).Value, 
			TSetPlayerOperationRestriction.IEnableAllPlayerOperation => IEnableAllPlayerOperation.Pack(builder, _o.AsIEnableAllPlayerOperation()).Value, 
			_ => 0, 
		};
	}
}
