using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiType_UnionUnion
{
	public ISceneItemAiType_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneItemAiType_UnionUnion()
	{
		Type = ISceneItemAiType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneItemAiTypeT AsISceneItemAiType()
	{
		return As<ISceneItemAiTypeT>();
	}

	public static ISceneItemAiType_UnionUnion FromISceneItemAiType(ISceneItemAiTypeT _isceneitemaitype)
	{
		return new ISceneItemAiType_UnionUnion
		{
			Type = ISceneItemAiType_Union.ISceneItemAiType,
			Value = _isceneitemaitype
		};
	}

	public ISceneItemPatrolT AsISceneItemPatrol()
	{
		return As<ISceneItemPatrolT>();
	}

	public static ISceneItemAiType_UnionUnion FromISceneItemPatrol(ISceneItemPatrolT _isceneitempatrol)
	{
		return new ISceneItemAiType_UnionUnion
		{
			Type = ISceneItemAiType_Union.ISceneItemPatrol,
			Value = _isceneitempatrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneItemAiType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneItemAiType_Union.ISceneItemAiType => ISceneItemAiType.Pack(builder, _o.AsISceneItemAiType()).Value, 
			ISceneItemAiType_Union.ISceneItemPatrol => ISceneItemPatrol.Pack(builder, _o.AsISceneItemPatrol()).Value, 
			_ => 0, 
		};
	}
}
