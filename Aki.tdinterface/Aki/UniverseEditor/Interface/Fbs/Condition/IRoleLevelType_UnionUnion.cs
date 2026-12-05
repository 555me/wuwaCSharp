using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IRoleLevelType_UnionUnion
{
	public IRoleLevelType_Union Type { get; set; }

	public object Value { get; set; }

	public IRoleLevelType_UnionUnion()
	{
		Type = IRoleLevelType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleLevelTypeT AsIRoleLevelType()
	{
		return As<IRoleLevelTypeT>();
	}

	public static IRoleLevelType_UnionUnion FromIRoleLevelType(IRoleLevelTypeT _iroleleveltype)
	{
		return new IRoleLevelType_UnionUnion
		{
			Type = IRoleLevelType_Union.IRoleLevelType,
			Value = _iroleleveltype
		};
	}

	public ISpecifyRoleLevelT AsISpecifyRoleLevel()
	{
		return As<ISpecifyRoleLevelT>();
	}

	public static IRoleLevelType_UnionUnion FromISpecifyRoleLevel(ISpecifyRoleLevelT _ispecifyrolelevel)
	{
		return new IRoleLevelType_UnionUnion
		{
			Type = IRoleLevelType_Union.ISpecifyRoleLevel,
			Value = _ispecifyrolelevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoleLevelType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoleLevelType_Union.IRoleLevelType => IRoleLevelType.Pack(builder, _o.AsIRoleLevelType()).Value, 
			IRoleLevelType_Union.ISpecifyRoleLevel => ISpecifyRoleLevel.Pack(builder, _o.AsISpecifyRoleLevel()).Value, 
			_ => 0, 
		};
	}
}
