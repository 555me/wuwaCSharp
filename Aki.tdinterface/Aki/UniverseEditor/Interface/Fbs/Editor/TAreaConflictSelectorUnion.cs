using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TAreaConflictSelectorUnion
{
	public TAreaConflictSelector Type { get; set; }

	public object Value { get; set; }

	public TAreaConflictSelectorUnion()
	{
		Type = TAreaConflictSelector.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomShapeAreaConflictSelectorT AsICustomShapeAreaConflictSelector()
	{
		return As<ICustomShapeAreaConflictSelectorT>();
	}

	public static TAreaConflictSelectorUnion FromICustomShapeAreaConflictSelector(ICustomShapeAreaConflictSelectorT _icustomshapeareaconflictselector)
	{
		return new TAreaConflictSelectorUnion
		{
			Type = TAreaConflictSelector.ICustomShapeAreaConflictSelector,
			Value = _icustomshapeareaconflictselector
		};
	}

	public ILevelPlayAreaConflictSelectorT AsILevelPlayAreaConflictSelector()
	{
		return As<ILevelPlayAreaConflictSelectorT>();
	}

	public static TAreaConflictSelectorUnion FromILevelPlayAreaConflictSelector(ILevelPlayAreaConflictSelectorT _ilevelplayareaconflictselector)
	{
		return new TAreaConflictSelectorUnion
		{
			Type = TAreaConflictSelector.ILevelPlayAreaConflictSelector,
			Value = _ilevelplayareaconflictselector
		};
	}

	public IQuestAreaConflictSelectorT AsIQuestAreaConflictSelector()
	{
		return As<IQuestAreaConflictSelectorT>();
	}

	public static TAreaConflictSelectorUnion FromIQuestAreaConflictSelector(IQuestAreaConflictSelectorT _iquestareaconflictselector)
	{
		return new TAreaConflictSelectorUnion
		{
			Type = TAreaConflictSelector.IQuestAreaConflictSelector,
			Value = _iquestareaconflictselector
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAreaConflictSelectorUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAreaConflictSelector.ICustomShapeAreaConflictSelector => ICustomShapeAreaConflictSelector.Pack(builder, _o.AsICustomShapeAreaConflictSelector()).Value, 
			TAreaConflictSelector.ILevelPlayAreaConflictSelector => ILevelPlayAreaConflictSelector.Pack(builder, _o.AsILevelPlayAreaConflictSelector()).Value, 
			TAreaConflictSelector.IQuestAreaConflictSelector => IQuestAreaConflictSelector.Pack(builder, _o.AsIQuestAreaConflictSelector()).Value, 
			_ => 0, 
		};
	}
}
