using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TInfrActivityBuildStageTypeUnion
{
	public TInfrActivityBuildStageType Type { get; set; }

	public object Value { get; set; }

	public TInfrActivityBuildStageTypeUnion()
	{
		Type = TInfrActivityBuildStageType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInfrActivityInfrastructureStageT AsIInfrActivityInfrastructureStage()
	{
		return As<IInfrActivityInfrastructureStageT>();
	}

	public static TInfrActivityBuildStageTypeUnion FromIInfrActivityInfrastructureStage(IInfrActivityInfrastructureStageT _iinfractivityinfrastructurestage)
	{
		return new TInfrActivityBuildStageTypeUnion
		{
			Type = TInfrActivityBuildStageType.IInfrActivityInfrastructureStage,
			Value = _iinfractivityinfrastructurestage
		};
	}

	public IInfrActivityRoadProcessT AsIInfrActivityRoadProcess()
	{
		return As<IInfrActivityRoadProcessT>();
	}

	public static TInfrActivityBuildStageTypeUnion FromIInfrActivityRoadProcess(IInfrActivityRoadProcessT _iinfractivityroadprocess)
	{
		return new TInfrActivityBuildStageTypeUnion
		{
			Type = TInfrActivityBuildStageType.IInfrActivityRoadProcess,
			Value = _iinfractivityroadprocess
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInfrActivityBuildStageTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInfrActivityBuildStageType.IInfrActivityInfrastructureStage => IInfrActivityInfrastructureStage.Pack(builder, _o.AsIInfrActivityInfrastructureStage()).Value, 
			TInfrActivityBuildStageType.IInfrActivityRoadProcess => IInfrActivityRoadProcess.Pack(builder, _o.AsIInfrActivityRoadProcess()).Value, 
			_ => 0, 
		};
	}
}
