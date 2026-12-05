using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IAreaConflictSelector_UnionUnion
{
	public IAreaConflictSelector_Union Type { get; set; }

	public object Value { get; set; }

	public IAreaConflictSelector_UnionUnion()
	{
		Type = IAreaConflictSelector_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAreaConflictSelectorT AsIAreaConflictSelector()
	{
		return As<IAreaConflictSelectorT>();
	}

	public static IAreaConflictSelector_UnionUnion FromIAreaConflictSelector(IAreaConflictSelectorT _iareaconflictselector)
	{
		return new IAreaConflictSelector_UnionUnion
		{
			Type = IAreaConflictSelector_Union.IAreaConflictSelector,
			Value = _iareaconflictselector
		};
	}

	public IQuestAreaConflictSelectorT AsIQuestAreaConflictSelector()
	{
		return As<IQuestAreaConflictSelectorT>();
	}

	public static IAreaConflictSelector_UnionUnion FromIQuestAreaConflictSelector(IQuestAreaConflictSelectorT _iquestareaconflictselector)
	{
		return new IAreaConflictSelector_UnionUnion
		{
			Type = IAreaConflictSelector_Union.IQuestAreaConflictSelector,
			Value = _iquestareaconflictselector
		};
	}

	public ILevelPlayAreaConflictSelectorT AsILevelPlayAreaConflictSelector()
	{
		return As<ILevelPlayAreaConflictSelectorT>();
	}

	public static IAreaConflictSelector_UnionUnion FromILevelPlayAreaConflictSelector(ILevelPlayAreaConflictSelectorT _ilevelplayareaconflictselector)
	{
		return new IAreaConflictSelector_UnionUnion
		{
			Type = IAreaConflictSelector_Union.ILevelPlayAreaConflictSelector,
			Value = _ilevelplayareaconflictselector
		};
	}

	public ICustomShapeAreaConflictSelectorT AsICustomShapeAreaConflictSelector()
	{
		return As<ICustomShapeAreaConflictSelectorT>();
	}

	public static IAreaConflictSelector_UnionUnion FromICustomShapeAreaConflictSelector(ICustomShapeAreaConflictSelectorT _icustomshapeareaconflictselector)
	{
		return new IAreaConflictSelector_UnionUnion
		{
			Type = IAreaConflictSelector_Union.ICustomShapeAreaConflictSelector,
			Value = _icustomshapeareaconflictselector
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAreaConflictSelector_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAreaConflictSelector_Union.IAreaConflictSelector => IAreaConflictSelector.Pack(builder, _o.AsIAreaConflictSelector()).Value, 
			IAreaConflictSelector_Union.IQuestAreaConflictSelector => IQuestAreaConflictSelector.Pack(builder, _o.AsIQuestAreaConflictSelector()).Value, 
			IAreaConflictSelector_Union.ILevelPlayAreaConflictSelector => ILevelPlayAreaConflictSelector.Pack(builder, _o.AsILevelPlayAreaConflictSelector()).Value, 
			IAreaConflictSelector_Union.ICustomShapeAreaConflictSelector => ICustomShapeAreaConflictSelector.Pack(builder, _o.AsICustomShapeAreaConflictSelector()).Value, 
			_ => 0, 
		};
	}
}
