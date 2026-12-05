using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiNodeBase_UnionUnion
{
	public IPerformerAiNodeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPerformerAiNodeBase_UnionUnion()
	{
		Type = IPerformerAiNodeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiNodeBaseT AsIPerformerAiNodeBase()
	{
		return As<IPerformerAiNodeBaseT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiNodeBase(IPerformerAiNodeBaseT _iperformerainodebase)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiNodeBase,
			Value = _iperformerainodebase
		};
	}

	public IPerformerAiStartT AsIPerformerAiStart()
	{
		return As<IPerformerAiStartT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiStart(IPerformerAiStartT _iperformeraistart)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiStart,
			Value = _iperformeraistart
		};
	}

	public IPerformerAiSequenceT AsIPerformerAiSequence()
	{
		return As<IPerformerAiSequenceT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiSequence(IPerformerAiSequenceT _iperformeraisequence)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiSequence,
			Value = _iperformeraisequence
		};
	}

	public IPerformerAiSelectorT AsIPerformerAiSelector()
	{
		return As<IPerformerAiSelectorT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiSelector(IPerformerAiSelectorT _iperformeraiselector)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiSelector,
			Value = _iperformeraiselector
		};
	}

	public IPerformerAiTaskT AsIPerformerAiTask()
	{
		return As<IPerformerAiTaskT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiTask(IPerformerAiTaskT _iperformeraitask)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiTask,
			Value = _iperformeraitask
		};
	}

	public IPerformerAiProbabilityT AsIPerformerAiProbability()
	{
		return As<IPerformerAiProbabilityT>();
	}

	public static IPerformerAiNodeBase_UnionUnion FromIPerformerAiProbability(IPerformerAiProbabilityT _iperformeraiprobability)
	{
		return new IPerformerAiNodeBase_UnionUnion
		{
			Type = IPerformerAiNodeBase_Union.IPerformerAiProbability,
			Value = _iperformeraiprobability
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPerformerAiNodeBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPerformerAiNodeBase_Union.IPerformerAiNodeBase => IPerformerAiNodeBase.Pack(builder, _o.AsIPerformerAiNodeBase()).Value, 
			IPerformerAiNodeBase_Union.IPerformerAiStart => IPerformerAiStart.Pack(builder, _o.AsIPerformerAiStart()).Value, 
			IPerformerAiNodeBase_Union.IPerformerAiSequence => IPerformerAiSequence.Pack(builder, _o.AsIPerformerAiSequence()).Value, 
			IPerformerAiNodeBase_Union.IPerformerAiSelector => IPerformerAiSelector.Pack(builder, _o.AsIPerformerAiSelector()).Value, 
			IPerformerAiNodeBase_Union.IPerformerAiTask => IPerformerAiTask.Pack(builder, _o.AsIPerformerAiTask()).Value, 
			IPerformerAiNodeBase_Union.IPerformerAiProbability => IPerformerAiProbability.Pack(builder, _o.AsIPerformerAiProbability()).Value, 
			_ => 0, 
		};
	}
}
