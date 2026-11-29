using System;
using CSharpScript.Core.Framework;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[TickController(0)]
public class MultiInteractionActorController : ControllerBase
{
	private const int MAX_DESTROY_TIME = 3;

	private readonly Queue<SceneInteractionActor> WaitDestroyActors = new Queue<SceneInteractionActor>(4);

	private static MultiInteractionActorController? _Instance;

	public static MultiInteractionActorController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		if (WaitDestroyActors.Size <= 0)
		{
			return;
		}
		int num = 0;
		while (num < 3 && WaitDestroyActors.Size > 0)
		{
			SceneInteractionActor sceneInteractionActor = WaitDestroyActors.Pop();
			if (sceneInteractionActor != null && ((UnrealObject)sceneInteractionActor).IsValid())
			{
				sceneInteractionActor.DestroySelf();
				num++;
			}
		}
	}

	protected override bool OnClear()
	{
		ProcessRemainingActor();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ProcessRemainingActor();
		return true;
	}

	private void ProcessRemainingActor()
	{
		while (WaitDestroyActors.Size > 0)
		{
			SceneInteractionActor sceneInteractionActor = WaitDestroyActors.Pop();
			if (sceneInteractionActor != null && ((UnrealObject)sceneInteractionActor).IsValid())
			{
				sceneInteractionActor.DestroySelf();
			}
		}
	}

	public void AddWaitDestroyActor(SceneInteractionActor actor)
	{
		WaitDestroyActors.Push(actor);
		AttachToActorController.Instance.DetachActor((AActor?)(object)actor, destroy: false, "MultiInteractionActorController.AddWaitDestroyActor", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
	}

	public static MultiInteractionActorController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MultiInteractionActorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MultiInteractionActorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
