using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using UnrealEngine;

[TickController(0)]
public class MeshStreamController : ControllerBase
{
	private int IncrementId = 1;

	private readonly HashSet<int> MeshSteamFinishedTaskSet = new HashSet<int>();

	private readonly Dictionary<int, MeshStreamTask> MeshStreamTaskMap = new Dictionary<int, MeshStreamTask>();

	private static MeshStreamController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static MeshStreamController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		if (MeshSteamFinishedTaskSet.Count == 0)
		{
			return;
		}
		foreach (int item in MeshSteamFinishedTaskSet)
		{
			if (MeshStreamTaskMap.TryGetValue(item, out MeshStreamTask value))
			{
				value.Context?.OnTaskFinish?.Invoke();
			}
		}
		MeshSteamFinishedTaskSet.Clear();
	}

	public int AddMeshStreamTask(MeshStreamTaskContext context)
	{
		MeshStreamTask meshStreamTask = new MeshStreamTask();
		meshStreamTask.Id = IncrementId++;
		MeshStreamTaskMap[meshStreamTask.Id] = meshStreamTask;
		meshStreamTask.Context = context;
		ExecuteTask(meshStreamTask);
		return meshStreamTask.Id;
	}

	private void ExecuteTask(MeshStreamTask task)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		task.MeshStreamFinishDelegate = delegate
		{
			if (task.TaskState != EMeshStreamTaskState.Canceled)
			{
				task.TaskState = EMeshStreamTaskState.StreamFinished;
				MeshSteamFinishedTaskSet.Add(task.Id);
			}
		};
		MeshStreamTask meshStreamTask = task;
		ref TArray<USkeletalMesh> skeletalMeshes = ref task.Context.SkeletalMeshes;
		ref TArray<UStaticMesh> staticMeshes = ref task.Context.StaticMeshes;
		FOnStreamedMeshesCompBundleAllMips val = DelegateUtils.ToManualReleaseDelegate<FOnStreamedMeshesCompBundleAllMips>((Delegate)(object)task.MeshStreamFinishDelegate);
		meshStreamTask.SteamingHandleId = UKuroMeshTextureFunctionLibrary.ForceMeshesBundleStreamingInAllMips(ref skeletalMeshes, ref staticMeshes, ref val);
		task.TaskState = EMeshStreamTaskState.Streaming;
	}

	public void RemoveMeshStreamTask(int taskId)
	{
		if (MeshStreamTaskMap.TryGetValue(taskId, out MeshStreamTask value))
		{
			MeshStreamTaskMap.Remove(taskId);
			MeshSteamFinishedTaskSet.Remove(taskId);
			StopMeshStreaming(value);
			value.TaskState = EMeshStreamTaskState.Canceled;
		}
	}

	private void StopMeshStreaming(MeshStreamTask task)
	{
		if (task.SteamingHandleId >= 0)
		{
			UKuroMeshTextureFunctionLibrary.StopMeshesBundleStreamingInAllMips(task.SteamingHandleId);
			if (task.MeshStreamFinishDelegate != null)
			{
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)(object)task.MeshStreamFinishDelegate);
			}
			task.SteamingHandleId = -1;
		}
	}

	protected override bool OnClear()
	{
		if (MeshStreamTaskMap.Count > 0)
		{
			Log.Instance.Error((ELogModule)293, (ELogAuthor)44, "[MeshStream] 清理时有未完成的网格体流送任务", new ReadOnlySpan<(string, object)>(("TaskCount", (object)MeshStreamTaskMap.Count)));
			MeshStreamTaskMap.Clear();
		}
		if (MeshSteamFinishedTaskSet.Count > 0)
		{
			Log.Instance.Error((ELogModule)293, (ELogAuthor)44, "[MeshStream] 清理时有未完成的网格体流送回调", new ReadOnlySpan<(string, object)>(("TaskCount", (object)MeshSteamFinishedTaskSet.Count)));
			MeshSteamFinishedTaskSet.Clear();
		}
		return true;
	}

	public static MeshStreamController GetOrCreateInstance()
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
		_Instance = new MeshStreamController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MeshStreamController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
