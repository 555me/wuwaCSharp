using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSceneItemAiPatrolTypeUnion
{
	public TSceneItemAiPatrolType Type { get; set; }

	public object Value { get; set; }

	public TSceneItemAiPatrolTypeUnion()
	{
		Type = TSceneItemAiPatrolType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneItemAiPatrolByGameTimeT AsISceneItemAiPatrolByGameTime()
	{
		return As<ISceneItemAiPatrolByGameTimeT>();
	}

	public static TSceneItemAiPatrolTypeUnion FromISceneItemAiPatrolByGameTime(ISceneItemAiPatrolByGameTimeT _isceneitemaipatrolbygametime)
	{
		return new TSceneItemAiPatrolTypeUnion
		{
			Type = TSceneItemAiPatrolType.ISceneItemAiPatrolByGameTime,
			Value = _isceneitemaipatrolbygametime
		};
	}

	public ISceneItemAiPatrolBySplineT AsISceneItemAiPatrolBySpline()
	{
		return As<ISceneItemAiPatrolBySplineT>();
	}

	public static TSceneItemAiPatrolTypeUnion FromISceneItemAiPatrolBySpline(ISceneItemAiPatrolBySplineT _isceneitemaipatrolbyspline)
	{
		return new TSceneItemAiPatrolTypeUnion
		{
			Type = TSceneItemAiPatrolType.ISceneItemAiPatrolBySpline,
			Value = _isceneitemaipatrolbyspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneItemAiPatrolTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneItemAiPatrolType.ISceneItemAiPatrolByGameTime => ISceneItemAiPatrolByGameTime.Pack(builder, _o.AsISceneItemAiPatrolByGameTime()).Value, 
			TSceneItemAiPatrolType.ISceneItemAiPatrolBySpline => ISceneItemAiPatrolBySpline.Pack(builder, _o.AsISceneItemAiPatrolBySpline()).Value, 
			_ => 0, 
		};
	}
}
