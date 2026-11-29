using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteType_UnionUnion
{
	public IActorFxEmoteType_Union Type { get; set; }

	public object Value { get; set; }

	public IActorFxEmoteType_UnionUnion()
	{
		Type = IActorFxEmoteType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFxEmoteTypeT AsIActorFxEmoteType()
	{
		return As<IActorFxEmoteTypeT>();
	}

	public static IActorFxEmoteType_UnionUnion FromIActorFxEmoteType(IActorFxEmoteTypeT _iactorfxemotetype)
	{
		return new IActorFxEmoteType_UnionUnion
		{
			Type = IActorFxEmoteType_Union.IActorFxEmoteType,
			Value = _iactorfxemotetype
		};
	}

	public IActorFxEmotePlayT AsIActorFxEmotePlay()
	{
		return As<IActorFxEmotePlayT>();
	}

	public static IActorFxEmoteType_UnionUnion FromIActorFxEmotePlay(IActorFxEmotePlayT _iactorfxemoteplay)
	{
		return new IActorFxEmoteType_UnionUnion
		{
			Type = IActorFxEmoteType_Union.IActorFxEmotePlay,
			Value = _iactorfxemoteplay
		};
	}

	public IActorFxEmoteStopT AsIActorFxEmoteStop()
	{
		return As<IActorFxEmoteStopT>();
	}

	public static IActorFxEmoteType_UnionUnion FromIActorFxEmoteStop(IActorFxEmoteStopT _iactorfxemotestop)
	{
		return new IActorFxEmoteType_UnionUnion
		{
			Type = IActorFxEmoteType_Union.IActorFxEmoteStop,
			Value = _iactorfxemotestop
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorFxEmoteType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorFxEmoteType_Union.IActorFxEmoteType => IActorFxEmoteType.Pack(builder, _o.AsIActorFxEmoteType()).Value, 
			IActorFxEmoteType_Union.IActorFxEmotePlay => IActorFxEmotePlay.Pack(builder, _o.AsIActorFxEmotePlay()).Value, 
			IActorFxEmoteType_Union.IActorFxEmoteStop => IActorFxEmoteStop.Pack(builder, _o.AsIActorFxEmoteStop()).Value, 
			_ => 0, 
		};
	}
}
