using System;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class GameplayCueHitEffect : GameplayCueBase
{
	private int HandleId;

	private bool IsReplaced;

	protected override void OnCreate()
	{
		if (string.IsNullOrEmpty(CueConfig.Path))
		{
			return;
		}
		HandleId = ResourceSystem.Instance.LoadAsync<BP_ReplaceHitEffect_C>(CueConfig.Path, (Action<BP_ReplaceHitEffect_C, string>)((BP_ReplaceHitEffect_C? res, string _) =>
		{
			HandleId = 0;
			if (ReplaceHitEffect(res))
			{
				IsReplaced = true;
			}
		}), 100, "js_undefined");
	}

	protected override void OnDestroy()
	{
		if (HandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = 0;
		}
		if (IsReplaced)
		{
			IsReplaced = false;
			RemoveHitEffectReplaced();
		}
	}

	private bool ReplaceHitEffect(BP_ReplaceHitEffect_C? dataAsset)
	{
		if (dataAsset == null)
		{
			return false;
		}
		if (!EntityHandle.Valid)
		{
			return false;
		}
		return ((Entity)EntityHandle.Entity).GetComponent<CharacterHitComponent>()?.ReplaceHitEffect(dataAsset) ?? false;
	}

	private void RemoveHitEffectReplaced()
	{
		if (EntityHandle.Valid)
		{
			((Entity)EntityHandle.Entity).GetComponent<CharacterHitComponent>()?.RemoveHitEffectReplaced();
		}
	}
}
