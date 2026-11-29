using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInhalationPerformanceUnion
{
	public TInhalationPerformance Type { get; set; }

	public object Value { get; set; }

	public TInhalationPerformanceUnion()
	{
		Type = TInhalationPerformance.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleInhalationT AsIRoleInhalation()
	{
		return As<IRoleInhalationT>();
	}

	public static TInhalationPerformanceUnion FromIRoleInhalation(IRoleInhalationT _iroleinhalation)
	{
		return new TInhalationPerformanceUnion
		{
			Type = TInhalationPerformance.IRoleInhalation,
			Value = _iroleinhalation
		};
	}

	public ISceneItemInhalationT AsISceneItemInhalation()
	{
		return As<ISceneItemInhalationT>();
	}

	public static TInhalationPerformanceUnion FromISceneItemInhalation(ISceneItemInhalationT _isceneiteminhalation)
	{
		return new TInhalationPerformanceUnion
		{
			Type = TInhalationPerformance.ISceneItemInhalation,
			Value = _isceneiteminhalation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInhalationPerformanceUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInhalationPerformance.IRoleInhalation => IRoleInhalation.Pack(builder, _o.AsIRoleInhalation()).Value, 
			TInhalationPerformance.ISceneItemInhalation => ISceneItemInhalation.Pack(builder, _o.AsISceneItemInhalation()).Value, 
			_ => 0, 
		};
	}
}
