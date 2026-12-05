using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestBase_UnionUnion
{
	public IVisionSystemQuestBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisionSystemQuestBase_UnionUnion()
	{
		Type = IVisionSystemQuestBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisionSystemQuestBaseT AsIVisionSystemQuestBase()
	{
		return As<IVisionSystemQuestBaseT>();
	}

	public static IVisionSystemQuestBase_UnionUnion FromIVisionSystemQuestBase(IVisionSystemQuestBaseT _ivisionsystemquestbase)
	{
		return new IVisionSystemQuestBase_UnionUnion
		{
			Type = IVisionSystemQuestBase_Union.IVisionSystemQuestBase,
			Value = _ivisionsystemquestbase
		};
	}

	public IVisionSystemQuestTargetLevelT AsIVisionSystemQuestTargetLevel()
	{
		return As<IVisionSystemQuestTargetLevelT>();
	}

	public static IVisionSystemQuestBase_UnionUnion FromIVisionSystemQuestTargetLevel(IVisionSystemQuestTargetLevelT _ivisionsystemquesttargetlevel)
	{
		return new IVisionSystemQuestBase_UnionUnion
		{
			Type = IVisionSystemQuestBase_Union.IVisionSystemQuestTargetLevel,
			Value = _ivisionsystemquesttargetlevel
		};
	}

	public IVisionSystemQuestSetActivatedT AsIVisionSystemQuestSetActivated()
	{
		return As<IVisionSystemQuestSetActivatedT>();
	}

	public static IVisionSystemQuestBase_UnionUnion FromIVisionSystemQuestSetActivated(IVisionSystemQuestSetActivatedT _ivisionsystemquestsetactivated)
	{
		return new IVisionSystemQuestBase_UnionUnion
		{
			Type = IVisionSystemQuestBase_Union.IVisionSystemQuestSetActivated,
			Value = _ivisionsystemquestsetactivated
		};
	}

	public IVisionSystemQuestDoIdentifyT AsIVisionSystemQuestDoIdentify()
	{
		return As<IVisionSystemQuestDoIdentifyT>();
	}

	public static IVisionSystemQuestBase_UnionUnion FromIVisionSystemQuestDoIdentify(IVisionSystemQuestDoIdentifyT _ivisionsystemquestdoidentify)
	{
		return new IVisionSystemQuestBase_UnionUnion
		{
			Type = IVisionSystemQuestBase_Union.IVisionSystemQuestDoIdentify,
			Value = _ivisionsystemquestdoidentify
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisionSystemQuestBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisionSystemQuestBase_Union.IVisionSystemQuestBase => IVisionSystemQuestBase.Pack(builder, _o.AsIVisionSystemQuestBase()).Value, 
			IVisionSystemQuestBase_Union.IVisionSystemQuestTargetLevel => IVisionSystemQuestTargetLevel.Pack(builder, _o.AsIVisionSystemQuestTargetLevel()).Value, 
			IVisionSystemQuestBase_Union.IVisionSystemQuestSetActivated => IVisionSystemQuestSetActivated.Pack(builder, _o.AsIVisionSystemQuestSetActivated()).Value, 
			IVisionSystemQuestBase_Union.IVisionSystemQuestDoIdentify => IVisionSystemQuestDoIdentify.Pack(builder, _o.AsIVisionSystemQuestDoIdentify()).Value, 
			_ => 0, 
		};
	}
}
