using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityPrefabPerformance_UnionUnion
{
	public IChangeEntityPrefabPerformance_Union Type { get; set; }

	public object Value { get; set; }

	public IChangeEntityPrefabPerformance_UnionUnion()
	{
		Type = IChangeEntityPrefabPerformance_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeEntityPrefabPerformanceT AsIChangeEntityPrefabPerformance()
	{
		return As<IChangeEntityPrefabPerformanceT>();
	}

	public static IChangeEntityPrefabPerformance_UnionUnion FromIChangeEntityPrefabPerformance(IChangeEntityPrefabPerformanceT _ichangeentityprefabperformance)
	{
		return new IChangeEntityPrefabPerformance_UnionUnion
		{
			Type = IChangeEntityPrefabPerformance_Union.IChangeEntityPrefabPerformance,
			Value = _ichangeentityprefabperformance
		};
	}

	public IChangeTargetEntityPrefabPerformanceT AsIChangeTargetEntityPrefabPerformance()
	{
		return As<IChangeTargetEntityPrefabPerformanceT>();
	}

	public static IChangeEntityPrefabPerformance_UnionUnion FromIChangeTargetEntityPrefabPerformance(IChangeTargetEntityPrefabPerformanceT _ichangetargetentityprefabperformance)
	{
		return new IChangeEntityPrefabPerformance_UnionUnion
		{
			Type = IChangeEntityPrefabPerformance_Union.IChangeTargetEntityPrefabPerformance,
			Value = _ichangetargetentityprefabperformance
		};
	}

	public IChangeSelfEntityPrefabPerformanceT AsIChangeSelfEntityPrefabPerformance()
	{
		return As<IChangeSelfEntityPrefabPerformanceT>();
	}

	public static IChangeEntityPrefabPerformance_UnionUnion FromIChangeSelfEntityPrefabPerformance(IChangeSelfEntityPrefabPerformanceT _ichangeselfentityprefabperformance)
	{
		return new IChangeEntityPrefabPerformance_UnionUnion
		{
			Type = IChangeEntityPrefabPerformance_Union.IChangeSelfEntityPrefabPerformance,
			Value = _ichangeselfentityprefabperformance
		};
	}

	public static int Pack(FlatBufferBuilder builder, IChangeEntityPrefabPerformance_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IChangeEntityPrefabPerformance_Union.IChangeEntityPrefabPerformance => IChangeEntityPrefabPerformance.Pack(builder, _o.AsIChangeEntityPrefabPerformance()).Value, 
			IChangeEntityPrefabPerformance_Union.IChangeTargetEntityPrefabPerformance => IChangeTargetEntityPrefabPerformance.Pack(builder, _o.AsIChangeTargetEntityPrefabPerformance()).Value, 
			IChangeEntityPrefabPerformance_Union.IChangeSelfEntityPrefabPerformance => IChangeSelfEntityPrefabPerformance.Pack(builder, _o.AsIChangeSelfEntityPrefabPerformance()).Value, 
			_ => 0, 
		};
	}
}
