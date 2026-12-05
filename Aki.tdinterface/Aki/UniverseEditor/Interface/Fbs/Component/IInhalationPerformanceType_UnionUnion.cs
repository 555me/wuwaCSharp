using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhalationPerformanceType_UnionUnion
{
	public IInhalationPerformanceType_Union Type { get; set; }

	public object Value { get; set; }

	public IInhalationPerformanceType_UnionUnion()
	{
		Type = IInhalationPerformanceType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInhalationPerformanceTypeT AsIInhalationPerformanceType()
	{
		return As<IInhalationPerformanceTypeT>();
	}

	public static IInhalationPerformanceType_UnionUnion FromIInhalationPerformanceType(IInhalationPerformanceTypeT _iinhalationperformancetype)
	{
		return new IInhalationPerformanceType_UnionUnion
		{
			Type = IInhalationPerformanceType_Union.IInhalationPerformanceType,
			Value = _iinhalationperformancetype
		};
	}

	public IRoleInhalationT AsIRoleInhalation()
	{
		return As<IRoleInhalationT>();
	}

	public static IInhalationPerformanceType_UnionUnion FromIRoleInhalation(IRoleInhalationT _iroleinhalation)
	{
		return new IInhalationPerformanceType_UnionUnion
		{
			Type = IInhalationPerformanceType_Union.IRoleInhalation,
			Value = _iroleinhalation
		};
	}

	public ISceneItemInhalationT AsISceneItemInhalation()
	{
		return As<ISceneItemInhalationT>();
	}

	public static IInhalationPerformanceType_UnionUnion FromISceneItemInhalation(ISceneItemInhalationT _isceneiteminhalation)
	{
		return new IInhalationPerformanceType_UnionUnion
		{
			Type = IInhalationPerformanceType_Union.ISceneItemInhalation,
			Value = _isceneiteminhalation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInhalationPerformanceType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInhalationPerformanceType_Union.IInhalationPerformanceType => IInhalationPerformanceType.Pack(builder, _o.AsIInhalationPerformanceType()).Value, 
			IInhalationPerformanceType_Union.IRoleInhalation => IRoleInhalation.Pack(builder, _o.AsIRoleInhalation()).Value, 
			IInhalationPerformanceType_Union.ISceneItemInhalation => ISceneItemInhalation.Pack(builder, _o.AsISceneItemInhalation()).Value, 
			_ => 0, 
		};
	}
}
