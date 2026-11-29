using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapLifeEventTriggerLevelPlayParam : IMapSceneGameplayUnlockData
{
	public EMarkRelativeType RelativeType;

	public int RelativeSubType;

	int IMapSceneGameplayUnlockData.RelativeType
	{
		get
		{
			return (int)RelativeType;
		}
		set
		{
			RelativeType = (EMarkRelativeType)value;
		}
	}

	int IMapSceneGameplayUnlockData.RelativeSubType
	{
		get
		{
			return RelativeSubType;
		}
		set
		{
			RelativeSubType = value;
		}
	}
}
