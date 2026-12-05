using CSharpScript.Game.Render.Effect.ScreenEffectSystem;

public class GameplayCueCameraEffect : GameplayCueBase
{
	private int HandleId;

	protected override void OnCreate()
	{
		if (!string.IsNullOrEmpty(CueConfig.Path) && ((Entity)EntityHandle.Entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy && CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(EntityHandle))
		{
			if (HandleId != 0)
			{
				ScreenEffectModel.Instance.EndScreenEffect(HandleId);
			}
			HandleId = ScreenEffectModel.Instance.PlayScreenEffect(CueConfig.Path);
		}
	}

	protected override void OnDestroy()
	{
		if (HandleId != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(HandleId);
			HandleId = 0;
		}
	}

	public override void OnEnable()
	{
		OnCreate();
	}

	public override void OnDisable()
	{
		OnDestroy();
	}
}
