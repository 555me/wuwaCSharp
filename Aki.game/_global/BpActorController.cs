using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;
using AkiClient.Game.Aki.Render.RuntimeBP.SceneCapture_3To2;
using AkiClient.Game.Aki.Render.RuntimeBP.SceneViedoPlay;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[TickController(0)]
public class BpActorController : ControllerBase
{
	public enum EPendingStopReason
	{
		OutOfAOI,
		ManualControl
	}

	internal class ActiveResourceGroup
	{
		public UMediaPlayer MediaPlayer;

		public UMediaTexture MediaTexture;

		public HashSet<MediaPlayForModel_Special_C> Actors;

		public ActiveResourceGroup(UMediaPlayer mediaPlayer, UMediaTexture mediaTexture, HashSet<MediaPlayForModel_Special_C> actors)
		{
			MediaPlayer = mediaPlayer;
			MediaTexture = mediaTexture;
			Actors = actors;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSceneCapture3To2Rt_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_SceneCapture_3To2_C actor;

		private string _003CrtPath_003E5__2;

		private Awaiter<UTextureRenderTarget2D> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UTextureRenderTarget2D> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				_003CrtPath_003E5__2 = ((FSoftObjectPtr)actor.RTSoft).ToAssetPathName();
				if (!string.IsNullOrEmpty(_003CrtPath_003E5__2) && !(_003CrtPath_003E5__2 == "None"))
				{
					val = new LoadAsyncPromise<UTextureRenderTarget2D>(_003CrtPath_003E5__2, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTextureRenderTarget2D>, _003CLoadSceneCapture3To2Rt_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				}
				Log.Instance.Error((ELogModule)83, (ELogAuthor)105, "[BpActorController] BP_SceneCapture_3To2_C未配置RTSoft", new ReadOnlySpan<(string, object)>(("Actor", (object)actor)));
				goto end_IL_0007;
				IL_00d9:
				UTextureRenderTarget2D result = val.GetResult();
				if (!((UnrealObject)actor).IsValid())
				{
					Log.Instance.Warn((ELogModule)83, (ELogAuthor)105, "[BpActorController] RTSoft加载完成后BP_SceneCapture_3To2_C已失效", new ReadOnlySpan<(string, object)>(("RTSoft", (object)_003CrtPath_003E5__2)));
				}
				else if (result == null || !((UnrealObject)result).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Actor", actor);
					buffer[1] = ("RTSoft", _003CrtPath_003E5__2);
					instance.Error((ELogModule)83, (ELogAuthor)105, "[BpActorController] BP_SceneCapture_3To2_C RTSoft加载失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					actor.RT = result;
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Actor", actor);
					buffer2[1] = ("RTSoft", _003CrtPath_003E5__2);
					buffer2[2] = ("RT", result);
					instance2.Info((ELogModule)83, (ELogAuthor)105, "[BpActorController] BP_SceneCapture_3To2_C RTSoft加载完成", (ReadOnlySpan<(string, object)>)buffer2);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrtPath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrtPath_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryLoadSpecialMediaActorAsset_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BpActorController _003C_003E4__this;

		private Awaiter<UMediaActorAsset> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BpActorController bpActorController = _003C_003E4__this;
			try
			{
				Awaiter<UMediaActorAsset> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (!bpActorController.LoadingSpecialActorAsset && !bpActorController.SpecialActorAssetLoadCompleted)
				{
					bpActorController.LoadingSpecialActorAsset = true;
					val = new LoadAsyncPromise<UMediaActorAsset>("/Game/Aki/Render/RuntimeBP/SceneViedoPlay/SpecialMediaPlayActorAsset.SpecialMediaPlayActorAsset", (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMediaActorAsset>, _003CTryLoadSpecialMediaActorAsset_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				UMediaActorAsset result = val.GetResult();
				if (bpActorController.LoadingSpecialActorAsset)
				{
					bpActorController.LoadingSpecialActorAsset = false;
					bpActorController.SpecialActorAssetLoadCompleted = true;
					if (result == null)
					{
						Log.Instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] LoadAsset失败: MediaAssetPool 加载失败", default(ReadOnlySpan<(string, object)>));
					}
					else if (bpActorController.DebugSpecialMediaSingleModeEnabled)
					{
						UMediaPlayer val2 = ((result.MediaPlayerArray.Num() > 0) ? result.MediaPlayerArray[0] : null);
						UMediaTexture val3 = ((result.MediaTextureArray.Num() > 0) ? result.MediaTextureArray[0] : null);
						if (val2 != null && val3 != null)
						{
							bpActorController.DebugFixedMediaPlayer = val2;
							bpActorController.DebugFixedMediaTexture = val3;
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("DebugFixedMediaPlayer", val2);
							buffer[1] = ("DebugFixedMediaTexture", val3);
							instance.Info((ELogModule)83, (ELogAuthor)80, "[BpActorController] TryLoadSpecialMediaActorAsset: 单资源调试模式, 已从DA直接加载固定资源", (ReadOnlySpan<(string, object)>)buffer);
						}
						else
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("MediaPlayerArrayNum", result.MediaPlayerArray.Num());
							buffer2[1] = ("MediaTextureArrayNum", result.MediaTextureArray.Num());
							instance2.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] TryLoadSpecialMediaActorAsset: 单资源调试模式, DA中没有可用的Player或Texture", (ReadOnlySpan<(string, object)>)buffer2);
						}
					}
					else if (bpActorController.AvailableMediaPlayerPool.Count == 0)
					{
						for (int i = 0; i < result.MediaPlayerArray.Num(); i++)
						{
							UMediaPlayer item = result.MediaPlayerArray[i];
							UMediaTexture item2 = result.MediaTextureArray[i];
							bpActorController.AvailableMediaPlayerPool.Add(item);
							bpActorController.AvailableMediaTexturePool.Add(item2);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int AOI_OFFSET = 1000;

	private const int MEDIA_ACTOR_TICK_FEQ = 30;

	private readonly FName MEDIA_ACTOR_GROUP = new FName("MediaActor");

	private const int MEDIA_ACTOR_CHECKFRAME_CLOSE = 10;

	private const int MEDIA_ACTOR_CHECKFRAME_PLAY = 15;

	private readonly FName MEDIA_ACTOR_GROUP_EXTRA = new FName("MediaActor_Extra");

	private const int MEDIA_ACTOR_EXTRA_CHECKFRAME_CLOSE = 20;

	private const int MEDIA_ACTOR_EXTRA_CHECKFRAME_PLAY = 25;

	private readonly FName MEDIA_ACTOR_GROUP_SPECIAL = new FName("MediaActor_Special");

	private readonly FName SCENE_CAPTURE_3TO2_GROUP = new FName("SceneCapture_3To2");

	private const int MEDIA_ACTOR_SPECIAL_MAX_ACTIVE = 5;

	private const int MEDIA_ACTOR_SPECIAL_FRAMES_PER_ACTION = 5;

	private const string SpecialMediaActorAssetPoolDAPath = "/Game/Aki/Render/RuntimeBP/SceneViedoPlay/SpecialMediaPlayActorAsset.SpecialMediaPlayActorAsset";

	private const int DAY_MINITE_START = 360;

	private const int DAY_MINITE_END = 1080;

	public bool DebugMediaDisabled;

	public bool DebugSpecialMediaDisabled;

	public bool DebugSpecialMediaSingleModeEnabled;

	private UMediaPlayer? DebugFixedMediaPlayer;

	private UMediaTexture? DebugFixedMediaTexture;

	private int BpMediaActorTickInternal;

	private readonly HashSet<IBPI_SceneBp_C> MediaActors = new HashSet<IBPI_SceneBp_C>();

	private IBPI_SceneBp_C? LastActiveMediaActor;

	private readonly HashSet<IBPI_SceneBp_C> MediaActors_Extra = new HashSet<IBPI_SceneBp_C>();

	private IBPI_SceneBp_C? LastActiveMediaActor_Extra;

	private readonly HashSet<IBPI_DayNightEvent_C> DayNightActors = new HashSet<IBPI_DayNightEvent_C>();

	private bool LoadingSpecialActorAsset;

	private bool SpecialActorAssetLoadCompleted;

	private readonly List<UMediaPlayer> AvailableMediaPlayerPool = new List<UMediaPlayer>();

	private readonly List<UMediaTexture> AvailableMediaTexturePool = new List<UMediaTexture>();

	private readonly HashSet<MediaPlayForModel_Special_C> RegisterMediaActors_Special = new HashSet<MediaPlayForModel_Special_C>();

	private readonly Dictionary<PDA_MediaPlayDataAsset_C, ActiveResourceGroup> ActiveResourceGroups = new Dictionary<PDA_MediaPlayDataAsset_C, ActiveResourceGroup>();

	private readonly List<MediaPlayForModel_Special_C> PendingPlayMediaActors_Special = new List<MediaPlayForModel_Special_C>();

	private readonly List<MediaPlayForModel_Special_C> PendingCloseMediaActors_Special = new List<MediaPlayForModel_Special_C>();

	private readonly HashSet<MediaPlayForModel_Special_C> PendingReleaseMediaActors_Special = new HashSet<MediaPlayForModel_Special_C>();

	private int FrameCounter;

	private bool? IsDayState;

	private readonly HashSet<IBPI_DayNightEvent_C> PendingRemoveDayNightActors = new HashSet<IBPI_DayNightEvent_C>();

	private readonly List<MediaPlayForModel_Special_C> TempInvalidReleaseActors = new List<MediaPlayForModel_Special_C>();

	private static BpActorController? _Instance;

	public static BpActorController Instance => _Instance;

	public void SetDebugMediaDisabled(bool disabled)
	{
		DebugMediaDisabled = disabled;
		if (DebugMediaDisabled)
		{
			LastActiveMediaActor?.Stop();
			LastActiveMediaActor = null;
			LastActiveMediaActor_Extra?.Stop();
			LastActiveMediaActor_Extra = null;
		}
	}

	public void SetDebugSpecialMediaDisabled(bool disabled)
	{
		DebugSpecialMediaDisabled = disabled;
		if (!DebugSpecialMediaDisabled)
		{
			return;
		}
		foreach (ActiveResourceGroup value in ActiveResourceGroups.Values)
		{
			foreach (MediaPlayForModel_Special_C actor in value.Actors)
			{
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					actor.Stop();
				}
			}
		}
		ActiveResourceGroups.Clear();
		PendingPlayMediaActors_Special.Clear();
		PendingCloseMediaActors_Special.Clear();
		PendingReleaseMediaActors_Special.Clear();
	}

	public void SetDebugSpecialMediaSingleModeEnabled(bool enabled)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		DebugSpecialMediaSingleModeEnabled = enabled;
		if (DebugSpecialMediaSingleModeEnabled)
		{
			foreach (ActiveResourceGroup value in ActiveResourceGroups.Values)
			{
				foreach (MediaPlayForModel_Special_C actor in value.Actors)
				{
					if (actor != null && ((UnrealObject)actor).IsValid())
					{
						actor.Stop();
					}
				}
			}
			ActiveResourceGroups.Clear();
			PendingPlayMediaActors_Special.Clear();
			PendingCloseMediaActors_Special.Clear();
			PendingReleaseMediaActors_Special.Clear();
			DebugFixedMediaPlayer = null;
			DebugFixedMediaTexture = null;
			SpecialActorAssetLoadCompleted = false;
			LoadingSpecialActorAsset = false;
			UniTaskExtensions.Forget(TryLoadSpecialMediaActorAsset());
			Log.Instance.Info((ELogModule)83, (ELogAuthor)80, "[BpActorController] 已开启单资源调试模式, 正在从DA直接加载固定资源", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DebugFixedMediaPlayer = null;
			DebugFixedMediaTexture = null;
			WorldController.Instance.ForceGarbageCollection(bFullPurge: true);
			Log.Instance.Info((ELogModule)83, (ELogAuthor)80, "[BpActorController] 已关闭单资源调试模式", default(ReadOnlySpan<(string, object)>));
		}
	}

	private bool DebugImmediatePlayMedia_Special(MediaPlayForModel_Special_C actor, PDA_MediaPlayDataAsset_C dataAsset, int? pbDataId)
	{
		if (ActiveResourceGroups.Count > 0)
		{
			return false;
		}
		if (DebugFixedMediaPlayer == null || DebugFixedMediaTexture == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] DebugImmediatePlayMedia_Special: 固定资源尚未就绪(DA直接加载中)", new ReadOnlySpan<(string, object)>(("Actor", (object)actor)));
			return false;
		}
		actor.AllocatePlayerAsset(DebugFixedMediaPlayer, DebugFixedMediaTexture);
		actor.Start();
		ActiveResourceGroups[dataAsset] = new ActiveResourceGroup(DebugFixedMediaPlayer, DebugFixedMediaTexture, new HashSet<MediaPlayForModel_Special_C> { actor });
		return true;
	}

	private bool DebugImmediateStopMedia_Special(MediaPlayForModel_Special_C actor, PDA_MediaPlayDataAsset_C dataAsset, int? pbDataId, EPendingStopReason reason)
	{
		if (!ActiveResourceGroups.TryGetValue(dataAsset, out ActiveResourceGroup value) || !value.Actors.Contains(actor))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("Actor", actor);
			buffer[2] = ("DataAsset", dataAsset);
			buffer[3] = ("Reason", (reason == EPendingStopReason.OutOfAOI) ? "OutOfAOI" : "ManualControl");
			buffer[4] = ("IsMainPlayer", actor.IsMainPlayer);
			instance.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] DebugImmediateStopMedia_Special: Actor无需停止", (ReadOnlySpan<(string, object)>)buffer);
			return true;
		}
		value.Actors.Remove(actor);
		ActiveResourceGroups.Remove(dataAsset);
		actor.Stop();
		return true;
	}

	protected override bool OnInit()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		TArray<FGameBudgetBlueprintGroupConfig> val = new TArray<FGameBudgetBlueprintGroupConfig>();
		FGameBudgetBlueprintGroupConfig val2 = new FGameBudgetBlueprintGroupConfig();
		val2.Group = (EGameBudgetBlueprintGroup)2;
		val2.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.BlueprintSingleton").Value;
		FGameBudgetBlueprintGroupConfig val3 = new FGameBudgetBlueprintGroupConfig();
		val3.Group = (EGameBudgetBlueprintGroup)3;
		val3.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.SceneBlueprintActor").Value;
		FGameBudgetBlueprintGroupConfig val4 = new FGameBudgetBlueprintGroupConfig();
		val4.Group = (EGameBudgetBlueprintGroup)7;
		val4.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.FarBlueprintActor").Value;
		FGameBudgetBlueprintGroupConfig val5 = new FGameBudgetBlueprintGroupConfig();
		val5.Group = (EGameBudgetBlueprintGroup)4;
		val5.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.SuperFarBlueprintActor").Value;
		FGameBudgetBlueprintGroupConfig val6 = new FGameBudgetBlueprintGroupConfig();
		val6.Group = (EGameBudgetBlueprintGroup)5;
		val6.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.DynamicPhysicsInteractionActor").Value;
		FGameBudgetBlueprintGroupConfig val7 = new FGameBudgetBlueprintGroupConfig();
		val7.Group = (EGameBudgetBlueprintGroup)6;
		val7.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.StaticPhysicsInteractionActor").Value;
		FGameBudgetBlueprintGroupConfig val8 = new FGameBudgetBlueprintGroupConfig();
		val8.Group = (EGameBudgetBlueprintGroup)8;
		val8.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.HighPriorityPhysicsInteractionActor").Value;
		FGameBudgetBlueprintGroupConfig val9 = new FGameBudgetBlueprintGroupConfig();
		val9.Group = (EGameBudgetBlueprintGroup)9;
		val9.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.SpecialBlueprintActor").Value;
		FGameBudgetBlueprintGroupConfig val10 = new FGameBudgetBlueprintGroupConfig();
		val10.Group = (EGameBudgetBlueprintGroup)10;
		val10.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.SparseGridPhysicsInteractionActor").Value;
		FGameBudgetBlueprintGroupConfig val11 = new FGameBudgetBlueprintGroupConfig();
		val11.Group = (EGameBudgetBlueprintGroup)11;
		val11.GameBudgetGroupName = FNameUtil.GetDynamicFName("BlueprintTick.ScreenDecalActor").Value;
		val.Add(val2);
		val.Add(val3);
		val.Add(val4);
		val.Add(val5);
		val.Add(val6);
		val.Add(val7);
		val.Add(val8);
		val.Add(val9);
		val.Add(val10);
		val.Add(val11);
		UKuroGameBudgetBlueprintDefine.Initialize(ref val);
		EventSystem.Instance.Add<int>(EEventName.SetEnvironmentInteraction, OnSetEnvironmentInteraction);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int>(EEventName.SetEnvironmentInteraction, OnSetEnvironmentInteraction);
		UKuroGameBudgetBlueprintDefine.Clear();
		return true;
	}

	private void OnSetEnvironmentInteraction(int value)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UWorldSubsystem worldSubsystem = USubsystemBlueprintLibrary.GetWorldSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroGameBudgetSubSystem.StaticClass()));
		UKuroGameBudgetSubSystem val = (UKuroGameBudgetSubSystem)(object)((worldSubsystem is UKuroGameBudgetSubSystem) ? worldSubsystem : null);
		if (val != null)
		{
			val.SetEnvInteractChange(value > 0);
		}
	}

