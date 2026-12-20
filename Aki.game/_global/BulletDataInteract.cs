using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataInteract
{
	private readonly SReBulletDataInteraction Data;

	private FName SceneInteractInternal = FName.NAME_None;

	private bool IsSceneInteractInternal;

	private bool SceneInteractInit;

	public FName SceneInteract
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			InitSceneInteract();
			return SceneInteractInternal;
		}
	}

	public bool IsSceneInteract
	{
		get
		{
			InitSceneInteract();
			return IsSceneInteractInternal;
		}
	}

	private void InitSceneInteract()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!SceneInteractInit)
		{
			SceneInteractInit = true;
			SceneInteractInternal = ((FSoftObjectPtr)Data.场景物件交互).GetAssetPathName();
			IsSceneInteractInternal = SceneInteractInternal != FName.NAME_None;
		}
	}

	public BulletDataInteract(SReBulletDataInteraction data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
	}

	public void Preload()
	{
		InitSceneInteract();
	}
}
