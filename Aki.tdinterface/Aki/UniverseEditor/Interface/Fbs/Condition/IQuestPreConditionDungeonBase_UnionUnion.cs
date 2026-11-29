using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IQuestPreConditionDungeonBase_UnionUnion
{
	public IQuestPreConditionDungeonBase_Union Type { get; set; }

	public object Value { get; set; }

	public IQuestPreConditionDungeonBase_UnionUnion()
	{
		Type = IQuestPreConditionDungeonBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestPreConditionDungeonBaseT AsIQuestPreConditionDungeonBase()
	{
		return As<IQuestPreConditionDungeonBaseT>();
	}

	public static IQuestPreConditionDungeonBase_UnionUnion FromIQuestPreConditionDungeonBase(IQuestPreConditionDungeonBaseT _iquestpreconditiondungeonbase)
	{
		return new IQuestPreConditionDungeonBase_UnionUnion
		{
			Type = IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonBase,
			Value = _iquestpreconditiondungeonbase
		};
	}

	public IQuestPreConditionDungeonIdT AsIQuestPreConditionDungeonId()
	{
		return As<IQuestPreConditionDungeonIdT>();
	}

	public static IQuestPreConditionDungeonBase_UnionUnion FromIQuestPreConditionDungeonId(IQuestPreConditionDungeonIdT _iquestpreconditiondungeonid)
	{
		return new IQuestPreConditionDungeonBase_UnionUnion
		{
			Type = IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonId,
			Value = _iquestpreconditiondungeonid
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQuestPreConditionDungeonBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonBase => IQuestPreConditionDungeonBase.Pack(builder, _o.AsIQuestPreConditionDungeonBase()).Value, 
			IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonId => IQuestPreConditionDungeonId.Pack(builder, _o.AsIQuestPreConditionDungeonId()).Value, 
			_ => 0, 
		};
	}
}
