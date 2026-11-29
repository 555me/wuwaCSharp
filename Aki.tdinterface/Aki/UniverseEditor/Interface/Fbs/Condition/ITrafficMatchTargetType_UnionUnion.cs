using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITrafficMatchTargetType_UnionUnion
{
	public ITrafficMatchTargetType_Union Type { get; set; }

	public object Value { get; set; }

	public ITrafficMatchTargetType_UnionUnion()
	{
		Type = ITrafficMatchTargetType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrafficMatchTargetTypeT AsITrafficMatchTargetType()
	{
		return As<ITrafficMatchTargetTypeT>();
	}

	public static ITrafficMatchTargetType_UnionUnion FromITrafficMatchTargetType(ITrafficMatchTargetTypeT _itrafficmatchtargettype)
	{
		return new ITrafficMatchTargetType_UnionUnion
		{
			Type = ITrafficMatchTargetType_Union.ITrafficMatchTargetType,
			Value = _itrafficmatchtargettype
		};
	}

	public ITrafficMatchTargetByEntityLogicT AsITrafficMatchTargetByEntityLogic()
	{
		return As<ITrafficMatchTargetByEntityLogicT>();
	}

	public static ITrafficMatchTargetType_UnionUnion FromITrafficMatchTargetByEntityLogic(ITrafficMatchTargetByEntityLogicT _itrafficmatchtargetbyentitylogic)
	{
		return new ITrafficMatchTargetType_UnionUnion
		{
			Type = ITrafficMatchTargetType_Union.ITrafficMatchTargetByEntityLogic,
			Value = _itrafficmatchtargetbyentitylogic
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrafficMatchTargetType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrafficMatchTargetType_Union.ITrafficMatchTargetType => ITrafficMatchTargetType.Pack(builder, _o.AsITrafficMatchTargetType()).Value, 
			ITrafficMatchTargetType_Union.ITrafficMatchTargetByEntityLogic => ITrafficMatchTargetByEntityLogic.Pack(builder, _o.AsITrafficMatchTargetByEntityLogic()).Value, 
			_ => 0, 
		};
	}
}
