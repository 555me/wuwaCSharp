using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

[Model(0)]
public class CameraStreamingSourceModel : ModelBase
{
	private sealed class StreamingSourceData(AActor source)
	{
		public readonly AActor Source = source;

		public TimerHandle? Timer;

		public UniTaskCompletionSource<bool>? Completion;

		public double StartedAt;
	}

	private const int DefaultStreamingAngle = 75;

	private const float DefaultStreamingRadiusCm = 3000f;

	private const int MaxStreamingSourceCount = 1;

	private int StreamingAngle = 75;

	private const float StreamingLoadingRangeScale = 1f;

	private float StreamingRadiusCm = 3000f;

	private readonly Dictionary<CameraModelInstance, StreamingSourceData> SeparateStreamingSources = new Dictionary<CameraModelInstance, StreamingSourceData>();

	private static CameraStreamingSourceModel? _Instance;

	public static CameraStreamingSourceModel Instance => _Instance;

	public bool EnableStreamingSource(CameraModelInstance cameraModel)
	{
		if (cameraModel.CameraName == "MainCamera")
		{
			return false;
		}
		List<CameraModelInstance> list = null;
		foreach (var (item, streamingSourceData2) in SeparateStreamingSources)
		{
			UWorldPartitionStreamingSourceComponent? streamingComponent = GetStreamingComponent(streamingSourceData2.Source);
			if (streamingComponent == null || !((UnrealObject)streamingComponent).IsValid())
			{
				if (list == null)
				{
					list = new List<CameraModelInstance>();
				}
				list.Add(item);
			}
		}
		if (list != null)
		{
			foreach (CameraModelInstance item2 in list)
			{
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "清理无效副流送源，释放数量名额", new ReadOnlySpan<(string, object)>(("cameraName", (object)item2.CameraName)));
				ReleaseStreamingSource(item2);
			}
		}
		if (SeparateStreamingSources.ContainsKey(cameraModel))
		{
			return true;
		}
		if (SeparateStreamingSources.Count >= 1)
		{
			Log instance = Log.Instance;
			string text = $"受性能限制，当前最多允许存在 {1} 个副流送源；如需支持更多，请与技术沟通。";
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("currentCount", SeparateStreamingSources.Count);
			buffer[1] = ("maxCount", 1);
			buffer[2] = ("cameraName", cameraModel.CameraName);
			instance.Error((ELogModule)28, (ELogAuthor)10, text, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AActor val = GameModeModel.Instance?.CreateShapedStreamingSource(StreamingAngle, 1f, StreamingRadiusCm);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "创建分屏流送源失败", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
			return false;
		}
		SeparateStreamingSources[cameraModel] = new StreamingSourceData(val);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("cameraName", cameraModel.CameraName);
		buffer2[1] = ("source", ((UnrealUObject)val).GetName());
		buffer2[2] = ("angle", StreamingAngle);
		buffer2[3] = ("radiusMeters", StreamingRadiusCm / 100f);
		instance2.Info((ELogModule)28, (ELogAuthor)10, "创建分屏流送源成功", (ReadOnlySpan<(string, object)>)buffer2);
		RefreshMainStreamingShape();
		return true;
	}

