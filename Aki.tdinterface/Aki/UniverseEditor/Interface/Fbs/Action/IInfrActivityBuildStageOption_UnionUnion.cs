using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrActivityBuildStageOption_UnionUnion
{
	public IInfrActivityBuildStageOption_Union Type { get; set; }

	public object Value { get; set; }

	public IInfrActivityBuildStageOption_UnionUnion()
	{
		Type = IInfrActivityBuildStageOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInfrActivityBuildStageOptionT AsIInfrActivityBuildStageOption()
	{
		return As<IInfrActivityBuildStageOptionT>();
	}

	public static IInfrActivityBuildStageOption_UnionUnion FromIInfrActivityBuildStageOption(IInfrActivityBuildStageOptionT _iinfractivitybuildstageoption)
	{
		return new IInfrActivityBuildStageOption_UnionUnion
		{
			Type = IInfrActivityBuildStageOption_Union.IInfrActivityBuildStageOption,
			Value = _iinfractivitybuildstageoption
		};
	}

	public IInfrActivityInfrastructureStageT AsIInfrActivityInfrastructureStage()
	{
		return As<IInfrActivityInfrastructureStageT>();
	}

	public static IInfrActivityBuildStageOption_UnionUnion FromIInfrActivityInfrastructureStage(IInfrActivityInfrastructureStageT _iinfractivityinfrastructurestage)
	{
		return new IInfrActivityBuildStageOption_UnionUnion
		{
			Type = IInfrActivityBuildStageOption_Union.IInfrActivityInfrastructureStage,
			Value = _iinfractivityinfrastructurestage
		};
	}

	public IInfrActivityRoadProcessT AsIInfrActivityRoadProcess()
	{
		return As<IInfrActivityRoadProcessT>();
	}

	public static IInfrActivityBuildStageOption_UnionUnion FromIInfrActivityRoadProcess(IInfrActivityRoadProcessT _iinfractivityroadprocess)
	{
		return new IInfrActivityBuildStageOption_UnionUnion
		{
			Type = IInfrActivityBuildStageOption_Union.IInfrActivityRoadProcess,
			Value = _iinfractivityroadprocess
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInfrActivityBuildStageOption_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInfrActivityBuildStageOption_Union.IInfrActivityBuildStageOption => IInfrActivityBuildStageOption.Pack(builder, _o.AsIInfrActivityBuildStageOption()).Value, 
			IInfrActivityBuildStageOption_Union.IInfrActivityInfrastructureStage => IInfrActivityInfrastructureStage.Pack(builder, _o.AsIInfrActivityInfrastructureStage()).Value, 
			IInfrActivityBuildStageOption_Union.IInfrActivityRoadProcess => IInfrActivityRoadProcess.Pack(builder, _o.AsIInfrActivityRoadProcess()).Value, 
			_ => 0, 
		};
	}
}
