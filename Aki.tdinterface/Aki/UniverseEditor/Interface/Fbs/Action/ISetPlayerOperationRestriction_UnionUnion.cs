using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPlayerOperationRestriction_UnionUnion
{
	public ISetPlayerOperationRestriction_Union Type { get; set; }

	public object Value { get; set; }

	public ISetPlayerOperationRestriction_UnionUnion()
	{
		Type = ISetPlayerOperationRestriction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetPlayerOperationRestrictionT AsISetPlayerOperationRestriction()
	{
		return As<ISetPlayerOperationRestrictionT>();
	}

	public static ISetPlayerOperationRestriction_UnionUnion FromISetPlayerOperationRestriction(ISetPlayerOperationRestrictionT _isetplayeroperationrestriction)
	{
		return new ISetPlayerOperationRestriction_UnionUnion
		{
			Type = ISetPlayerOperationRestriction_Union.ISetPlayerOperationRestriction,
			Value = _isetplayeroperationrestriction
		};
	}

	public IEnableAllPlayerOperationT AsIEnableAllPlayerOperation()
	{
		return As<IEnableAllPlayerOperationT>();
	}

	public static ISetPlayerOperationRestriction_UnionUnion FromIEnableAllPlayerOperation(IEnableAllPlayerOperationT _ienableallplayeroperation)
	{
		return new ISetPlayerOperationRestriction_UnionUnion
		{
			Type = ISetPlayerOperationRestriction_Union.IEnableAllPlayerOperation,
			Value = _ienableallplayeroperation
		};
	}

	public IDisableAllPlayerOperationT AsIDisableAllPlayerOperation()
	{
		return As<IDisableAllPlayerOperationT>();
	}

	public static ISetPlayerOperationRestriction_UnionUnion FromIDisableAllPlayerOperation(IDisableAllPlayerOperationT _idisableallplayeroperation)
	{
		return new ISetPlayerOperationRestriction_UnionUnion
		{
			Type = ISetPlayerOperationRestriction_Union.IDisableAllPlayerOperation,
			Value = _idisableallplayeroperation
		};
	}

	public IDisableModulePlayerOperationT AsIDisableModulePlayerOperation()
	{
		return As<IDisableModulePlayerOperationT>();
	}

	public static ISetPlayerOperationRestriction_UnionUnion FromIDisableModulePlayerOperation(IDisableModulePlayerOperationT _idisablemoduleplayeroperation)
	{
		return new ISetPlayerOperationRestriction_UnionUnion
		{
			Type = ISetPlayerOperationRestriction_Union.IDisableModulePlayerOperation,
			Value = _idisablemoduleplayeroperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetPlayerOperationRestriction_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetPlayerOperationRestriction_Union.ISetPlayerOperationRestriction => ISetPlayerOperationRestriction.Pack(builder, _o.AsISetPlayerOperationRestriction()).Value, 
			ISetPlayerOperationRestriction_Union.IEnableAllPlayerOperation => IEnableAllPlayerOperation.Pack(builder, _o.AsIEnableAllPlayerOperation()).Value, 
			ISetPlayerOperationRestriction_Union.IDisableAllPlayerOperation => IDisableAllPlayerOperation.Pack(builder, _o.AsIDisableAllPlayerOperation()).Value, 
			ISetPlayerOperationRestriction_Union.IDisableModulePlayerOperation => IDisableModulePlayerOperation.Pack(builder, _o.AsIDisableModulePlayerOperation()).Value, 
			_ => 0, 
		};
	}
}
