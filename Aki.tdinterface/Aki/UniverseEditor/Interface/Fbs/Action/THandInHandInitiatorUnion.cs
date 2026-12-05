using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THandInHandInitiatorUnion
{
	public THandInHandInitiator Type { get; set; }

	public object Value { get; set; }

	public THandInHandInitiatorUnion()
	{
		Type = THandInHandInitiator.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityHandInHandInitiatorT AsIEntityHandInHandInitiator()
	{
		return As<IEntityHandInHandInitiatorT>();
	}

	public static THandInHandInitiatorUnion FromIEntityHandInHandInitiator(IEntityHandInHandInitiatorT _ientityhandinhandinitiator)
	{
		return new THandInHandInitiatorUnion
		{
			Type = THandInHandInitiator.IEntityHandInHandInitiator,
			Value = _ientityhandinhandinitiator
		};
	}

	public IPlayerHandInHandInitiatorT AsIPlayerHandInHandInitiator()
	{
		return As<IPlayerHandInHandInitiatorT>();
	}

	public static THandInHandInitiatorUnion FromIPlayerHandInHandInitiator(IPlayerHandInHandInitiatorT _iplayerhandinhandinitiator)
	{
		return new THandInHandInitiatorUnion
		{
			Type = THandInHandInitiator.IPlayerHandInHandInitiator,
			Value = _iplayerhandinhandinitiator
		};
	}

	public static int Pack(FlatBufferBuilder builder, THandInHandInitiatorUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THandInHandInitiator.IEntityHandInHandInitiator => IEntityHandInHandInitiator.Pack(builder, _o.AsIEntityHandInHandInitiator()).Value, 
			THandInHandInitiator.IPlayerHandInHandInitiator => IPlayerHandInHandInitiator.Pack(builder, _o.AsIPlayerHandInHandInitiator()).Value, 
			_ => 0, 
		};
	}
}
