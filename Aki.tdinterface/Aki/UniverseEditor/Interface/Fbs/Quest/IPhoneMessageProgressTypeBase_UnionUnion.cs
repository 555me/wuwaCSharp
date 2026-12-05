using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhoneMessageProgressTypeBase_UnionUnion
{
	public IPhoneMessageProgressTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPhoneMessageProgressTypeBase_UnionUnion()
	{
		Type = IPhoneMessageProgressTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhoneMessageProgressTypeBaseT AsIPhoneMessageProgressTypeBase()
	{
		return As<IPhoneMessageProgressTypeBaseT>();
	}

	public static IPhoneMessageProgressTypeBase_UnionUnion FromIPhoneMessageProgressTypeBase(IPhoneMessageProgressTypeBaseT _iphonemessageprogresstypebase)
	{
		return new IPhoneMessageProgressTypeBase_UnionUnion
		{
			Type = IPhoneMessageProgressTypeBase_Union.IPhoneMessageProgressTypeBase,
			Value = _iphonemessageprogresstypebase
		};
	}

	public ICompleteMessageQuestConditionT AsICompleteMessageQuestCondition()
	{
		return As<ICompleteMessageQuestConditionT>();
	}

	public static IPhoneMessageProgressTypeBase_UnionUnion FromICompleteMessageQuestCondition(ICompleteMessageQuestConditionT _icompletemessagequestcondition)
	{
		return new IPhoneMessageProgressTypeBase_UnionUnion
		{
			Type = IPhoneMessageProgressTypeBase_Union.ICompleteMessageQuestCondition,
			Value = _icompletemessagequestcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhoneMessageProgressTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhoneMessageProgressTypeBase_Union.IPhoneMessageProgressTypeBase => IPhoneMessageProgressTypeBase.Pack(builder, _o.AsIPhoneMessageProgressTypeBase()).Value, 
			IPhoneMessageProgressTypeBase_Union.ICompleteMessageQuestCondition => ICompleteMessageQuestCondition.Pack(builder, _o.AsICompleteMessageQuestCondition()).Value, 
			_ => 0, 
		};
	}
}
