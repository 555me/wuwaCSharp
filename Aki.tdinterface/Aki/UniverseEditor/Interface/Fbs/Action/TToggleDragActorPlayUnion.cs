using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TToggleDragActorPlayUnion
{
	public TToggleDragActorPlay Type { get; set; }

	public object Value { get; set; }

	public TToggleDragActorPlayUnion()
	{
		Type = TToggleDragActorPlay.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleDragActorPlayDisableT AsIToggleDragActorPlayDisable()
	{
		return As<IToggleDragActorPlayDisableT>();
	}

	public static TToggleDragActorPlayUnion FromIToggleDragActorPlayDisable(IToggleDragActorPlayDisableT _itoggledragactorplaydisable)
	{
		return new TToggleDragActorPlayUnion
		{
			Type = TToggleDragActorPlay.IToggleDragActorPlayDisable,
			Value = _itoggledragactorplaydisable
		};
	}

	public IToggleDragActorPlayEnableT AsIToggleDragActorPlayEnable()
	{
		return As<IToggleDragActorPlayEnableT>();
	}

	public static TToggleDragActorPlayUnion FromIToggleDragActorPlayEnable(IToggleDragActorPlayEnableT _itoggledragactorplayenable)
	{
		return new TToggleDragActorPlayUnion
		{
			Type = TToggleDragActorPlay.IToggleDragActorPlayEnable,
			Value = _itoggledragactorplayenable
		};
	}

	public static int Pack(FlatBufferBuilder builder, TToggleDragActorPlayUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TToggleDragActorPlay.IToggleDragActorPlayDisable => IToggleDragActorPlayDisable.Pack(builder, _o.AsIToggleDragActorPlayDisable()).Value, 
			TToggleDragActorPlay.IToggleDragActorPlayEnable => IToggleDragActorPlayEnable.Pack(builder, _o.AsIToggleDragActorPlayEnable()).Value, 
			_ => 0, 
		};
	}
}
