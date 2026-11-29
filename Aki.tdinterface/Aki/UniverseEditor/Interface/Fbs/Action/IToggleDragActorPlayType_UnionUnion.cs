using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleDragActorPlayType_UnionUnion
{
	public IToggleDragActorPlayType_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleDragActorPlayType_UnionUnion()
	{
		Type = IToggleDragActorPlayType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleDragActorPlayTypeT AsIToggleDragActorPlayType()
	{
		return As<IToggleDragActorPlayTypeT>();
	}

	public static IToggleDragActorPlayType_UnionUnion FromIToggleDragActorPlayType(IToggleDragActorPlayTypeT _itoggledragactorplaytype)
	{
		return new IToggleDragActorPlayType_UnionUnion
		{
			Type = IToggleDragActorPlayType_Union.IToggleDragActorPlayType,
			Value = _itoggledragactorplaytype
		};
	}

	public IToggleDragActorPlayEnableT AsIToggleDragActorPlayEnable()
	{
		return As<IToggleDragActorPlayEnableT>();
	}

	public static IToggleDragActorPlayType_UnionUnion FromIToggleDragActorPlayEnable(IToggleDragActorPlayEnableT _itoggledragactorplayenable)
	{
		return new IToggleDragActorPlayType_UnionUnion
		{
			Type = IToggleDragActorPlayType_Union.IToggleDragActorPlayEnable,
			Value = _itoggledragactorplayenable
		};
	}

	public IToggleDragActorPlayDisableT AsIToggleDragActorPlayDisable()
	{
		return As<IToggleDragActorPlayDisableT>();
	}

	public static IToggleDragActorPlayType_UnionUnion FromIToggleDragActorPlayDisable(IToggleDragActorPlayDisableT _itoggledragactorplaydisable)
	{
		return new IToggleDragActorPlayType_UnionUnion
		{
			Type = IToggleDragActorPlayType_Union.IToggleDragActorPlayDisable,
			Value = _itoggledragactorplaydisable
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleDragActorPlayType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleDragActorPlayType_Union.IToggleDragActorPlayType => IToggleDragActorPlayType.Pack(builder, _o.AsIToggleDragActorPlayType()).Value, 
			IToggleDragActorPlayType_Union.IToggleDragActorPlayEnable => IToggleDragActorPlayEnable.Pack(builder, _o.AsIToggleDragActorPlayEnable()).Value, 
			IToggleDragActorPlayType_Union.IToggleDragActorPlayDisable => IToggleDragActorPlayDisable.Pack(builder, _o.AsIToggleDragActorPlayDisable()).Value, 
			_ => 0, 
		};
	}
}
