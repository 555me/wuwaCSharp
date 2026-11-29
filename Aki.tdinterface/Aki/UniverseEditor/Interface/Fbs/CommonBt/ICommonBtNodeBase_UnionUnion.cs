using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtNodeBase_UnionUnion
{
	public ICommonBtNodeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonBtNodeBase_UnionUnion()
	{
		Type = ICommonBtNodeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtNodeBaseT AsICommonBtNodeBase()
	{
		return As<ICommonBtNodeBaseT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtNodeBase(ICommonBtNodeBaseT _icommonbtnodebase)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtNodeBase,
			Value = _icommonbtnodebase
		};
	}

	public ICommonBtStartT AsICommonBtStart()
	{
		return As<ICommonBtStartT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtStart(ICommonBtStartT _icommonbtstart)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtStart,
			Value = _icommonbtstart
		};
	}

	public ICommonBtSequenceT AsICommonBtSequence()
	{
		return As<ICommonBtSequenceT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtSequence(ICommonBtSequenceT _icommonbtsequence)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtSequence,
			Value = _icommonbtsequence
		};
	}

	public ICommonBtSelectorT AsICommonBtSelector()
	{
		return As<ICommonBtSelectorT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtSelector(ICommonBtSelectorT _icommonbtselector)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtSelector,
			Value = _icommonbtselector
		};
	}

	public ICommonBtTaskT AsICommonBtTask()
	{
		return As<ICommonBtTaskT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtTask(ICommonBtTaskT _icommonbttask)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtTask,
			Value = _icommonbttask
		};
	}

	public ICommonBtProbabilityT AsICommonBtProbability()
	{
		return As<ICommonBtProbabilityT>();
	}

	public static ICommonBtNodeBase_UnionUnion FromICommonBtProbability(ICommonBtProbabilityT _icommonbtprobability)
	{
		return new ICommonBtNodeBase_UnionUnion
		{
			Type = ICommonBtNodeBase_Union.ICommonBtProbability,
			Value = _icommonbtprobability
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonBtNodeBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonBtNodeBase_Union.ICommonBtNodeBase => ICommonBtNodeBase.Pack(builder, _o.AsICommonBtNodeBase()).Value, 
			ICommonBtNodeBase_Union.ICommonBtStart => ICommonBtStart.Pack(builder, _o.AsICommonBtStart()).Value, 
			ICommonBtNodeBase_Union.ICommonBtSequence => ICommonBtSequence.Pack(builder, _o.AsICommonBtSequence()).Value, 
			ICommonBtNodeBase_Union.ICommonBtSelector => ICommonBtSelector.Pack(builder, _o.AsICommonBtSelector()).Value, 
			ICommonBtNodeBase_Union.ICommonBtTask => ICommonBtTask.Pack(builder, _o.AsICommonBtTask()).Value, 
			ICommonBtNodeBase_Union.ICommonBtProbability => ICommonBtProbability.Pack(builder, _o.AsICommonBtProbability()).Value, 
			_ => 0, 
		};
	}
}
