using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMechCondition_UnionUnion
{
	public IMechCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IMechCondition_UnionUnion()
	{
		Type = IMechCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechConditionT AsIMechCondition()
	{
		return As<IMechConditionT>();
	}

	public static IMechCondition_UnionUnion FromIMechCondition(IMechConditionT _imechcondition)
	{
		return new IMechCondition_UnionUnion
		{
			Type = IMechCondition_Union.IMechCondition,
			Value = _imechcondition
		};
	}

	public ICheckPlayerInMechT AsICheckPlayerInMech()
	{
		return As<ICheckPlayerInMechT>();
	}

	public static IMechCondition_UnionUnion FromICheckPlayerInMech(ICheckPlayerInMechT _icheckplayerinmech)
	{
		return new IMechCondition_UnionUnion
		{
			Type = IMechCondition_Union.ICheckPlayerInMech,
			Value = _icheckplayerinmech
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMechCondition_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMechCondition_Union.IMechCondition => IMechCondition.Pack(builder, _o.AsIMechCondition()).Value, 
			IMechCondition_Union.ICheckPlayerInMech => ICheckPlayerInMech.Pack(builder, _o.AsICheckPlayerInMech()).Value, 
			_ => 0, 
		};
	}
}
