using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSceneItemSeqEventCbTypeUnion
{
	public TSceneItemSeqEventCbType Type { get; set; }

	public object Value { get; set; }

	public TSceneItemSeqEventCbTypeUnion()
	{
		Type = TSceneItemSeqEventCbType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAnEventT AsIAnEvent()
	{
		return As<IAnEventT>();
	}

	public static TSceneItemSeqEventCbTypeUnion FromIAnEvent(IAnEventT _ianevent)
	{
		return new TSceneItemSeqEventCbTypeUnion
		{
			Type = TSceneItemSeqEventCbType.IAnEvent,
			Value = _ianevent
		};
	}

	public IAnsEventT AsIAnsEvent()
	{
		return As<IAnsEventT>();
	}

	public static TSceneItemSeqEventCbTypeUnion FromIAnsEvent(IAnsEventT _iansevent)
	{
		return new TSceneItemSeqEventCbTypeUnion
		{
			Type = TSceneItemSeqEventCbType.IAnsEvent,
			Value = _iansevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneItemSeqEventCbTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneItemSeqEventCbType.IAnEvent => IAnEvent.Pack(builder, _o.AsIAnEvent()).Value, 
			TSceneItemSeqEventCbType.IAnsEvent => IAnsEvent.Pack(builder, _o.AsIAnsEvent()).Value, 
			_ => 0, 
		};
	}
}
