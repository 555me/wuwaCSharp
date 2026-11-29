using Aki.Config;

public interface IDynamicConditionSwitch
{
	void Init(CharacterActorComponent actor, EntityAudioConfig config);

	void Do(CharacterActorComponent actor);

	void Clear();
}
