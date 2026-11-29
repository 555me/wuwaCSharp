using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiPatrolType_UnionUnion
{
	public ISceneItemAiPatrolType_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneItemAiPatrolType_UnionUnion()
	{
		Type = ISceneItemAiPatrolType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneItemAiPatrolTypeT AsISceneItemAiPatrolType()
	{
		return As<ISceneItemAiPatrolTypeT>();
	}

	public static ISceneItemAiPatrolType_UnionUnion FromISceneItemAiPatrolType(ISceneItemAiPatrolTypeT _isceneitemaipatroltype)
	{
		return new ISceneItemAiPatrolType_UnionUnion
		{
			Type = ISceneItemAiPatrolType_Union.ISceneItemAiPatrolType,
			Value = _isceneitemaipatroltype
		};
	}

	public ISceneItemAiPatrolByGameTimeT AsISceneItemAiPatrolByGameTime()
	{
		return As<ISceneItemAiPatrolByGameTimeT>();
	}

	public static ISceneItemAiPatrolType_UnionUnion FromISceneItemAiPatrolByGameTime(ISceneItemAiPatrolByGameTimeT _isceneitemaipatrolbygametime)
	{
		return new ISceneItemAiPatrolType_UnionUnion
		{
			Type = ISceneItemAiPatrolType_Union.ISceneItemAiPatrolByGameTime,
			Value = _isceneitemaipatrolbygametime
		};
	}

	public ISceneItemAiPatrolBySplineT AsISceneItemAiPatrolBySpline()
	{
		return As<ISceneItemAiPatrolBySplineT>();
	}

	public static ISceneItemAiPatrolType_UnionUnion FromISceneItemAiPatrolBySpline(ISceneItemAiPatrolBySplineT _isceneitemaipatrolbyspline)
	{
		return new ISceneItemAiPatrolType_UnionUnion
		{
			Type = ISceneItemAiPatrolType_Union.ISceneItemAiPatrolBySpline,
			Value = _isceneitemaipatrolbyspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneItemAiPatrolType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolType => ISceneItemAiPatrolType.Pack(builder, _o.AsISceneItemAiPatrolType()).Value, 
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolByGameTime => ISceneItemAiPatrolByGameTime.Pack(builder, _o.AsISceneItemAiPatrolByGameTime()).Value, 
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolBySpline => ISceneItemAiPatrolBySpline.Pack(builder, _o.AsISceneItemAiPatrolBySpline()).Value, 
			_ => 0, 
		};
	}
}
