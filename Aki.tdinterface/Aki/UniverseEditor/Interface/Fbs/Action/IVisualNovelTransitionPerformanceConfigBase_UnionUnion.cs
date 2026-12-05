using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionPerformanceConfigBase_UnionUnion
{
	public IVisualNovelTransitionPerformanceConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelTransitionPerformanceConfigBase_UnionUnion()
	{
		Type = IVisualNovelTransitionPerformanceConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelTransitionPerformanceConfigBaseT AsIVisualNovelTransitionPerformanceConfigBase()
	{
		return As<IVisualNovelTransitionPerformanceConfigBaseT>();
	}

	public static IVisualNovelTransitionPerformanceConfigBase_UnionUnion FromIVisualNovelTransitionPerformanceConfigBase(IVisualNovelTransitionPerformanceConfigBaseT _ivisualnoveltransitionperformanceconfigbase)
	{
		return new IVisualNovelTransitionPerformanceConfigBase_UnionUnion
		{
			Type = IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceConfigBase,
			Value = _ivisualnoveltransitionperformanceconfigbase
		};
	}

	public IVisualNovelTransitionPerformanceSolarSchoolT AsIVisualNovelTransitionPerformanceSolarSchool()
	{
		return As<IVisualNovelTransitionPerformanceSolarSchoolT>();
	}

	public static IVisualNovelTransitionPerformanceConfigBase_UnionUnion FromIVisualNovelTransitionPerformanceSolarSchool(IVisualNovelTransitionPerformanceSolarSchoolT _ivisualnoveltransitionperformancesolarschool)
	{
		return new IVisualNovelTransitionPerformanceConfigBase_UnionUnion
		{
			Type = IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceSolarSchool,
			Value = _ivisualnoveltransitionperformancesolarschool
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelTransitionPerformanceConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceConfigBase => IVisualNovelTransitionPerformanceConfigBase.Pack(builder, _o.AsIVisualNovelTransitionPerformanceConfigBase()).Value, 
			IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceSolarSchool => IVisualNovelTransitionPerformanceSolarSchool.Pack(builder, _o.AsIVisualNovelTransitionPerformanceSolarSchool()).Value, 
			_ => 0, 
		};
	}
}
