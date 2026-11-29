using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class TCommonBtNodeUnion
{
	public TCommonBtNode Type { get; set; }

	public object Value { get; set; }

	public TCommonBtNodeUnion()
	{
		Type = TCommonBtNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtProbabilityT AsICommonBtProbability()
	{
		return As<ICommonBtProbabilityT>();
	}

	public static TCommonBtNodeUnion FromICommonBtProbability(ICommonBtProbabilityT _icommonbtprobability)
	{
		return new TCommonBtNodeUnion
		{
			Type = TCommonBtNode.ICommonBtProbability,
			Value = _icommonbtprobability
		};
	}

	public ICommonBtSelectorT AsICommonBtSelector()
	{
		return As<ICommonBtSelectorT>();
	}

	public static TCommonBtNodeUnion FromICommonBtSelector(ICommonBtSelectorT _icommonbtselector)
	{
		return new TCommonBtNodeUnion
		{
			Type = TCommonBtNode.ICommonBtSelector,
			Value = _icommonbtselector
		};
	}

	public ICommonBtSequenceT AsICommonBtSequence()
	{
		return As<ICommonBtSequenceT>();
	}

	public static TCommonBtNodeUnion FromICommonBtSequence(ICommonBtSequenceT _icommonbtsequence)
	{
		return new TCommonBtNodeUnion
		{
			Type = TCommonBtNode.ICommonBtSequence,
			Value = _icommonbtsequence
		};
	}

	public ICommonBtStartT AsICommonBtStart()
	{
		return As<ICommonBtStartT>();
	}

	public static TCommonBtNodeUnion FromICommonBtStart(ICommonBtStartT _icommonbtstart)
	{
		return new TCommonBtNodeUnion
		{
			Type = TCommonBtNode.ICommonBtStart,
			Value = _icommonbtstart
		};
	}

	public ICommonBtTaskT AsICommonBtTask()
	{
		return As<ICommonBtTaskT>();
	}

	public static TCommonBtNodeUnion FromICommonBtTask(ICommonBtTaskT _icommonbttask)
	{
		return new TCommonBtNodeUnion
		{
			Type = TCommonBtNode.ICommonBtTask,
			Value = _icommonbttask
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonBtNodeUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonBtNode.ICommonBtProbability => ICommonBtProbability.Pack(builder, _o.AsICommonBtProbability()).Value, 
			TCommonBtNode.ICommonBtSelector => ICommonBtSelector.Pack(builder, _o.AsICommonBtSelector()).Value, 
			TCommonBtNode.ICommonBtSequence => ICommonBtSequence.Pack(builder, _o.AsICommonBtSequence()).Value, 
			TCommonBtNode.ICommonBtStart => ICommonBtStart.Pack(builder, _o.AsICommonBtStart()).Value, 
			TCommonBtNode.ICommonBtTask => ICommonBtTask.Pack(builder, _o.AsICommonBtTask()).Value, 
			_ => 0, 
		};
	}
}
