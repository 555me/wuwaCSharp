using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class RefCompLevelSequenceController(Entity entity, long creatureDataId, int pbDataId) : RefCompControllerBase(entity, creatureDataId, pbDataId)
{
	private class ResourceLoadCallbackHandle(string path, Action<UObject?, string> callback)
	{
		public readonly Action<UObject?, string> Callback = callback;

		public readonly string Path = path;

		public UObject? Asset;

		public bool LoadAsyncFinished;

		public int ResourceSystemId = -1;
	}

	private enum ESequenceTickMode
	{
		Engine,
		ManualTick
	}

	[StaticVariableRuleIgnore]
	private static readonly Stat StatInstance = Stat.Create("RefCompLevelSequenceController", "", "");

	private LevelSequenceFrameEventComponent? EventComp;

	private readonly FloatingSubtitle2dCloseGuard SubtitleCloseGuard = new FloatingSubtitle2dCloseGuard();

	private EntityComponent? HostComponent;

	private ESequenceTickMode? LockedDriveMode;

	private ManualTickSequenceDriver? ManualTickDriver;

	private int ManualTickLoadRequestId;

	private bool ManualTickRegistered;

	private bool IsHostDisabled;

	public bool NextSequenceJumpToEnd = true;

	private Queue<ResourceLoadCallbackHandle>? ResourceLoadCallbackHandleQueue;

	public SimpleLevelSequenceActor? SimpleSequenceActor;

	public override RefCompDefine.ERefCompControllerType Type => RefCompDefine.ERefCompControllerType.LevelSequence;

	public override void OnStart()
	{
		EventComp = Entity.GetComponent<LevelSequenceFrameEventComponent>();
		HostComponent = (EntityComponent?)(object)Entity.GetComponent<SceneItemReferenceComponent>();
	}

	private void ManualTickPreMove(float deltaMs)
	{
		ManualTickDriver?.Tick(deltaMs);
	}

	public override void OnEnd()
	{
		SubtitleCloseGuard.Stop();
		while (ResourceLoadCallbackHandleQueue != null && ResourceLoadCallbackHandleQueue.Size > 0)
		{
			ResourceLoadCallbackHandle resourceLoadCallbackHandle = ResourceLoadCallbackHandleQueue.Pop();
			if (resourceLoadCallbackHandle != null && !resourceLoadCallbackHandle.LoadAsyncFinished && resourceLoadCallbackHandle.ResourceSystemId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(resourceLoadCallbackHandle.ResourceSystemId);
			}
		}
		if (SimpleSequenceActor != null)
		{
			SimpleSequenceActor.Clear();
		}
		ReleaseManualTickDriver();
	}

	public void OnActorRemove()
	{
		SubtitleCloseGuard.Stop();
		NextSequenceJumpToEnd = true;
		SimpleSequenceActor?.Clear();
		SimpleSequenceActor = null;
		ReleaseManualTickDriver();
	}

	private void ReleaseManualTickDriver()
	{
		ManualTickLoadRequestId++;
		UnregisterManualTickPreMove();
		if (ManualTickDriver != null)
		{
			ManualTickDriver.Release();
			ManualTickDriver = null;
		}
	}

	private void RegisterManualTickPreMove()
	{
		if (IsHostDisabled)
		{
			ManualTickDriver?.PauseManualAudio();
		}
		else if (!ManualTickRegistered)
		{
			if (HostComponent == null)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] 逐帧驱动注册 PreMoveTick 失败,宿主组件为空", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
				return;
			}
			ComponentForceTickController.Instance.RegisterPreMoveTick(HostComponent, ManualTickPreMove);
			ManualTickRegistered = true;
		}
	}

	private void UnregisterManualTickPreMove()
	{
		ManualTickDriver?.PauseManualAudio();
		if (ManualTickRegistered && HostComponent != null)
		{
			ComponentForceTickController.Instance.UnregisterPreMoveTick(HostComponent);
			ManualTickRegistered = false;
		}
	}

	public void OnHostEnable()
	{
		IsHostDisabled = false;
		ManualTickSequenceDriver? manualTickDriver = ManualTickDriver;
		if (manualTickDriver != null && manualTickDriver.IsPlaying())
		{
			RegisterManualTickPreMove();
		}
	}

	public void OnHostDisable()
	{
		IsHostDisabled = true;
		UnregisterManualTickPreMove();
	}

	public void HandleSequence(PlayLevelSequence inSequenceConfig)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Invalid comparison between Unknown and I4
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected I4, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		SubtitleCloseGuard.Stop();
		if (string.IsNullOrEmpty(inSequenceConfig.LevelSequencePath) || inSequenceConfig.LevelSequencePath == "None")
		{
			Log.Instance.Error((ELogModule)133, (ELogAuthor)7, "LevelSequence", default(ReadOnlySpan<(string, object)>));
		}
		if (!CheckAndDispatchDriveMode(inSequenceConfig))
		{
			return;
		}
		bool jumpToEnd = NextSequenceJumpToEnd;
		ILevelSequenceTransitionType val = null;
		RefCompDefine.TransitStruct tempInTransit = null;
		RefCompDefine.TransitStruct tempOutTransit = null;
		if (inSequenceConfig.Intro == null)
		{
			tempInTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, 0f, 0f, 0f, false);
		}
		else
		{
			ILevelSequenceTransitionType intro = inSequenceConfig.Intro;
			if (intro != null && (int)intro.Type == 0)
			{
				ILevelSequenceTransitionType intro2 = inSequenceConfig.Intro;
				val = ((intro2 is ICameraTransition) ? intro2 : null);
				float? duration;
				if (val.Duration.HasValue)
				{
					duration = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				else
				{
					duration = 0f;
				}
				tempInTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, duration, 0f, 0f, true);
			}
			else
			{
				ILevelSequenceTransitionType intro3 = inSequenceConfig.Intro;
				val = ((intro3 is IMaskTransition) ? intro3 : null);
				IMaskTransition val2 = (IMaskTransition)(object)((val is IMaskTransition) ? val : null);
				float? num;
				if (val.Duration.HasValue)
				{
					num = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				else
				{
					num = 0f;
				}
				float? num2 = num;
				float value;
				if (val2.FadeIn == null)
				{
					value = 1f;
				}
				else
				{
					value = ((val2.FadeIn.Duration > 0f) ? val2.FadeIn.Duration : 1f);
				}
				float? duration2 = num2;
				float? transitFadeIn = value;
				float value2;
				if (val2.FadeOut == null)
				{
					value2 = 1f;
				}
				else
				{
					value2 = ((val2.FadeOut.Duration > 0f) ? val2.FadeOut.Duration : 1f);
				}
				tempInTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)1, duration2, transitFadeIn, value2, true, val2.Mask);
			}
		}
		if (inSequenceConfig.Outro == null)
		{
			tempOutTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, 0f, 0f, 0f, false);
		}
		else
		{
			ILevelSequenceTransitionType outro = inSequenceConfig.Outro;
			if (outro != null && (int)outro.Type == 0)
			{
				ILevelSequenceTransitionType outro2 = inSequenceConfig.Outro;
				val = ((outro2 is ICameraTransition) ? outro2 : null);
				float? duration3;
				if (val.Duration.HasValue)
				{
					duration3 = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				else
				{
					duration3 = 0f;
				}
				tempOutTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, duration3, 0f, 0f, true);
			}
			else
			{
				ILevelSequenceTransitionType outro3 = inSequenceConfig.Outro;
				val = ((outro3 is IMaskTransition) ? outro3 : null);
				IMaskTransition val3 = (IMaskTransition)(object)((val is IMaskTransition) ? val : null);
				float? num3;
				if (val.Duration.HasValue)
				{
					num3 = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				else
				{
					num3 = 0f;
				}
				float? num4 = num3;
				float value3;
				if (val3.FadeIn == null)
				{
					value3 = 1f;
				}
				else
				{
					value3 = ((val3.FadeIn.Duration > 0f) ? val3.FadeIn.Duration : 1f);
				}
				float? duration4 = num4;
				float? transitFadeIn2 = value3;
				float value4;
				if (val3.FadeOut == null)
				{
					value4 = 1f;
				}
				else
				{
					value4 = ((val3.FadeOut.Duration > 0f) ? val3.FadeOut.Duration : 1f);
				}
				tempOutTransit = new RefCompDefine.TransitStruct((ELevelSequenceTransition)1, duration4, transitFadeIn2, value4, true, val3.Mask);
			}
		}
		float? playRateAbs = Math.Abs(inSequenceConfig.Rate ?? 1f);
		IEaseData rateEase = inSequenceConfig.RateEase;
		RefCompDefine.PlayRateStruct tempPlayRateStruct = new RefCompDefine.PlayRateStruct(playRateAbs, (EKuroEasingFuncType)0, (rateEase != null) ? rateEase.Duration : 0f, 0f);
		IEaseData rateEase2 = inSequenceConfig.RateEase;
		switch ((rateEase2 != null) ? new Nullable(rateEase2.Type) : ((Nullable)null))
		{
		case (EEaseType)1L:
			tempPlayRateStruct.EaseType = (EKuroEasingFuncType)0;
			tempPlayRateStruct.EaseDuration = 0f;
			break;
		case (EEaseType)2L:
			tempPlayRateStruct.EaseType = (EKuroEasingFuncType)3;
			tempPlayRateStruct.EaseExponent = 3f;
			break;
		case (EEaseType)4L:
			tempPlayRateStruct.EaseType = (EKuroEasingFuncType)2;
			tempPlayRateStruct.EaseExponent = 4f;
			break;
		case (EEaseType)3L:
			tempPlayRateStruct.EaseType = (EKuroEasingFuncType)5;
			break;
		default:
			tempPlayRateStruct.EaseType = (EKuroEasingFuncType)0;
			break;
		}
		LoadResourceAsyncWithQueue<ULevelSequence>(inSequenceConfig.LevelSequencePath, (Action<UObject?, string>)((UObject? data, string _) =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			if (data == null || !((UnrealObject)data).IsValid())
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)7, "此LevelEvent只能配置在SceneActorRefComponent中", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				LevelSequencePreprocessHelper.Instance.Apply((ULevelSequence)data, inSequenceConfig.PreprocessOperation);
				if (SimpleSequenceActor == null)
				{
					SimpleSequenceActor = new SimpleLevelSequenceActor((ULevelSequence)data);
				}
				else
				{
					ALevelSequenceActor? sequenceActor = SimpleSequenceActor.GetSequenceActor();
					if ((object)((sequenceActor != null) ? sequenceActor.GetSequence() : null) != data)
					{
						SimpleSequenceActor.SetSequenceData((ULevelSequence)data);
					}
				}
				SubtitleCloseGuard.Start(SimpleSequenceActor, (ULevelSequence)data, inSequenceConfig);
				SimpleSequenceActor.UpdateSettings(inSequenceConfig.KeepUI == true);
				SimpleSequenceActor.SetCanPlayInLoading(inSequenceConfig.IsPlayOnTeleport == true);
				if (inSequenceConfig.IsEnableCenterOffset == true)
				{
					SimpleSequenceActor.SetOriginTransform();
				}
				if (!string.IsNullOrEmpty(inSequenceConfig.Mark))
				{
					EventComp?.OnSequencePlayToMark(inSequenceConfig.Mark, SimpleSequenceActor.GetCurrentFrame(), jumpToEnd, inSequenceConfig.LevelSequencePath);
					if (EventComp != null)
					{
						SimpleSequenceActor.AddOnPauseCallback(EventComp.OnSequencePaused);
					}
					else
					{
						SimpleSequenceActor.AddOnPauseCallback(null);
					}
				}
				else
				{
					ILoopRange loopRange = inSequenceConfig.LoopRange;
					if (!string.IsNullOrEmpty((loopRange != null) ? loopRange.LeftMark : null))
					{
						SimpleSequenceActor.PlayToMark(inSequenceConfig.LoopRange.LeftMark, tempInTransit, tempOutTransit, tempPlayRateStruct, jumpToEnd);
					}
				}
				if (RefCompDefine.PrePhysicsSequenceConfig.Check(inSequenceConfig.LevelSequencePath))
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
				}
				Nullable playMode = inSequenceConfig.PlayMode;
				string text = (playMode.HasValue ? TPlayModeExtensions.ToEnumString(playMode.GetValueOrDefault()) : null);
				if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)1))
				{
					SimpleSequenceActor.PlayToMarkByCheckWay(inSequenceConfig.Mark, tempInTransit, tempOutTransit, tempPlayRateStruct, jumpToEnd);
				}
				else if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)3))
				{
					SimpleSequenceActor.PlayToMark(inSequenceConfig.Mark, tempInTransit, tempOutTransit, tempPlayRateStruct, jumpToEnd: true);
				}
				else if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)2))
				{
					if (inSequenceConfig.LoopRange != null)
					{
						SimpleSequenceActor.PlayLoopBetweenMarks(inSequenceConfig.LoopRange, (inSequenceConfig.Rate ?? 1f) < 0f, tempInTransit, tempOutTransit, tempPlayRateStruct, jumpToEnd);
					}
					else
					{
						SimpleSequenceActor.PlayLoop((inSequenceConfig.Rate ?? 1f) < 0f, -1, tempInTransit, tempOutTransit, tempPlayRateStruct);
					}
				}
				else
				{
					SimpleSequenceActor.PlayToMark(inSequenceConfig.Mark, tempInTransit, tempOutTransit, tempPlayRateStruct, jumpToEnd);
				}
				if (RefCompDefine.PrePhysicsSequenceConfig.Check(inSequenceConfig.LevelSequencePath))
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
				}
			}
		}), (EResourceLoadPriority)100);
	}

	private bool CheckAndDispatchDriveMode(PlayLevelSequence inSequenceConfig)
	{
		string levelSequencePath = inSequenceConfig.LevelSequencePath;
		if (string.IsNullOrEmpty(levelSequencePath) || levelSequencePath == "None")
		{
			return false;
		}
		ESequenceTickMode eSequenceTickMode = ((inSequenceConfig.IsCarryCharacter == true) ? ESequenceTickMode.ManualTick : ESequenceTickMode.Engine);
		if (LockedDriveMode.HasValue && LockedDriveMode != eSequenceTickMode)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Path", levelSequencePath);
			buffer[1] = ("LockedMode", LockedDriveMode);
			buffer[2] = ("DesiredMode", eSequenceTickMode);
			instance.Error((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] Sequence 驱动方式冲突,同一组件不可混用驱动方式,跳过本次播放", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		LockedDriveMode = eSequenceTickMode;
		if (eSequenceTickMode == ESequenceTickMode.ManualTick)
		{
			WarnUnsupportedManualTickOptions(inSequenceConfig);
			Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] 分流至逐帧驱动分支(ManualTick)", new ReadOnlySpan<(string, object)>(("Path", (object)levelSequencePath)));
			HandleSequenceByManualTick(inSequenceConfig);
			return false;
		}
		return true;
	}

	private void WarnUnsupportedManualTickOptions(PlayLevelSequence inSequenceConfig)
	{
		List<string> list = new List<string>();
		if (inSequenceConfig.Intro != null)
		{
			list.Add("Intro");
		}
		if (inSequenceConfig.Outro != null)
		{
			list.Add("Outro");
		}
		if (inSequenceConfig.KeepUI == true)
		{
			list.Add("KeepUI");
		}
		if (inSequenceConfig.IsPlayOnTeleport == true)
		{
			list.Add("IsPlayOnTeleport");
		}
		if (inSequenceConfig.RateEase != null)
		{
			list.Add("RateEase");
		}
		if (list.Count != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", inSequenceConfig.LevelSequencePath);
			buffer[1] = ("UnsupportedFields", string.Join(",", list));
			instance.Error((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] ManualTick(IsCarryCharacter)分支暂不支持以下配置,将被忽略,请勿与角色承载混用或改用引擎驱动", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void HandleSequenceByManualTick(PlayLevelSequence inSequenceConfig)
	{
		string path = inSequenceConfig.LevelSequencePath;
		bool jumpToEnd = NextSequenceJumpToEnd;
		if (ManualTickDriver == null)
		{
			ManualTickDriver = new ManualTickSequenceDriver();
		}
		ManualTickLoadRequestId++;
		int requestId = ManualTickLoadRequestId;
		TTimerAction val2 = default;
		LoadResourceAsyncWithQueue<ULevelSequence>(path, (Action<UObject?, string>)((UObject? data, string _) =>
		{
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Expected Obj, but got Unknown
			if (requestId == ManualTickLoadRequestId)
			{
				if (data == null || !((UnrealObject)data).IsValid())
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[RefCompLevelSequenceController] 逐帧驱动 Sequence 加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
				}
				else if (ManualTickDriver != null)
				{
					Action frameEventCompensation = null;
					if (!string.IsNullOrEmpty(inSequenceConfig.Mark))
					{
						ALevelSequenceActor? sequenceActor = ManualTickDriver.GetSequenceActor();
						int? num;
						if (sequenceActor == null)
						{
							num = null;
						}
						else
						{
							ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
							num = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
						}
						int? num2 = num;
						int valueOrDefault = num2.GetValueOrDefault();
						EventComp?.OnSequencePlayToMark(inSequenceConfig.Mark, valueOrDefault, jumpToEnd, path);
						if (EventComp != null)
						{
							frameEventCompensation = EventComp.OnSequencePaused;
						}
					}
					Action onStopped = () =>
					{
						//IL_0037: Unknown result type (might be due to invalid IL or missing references)
						//IL_003c: Unknown result type (might be due to invalid IL or missing references)
						//IL_003e: Expected Obj, but got Unknown
						//IL_0043: Expected Obj, but got Unknown
						frameEventCompensation?.Invoke();
						TimerSystemInstance instance = TimerSystem.Instance;
						TTimerAction val = val2;
						if (val == null)
						{
							val2 = (float num3) =>
							{
								ManualTickSequenceDriver? manualTickDriver = ManualTickDriver;
								if (manualTickDriver == null || !manualTickDriver.IsPlaying())
								{
									UnregisterManualTickPreMove();
								}
							};
							TTimerAction val3 = val2;
							val2 = val2;
							val = val3;
						}
						instance.Next(val, (Stat)null, (string)null);
					};
					ManualTickDriver.Play((ULevelSequence)data, inSequenceConfig, jumpToEnd, onStopped);
					if (!ManualTickDriver.IsPlaying())
					{
						Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] 逐帧驱动 Sequence 瞬时归位, 无需注册 PreMoveTick", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
					}
					else
					{
						RegisterManualTickPreMove();
						Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[RefCompLevelSequenceController] 逐帧驱动 Sequence 开始播放", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
					}
				}
			}
		}), (EResourceLoadPriority)100);
	}

	private int LoadResourceAsyncWithQueue<T>(string path, Action<UObject?, string> callback, EResourceLoadPriority priority = (EResourceLoadPriority)100) where T : UObject
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (ResourceLoadCallbackHandleQueue == null)
		{
			ResourceLoadCallbackHandleQueue = new Queue<ResourceLoadCallbackHandle>(4);
		}
		ResourceLoadCallbackHandle handle = new ResourceLoadCallbackHandle(path, callback);
		ResourceLoadCallbackHandleQueue.Push(handle);
		handle.ResourceSystemId = ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T? asset, string loadPath) =>
		{
			OnResourceLoadAsyncCallback(handle, (UObject?)(object)asset);
		}), priority, "js_undefined");
		return handle.ResourceSystemId;
	}

	private void OnResourceLoadAsyncCallback(ResourceLoadCallbackHandle handle, UObject? asset)
	{
		handle.Asset = asset;
		handle.LoadAsyncFinished = true;
		while (ResourceLoadCallbackHandleQueue != null && !ResourceLoadCallbackHandleQueue.Empty)
		{
			ResourceLoadCallbackHandle front = ResourceLoadCallbackHandleQueue.Front;
			if (front == null || !front.LoadAsyncFinished)
			{
				break;
			}
			ResourceLoadCallbackHandle frontHandle = ResourceLoadCallbackHandleQueue.Pop();
			if (RefCompDefine.PrePhysicsSequenceConfig.Check(frontHandle?.Path))
			{
				PlotController.Instance.NextAfterTick((float _) =>
				{
					frontHandle?.Callback?.Invoke(frontHandle.Asset, frontHandle.Path);
				});
			}
			else
			{
				frontHandle?.Callback?.Invoke(frontHandle.Asset, frontHandle.Path);
			}
		}
	}

	public bool ForceSwitchSceneCamera(bool bEnable)
	{
		if (SimpleSequenceActor == null)
		{
			if (bEnable)
			{
				Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:失败，SimpleSequenceActor为空", default(ReadOnlySpan<(string, object)>));
			}
			return false;
		}
		return SimpleSequenceActor.ForceSwitchSceneCamera(bEnable);
	}

	public void OnChangeTimeDilation(float timeDilation)
	{
		SimpleSequenceActor?.SetTimeDilation(timeDilation);
		ManualTickDriver?.SetTimeDilation(timeDilation);
	}

	public bool IsPlaying()
	{
		if (LockedDriveMode == ESequenceTickMode.ManualTick)
		{
			return ManualTickDriver?.IsPlaying() ?? false;
		}
		return SimpleSequenceActor?.IsPlaying() ?? false;
	}

	public ALevelSequenceActor? GetPlayingSequenceActor()
	{
		ALevelSequenceActor? obj = ManualTickDriver?.GetSequenceActor();
		if (obj == null)
		{
			SimpleLevelSequenceActor? simpleSequenceActor = SimpleSequenceActor;
			if (simpleSequenceActor == null)
			{
				return null;
			}
			obj = simpleSequenceActor.GetSequenceActor();
		}
		return obj;
	}

	public bool IsPlayToMarkFinished(string mark)
	{
		if (LockedDriveMode == ESequenceTickMode.ManualTick)
		{
			if (ManualTickDriver == null || ManualTickDriver.IsPlaying())
			{
				return false;
			}
			float? markTimeInSeconds = ManualTickDriver.GetMarkTimeInSeconds(mark);
			if (!markTimeInSeconds.HasValue)
			{
				return false;
			}
			return MathF.Abs(ManualTickDriver.GetCurrentSeconds() - markTimeInSeconds.Value) <= 0.001f;
		}
		if (SimpleSequenceActor == null)
		{
			return false;
		}
		int? num = (int?)SimpleSequenceActor.GetMarkValue(mark);
		if (!num.HasValue)
		{
			return false;
		}
		if (IsPlaying())
		{
			return false;
		}
		return SimpleSequenceActor.GetCurrentFrame() == num.Value;
	}

	public bool IsPlayBetweenMarks(string startMark, string endMark)
	{
		if (LockedDriveMode == ESequenceTickMode.ManualTick)
		{
			if (ManualTickDriver == null)
			{
				return false;
			}
			float? markTimeInSeconds = ManualTickDriver.GetMarkTimeInSeconds(startMark);
			float? markTimeInSeconds2 = ManualTickDriver.GetMarkTimeInSeconds(endMark);
			if (!markTimeInSeconds.HasValue || !markTimeInSeconds2.HasValue)
			{
				return false;
			}
			float num = MathF.Min(markTimeInSeconds.Value, markTimeInSeconds2.Value);
			float num2 = MathF.Max(markTimeInSeconds.Value, markTimeInSeconds2.Value);
			float currentSeconds = ManualTickDriver.GetCurrentSeconds();
			if (currentSeconds >= num)
			{
				return currentSeconds <= num2;
			}
			return false;
		}
		if (SimpleSequenceActor == null)
		{
			return false;
		}
		double? markValue = SimpleSequenceActor.GetMarkValue(startMark);
		double? markValue2 = SimpleSequenceActor.GetMarkValue(endMark);
		if (!markValue.HasValue || !markValue2.HasValue)
		{
			return false;
		}
		double num3 = Math.Min(markValue.Value, markValue2.Value);
		double num4 = Math.Max(markValue.Value, markValue2.Value);
		int currentFrame = SimpleSequenceActor.GetCurrentFrame();
		if ((double)currentFrame >= num3)
		{
			return (double)currentFrame <= num4;
		}
		return false;
	}

	public ISequenceProgressController? CreateSequenceProgressController(string sequencePath)
	{
		if (StringUtils.IsBlank(sequencePath) || sequencePath == "None")
		{
			return null;
		}
		SplineConstrainedDragSequenceProgressController controller = new SplineConstrainedDragSequenceProgressController();
		LoadResourceAsyncWithQueue<ULevelSequence>(sequencePath, (Action<UObject?, string>)((UObject? data, string _) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			controller.OnSequenceLoaded((ULevelSequence)data, sequencePath);
		}), (EResourceLoadPriority)100);
		return controller;
	}
}
