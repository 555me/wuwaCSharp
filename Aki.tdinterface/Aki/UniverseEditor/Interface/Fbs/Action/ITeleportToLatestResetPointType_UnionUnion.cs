using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToLatestResetPointType_UnionUnion
{
	public ITeleportToLatestResetPointType_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleportToLatestResetPointType_UnionUnion()
	{
		Type = ITeleportToLatestResetPointType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleportToLatestResetPointTypeT AsITeleportToLatestResetPointType()
	{
		return As<ITeleportToLatestResetPointTypeT>();
	}

	public static ITeleportToLatestResetPointType_UnionUnion FromITeleportToLatestResetPointType(ITeleportToLatestResetPointTypeT _iteleporttolatestresetpointtype)
	{
		return new ITeleportToLatestResetPointType_UnionUnion
		{
			Type = ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointType,
			Value = _iteleporttolatestresetpointtype
		};
	}

	public ITeleportToLatestResetPointDirectlyT AsITeleportToLatestResetPointDirectly()
	{
		return As<ITeleportToLatestResetPointDirectlyT>();
	}

	public static ITeleportToLatestResetPointType_UnionUnion FromITeleportToLatestResetPointDirectly(ITeleportToLatestResetPointDirectlyT _iteleporttolatestresetpointdirectly)
	{
		return new ITeleportToLatestResetPointType_UnionUnion
		{
			Type = ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointDirectly,
			Value = _iteleporttolatestresetpointdirectly
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleportToLatestResetPointType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointType => ITeleportToLatestResetPointType.Pack(builder, _o.AsITeleportToLatestResetPointType()).Value, 
			ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointDirectly => ITeleportToLatestResetPointDirectly.Pack(builder, _o.AsITeleportToLatestResetPointDirectly()).Value, 
			_ => 0, 
		};
	}
}