	public void RegisterBpActor(FName groupTag, IBPI_SceneBp_C sceneBp)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (sceneBp == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "BpActorController sceneBp 是空的", default(ReadOnlySpan<(string, object)>));
		}
		else if (groupTag == MEDIA_ACTOR_GROUP)
		{
			AActor val = (AActor)((sceneBp is AActor) ? sceneBp : null);
			if (val == null)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "BpActorController MediaActor 只能放在Actor下实现接口", default(ReadOnlySpan<(string, object)>));
				return;
			}
			val.SetActorTickEnabled(false);
			MediaActors.Add(sceneBp);
		}
		else if (groupTag == MEDIA_ACTOR_GROUP_EXTRA)
		{
			AActor val2 = (AActor)((sceneBp is AActor) ? sceneBp : null);
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "BpActorController MediaActor_Extra 只能放在Actor下实现接口", default(ReadOnlySpan<(string, object)>));
				return;
			}
			val2.SetActorTickEnabled(false);
			MediaActors_Extra.Add(sceneBp);
		}
		else if (groupTag == MEDIA_ACTOR_GROUP_SPECIAL)
		{
			if (!(sceneBp is MediaPlayForModel_Special_C mediaPlayForModel_Special_C))
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] RegisterBpActor 失败: Actor类型错误", default(ReadOnlySpan<(string, object)>));
				return;
			}
			((AActor)mediaPlayForModel_Special_C).SetActorTickEnabled(false);
			RegisterMediaActors_Special.Add(mediaPlayForModel_Special_C);
			UniTaskExtensions.Forget(TryLoadSpecialMediaActorAsset());
		}
		else if (groupTag == SCENE_CAPTURE_3TO2_GROUP)
		{
			UObject item = (UObject)((sceneBp is UObject) ? sceneBp : null);
			if (!(sceneBp is BP_SceneCapture_3To2_C actor))
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)105, "[BpActorController] SceneCapture_3To2 Actor类型错误", new ReadOnlySpan<(string, object)>(("SceneBpActor", (object)item)));
			}
			else
			{
				UniTaskExtensions.Forget(LoadSceneCapture3To2Rt(actor));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "SceneBp 注册失败,没有对应的处理类型", default(ReadOnlySpan<(string, object)>));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSceneCapture3To2Rt_003Ed__47))]
	private UniTask LoadSceneCapture3To2Rt(BP_SceneCapture_3To2_C actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSceneCapture3To2Rt_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSceneCapture3To2Rt_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UnregisterBpActor(FName groupTag, IBPI_SceneBp_C sceneBp)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if (sceneBp == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "BpActorController sceneBp 是空的", default(ReadOnlySpan<(string, object)>));
		}
		else if (groupTag == MEDIA_ACTOR_GROUP)
		{
			if (!(sceneBp is AActor))
			{
				return;
			}
			MediaActors.Remove(sceneBp);
			if (MediaActors.Count == 0)
			{
				IBPI_SceneBp_C? lastActiveMediaActor = LastActiveMediaActor;
				AActor val = (AActor)((lastActiveMediaActor is AActor) ? lastActiveMediaActor : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					LastActiveMediaActor.Stop();
					LastActiveMediaActor = null;
				}
			}
		}
		else if (groupTag == MEDIA_ACTOR_GROUP_EXTRA)
		{
			if (!(sceneBp is AActor))
			{
				return;
			}
			MediaActors_Extra.Remove(sceneBp);
			if (MediaActors_Extra.Count == 0)
			{
				IBPI_SceneBp_C? lastActiveMediaActor_Extra = LastActiveMediaActor_Extra;
				AActor val2 = (AActor)((lastActiveMediaActor_Extra is AActor) ? lastActiveMediaActor_Extra : null);
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					LastActiveMediaActor_Extra.Stop();
					LastActiveMediaActor_Extra = null;
				}
			}
		}
		else if (groupTag == MEDIA_ACTOR_GROUP_SPECIAL)
		{
			if (!(sceneBp is MediaPlayForModel_Special_C mediaPlayForModel_Special_C))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SceneBpActor", sceneBp);
				buffer[1] = ("GroupTag", groupTag);
				instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] UnregisterBpActor失败: Actor类型错误", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			RegisterMediaActors_Special.Remove(mediaPlayForModel_Special_C);
			(bool, bool) tuple = RemovePendingSpecialMediaActor(mediaPlayForModel_Special_C);
			PDA_MediaPlayDataAsset_C mediaPlayDataAsset = mediaPlayForModel_Special_C.MediaPlayDataAsset;
			ActiveResourceGroup activeResourceGroup;
			if (mediaPlayDataAsset == null)
			{
				activeResourceGroup = null;
			}
			else
			{
				activeResourceGroup = (ActiveResourceGroups.TryGetValue(mediaPlayDataAsset, out ActiveResourceGroup value) ? value : null);
			}
			if (activeResourceGroup != null && activeResourceGroup.Actors.Remove(mediaPlayForModel_Special_C))
			{
				if (activeResourceGroup.Actors.Count == 0 || mediaPlayForModel_Special_C.IsMainPlayer)
				{
					ActiveResourceGroups.Remove(mediaPlayDataAsset);
					PendingReleaseMediaActors_Special.Add(mediaPlayForModel_Special_C);
				}
			}
			else if (!tuple.Item1)
			{
				_ = tuple.Item2;
			}
			if (RegisterMediaActors_Special.Count != 0)
			{
				return;
			}
			foreach (ActiveResourceGroup value2 in ActiveResourceGroups.Values)
			{
				foreach (MediaPlayForModel_Special_C actor in value2.Actors)
				{
					if (actor != null && ((UnrealObject)actor).IsValid())
					{
						actor.Stop();
					}
				}
			}
			ActiveResourceGroups.Clear();
			PendingPlayMediaActors_Special.Clear();
			PendingCloseMediaActors_Special.Clear();
			PendingReleaseMediaActors_Special.Clear();
			AvailableMediaPlayerPool.Clear();
			AvailableMediaTexturePool.Clear();
			SpecialActorAssetLoadCompleted = false;
			LoadingSpecialActorAsset = false;
		}
		else if (!(groupTag == SCENE_CAPTURE_3TO2_GROUP))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "SceneBp 反注册失败,没有对应的处理类型", default(ReadOnlySpan<(string, object)>));
		}
	}

	private (bool PendingPlayRemoved, bool PendingCloseRemoved) RemovePendingSpecialMediaActor(MediaPlayForModel_Special_C actor)
	{
		int num = PendingPlayMediaActors_Special.IndexOf(actor);
		bool flag = num != -1;
		if (flag)
		{
			PendingPlayMediaActors_Special.RemoveAt(num);
		}
		int num2 = PendingCloseMediaActors_Special.IndexOf(actor);
		bool flag2 = num2 != -1;
		if (flag2)
		{
			PendingCloseMediaActors_Special.RemoveAt(num2);
		}
		return (PendingPlayRemoved: flag, PendingCloseRemoved: flag2);
	}

	private bool CheckDayState()
	{
		return TimeOfDayController.Instance.CheckInMinuteSpan(360, 1080);
	}

	public void RegisterDayNightActor(IBPI_DayNightEvent_C dayNightBp)
	{
		if (!DayNightActors.Contains(dayNightBp))
		{
			DayNightActors.Add(dayNightBp);
			if (CheckDayState())
			{
				dayNightBp.OnEnterDay();
			}
			else
			{
				dayNightBp.OnEnterNight();
			}
		}
	}

	public void UnregisterDayNightActor(IBPI_DayNightEvent_C dayNightBp)
	{
		if (DayNightActors.Contains(dayNightBp))
		{
			DayNightActors.Remove(dayNightBp);
		}
	}

	public bool PendingPlayMedia_Special(MediaPlayForModel_Special_C actor, int? pbDataId)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("Actor", actor);
			instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingPlayMedia_Special失败: Actor无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!RegisterMediaActors_Special.Contains(actor))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", pbDataId);
			buffer2[1] = ("Actor", actor);
			buffer2[2] = ("DataAsset", actor.MediaPlayDataAsset);
			buffer2[3] = ("IsMainPlayer", actor.IsMainPlayer);
			instance2.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingPlayMedia_Special失败: Actor未注册", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		PDA_MediaPlayDataAsset_C mediaPlayDataAsset = actor.MediaPlayDataAsset;
		if (mediaPlayDataAsset == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", pbDataId);
			buffer3[1] = ("Actor", actor);
			buffer3[2] = ("IsMainPlayer", actor.IsMainPlayer);
			instance3.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingPlayMedia_Special失败: Actor没有MediaPlayDataAsset", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		ActiveResourceGroups.TryGetValue(mediaPlayDataAsset, out ActiveResourceGroup value);
		if (value != null && value.Actors.Contains(actor))
		{
			int num = PendingCloseMediaActors_Special.IndexOf(actor);
			if (num != -1)
			{
				PendingCloseMediaActors_Special.RemoveAt(num);
				return true;
			}
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("PbDataId", pbDataId);
			buffer4[1] = ("Actor", actor);
			buffer4[2] = ("DataAsset", mediaPlayDataAsset);
			buffer4[3] = ("IsMainPlayer", actor.IsMainPlayer);
			instance4.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingPlayMedia_Special忽略: Actor已在播放中", (ReadOnlySpan<(string, object)>)buffer4);
			return true;
		}
		if (DebugSpecialMediaSingleModeEnabled)
		{
			return DebugImmediatePlayMedia_Special(actor, mediaPlayDataAsset, pbDataId);
		}
		if (!PendingPlayMediaActors_Special.Contains(actor))
		{
			PendingPlayMediaActors_Special.Add(actor);
		}
		return true;
	}

	public bool PendingStopMedia_Special(MediaPlayForModel_Special_C actor, int? pbDataId, EPendingStopReason reason = EPendingStopReason.ManualControl)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("Actor", actor);
			instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingStopMedia_Special失败: Actor无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		PDA_MediaPlayDataAsset_C mediaPlayDataAsset = actor.MediaPlayDataAsset;
		if (mediaPlayDataAsset == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", pbDataId);
			buffer2[1] = ("Actor", actor);
			buffer2[2] = ("IsMainPlayer", actor.IsMainPlayer);
			instance2.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingStopMedia_Special失败: Actor没有MediaPlayDataAsset", (ReadOnlySpan<(string, object)>)buffer2);
			return true;
		}
		if (DebugSpecialMediaSingleModeEnabled)
		{
			return DebugImmediateStopMedia_Special(actor, mediaPlayDataAsset, pbDataId, reason);
		}
		if (!ActiveResourceGroups.TryGetValue(mediaPlayDataAsset, out ActiveResourceGroup value) || !value.Actors.Contains(actor))
		{
			int num = PendingPlayMediaActors_Special.IndexOf(actor);
			if (num != -1)
			{
				PendingPlayMediaActors_Special.RemoveAt(num);
				return true;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", pbDataId);
			buffer3[1] = ("Actor", actor);
			buffer3[2] = ("DataAsset", mediaPlayDataAsset);
			buffer3[3] = ("IsMainPlayer", actor.IsMainPlayer);
			instance3.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] PendingStopMedia_Special失败: Actor无需停止", (ReadOnlySpan<(string, object)>)buffer3);
			return true;
		}
		if (!PendingCloseMediaActors_Special.Contains(actor))
		{
			PendingCloseMediaActors_Special.Add(actor);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CTryLoadSpecialMediaActorAsset_003Ed__55))]
	private UniTask TryLoadSpecialMediaActorAsset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLoadSpecialMediaActorAsset_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLoadSpecialMediaActorAsset_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckDayNightChange()
	{
		if (DayNightActors.Count < 0)
		{
			return;
		}
		if (!IsDayState.HasValue)
		{
			IsDayState = CheckDayState();
			return;
		}
		bool flag = CheckDayState();
		if (IsDayState == flag)
		{
			return;
		}
		IsDayState = flag;
		if (flag)
		{
			foreach (IBPI_DayNightEvent_C dayNightActor in DayNightActors)
			{
				AActor val = (AActor)((dayNightActor is AActor) ? dayNightActor : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					dayNightActor.OnEnterDay();
				}
				else
				{
					PendingRemoveDayNightActors.Add(dayNightActor);
				}
			}
		}
		else
		{
			foreach (IBPI_DayNightEvent_C dayNightActor2 in DayNightActors)
			{
				AActor val2 = (AActor)((dayNightActor2 is AActor) ? dayNightActor2 : null);
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					dayNightActor2.OnEnterNight();
				}
				else
				{
					PendingRemoveDayNightActors.Add(dayNightActor2);
				}
			}
		}
		if (PendingRemoveDayNightActors.Count <= 0)
		{
			return;
		}
		foreach (IBPI_DayNightEvent_C pendingRemoveDayNightActor in PendingRemoveDayNightActors)
		{
			DayNightActors.Remove(pendingRemoveDayNightActor);
		}
		PendingRemoveDayNightActors.Clear();
	}

	protected override void OnTick(float delta)
	{
		CheckMediaActor();
		CheckDayNightChange();
	}

	private void CheckMediaActor()
	{
		if (MediaActors.Count > 0 || MediaActors_Extra.Count > 0)
		{
			if (DebugMediaDisabled)
			{
				return;
			}
			BpMediaActorTickInternal++;
			if (BpMediaActorTickInternal > 30)
			{
				BpMediaActorTickInternal = 0;
			}
			if (MediaActors.Count > 0)
			{
				if (BpMediaActorTickInternal == 10)
				{
					CheckMediaActorClose();
					return;
				}
				if (BpMediaActorTickInternal == 15)
				{
					CheckMediaActorPlay();
					return;
				}
			}
			if (MediaActors_Extra.Count > 0)
			{
				if (BpMediaActorTickInternal == 20)
				{
					CheckMediaActorClose_Extra();
					return;
				}
				if (BpMediaActorTickInternal == 25)
				{
					CheckMediaActorPlay_Extra();
				}
			}
		}
		if (RegisterMediaActors_Special.Count > 0 && !DebugSpecialMediaDisabled && SpecialActorAssetLoadCompleted)
		{
			HandleMediaActor_Special_OutOfAOI();
			FrameCounter++;
			if (FrameCounter >= 5)
			{
				FrameCounter = 0;
				ProcessMediaActorOneAction();
			}
		}
	}

	private void HandleMediaActor_Special_OutOfAOI()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		foreach (var (item, activeResourceGroup2) in ActiveResourceGroups)
		{
			foreach (MediaPlayForModel_Special_C actor in activeResourceGroup2.Actors)
			{
				if (((UnrealObject)actor).IsValid())
				{
					Vector val = Vector.Create();
					FVectorDouble val2 = ((AActor)actor).D_K2_GetActorLocation();
					val.FromUeVector(ref val2);
					double num = Vector.Dist(cameraLocation, val);
					int aoiRange = GetAoiRange(actor);
					if (aoiRange > 0 && (double)aoiRange < num && !PendingCloseMediaActors_Special.Contains(actor))
					{
						PendingStopMedia_Special(actor, null, EPendingStopReason.OutOfAOI);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray5<(string, object)> buffer = default;
						buffer[0] = ("Actor", actor);
						buffer[1] = ("DataAsset", item);
						buffer[2] = ("Distance", num);
						buffer[3] = ("AoiRange", aoiRange);
						buffer[4] = ("IsMainPlayer", actor.IsMainPlayer);
						instance.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] CheckMediaActor_Special_OutOfAOI: Actor超出AOI范围, 停止播放", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
			}
		}
	}

	private bool CheckMediaActor_Special_InAOI(MediaPlayForModel_Special_C actor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)actor).IsValid())
		{
			return false;
		}
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		Vector val = Vector.Create();
		FVectorDouble val2 = ((AActor)actor).D_K2_GetActorLocation();
		val.FromUeVector(ref val2);
		double num = Vector.Dist(cameraLocation, val);
		int aoiRange = GetAoiRange(actor);
		if (aoiRange == 0)
		{
			return true;
		}
		return num <= (double)aoiRange;
	}

	private bool HasPendingReleaseMediaResource()
	{
		TempInvalidReleaseActors.Clear();
		foreach (MediaPlayForModel_Special_C item in PendingReleaseMediaActors_Special)
		{
			if (item == null || !((UnrealObject)item).IsValid())
			{
				TempInvalidReleaseActors.Add(item);
			}
		}
		foreach (MediaPlayForModel_Special_C tempInvalidReleaseActor in TempInvalidReleaseActors)
		{
			PendingReleaseMediaActors_Special.Remove(tempInvalidReleaseActor);
		}
		return PendingReleaseMediaActors_Special.Count > 0;
	}

	private void ProcessMediaActorOneAction()
	{
		MediaPlayForModel_Special_C mediaPlayForModel_Special_C = null;
		if (PendingCloseMediaActors_Special.Count > 0)
		{
			mediaPlayForModel_Special_C = PendingCloseMediaActors_Special[0];
			PendingCloseMediaActors_Special.RemoveAt(0);
			if (mediaPlayForModel_Special_C == null || !((UnrealObject)mediaPlayForModel_Special_C).IsValid())
			{
				return;
			}
			PDA_MediaPlayDataAsset_C mediaPlayDataAsset = mediaPlayForModel_Special_C.MediaPlayDataAsset;
			if (mediaPlayDataAsset != null && ActiveResourceGroups.TryGetValue(mediaPlayDataAsset, out ActiveResourceGroup value) && value != null)
			{
				value.Actors.Remove(mediaPlayForModel_Special_C);
				if (value.Actors.Count == 0)
				{
					ActiveResourceGroups.Remove(mediaPlayDataAsset);
					PendingReleaseMediaActors_Special.Add(mediaPlayForModel_Special_C);
					mediaPlayForModel_Special_C.Stop();
				}
				else
				{
					mediaPlayForModel_Special_C.Stop();
				}
			}
		}
		else
		{
			if (PendingPlayMediaActors_Special.Count <= 0)
			{
				return;
			}
			mediaPlayForModel_Special_C = PendingPlayMediaActors_Special[0];
			PendingPlayMediaActors_Special.RemoveAt(0);
			if (mediaPlayForModel_Special_C == null || !((UnrealObject)mediaPlayForModel_Special_C).IsValid())
			{
				return;
			}
			PDA_MediaPlayDataAsset_C mediaPlayDataAsset2 = mediaPlayForModel_Special_C.MediaPlayDataAsset;
			if (mediaPlayDataAsset2 == null)
			{
				return;
			}
			ActiveResourceGroup value2;
			if (!RegisterMediaActors_Special.Contains(mediaPlayForModel_Special_C))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Actor", mediaPlayForModel_Special_C);
				buffer[1] = ("DataAsset", mediaPlayForModel_Special_C.MediaPlayDataAsset);
				buffer[2] = ("IsMainPlayer", mediaPlayForModel_Special_C.IsMainPlayer);
				instance.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] ProcessMediaActorOneAction: Actor已反注册, 跳过待播放请求", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!CheckMediaActor_Special_InAOI(mediaPlayForModel_Special_C))
			{
				PendingPlayMediaActors_Special.Add(mediaPlayForModel_Special_C);
			}
			else if (ActiveResourceGroups.TryGetValue(mediaPlayDataAsset2, out value2))
			{
				if (!value2.Actors.Contains(mediaPlayForModel_Special_C))
				{
					mediaPlayForModel_Special_C.AllocatePlayerAsset(value2.MediaPlayer, value2.MediaTexture);
					mediaPlayForModel_Special_C.IsMainPlayer = false;
					mediaPlayForModel_Special_C.Start();
					value2.Actors.Add(mediaPlayForModel_Special_C);
				}
			}
			else if (ActiveResourceGroups.Count >= 5)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("当前资源组数量", ActiveResourceGroups.Count);
				buffer2[1] = ("最大资源组数量", 5);
				buffer2[2] = ("Actor", mediaPlayForModel_Special_C);
				buffer2[3] = ("DataAsset", mediaPlayDataAsset2);
				buffer2[4] = ("IsMainPlayer", mediaPlayForModel_Special_C.IsMainPlayer);
				instance2.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] ProcessMediaActorOneAction: 资源组已满, 无法分配新资源", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else if ((AvailableMediaPlayerPool.Count == 0 || AvailableMediaTexturePool.Count == 0) && HasPendingReleaseMediaResource())
			{
				PendingPlayMediaActors_Special.Add(mediaPlayForModel_Special_C);
			}
			else if (AllocateToMediaPlayActor(mediaPlayForModel_Special_C))
			{
				UMediaPlayer shareMediaPlayer = mediaPlayForModel_Special_C.ShareMediaPlayer;
				UMediaTexture shareMediaTexture = mediaPlayForModel_Special_C.ShareMediaTexture;
				if (shareMediaPlayer != null && shareMediaTexture != null)
				{
					ActiveResourceGroup value3 = new ActiveResourceGroup(shareMediaPlayer, shareMediaTexture, new HashSet<MediaPlayForModel_Special_C> { mediaPlayForModel_Special_C });
					ActiveResourceGroups[mediaPlayDataAsset2] = value3;
					mediaPlayForModel_Special_C.IsMainPlayer = true;
					mediaPlayForModel_Special_C.Start();
				}
			}
		}
	}

	private bool AllocateToMediaPlayActor(MediaPlayForModel_Special_C actor)
	{
		if (AvailableMediaPlayerPool.Count == 0 || AvailableMediaTexturePool.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AvailableMediaPlayerPool", AvailableMediaPlayerPool.Count);
			buffer[1] = ("AvailableMediaTexturePool", AvailableMediaTexturePool.Count);
			instance.Error((ELogModule)83, (ELogAuthor)80, "[BpActorController] AllocateToMediaPlayActor失败: 没有可用的资源", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UMediaPlayer val = AvailableMediaPlayerPool[AvailableMediaPlayerPool.Count - 1];
		AvailableMediaPlayerPool.RemoveAt(AvailableMediaPlayerPool.Count - 1);
		UMediaTexture val2 = AvailableMediaTexturePool[AvailableMediaTexturePool.Count - 1];
		AvailableMediaTexturePool.RemoveAt(AvailableMediaTexturePool.Count - 1);
		val2.SetMediaPlayer(val);
		actor.AllocatePlayerAsset(val, val2);
		return true;
	}

	public void ReleaseFromMediaPlayActor(IBPI_SceneBp_C sceneBpActor)
	{
		if (!(sceneBpActor is MediaPlayForModel_Special_C mediaPlayForModel_Special_C) || !((UnrealObject)mediaPlayForModel_Special_C).IsValid())
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] ReleaseFromMediaPlayActor失败: sceneBpActor类型错误", new ReadOnlySpan<(string, object)>(("SceneBpActor", (object)sceneBpActor)));
			return;
		}
		PendingReleaseMediaActors_Special.Remove(mediaPlayForModel_Special_C);
		UMediaPlayer shareMediaPlayer = mediaPlayForModel_Special_C.ShareMediaPlayer;
		UMediaTexture shareMediaTexture = mediaPlayForModel_Special_C.ShareMediaTexture;
		PDA_MediaPlayDataAsset_C mediaPlayDataAsset = mediaPlayForModel_Special_C.MediaPlayDataAsset;
		if (shareMediaPlayer == null || shareMediaTexture == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("Actor", mediaPlayForModel_Special_C);
			buffer[1] = ("DataAsset", mediaPlayDataAsset);
			buffer[2] = ("ShareMediaPlayer", shareMediaPlayer);
			buffer[3] = ("ShareMediaTexture", shareMediaTexture);
			buffer[4] = ("IsMainPlayer", mediaPlayForModel_Special_C.IsMainPlayer);
			instance.Warn((ELogModule)83, (ELogAuthor)80, "[BpActorController] ReleaseFromMediaPlayActor失败: player或texture为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!DebugSpecialMediaSingleModeEnabled)
		{
			ActiveResourceGroup activeResourceGroup = ((mediaPlayDataAsset != null) ? ActiveResourceGroups.GetValueOrDefault(mediaPlayDataAsset) : null);
			if (activeResourceGroup?.MediaPlayer != shareMediaPlayer || activeResourceGroup.MediaTexture != shareMediaTexture)
			{
				AvailableMediaPlayerPool.Add(shareMediaPlayer);
				AvailableMediaTexturePool.Add(shareMediaTexture);
				shareMediaTexture.SetMediaPlayer((UMediaPlayer)null);
			}
		}
	}

	private int GetAoiRange(IBPI_SceneBp_C actor)
	{
		int ret = 0;
		actor.GetAoiRange(ref ret);
		return ret;
	}

	private bool GetShouldStopOnHide(IBPI_SceneBp_C actor)
	{
		bool ret = false;
		actor.ShouldStopOnHide(ref ret);
		return ret;
	}

	private void CheckMediaActorClose()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (MediaActors.Count <= 0)
		{
			return;
		}
		IBPI_SceneBp_C? lastActiveMediaActor = LastActiveMediaActor;
		AActor val = (AActor)((lastActiveMediaActor is AActor) ? lastActiveMediaActor : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		IBPI_SceneBp_C iBPI_SceneBp_C = null;
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		double num = double.MaxValue;
		foreach (IBPI_SceneBp_C mediaActor in MediaActors)
		{
			AActor val2 = (AActor)((mediaActor is AActor) ? mediaActor : null);
			Vector val3 = Vector.Create();
			FVectorDouble val4 = val2.D_K2_GetActorLocation();
			val3.FromUeVector(ref val4);
			double num2 = Vector.Dist(cameraLocation, val3);
			if (num2 < num && !GetShouldStopOnHide(mediaActor))
			{
				num = num2;
				iBPI_SceneBp_C = mediaActor;
			}
		}
		AActor val5 = (AActor)((iBPI_SceneBp_C is AActor) ? iBPI_SceneBp_C : null);
		if (val5 != null && ((UnrealObject)val5).IsValid() && LastActiveMediaActor == iBPI_SceneBp_C)
		{
			int aoiRange = GetAoiRange(iBPI_SceneBp_C);
			if (aoiRange > 0 && (double)(aoiRange + 1000) < num)
			{
				LastActiveMediaActor.Stop();
				LastActiveMediaActor = null;
			}
		}
		else
		{
			LastActiveMediaActor.Stop();
			LastActiveMediaActor = null;
		}
	}

	private void CheckMediaActorPlay()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (MediaActors.Count <= 0)
		{
			return;
		}
		IBPI_SceneBp_C? lastActiveMediaActor = LastActiveMediaActor;
		AActor val = (AActor)((lastActiveMediaActor is AActor) ? lastActiveMediaActor : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return;
		}
		IBPI_SceneBp_C iBPI_SceneBp_C = null;
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		double num = double.MaxValue;
		foreach (IBPI_SceneBp_C mediaActor in MediaActors)
		{
			AActor val2 = (AActor)((mediaActor is AActor) ? mediaActor : null);
			Vector val3 = Vector.Create();
			FVectorDouble val4 = val2.D_K2_GetActorLocation();
			val3.FromUeVector(ref val4);
			double num2 = Vector.DistSquared(cameraLocation, val3);
			if (num2 < num && !GetShouldStopOnHide(mediaActor))
			{
				num = num2;
				iBPI_SceneBp_C = mediaActor;
			}
		}
		AActor val5 = (AActor)((iBPI_SceneBp_C is AActor) ? iBPI_SceneBp_C : null);
		if (val5 != null && ((UnrealObject)val5).IsValid())
		{
			num = Math.Sqrt(num);
			int aoiRange = GetAoiRange(iBPI_SceneBp_C);
			if (aoiRange > 0 && (double)aoiRange > num)
			{
				iBPI_SceneBp_C.Start();
				LastActiveMediaActor = iBPI_SceneBp_C;
			}
		}
	}

	private void CheckMediaActorClose_Extra()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (MediaActors_Extra.Count <= 0)
		{
			return;
		}
		IBPI_SceneBp_C? lastActiveMediaActor_Extra = LastActiveMediaActor_Extra;
		AActor val = (AActor)((lastActiveMediaActor_Extra is AActor) ? lastActiveMediaActor_Extra : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		IBPI_SceneBp_C iBPI_SceneBp_C = null;
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		double num = double.MaxValue;
		foreach (IBPI_SceneBp_C item in MediaActors_Extra)
		{
			AActor val2 = (AActor)((item is AActor) ? item : null);
			Vector val3 = Vector.Create();
			FVectorDouble val4 = val2.D_K2_GetActorLocation();
			val3.FromUeVector(ref val4);
			double num2 = Vector.Dist(cameraLocation, val3);
			if (num2 < num && !GetShouldStopOnHide(item))
			{
				num = num2;
				iBPI_SceneBp_C = item;
			}
		}
		AActor val5 = (AActor)((iBPI_SceneBp_C is AActor) ? iBPI_SceneBp_C : null);
		if (val5 != null && ((UnrealObject)val5).IsValid() && LastActiveMediaActor_Extra == iBPI_SceneBp_C)
		{
			int aoiRange = GetAoiRange(iBPI_SceneBp_C);
			if (aoiRange > 0 && (double)(aoiRange + 1000) < num)
			{
				LastActiveMediaActor_Extra.Stop();
				LastActiveMediaActor_Extra = null;
			}
		}
		else
		{
			LastActiveMediaActor_Extra.Stop();
			LastActiveMediaActor_Extra = null;
		}
	}

	private void CheckMediaActorPlay_Extra()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (MediaActors_Extra.Count <= 0)
		{
			return;
		}
		IBPI_SceneBp_C? lastActiveMediaActor_Extra = LastActiveMediaActor_Extra;
		AActor val = (AActor)((lastActiveMediaActor_Extra is AActor) ? lastActiveMediaActor_Extra : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return;
		}
		IBPI_SceneBp_C iBPI_SceneBp_C = null;
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		double num = double.MaxValue;
		foreach (IBPI_SceneBp_C item in MediaActors_Extra)
		{
			AActor val2 = (AActor)((item is AActor) ? item : null);
			Vector val3 = Vector.Create();
			FVectorDouble val4 = val2.D_K2_GetActorLocation();
			val3.FromUeVector(ref val4);
			double num2 = Vector.DistSquared(cameraLocation, val3);
			if (num2 < num && !GetShouldStopOnHide(item))
			{
				num = num2;
				iBPI_SceneBp_C = item;
			}
		}
		AActor val5 = (AActor)((iBPI_SceneBp_C is AActor) ? iBPI_SceneBp_C : null);
		if (val5 != null && ((UnrealObject)val5).IsValid())
		{
			num = Math.Sqrt(num);
			int aoiRange = GetAoiRange(iBPI_SceneBp_C);
			if (aoiRange > 0 && (double)aoiRange > num)
			{
				iBPI_SceneBp_C.Start();
				LastActiveMediaActor_Extra = iBPI_SceneBp_C;
			}
		}
	}

	public static BpActorController GetOrCreateInstance()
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
		_Instance = new BpActorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BpActorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BpActorController()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
	}
}
