using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientSetPlayerOperationRestrictionUnion
{
	public TClientSetPlayerOperationRestriction Type { get; set; }

	public object Value { get; set; }

	public TClientSetPlayerOperationRestrictionUnion()
	{
		Type = TClientSetPlayerOperationRestriction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientDisableAllPlayerOperationT AsIClientDisableAllPlayerOperation()
	{
		return As<IClientDisableAllPlayerOperationT>();
	}

	public static TClientSetPlayerOperationRestrictionUnion FromIClientDisableAllPlayerOperation(IClientDisableAllPlayerOperationT _iclientdisableallplayeroperation)
	{
		return new TClientSetPlayerOperationRestrictionUnion
		{
			Type = TClientSetPlayerOperationRestriction.IClientDisableAllPlayerOperation,
			Value = _iclientdisableallplayeroperation
		};
	}

	public IClientDisableModulePlayerOperationT AsIClientDisableModulePlayerOperation()
	{
		return As<IClientDisableModulePlayerOperationT>();
	}

	public static TClientSetPlayerOperationRestrictionUnion FromIClientDisableModulePlayerOperation(IClientDisableModulePlayerOperationT _iclientdisablemoduleplayeroperation)
	{
		return new TClientSetPlayerOperationRestrictionUnion
		{
			Type = TClientSetPlayerOperationRestriction.IClientDisableModulePlayerOperation,
			Value = _iclientdisablemoduleplayeroperation
		};
	}

	public IClientEnableAllPlayerOperationT AsIClientEnableAllPlayerOperation()
	{
		return As<IClientEnableAllPlayerOperationT>();
	}

	public static TClientSetPlayerOperationRestrictionUnion FromIClientEnableAllPlayerOperation(IClientEnableAllPlayerOperationT _iclientenableallplayeroperation)
	{
		return new TClientSetPlayerOperationRestrictionUnion
		{
			Type = TClientSetPlayerOperationRestriction.IClientEnableAllPlayerOperation,
			Value = _iclientenableallplayeroperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientSetPlayerOperationRestrictionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientSetPlayerOperationRestriction.IClientDisableAllPlayerOperation => IClientDisableAllPlayerOperation.Pack(builder, _o.AsIClientDisableAllPlayerOperation()).Value, 
			TClientSetPlayerOperationRestriction.IClientDisableModulePlayerOperation => IClientDisableModulePlayerOperation.Pack(builder, _o.AsIClientDisableModulePlayerOperation()).Value, 
			TClientSetPlayerOperationRestriction.IClientEnableAllPlayerOperation => IClientEnableAllPlayerOperation.Pack(builder, _o.AsIClientEnableAllPlayerOperation()).Value, 
			_ => 0, 
		};
	}
}
