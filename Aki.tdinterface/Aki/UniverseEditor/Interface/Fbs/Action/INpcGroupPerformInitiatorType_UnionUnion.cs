using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupPerformInitiatorType_UnionUnion
{
	public INpcGroupPerformInitiatorType_Union Type { get; set; }

	public object Value { get; set; }

	public INpcGroupPerformInitiatorType_UnionUnion()
	{
		Type = INpcGroupPerformInitiatorType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcGroupPerformInitiatorTypeT AsINpcGroupPerformInitiatorType()
	{
		return As<INpcGroupPerformInitiatorTypeT>();
	}

	public static INpcGroupPerformInitiatorType_UnionUnion FromINpcGroupPerformInitiatorType(INpcGroupPerformInitiatorTypeT _inpcgroupperforminitiatortype)
	{
		return new INpcGroupPerformInitiatorType_UnionUnion
		{
			Type = INpcGroupPerformInitiatorType_Union.INpcGroupPerformInitiatorType,
			Value = _inpcgroupperforminitiatortype
		};
	}

	public IPlayerInitiatorT AsIPlayerInitiator()
	{
		return As<IPlayerInitiatorT>();
	}

	public static INpcGroupPerformInitiatorType_UnionUnion FromIPlayerInitiator(IPlayerInitiatorT _iplayerinitiator)
	{
		return new INpcGroupPerformInitiatorType_UnionUnion
		{
			Type = INpcGroupPerformInitiatorType_Union.IPlayerInitiator,
			Value = _iplayerinitiator
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcGroupPerformInitiatorType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcGroupPerformInitiatorType_Union.INpcGroupPerformInitiatorType => INpcGroupPerformInitiatorType.Pack(builder, _o.AsINpcGroupPerformInitiatorType()).Value, 
			INpcGroupPerformInitiatorType_Union.IPlayerInitiator => IPlayerInitiator.Pack(builder, _o.AsIPlayerInitiator()).Value, 
			_ => 0, 
		};
	}
}
