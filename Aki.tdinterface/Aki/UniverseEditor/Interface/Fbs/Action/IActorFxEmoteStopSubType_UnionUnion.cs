using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteStopSubType_UnionUnion
{
	public IActorFxEmoteStopSubType_Union Type { get; set; }

	public object Value { get; set; }

	public IActorFxEmoteStopSubType_UnionUnion()
	{
		Type = IActorFxEmoteStopSubType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFxEmoteStopSubTypeT AsIActorFxEmoteStopSubType()
	{
		return As<IActorFxEmoteStopSubTypeT>();
	}

	public static IActorFxEmoteStopSubType_UnionUnion FromIActorFxEmoteStopSubType(IActorFxEmoteStopSubTypeT _iactorfxemotestopsubtype)
	{
		return new IActorFxEmoteStopSubType_UnionUnion
		{
			Type = IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSubType,
			Value = _iactorfxemotestopsubtype
		};
	}

	public IActorFxEmoteStopAllT AsIActorFxEmoteStopAll()
	{
		return As<IActorFxEmoteStopAllT>();
	}

	public static IActorFxEmoteStopSubType_UnionUnion FromIActorFxEmoteStopAll(IActorFxEmoteStopAllT _iactorfxemotestopall)
	{
		return new IActorFxEmoteStopSubType_UnionUnion
		{
			Type = IActorFxEmoteStopSubType_Union.IActorFxEmoteStopAll,
			Value = _iactorfxemotestopall
		};
	}

	public IActorFxEmoteStopSocketsT AsIActorFxEmoteStopSockets()
	{
		return As<IActorFxEmoteStopSocketsT>();
	}

	public static IActorFxEmoteStopSubType_UnionUnion FromIActorFxEmoteStopSockets(IActorFxEmoteStopSocketsT _iactorfxemotestopsockets)
	{
		return new IActorFxEmoteStopSubType_UnionUnion
		{
			Type = IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSockets,
			Value = _iactorfxemotestopsockets
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorFxEmoteStopSubType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSubType => IActorFxEmoteStopSubType.Pack(builder, _o.AsIActorFxEmoteStopSubType()).Value, 
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopAll => IActorFxEmoteStopAll.Pack(builder, _o.AsIActorFxEmoteStopAll()).Value, 
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSockets => IActorFxEmoteStopSockets.Pack(builder, _o.AsIActorFxEmoteStopSockets()).Value, 
			_ => 0, 
		};
	}
}
