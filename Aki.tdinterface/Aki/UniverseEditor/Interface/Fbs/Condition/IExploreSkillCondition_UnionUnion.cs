using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IExploreSkillCondition_UnionUnion
{
	public IExploreSkillCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IExploreSkillCondition_UnionUnion()
	{
		Type = IExploreSkillCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExploreSkillConditionT AsIExploreSkillCondition()
	{
		return As<IExploreSkillConditionT>();
	}

	public static IExploreSkillCondition_UnionUnion FromIExploreSkillCondition(IExploreSkillConditionT _iexploreskillcondition)
	{
		return new IExploreSkillCondition_UnionUnion
		{
			Type = IExploreSkillCondition_Union.IExploreSkillCondition,
			Value = _iexploreskillcondition
		};
	}

	public ICheckPlayerAirBubbleEnabledT AsICheckPlayerAirBubbleEnabled()
	{
		return As<ICheckPlayerAirBubbleEnabledT>();
	}

	public static IExploreSkillCondition_UnionUnion FromICheckPlayerAirBubbleEnabled(ICheckPlayerAirBubbleEnabledT _icheckplayerairbubbleenabled)
	{
		return new IExploreSkillCondition_UnionUnion
		{
			Type = IExploreSkillCondition_Union.ICheckPlayerAirBubbleEnabled,
			Value = _icheckplayerairbubbleenabled
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExploreSkillCondition_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExploreSkillCondition_Union.IExploreSkillCondition => IExploreSkillCondition.Pack(builder, _o.AsIExploreSkillCondition()).Value, 
			IExploreSkillCondition_Union.ICheckPlayerAirBubbleEnabled => ICheckPlayerAirBubbleEnabled.Pack(builder, _o.AsICheckPlayerAirBubbleEnabled()).Value, 
			_ => 0, 
		};
	}
}
