using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using UnrealEngine;

[TickController(0)]
public class MeshStreamController : ControllerBase
{
	private int IncrementId = 1;

	private readonly HashSet<int> MeshSteamFinishedTaskSet = new HashSet<int>();

	private readonly List<int> MeshStreamFinishedTaskIds = new List<int>();

	private readonly Dictionary<int, MeshStreamTask> MeshStreamTaskMap = new Dictionary<int, MeshStreamTask>();

	private readonly List<int> MipRequestTaskIds = new List<int>();

	private static MeshStreamController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static MeshStreamController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		MipRequestTaskIds.Clear();
		foreach (KeyValuePair<int, MeshStreamTask> item in MeshStreamTaskMap)
		{
			if (item.Value.Context?.PollMipRequest != null)
			{
				MipRequestTaskIds.Add(item.Key);
			}
		}
		foreach (int mipRequestTaskId in MipRequestTaskIds)
		{
			if (!MeshStreamTaskMap.TryGetValue(mipRequestTaskId, out MeshStreamTask value))
			{
				continue;
			}
			int num = value.Context.PollMipRequest();
			if (num == 2)
			{
				value.Context.ReleaseMipRequest?.Invoke();
				value.Context.PollMipRequest = null;
				value.Context.ReleaseMipRequest = null;
			}
			if (num > 0 && value.TaskState == EMeshStreamTaskState.Streaming)
			{
				value.TaskState = EMeshStreamTaskState.StreamFinished;
				MeshSteamFinishedTaskSet.Add(value.Id);
			}
			else if (num < 0)
			{
				MeshSteamFinishedTaskSet.Remove(value.Id);
				value.Context.ReleaseMipRequest?.Invoke();
				value.Context.PollMipRequest = null;
				value.Context.ReleaseMipRequest = null;
				if (!value.CompletionDispatched)
				{
					Log.Instance.Warn((ELogModule)296, (ELogAuthor)44, "[FormationMip] target request failed, falling back to AllMips", new ReadOnlySpan<(string, object)>(("TaskId", (object)value.Id)));
					ExecuteAllMipsTask(value);
				}
			}
		}
		MipRequestTaskIds.Clear();
		if (MeshSteamFinishedTaskSet.Count != 0)
		{
			DispatchFinishedTasks();
		}
	}

	private void DispatchFinishedTasks()
	{
		MeshStreamFinishedTaskIds.Clear();
		MeshStreamFinishedTaskIds.AddRange(MeshSteamFinishedTaskSet);
		foreach (int meshStreamFinishedTaskId in MeshStreamFinishedTaskIds)
		{
			MeshSteamFinishedTaskSet.Remove(meshStreamFinishedTaskId);
			if (MeshStreamTaskMap.TryGetValue(meshStreamFinishedTaskId, out MeshStreamTask value) && !value.CompletionDispatched)
			{
				value.CompletionDispatched = true;
				value.Context?.OnTaskFinish?.Invoke();
			}
		}
		MeshStreamFinishedTaskIds.Clear();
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
		if (task.Context?.PollMipRequest != null)
		{
			task.TaskState = EMeshStreamTaskState.Streaming;
			task.SteamingHandleId = -1;
		}
		else
		{
			ExecuteAllMipsTask(task);
		}
	}

	private void ExecuteAllMipsTask(MeshStreamTask task)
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
		task.TaskState = EMeshStreamTaskState.Streaming;
		MeshStreamTask meshStreamTask = task;
		ref TArray<USkeletalMesh> skeletalMeshes = ref task.Context.SkeletalMeshes;
		ref TArray<UStaticMesh> staticMeshes = ref task.Context.StaticMeshes;
		FOnStreamedMeshesCompBundleAllMips val = DelegateUtils.ToManualReleaseDelegate<FOnStreamedMeshesCompBundleAllMips>((Delegate)(object)task.MeshStreamFinishDelegate);
		meshStreamTask.SteamingHandleId = UKuroMeshTextureFunctionLibrary.ForceMeshesBundleStreamingInAllMips(ref skeletalMeshes, ref staticMeshes, ref val);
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
		task.Context?.ReleaseMipRequest?.Invoke();
		if (task.Context != null)
		{
			task.Context.PollMipRequest = null;
			task.Context.ReleaseMipRequest = null;
			Action? releaseFinishCondition = task.Context.ReleaseFinishCondition;
			task.Context.ReleaseFinishCondition = null;
			releaseFinishCondition?.Invoke();
		}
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
			Log.Instance.Error((ELogModule)296, (ELogAuthor)44, "[MeshStream] 清理时有未完成的网格体流送任务", new ReadOnlySpan<(string, object)>(("TaskCount", (object)MeshStreamTaskMap.Count)));
			foreach (MeshStreamTask item in new List<MeshStreamTask>(MeshStreamTaskMap.Values))
			{
				if (MeshStreamTaskMap.ContainsKey(item.Id))
				{
					item.TaskState = EMeshStreamTaskState.Canceled;
					StopMeshStreaming(item);
				}
			}
			MeshStreamTaskMap.Clear();
		}
		if (MeshSteamFinishedTaskSet.Count > 0)
		{
			Log.Instance.Error((ELogModule)296, (ELogAuthor)44, "[MeshStream] 清理时有未完成的网格体流送回调", new ReadOnlySpan<(string, object)>(("TaskCount", (object)MeshSteamFinishedTaskSet.Count)));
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
