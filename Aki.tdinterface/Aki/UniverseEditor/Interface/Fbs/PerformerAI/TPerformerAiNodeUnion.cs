using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class TPerformerAiNodeUnion
{
	public TPerformerAiNode Type { get; set; }

	public object Value { get; set; }

	public TPerformerAiNodeUnion()
	{
		Type = TPerformerAiNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiProbabilityT AsIPerformerAiProbability()
	{
		return As<IPerformerAiProbabilityT>();
	}

	public static TPerformerAiNodeUnion FromIPerformerAiProbability(IPerformerAiProbabilityT _iperformeraiprobability)
	{
		return new TPerformerAiNodeUnion
		{
			Type = TPerformerAiNode.IPerformerAiProbability,
			Value = _iperformeraiprobability
		};
	}

	public IPerformerAiSelectorT AsIPerformerAiSelector()
	{
		return As<IPerformerAiSelectorT>();
	}

	public static TPerformerAiNodeUnion FromIPerformerAiSelector(IPerformerAiSelectorT _iperformeraiselector)
	{
		return new TPerformerAiNodeUnion
		{
			Type = TPerformerAiNode.IPerformerAiSelector,
			Value = _iperformeraiselector
		};
	}

	public IPerformerAiSequenceT AsIPerformerAiSequence()
	{
		return As<IPerformerAiSequenceT>();
	}

	public static TPerformerAiNodeUnion FromIPerformerAiSequence(IPerformerAiSequenceT _iperformeraisequence)
	{
		return new TPerformerAiNodeUnion
		{
			Type = TPerformerAiNode.IPerformerAiSequence,
			Value = _iperformeraisequence
		};
	}

	public IPerformerAiStartT AsIPerformerAiStart()
	{
		return As<IPerformerAiStartT>();
	}

	public static TPerformerAiNodeUnion FromIPerformerAiStart(IPerformerAiStartT _iperformeraistart)
	{
		return new TPerformerAiNodeUnion
		{
			Type = TPerformerAiNode.IPerformerAiStart,
			Value = _iperformeraistart
		};
	}

	public IPerformerAiTaskT AsIPerformerAiTask()
	{
		return As<IPerformerAiTaskT>();
	}

	public static TPerformerAiNodeUnion FromIPerformerAiTask(IPerformerAiTaskT _iperformeraitask)
	{
		return new TPerformerAiNodeUnion
		{
			Type = TPerformerAiNode.IPerformerAiTask,
			Value = _iperformeraitask
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPerformerAiNodeUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPerformerAiNode.IPerformerAiProbability => IPerformerAiProbability.Pack(builder, _o.AsIPerformerAiProbability()).Value, 
			TPerformerAiNode.IPerformerAiSelector => IPerformerAiSelector.Pack(builder, _o.AsIPerformerAiSelector()).Value, 
			TPerformerAiNode.IPerformerAiSequence => IPerformerAiSequence.Pack(builder, _o.AsIPerformerAiSequence()).Value, 
			TPerformerAiNode.IPerformerAiStart => IPerformerAiStart.Pack(builder, _o.AsIPerformerAiStart()).Value, 
			TPerformerAiNode.IPerformerAiTask => IPerformerAiTask.Pack(builder, _o.AsIPerformerAiTask()).Value, 
			_ => 0, 
		};
	}
}
