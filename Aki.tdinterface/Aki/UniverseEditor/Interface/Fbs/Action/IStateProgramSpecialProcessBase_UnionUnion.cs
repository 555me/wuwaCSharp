using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStateProgramSpecialProcessBase_UnionUnion
{
	public IStateProgramSpecialProcessBase_Union Type { get; set; }

	public object Value { get; set; }

	public IStateProgramSpecialProcessBase_UnionUnion()
	{
		Type = IStateProgramSpecialProcessBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStateProgramSpecialProcessBaseT AsIStateProgramSpecialProcessBase()
	{
		return As<IStateProgramSpecialProcessBaseT>();
	}

	public static IStateProgramSpecialProcessBase_UnionUnion FromIStateProgramSpecialProcessBase(IStateProgramSpecialProcessBaseT _istateprogramspecialprocessbase)
	{
		return new IStateProgramSpecialProcessBase_UnionUnion
		{
			Type = IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessBase,
			Value = _istateprogramspecialprocessbase
		};
	}

	public IStateProgramSpecialProcessChangeTeamOptimizationT AsIStateProgramSpecialProcessChangeTeamOptimization()
	{
		return As<IStateProgramSpecialProcessChangeTeamOptimizationT>();
	}

	public static IStateProgramSpecialProcessBase_UnionUnion FromIStateProgramSpecialProcessChangeTeamOptimization(IStateProgramSpecialProcessChangeTeamOptimizationT _istateprogramspecialprocesschangeteamoptimization)
	{
		return new IStateProgramSpecialProcessBase_UnionUnion
		{
			Type = IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessChangeTeamOptimization,
			Value = _istateprogramspecialprocesschangeteamoptimization
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStateProgramSpecialProcessBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessBase => IStateProgramSpecialProcessBase.Pack(builder, _o.AsIStateProgramSpecialProcessBase()).Value, 
			IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessChangeTeamOptimization => IStateProgramSpecialProcessChangeTeamOptimization.Pack(builder, _o.AsIStateProgramSpecialProcessChangeTeamOptimization()).Value, 
			_ => 0, 
		};
	}
}
