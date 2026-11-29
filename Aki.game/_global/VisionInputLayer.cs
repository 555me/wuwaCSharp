using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class VisionInputLayer : InputLayer
{
	private CharacterVisionComponent? VisionComp;

	private CharacterAbilityComponent? AbilityComp;

	public void Init(EntityHandle entityHandle)
	{
		WorldEntity? entity = entityHandle.Entity;
		VisionComp = ((entity != null) ? ((Entity)entity).GetComponent<CharacterVisionComponent>() : null);
		WorldEntity? entity2 = entityHandle.Entity;
		AbilityComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterAbilityComponent>() : null);
	}

	public override void Clear()
	{
		VisionComp = null;
		AbilityComp = null;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Vision;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		switch (action)
		{
		case 4:
			AbilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["幻象.Common.输入.声骸技能攻击按下"]).Value);
			if (VisionComp.HandlePress(action, time))
			{
				return InputLayer.GetSwallowCommand();
			}
			break;
		case 9:
			AbilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["幻象.Common.输入.声骸技能按下"]).Value);
			if (VisionComp.HandlePress(action, time))
			{
				return InputLayer.GetSwallowCommand();
			}
			break;
		}
		return null;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((byte)action == 9)
		{
			AbilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["幻象.Common.输入.声骸技能抬起"]).Value);
		}
		return null;
	}
}
