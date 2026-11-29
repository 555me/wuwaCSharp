using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TChangeEntityPrefabPerformanceUnion
{
	public TChangeEntityPrefabPerformance Type { get; set; }

	public object Value { get; set; }

	public TChangeEntityPrefabPerformanceUnion()
	{
		Type = TChangeEntityPrefabPerformance.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeSelfEntityPrefabPerformanceT AsIChangeSelfEntityPrefabPerformance()
	{
		return As<IChangeSelfEntityPrefabPerformanceT>();
	}

	public static TChangeEntityPrefabPerformanceUnion FromIChangeSelfEntityPrefabPerformance(IChangeSelfEntityPrefabPerformanceT _ichangeselfentityprefabperformance)
	{
		return new TChangeEntityPrefabPerformanceUnion
		{
			Type = TChangeEntityPrefabPerformance.IChangeSelfEntityPrefabPerformance,
			Value = _ichangeselfentityprefabperformance
		};
	}

	public IChangeTargetEntityPrefabPerformanceT AsIChangeTargetEntityPrefabPerformance()
	{
		return As<IChangeTargetEntityPrefabPerformanceT>();
	}

	public static TChangeEntityPrefabPerformanceUnion FromIChangeTargetEntityPrefabPerformance(IChangeTargetEntityPrefabPerformanceT _ichangetargetentityprefabperformance)
	{
		return new TChangeEntityPrefabPerformanceUnion
		{
			Type = TChangeEntityPrefabPerformance.IChangeTargetEntityPrefabPerformance,
			Value = _ichangetargetentityprefabperformance
		};
	}

	public static int Pack(FlatBufferBuilder builder, TChangeEntityPrefabPerformanceUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TChangeEntityPrefabPerformance.IChangeSelfEntityPrefabPerformance => IChangeSelfEntityPrefabPerformance.Pack(builder, _o.AsIChangeSelfEntityPrefabPerformance()).Value, 
			TChangeEntityPrefabPerformance.IChangeTargetEntityPrefabPerformance => IChangeTargetEntityPrefabPerformance.Pack(builder, _o.AsIChangeTargetEntityPrefabPerformance()).Value, 
			_ => 0, 
		};
	}
}
