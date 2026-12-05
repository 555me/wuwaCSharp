using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemSeqEventCbType_UnionUnion
{
	public ISceneItemSeqEventCbType_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneItemSeqEventCbType_UnionUnion()
	{
		Type = ISceneItemSeqEventCbType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneItemSeqEventCbTypeT AsISceneItemSeqEventCbType()
	{
		return As<ISceneItemSeqEventCbTypeT>();
	}

	public static ISceneItemSeqEventCbType_UnionUnion FromISceneItemSeqEventCbType(ISceneItemSeqEventCbTypeT _isceneitemseqeventcbtype)
	{
		return new ISceneItemSeqEventCbType_UnionUnion
		{
			Type = ISceneItemSeqEventCbType_Union.ISceneItemSeqEventCbType,
			Value = _isceneitemseqeventcbtype
		};
	}

	public IAnsEventT AsIAnsEvent()
	{
		return As<IAnsEventT>();
	}

	public static ISceneItemSeqEventCbType_UnionUnion FromIAnsEvent(IAnsEventT _iansevent)
	{
		return new ISceneItemSeqEventCbType_UnionUnion
		{
			Type = ISceneItemSeqEventCbType_Union.IAnsEvent,
			Value = _iansevent
		};
	}

	public IAnEventT AsIAnEvent()
	{
		return As<IAnEventT>();
	}

	public static ISceneItemSeqEventCbType_UnionUnion FromIAnEvent(IAnEventT _ianevent)
	{
		return new ISceneItemSeqEventCbType_UnionUnion
		{
			Type = ISceneItemSeqEventCbType_Union.IAnEvent,
			Value = _ianevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneItemSeqEventCbType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneItemSeqEventCbType_Union.ISceneItemSeqEventCbType => ISceneItemSeqEventCbType.Pack(builder, _o.AsISceneItemSeqEventCbType()).Value, 
			ISceneItemSeqEventCbType_Union.IAnsEvent => IAnsEvent.Pack(builder, _o.AsIAnsEvent()).Value, 
			ISceneItemSeqEventCbType_Union.IAnEvent => IAnEvent.Pack(builder, _o.AsIAnEvent()).Value, 
			_ => 0, 
		};
	}
}