	public void ReleaseStreamingSource(CameraModelInstance cameraModel)
	{
		if (SeparateStreamingSources.Remove(cameraModel, out StreamingSourceData value))
		{
			UniTaskCompletionSource<bool>? completion = value.Completion;
			StopWaitStreaming(value);
			AActor source = value.Source;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraModel.CameraName);
			buffer[1] = ("source", ((UnrealObject)source).IsValid() ? ((UnrealUObject)source).GetName() : "Invalid");
			buffer[2] = ("remainingSourceCount", SeparateStreamingSources.Count);
			instance.Info((ELogModule)28, (ELogAuthor)10, "释放分屏流送源", (ReadOnlySpan<(string, object)>)buffer);
			ReleaseStreamingActor(source, "CameraStreamingSourceModel.ReleaseStreamingSource");
			RefreshMainStreamingShape();
			completion?.TrySetCanceled(default(CancellationToken));
		}
	}

	public UniTask<bool> WaitStreamingCompleted(CameraModelInstance cameraModel, FTransformDouble transform)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		if (!SeparateStreamingSources.TryGetValue(cameraModel, out StreamingSourceData data))
		{
			return UniTask.FromResult<bool>(false);
		}
		if (data.Completion != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraModel.CameraName);
			buffer[1] = ("oldTransform", ((UnrealObject)data.Source).IsValid() ? ((object)data.Source.D_GetTransform()/*cast due to constrained. prefix*/).ToString() : "Invalid");
			buffer[2] = ("newTransform", ((object)transform/*cast due to constrained. prefix*/).ToString());
			instance.Info((ELogModule)28, (ELogAuthor)10, "副流送源等待重入，取消上一次等待", (ReadOnlySpan<(string, object)>)buffer);
			CancelWaitStreaming(cameraModel);
		}
		UWorldPartitionStreamingSourceComponent streamingComponent = GetStreamingComponent(data.Source);
		if (streamingComponent == null || !((UnrealObject)streamingComponent).IsValid())
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "副流送源无效，释放源并跳过等待", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
			ReleaseStreamingSource(cameraModel);
			return UniTask.FromResult<bool>(false);
		}
		data.Source.D_K2_SetActorTransform(ref transform, false, ref WorldGlobal.SweepHitResult, true);
		streamingComponent.EnableStreamingSource();
		if (!(cameraModel.CameraName == "MainCamera"))
		{
			GameModeModel instance2 = GameModeModel.Instance;
			if (instance2 == null || instance2.UseWorldPartition)
			{
				UniTaskCompletionSource<bool> completion = new UniTaskCompletionSource<bool>();
				data.Completion = completion;
				data.StartedAt = TimerSystem.Instance.Now;
				Log.Instance.Info((ELogModule)28, (ELogAuthor)10, "等待分屏流送完成", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
				data.Timer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
				{
					UWorldPartitionStreamingSourceComponent streamingComponent2 = GetStreamingComponent(data.Source);
					if (streamingComponent2 == null || !((UnrealObject)streamingComponent2).IsValid())
					{
						Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "等待期间副流送源失效，释放数量名额", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
						StopWaitStreaming(data);
						ReleaseStreamingSource(cameraModel);
						completion.TrySetResult(false);
					}
					else if (!streamingComponent2.IsStreamingSourceEnabled())
					{
						Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "副流送源已禁用，结束等待", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
						StopWaitStreaming(data);
						completion.TrySetResult(false);
					}
					else
					{
						float num = 0f;
						if (streamingComponent2.IsStreamingCompletedForLayers2((TArray<FName>)null, true, 0f, false, ref num, true))
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("cameraName", cameraModel.CameraName);
							buffer2[1] = ("elapsedMs", TimerSystem.Instance.Now - data.StartedAt);
							instance3.Info((ELogModule)28, (ELogAuthor)10, "分屏流送完成", (ReadOnlySpan<(string, object)>)buffer2);
							StopWaitStreaming(data);
							completion.TrySetResult(true);
						}
					}
				}), 100f, 1f, (Stat)null, (string)null, true);
				if (data.Timer == null)
				{
					Log.Instance.Warn((ELogModule)28, (ELogAuthor)10, "创建副流送源等待定时器失败", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraModel.CameraName)));
					StopWaitStreaming(data);
					completion.TrySetResult(false);
				}
				return completion.Task;
			}
		}
		return UniTask.FromResult<bool>(true);
	}

	public void CancelWaitStreaming(CameraModelInstance cameraModel)
	{
		if (SeparateStreamingSources.TryGetValue(cameraModel, out StreamingSourceData value))
		{
			UniTaskCompletionSource<bool>? completion = value.Completion;
			StopWaitStreaming(value);
			completion?.TrySetCanceled(default(CancellationToken));
		}
	}

	private static void StopWaitStreaming(StreamingSourceData data)
	{
		if (data.Timer != null)
		{
			TimerSystem.Instance.Remove(data.Timer);
			data.Timer = null;
		}
		data.Completion = null;
	}

	public bool SetStreamingSourceShapeForGm(int angle, float radiusMeters)
	{
		float num = radiusMeters * 100f;
		bool flag = ((angle < 1 || angle > 360) ? true : false);
		if (flag || !float.IsFinite(num) || num <= 0f)
		{
			return false;
		}
		int streamingAngle = StreamingAngle;
		float num2 = StreamingRadiusCm / 100f;
		StreamingAngle = angle;
		StreamingRadiusCm = num;
		RefreshMainStreamingShape();
		foreach (StreamingSourceData value in SeparateStreamingSources.Values)
		{
			UpdateStreamingShape(value.Source);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("previousAngle", streamingAngle);
		buffer[1] = ("angle", angle);
		buffer[2] = ("previousRadiusMeters", num2);
		buffer[3] = ("radiusMeters", radiusMeters);
		buffer[4] = ("sourceCount", SeparateStreamingSources.Count);
		instance.Info((ELogModule)28, (ELogAuthor)10, "调整分屏流送源", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private void RefreshMainStreamingShape()
	{
		GameModeModel.Instance?.SetSeparateCameraStreamingShapeOverride(SeparateStreamingSources.Count > 0, StreamingAngle, StreamingRadiusCm);
	}

	private static UWorldPartitionStreamingSourceComponent? GetStreamingComponent(AActor? source)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (source == null || !((UnrealObject)source).IsValid())
		{
			return null;
		}
		UActorComponent componentByClass = source.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
		return (UWorldPartitionStreamingSourceComponent?)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
	}

	private void UpdateStreamingShape(AActor? source)
	{
		UWorldPartitionStreamingSourceComponent streamingComponent = GetStreamingComponent(source);
		if (streamingComponent != null && ((UnrealObject)streamingComponent).IsValid() && streamingComponent.Shapes.Num() != 0)
		{
			FStreamingSourceShape val = streamingComponent.Shapes.Get(0);
			val.bUseGridLoadingRange = false;
			val.bIsSector = true;
			val.SectorAngle = StreamingAngle;
			val.Radius = StreamingRadiusCm;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("source", ((UnrealUObject)source).GetName());
			buffer[1] = ("angle", StreamingAngle);
			buffer[2] = ("radiusMeters", StreamingRadiusCm / 100f);
			instance.Info((ELogModule)28, (ELogAuthor)10, "修改分屏流送源配置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static void ReleaseStreamingActor(AActor source, string reason)
	{
		if (((UnrealObject)source).IsValid())
		{
			UWorldPartitionStreamingSourceComponent? streamingComponent = GetStreamingComponent(source);
			if (streamingComponent != null)
			{
				streamingComponent.DisableStreamingSource();
			}
			source.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			ActorSystem.Instance.Put(reason, source, (TClearFunction)null);
		}
	}

	protected override bool OnClear()
	{
		CameraModelInstance[] array = new CameraModelInstance[SeparateStreamingSources.Count];
		SeparateStreamingSources.Keys.CopyTo(array, 0);
		CameraModelInstance[] array2 = array;
		foreach (CameraModelInstance cameraModel in array2)
		{
			ReleaseStreamingSource(cameraModel);
		}
		return ((ModelBase)this).OnClear();
	}

	public static CameraStreamingSourceModel GetOrCreateInstance()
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
		_Instance = new CameraStreamingSourceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CameraStreamingSourceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
