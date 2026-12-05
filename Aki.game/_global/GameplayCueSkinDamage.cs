using System;

public class GameplayCueSkinDamage : GameplayCueBase
{
	protected override void OnCreate()
	{
		WorldEntity? entity = EntityHandle.Entity;
		CharacterSkinDamageComponent characterSkinDamageComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkinDamageComponent>() : null);
		if (characterSkinDamageComponent != null)
		{
			characterSkinDamageComponent.CuePath = GetPath();
			characterSkinDamageComponent.ApplySkinDamage(force: characterSkinDamageComponent.IsCueIgnoreEnableSetting = IsIgnoreEnableSetting(), damagePath: characterSkinDamageComponent.CuePath, message: "GameplayCueSkinDamage生成", pairs: default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnDestroy()
	{
		WorldEntity? entity = EntityHandle.Entity;
		((entity != null) ? ((Entity)entity).GetComponent<CharacterSkinDamageComponent>() : null)?.ResetCueSkinDamage();
	}

	protected bool IsIgnoreEnableSetting()
	{
		if (CueConfig.ParametersLength > 0 && CueConfig.Parameters(0) == "1")
		{
			return true;
		}
		return false;
	}
}
