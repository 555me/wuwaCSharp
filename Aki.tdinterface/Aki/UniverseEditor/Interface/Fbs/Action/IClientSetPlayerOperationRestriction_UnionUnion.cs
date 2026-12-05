using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetPlayerOperationRestriction_UnionUnion
{
	public IClientSetPlayerOperationRestriction_Union Type { get; set; }

	public object Value { get; set; }

	public IClientSetPlayerOperationRestriction_UnionUnion()
	{
		Type = IClientSetPlayerOperationRestriction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientSetPlayerOperationRestrictionT AsIClientSetPlayerOperationRestriction()
	{
		return As<IClientSetPlayerOperationRestrictionT>();
	}

	public static IClientSetPlayerOperationRestriction_UnionUnion FromIClientSetPlayerOperationRestriction(IClientSetPlayerOperationRestrictionT _iclientsetplayeroperationrestriction)
	{
		return new IClientSetPlayerOperationRestriction_UnionUnion
		{
			Type = IClientSetPlayerOperationRestriction_Union.IClientSetPlayerOperationRestriction,
			Value = _iclientsetplayeroperationrestriction
		};
	}

	public IClientEnableAllPlayerOperationT AsIClientEnableAllPlayerOperation()
	{
		return As<IClientEnableAllPlayerOperationT>();
	}

	public static IClientSetPlayerOperationRestriction_UnionUnion FromIClientEnableAllPlayerOperation(IClientEnableAllPlayerOperationT _iclientenableallplayeroperation)
	{
		return new IClientSetPlayerOperationRestriction_UnionUnion
		{
			Type = IClientSetPlayerOperationRestriction_Union.IClientEnableAllPlayerOperation,
			Value = _iclientenableallplayeroperation
		};
	}

	public IClientDisableAllPlayerOperationT AsIClientDisableAllPlayerOperation()
	{
		return As<IClientDisableAllPlayerOperationT>();
	}

	public static IClientSetPlayerOperationRestriction_UnionUnion FromIClientDisableAllPlayerOperation(IClientDisableAllPlayerOperationT _iclientdisableallplayeroperation)
	{
		return new IClientSetPlayerOperationRestriction_UnionUnion
		{
			Type = IClientSetPlayerOperationRestriction_Union.IClientDisableAllPlayerOperation,
			Value = _iclientdisableallplayeroperation
		};
	}

	public IClientDisableModulePlayerOperationT AsIClientDisableModulePlayerOperation()
	{
		return As<IClientDisableModulePlayerOperationT>();
	}

	public static IClientSetPlayerOperationRestriction_UnionUnion FromIClientDisableModulePlayerOperation(IClientDisableModulePlayerOperationT _iclientdisablemoduleplayeroperation)
	{
		return new IClientSetPlayerOperationRestriction_UnionUnion
		{
			Type = IClientSetPlayerOperationRestriction_Union.IClientDisableModulePlayerOperation,
			Value = _iclientdisablemoduleplayeroperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientSetPlayerOperationRestriction_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientSetPlayerOperationRestriction_Union.IClientSetPlayerOperationRestriction => IClientSetPlayerOperationRestriction.Pack(builder, _o.AsIClientSetPlayerOperationRestriction()).Value, 
			IClientSetPlayerOperationRestriction_Union.IClientEnableAllPlayerOperation => IClientEnableAllPlayerOperation.Pack(builder, _o.AsIClientEnableAllPlayerOperation()).Value, 
			IClientSetPlayerOperationRestriction_Union.IClientDisableAllPlayerOperation => IClientDisableAllPlayerOperation.Pack(builder, _o.AsIClientDisableAllPlayerOperation()).Value, 
			IClientSetPlayerOperationRestriction_Union.IClientDisableModulePlayerOperation => IClientDisableModulePlayerOperation.Pack(builder, _o.AsIClientDisableModulePlayerOperation()).Value, 
			_ => 0, 
		};
	}
}
