using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TVisionSystemQuestUnion
{
	public TVisionSystemQuest Type { get; set; }

	public object Value { get; set; }

	public TVisionSystemQuestUnion()
	{
		Type = TVisionSystemQuest.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisionSystemQuestDoIdentifyT AsIVisionSystemQuestDoIdentify()
	{
		return As<IVisionSystemQuestDoIdentifyT>();
	}

	public static TVisionSystemQuestUnion FromIVisionSystemQuestDoIdentify(IVisionSystemQuestDoIdentifyT _ivisionsystemquestdoidentify)
	{
		return new TVisionSystemQuestUnion
		{
			Type = TVisionSystemQuest.IVisionSystemQuestDoIdentify,
			Value = _ivisionsystemquestdoidentify
		};
	}

	public IVisionSystemQuestSetActivatedT AsIVisionSystemQuestSetActivated()
	{
		return As<IVisionSystemQuestSetActivatedT>();
	}

	public static TVisionSystemQuestUnion FromIVisionSystemQuestSetActivated(IVisionSystemQuestSetActivatedT _ivisionsystemquestsetactivated)
	{
		return new TVisionSystemQuestUnion
		{
			Type = TVisionSystemQuest.IVisionSystemQuestSetActivated,
			Value = _ivisionsystemquestsetactivated
		};
	}

	public IVisionSystemQuestTargetLevelT AsIVisionSystemQuestTargetLevel()
	{
		return As<IVisionSystemQuestTargetLevelT>();
	}

	public static TVisionSystemQuestUnion FromIVisionSystemQuestTargetLevel(IVisionSystemQuestTargetLevelT _ivisionsystemquesttargetlevel)
	{
		return new TVisionSystemQuestUnion
		{
			Type = TVisionSystemQuest.IVisionSystemQuestTargetLevel,
			Value = _ivisionsystemquesttargetlevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisionSystemQuestUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisionSystemQuest.IVisionSystemQuestDoIdentify => IVisionSystemQuestDoIdentify.Pack(builder, _o.AsIVisionSystemQuestDoIdentify()).Value, 
			TVisionSystemQuest.IVisionSystemQuestSetActivated => IVisionSystemQuestSetActivated.Pack(builder, _o.AsIVisionSystemQuestSetActivated()).Value, 
			TVisionSystemQuest.IVisionSystemQuestTargetLevel => IVisionSystemQuestTargetLevel.Pack(builder, _o.AsIVisionSystemQuestTargetLevel()).Value, 
			_ => 0, 
		};
	}
}
