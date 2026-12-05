using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandInHandInitiatorType_UnionUnion
{
	public IHandInHandInitiatorType_Union Type { get; set; }

	public object Value { get; set; }

	public IHandInHandInitiatorType_UnionUnion()
	{
		Type = IHandInHandInitiatorType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHandInHandInitiatorTypeT AsIHandInHandInitiatorType()
	{
		return As<IHandInHandInitiatorTypeT>();
	}

	public static IHandInHandInitiatorType_UnionUnion FromIHandInHandInitiatorType(IHandInHandInitiatorTypeT _ihandinhandinitiatortype)
	{
		return new IHandInHandInitiatorType_UnionUnion
		{
			Type = IHandInHandInitiatorType_Union.IHandInHandInitiatorType,
			Value = _ihandinhandinitiatortype
		};
	}

	public IPlayerHandInHandInitiatorT AsIPlayerHandInHandInitiator()
	{
		return As<IPlayerHandInHandInitiatorT>();
	}

	public static IHandInHandInitiatorType_UnionUnion FromIPlayerHandInHandInitiator(IPlayerHandInHandInitiatorT _iplayerhandinhandinitiator)
	{
		return new IHandInHandInitiatorType_UnionUnion
		{
			Type = IHandInHandInitiatorType_Union.IPlayerHandInHandInitiator,
			Value = _iplayerhandinhandinitiator
		};
	}

	public IEntityHandInHandInitiatorT AsIEntityHandInHandInitiator()
	{
		return As<IEntityHandInHandInitiatorT>();
	}

	public static IHandInHandInitiatorType_UnionUnion FromIEntityHandInHandInitiator(IEntityHandInHandInitiatorT _ientityhandinhandinitiator)
	{
		return new IHandInHandInitiatorType_UnionUnion
		{
			Type = IHandInHandInitiatorType_Union.IEntityHandInHandInitiator,
			Value = _ientityhandinhandinitiator
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHandInHandInitiatorType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHandInHandInitiatorType_Union.IHandInHandInitiatorType => IHandInHandInitiatorType.Pack(builder, _o.AsIHandInHandInitiatorType()).Value, 
			IHandInHandInitiatorType_Union.IPlayerHandInHandInitiator => IPlayerHandInHandInitiator.Pack(builder, _o.AsIPlayerHandInHandInitiator()).Value, 
			IHandInHandInitiatorType_Union.IEntityHandInHandInitiator => IEntityHandInHandInitiator.Pack(builder, _o.AsIEntityHandInHandInitiator()).Value, 
			_ => 0, 
		};
	}
}
