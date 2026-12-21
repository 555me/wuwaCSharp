using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.NPC.Common;
using AkiClient.Game.Aki.Character.Vehicle.Seq;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.NpcSequencePerform;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class ActorAssistant : SeqBaseAssistant
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAllStopPromise_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActorAssistant _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0504: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_0567: Unknown result type (might be due to invalid IL or missing references)
			//IL_056c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0570: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActorAssistant actorAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					actorAssistant.Promise = new CustomPromise<bool>();
					if (PlotModel.Instance.InSeamlessFormation)
					{
						UniTask val3 = PlotController.Instance.CheckFormation();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAllStopPromise_003Ed__39>(ref val2, ref this);
							return;
						}
						goto IL_009a;
					}
					goto IL_00a1;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0444;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_051b;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0444:
					result = val.GetResult();
					goto end_IL_000e;
					IL_051b:
					result = val.GetResult();
					goto end_IL_000e;
					IL_009a:
					val2.GetResult();
					goto IL_00a1;
					IL_00a1:
					actorAssistant.TeleportToFinal();
					actorAssistant.PredictSuppressor.Begin(Global.BaseCharacter);
					actorAssistant.ReleaseBindingEntity();
					actorAssistant.Model.BindingEntityMap.Clear();
					actorAssistant.PreLoadMouthAssetMap.Clear();
					if (actorAssistant.Model.IsSeamless && FlowController.Instance.CollectSeamlessFinalize(ESeamlessFinalizeFlag.ActorAllStop))
					{
						result = true;
					}
					else
					{
						bool flag = false;
						actorAssistant.SwitchingNpcList.Clear();
						HashSet<Entity>.Enumerator enumerator = SequenceModel.Instance.NeedHideNpcSet.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								Entity current = enumerator.Current;
								CreatureController.Instance.SetEntityEnable(current, enable: true, "显示NPC");
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						if (FlowController.Instance.HasPendingShowTalkOrSequenceDataAction())
						{
							Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "当前 FlowState 后续仍有演出，跳过 Seq 混出等待", default(ReadOnlySpan<(string, object)>));
							actorAssistant.HideBattleActor(valid: false);
							actorAssistant.PreLoadNpcMap.Clear();
							PlotBlendController instance = PlotBlendController.Instance;
							SequenceModel instance2 = SequenceModel.Instance;
							object sourceId;
							if (instance2 == null)
							{
								sourceId = null;
							}
							else
							{
								PlaySequenceData? config = instance2.Config;
								sourceId = ((config != null) ? config.Path : null);
							}
							UniTaskExtensions.Forget<bool>(instance.TryExecuteBlend((string?)sourceId));
							actorAssistant.DeleteBindingActor();
							actorAssistant.Promise = null;
							result = true;
						}
						else
						{
							if (actorAssistant.PreLoadNpcMap != null && actorAssistant.PreLoadNpcMap.Count > 0 && actorAssistant.Model.BlendOutCharacters != null)
							{
								Dictionary<int, TsBaseCharacter>.KeyCollection.Enumerator enumerator2 = actorAssistant.PreLoadNpcMap.Keys.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										int current2 = enumerator2.Current;
										if (!actorAssistant.PreLoadNpcMap.TryGetValue(current2, out TsBaseCharacter value) || !((UnrealObject)value).IsValid() || actorAssistant.Model.BlendOutCharacters == null)
										{
											continue;
										}
										List<AActor>? blendOutCharacters = actorAssistant.Model.BlendOutCharacters;
										USkeletalMeshComponent mesh = ((ACharacter)value).Mesh;
										AActor val4 = FindBlendRoleByMesh(blendOutCharacters, (mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null);
										if (value != null && val4 != null)
										{
											if (SequenceUtils.BeginSeqSwitchPose(val4, val4, (AActor?)(object)value, actorAssistant.Model.SequenceData.AnimationBlendOutTime))
											{
												flag = true;
												actorAssistant.SwitchingNpcList.Add(value);
												Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]BeginSwitchPose 开始", new ReadOnlySpan<(string, object)>(("Actor", (object)value)));
											}
											else
											{
												Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]混合姿势派发失败", new ReadOnlySpan<(string, object)>(("Actor", (object)value)));
											}
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							AActor val5 = actorAssistant.Model.BlendOutCharacter;
							if (val5 == null)
							{
								val5 = actorAssistant.Model.SeqMainCharacter;
							}
							if (val5 != null)
							{
								actorAssistant.HideBattleActor(valid: false);
								AActor val6 = val5;
								TsBaseCharacter baseCharacter = Global.BaseCharacter;
								if (!actorAssistant.Model.DoNotHandlePlayerForControlEntityMode && baseCharacter != null && CanSwitchPose(SequenceUtils.GetSeqBlendMesh(val6), ((ACharacter)baseCharacter).Mesh, "混出"))
								{
									flag = true;
									if (SequenceUtils.BeginSeqSwitchPose(val6, val6, (AActor?)(object)baseCharacter, actorAssistant.Model.SequenceData.AnimationBlendOutTime))
									{
										actorAssistant.CapturedPitchBlendTime = actorAssistant.Model.SequenceData.AnimationBlendOutTime;
									}
									if (flag)
									{
										actorAssistant.Model.BeginSwitchFrame = 2f;
										actorAssistant.Model.WaitSwitchTargetVisible = true;
										actorAssistant.Model.SwitchTargetWaitFrame = 0;
									}
									val = actorAssistant.Promise.Promise.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 3);
										_003C_003Eu__2 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAllStopPromise_003Ed__39>(ref val, ref this);
										return;
									}
									break;
								}
								if (flag)
								{
									actorAssistant.Model.BeginSwitchFrame = 2f;
									actorAssistant.Model.WaitSwitchTargetVisible = false;
									actorAssistant.Model.SwitchTargetWaitFrame = 0;
									val = actorAssistant.Promise.Promise.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAllStopPromise_003Ed__39>(ref val, ref this);
										return;
									}
									goto IL_0444;
								}
								PlotBlendController instance3 = PlotBlendController.Instance;
								SequenceModel instance4 = SequenceModel.Instance;
								object sourceId2;
								if (instance4 == null)
								{
									sourceId2 = null;
								}
								else
								{
									PlaySequenceData? config2 = instance4.Config;
									sourceId2 = ((config2 != null) ? config2.Path : null);
								}
								instance3.TryExecuteBlend((string?)sourceId2);
								actorAssistant.DeleteBindingActor();
								actorAssistant.Promise = null;
								result = true;
							}
							else
							{
								if (flag)
								{
									actorAssistant.Model.BeginSwitchFrame = 2f;
									actorAssistant.Model.WaitSwitchTargetVisible = false;
									actorAssistant.Model.SwitchTargetWaitFrame = 0;
									val = actorAssistant.Promise.Promise.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__2 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAllStopPromise_003Ed__39>(ref val, ref this);
										return;
									}
									goto IL_051b;
								}
								actorAssistant.Promise = null;
								result = true;
							}
						}
					}
					goto end_IL_000e;
				}
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CBeginLoadMouthAssetPromise_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActorAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActorAssistant actorAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				actorAssistant.LoadMouthAnimPromise = new CustomPromise<bool>();
				actorAssistant.CurLoadMouthIndex = 0;
				actorAssistant.PreLoadMouthAssetMap.Clear();
				if (actorAssistant.PreLoadMouthAssetName == null)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "预加载口型资源为空", default(ReadOnlySpan<(string, object)>));
					result = true;
				}
				else
				{
					if (actorAssistant.PreLoadMouthAssetName.Count != 0)
					{
						actorAssistant.LoadMouthAssetInternal();
						val = actorAssistant.LoadMouthAnimPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBeginLoadMouthAssetPromise_003Ed__62>(ref val, ref this);
							return;
						}
						goto IL_00ef;
					}
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "预加载口型资源为空", default(ReadOnlySpan<(string, object)>));
					result = true;
				}
				goto end_IL_000e;
				IL_00ef:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private const float BindingActorAnimBlendOutTime = 0.2f;

	private const int MaxSwitchTargetWaitFrame = 10;

	private readonly PredictMotionSuppressor PredictSuppressor = new PredictMotionSuppressor();

	private WaitEntityTask? WaitBindingEntityTask;

	private TimerHandle? BlendActionTimer;

	private int CharacterLoading = -1;

	private int MeshLoading = -1;

	private UAnimSequence? CurMouthAsset;

	private readonly List<UAnimInstance> CurDialogueUnison = new List<UAnimInstance>();

	public List<string> PreLoadMouthAssetName = new List<string>();

	public int CurLoadMouthIndex;

	public Dictionary<string, UAnimSequence> PreLoadMouthAssetMap = new Dictionary<string, UAnimSequence>();

	private CustomPromise<bool>? LoadMouthAnimPromise;

	private bool ControllingEntity;

	private readonly SequenceMotionInheritHandler DefaultMotionInheritHandler = new SequenceMotionInheritHandler();

	private readonly MechaSequenceMotionInheritHandler MechaMotionInheritHandler = new MechaSequenceMotionInheritHandler();

	private SequenceMotionInheritHandler? CapturedMotionInheritHandler;

	private float CapturedVelocityCmPerSecond;

	private float CapturedPitchBlendTime;

	public Dictionary<int, TsBaseCharacter> PreLoadNpcMap = new Dictionary<int, TsBaseCharacter>();

	private readonly List<TsBaseCharacter> SwitchingNpcList = new List<TsBaseCharacter>();

	private bool FollowingPlayerChangeWhileHide;

	public Dictionary<int, Entity> NpcEntityMap = new Dictionary<int, Entity>();

	private Vector StartBlendFromLocation = Vector.Create();

	private Rotator StartBlendFromRotation = Rotator.Create();

	private Vector StartBlendToLocation = Vector.Create();

	private Rotator StartBlendToRotation = Rotator.Create();

	private Ticker? StartBlendTicker;

	private Ticker? StartBlendPreTicker;

	private bool StartBlendFirstTickPending;

	private bool StartBlendHolding;

	private int StartBlendHoldTick;

	private const float AUTO_BLEND_MIN_SPEED = 50f;

	private const float AUTO_BLEND_TIME_MIN = 0.2f;

	private const float AUTO_BLEND_TIME_MAX = 3f;

	private const float START_BLEND_DEBUG_DURATION = 10f;

	private const int START_BLEND_HOLD_MAX_TICKS = 5;

	public override void Load(Action<bool>? callback = null)
	{
		CreateBindingActor();
		MakeNpcMap();
		WaitBindingEntities((Dictionary<FName, List<EntityHandle>>? tagEntities) =>
		{
			FilterNearestEntity(tagEntities);
			HandleMainCharacter(callback);
		});
	}

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		ClearCapturedSequenceMotion();
		PlotSequenceInertiaKeeper.Instance.Stop("ActorAssistant.PreAllPlay");
		int num;
		if (!Model.DoNotHandlePlayerForControlEntityMode && Model.SequenceData.SaveFinalTransform)
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity != null && getCurrentEntity.Valid)
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				if (entity != null && ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.IsOnVehicle == true)
				{
					WorldEntity? entity2 = getCurrentEntity.Entity;
					num = ((entity2 != null && (int)(((Entity)entity2).GetComponent<CharacterDriveVehicleComponent>()?.VehicleType).GetValueOrDefault() == 5) ? 1 : 0);
					goto IL_00bd;
				}
			}
			num = 0;
			goto IL_00bd;
		}
		goto IL_00ff;
		IL_00ff:
		if (PreLoadNpcMap != null && PreLoadNpcMap.Count > 0 && Model.BlendInCharacters != null)
		{
			foreach (int key in PreLoadNpcMap.Keys)
			{
				if (!PreLoadNpcMap.TryGetValue(key, out TsBaseCharacter value) || !((UnrealObject)value).IsValid() || Model.BlendInCharacters == null)
				{
					continue;
				}
				List<AActor>? blendInCharacters = Model.BlendInCharacters;
				USkeletalMeshComponent mesh = ((ACharacter)value).Mesh;
				AActor roleSeq = FindBlendRoleByMesh(blendInCharacters, (mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null);
				if (value == null || roleSeq == null)
				{
					continue;
				}
				if (SequenceUtils.BeginSeqSwitchPose(roleSeq, (AActor?)(object)value, roleSeq, Model.SequenceData.AnimationBlendInTime))
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]BeginSwitchPose 开始", new ReadOnlySpan<(string, object)>(("Actor", (object)roleSeq)));
					TTimerAction val3 = default;
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Expected Obj, but got Unknown
						//IL_0023: Expected Obj, but got Unknown
						TimerSystemInstance instance = TimerSystem.Instance;
						TTimerAction val2 = val3;
						if (val2 == null)
						{
							val3 = (float __) =>
							{
								SequenceUtils.EndSeqSwitchPose(roleSeq, roleSeq);
								Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]EndSwitchPose 结束", new ReadOnlySpan<(string, object)>(("Actor", (object)roleSeq)));
							};
							TTimerAction val4 = val3;
							val3 = val3;
							val2 = val4;
						}
						instance.Next(val2, (Stat)null, (string)null);
					}), (Stat)null, (string)null);
					if (NpcEntityMap.TryGetValue(key, out Entity value2))
					{
						SequenceModel.Instance.NeedHideNpcSet.Add(value2);
					}
				}
				else
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]混合姿势派发失败", new ReadOnlySpan<(string, object)>(("Actor", (object)roleSeq)));
				}
			}
		}
		AActor val = Model.BlendInCharacter;
		if (val == null && !FlowController.Instance.HasPreviousShowTalkOrSequenceDataAction())
		{
			val = Model.SeqMainCharacter;
		}
		if (val != null)
		{
			AActor SeqRole = val;
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (!Model.DoNotHandlePlayerForControlEntityMode && baseCharacter != null && CanSwitchPose(((ACharacter)baseCharacter).Mesh, SequenceUtils.GetSeqBlendMesh(SeqRole), "混入"))
			{
				SequenceUtils.BeginSeqSwitchPose(SeqRole, (AActor?)(object)baseCharacter, SeqRole, Model.SequenceData.AnimationBlendInTime);
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					SequenceUtils.EndSeqSwitchPose(SeqRole, SeqRole);
				}), (Stat)null, (string)null);
			}
		}
		callback?.Invoke(obj: true);
		return;
		IL_00bd:
		TsBaseCharacter baseCharacter2 = Global.BaseCharacter;
		if (num == 0)
		{
			baseCharacter2?.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)baseCharacter2).CharacterMovement.DefaultLandMovementMode),
				CustomMode = 0,
				Context = "[Plot Sequence: ActorAssistant.PreAllPlay]"
			});
		}
		goto IL_00ff;
	}

	public override void PreEachPlay()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		if (!ControllingEntity)
		{
			ControlBindingEntity();
			ControllingEntity = true;
		}
		TArray<AActor> val = new TArray<AActor>();
		foreach (KeyValuePair<FName, AActor> item in Model.BindingActorMap)
		{
			FName key = item.Key;
			AActor value = item.Value;
			FHitResult val2 = new FHitResult();
			value.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val2, true);
			val.Empty(true);
			val.Add(value);
			if (key == SequenceDefine.HERO_TAG)
			{
				TArray<FName> val3 = new TArray<FName>();
				val3.Add(SequenceDefine.HERO_TAG);
				TArray<FName> val4 = val3;
				PlayerInfoModel instance = PlayerInfoModel.Instance;
				val4.Add((instance != null && instance.GetPlayerGender() == EPlayerGender.Male) ? SequenceDefine.MALE_TAG : SequenceDefine.FEMALE_TAG);
				TArray<FMovieSceneObjectBindingID> val5 = UKuroSequenceRuntimeFunctionLibrary.FindMatchAllTagsBinding(ref val3, Model.GetCurrentSequence());
				UKuroSequenceRuntimeFunctionLibrary.SetBindings(Model.CurLevelSeqActor, ref val5, ref val, false);
			}
			else
			{
				ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
				if (curLevelSeqActor != null)
				{
					curLevelSeqActor.SetBindingByTag(key, ref val, false, true);
				}
			}
			UActorComponent componentByClass = value.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			USkeletalMeshComponent val6 = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
			if (val6 != null)
			{
				UAnimInstance linkedAnimGraphInstanceByTag = val6.GetLinkedAnimGraphInstanceByTag(SequenceDefine.ABP_Base_Name);
				if (linkedAnimGraphInstanceByTag != null)
				{
					linkedAnimGraphInstanceByTag.Montage_MuteAllMontage();
				}
			}
		}
		foreach (KeyValuePair<FName, EntityHandle> item2 in Model.BindingEntityMap)
		{
			FName key2 = item2.Key;
			EntityHandle value2 = item2.Value;
			val.Empty(true);
			WorldEntity? entity = value2.Entity;
			AActor val7 = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
			if (val7 != null)
			{
				val.Add(val7);
				ALevelSequenceActor? curLevelSeqActor2 = Model.CurLevelSeqActor;
				if (curLevelSeqActor2 != null)
				{
					curLevelSeqActor2.SetBindingByTag(key2, ref val, false, true);
				}
			}
		}
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		FName val8 = ((instance2 != null && instance2.GetPlayerGender() == EPlayerGender.Male) ? SequenceDefine.FEMALE_TAG : SequenceDefine.MALE_TAG);
		ALevelSequenceActor? curLevelSeqActor3 = Model.CurLevelSeqActor;
		TArray<UObject> val9 = ((curLevelSeqActor3 != null) ? curLevelSeqActor3.GetBindingByTag(val8, true) : null);
		for (int i = 0; i < val9.Num(); i++)
		{
			UObject val10 = val9.Get(i);
			AActor val11 = (AActor)(object)((val10 is AActor) ? val10 : null);
			if (val11 == null)
			{
				continue;
			}
			ULevelSequencePlayer sequencePlayer = Model.CurLevelSeqActor.SequencePlayer;
			TArray<FMovieSceneObjectBindingID> val12 = ((sequencePlayer != null) ? ((UMovieSceneSequencePlayer)sequencePlayer).GetObjectBindings((UObject)(object)val11) : null);
			if (val12 == null)
			{
				continue;
			}
			for (int j = 0; j < val12.Num(); j++)
			{
				FMovieSceneObjectBindingID val13 = val12.Get(j);
				if ((UnrealScriptStructProxy)(object)val13 != (UnrealScriptStructProxy)null)
				{
					Model.CurLevelSeqActor.RemoveBinding(val13, val11);
				}
			}
		}
	}

	public override void EachStop()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<FName, AActor> item in Model.BindingActorMap)
		{
			AActor value = item.Value;
			FHitResult val = new FHitResult();
			value.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val, true);
		}
	}

	private void ClearCapturedSequenceMotion()
	{
		CapturedVelocityCmPerSecond = 0f;
		CapturedPitchBlendTime = 0f;
		CapturedMotionInheritHandler = null;
	}

	public void CaptureSequenceMotion()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ClearCapturedSequenceMotion();
		if (!Model.WillFinish() || Model.DoNotHandlePlayerForControlEntityMode)
		{
			return;
		}
		AActor val = Model.BlendOutCharacter ?? Model.SeqMainCharacter;
		if (!SequenceUtils.TryGetSequenceVelocityCmPerSecond(val, out var velocityCmPerSecond))
		{
			return;
		}
		bool flag = false;
		ALevelSequenceActor curLevelSeqActor = Model.CurLevelSeqActor;
		if (curLevelSeqActor != null && ((UnrealObject)curLevelSeqActor).IsValid())
		{
			TArray<UObject> bindingByTag = curLevelSeqActor.GetBindingByTag(SequenceDefine.MECHA_TAG, true);
			int num = bindingByTag.Num();
			for (int i = 0; i < num; i++)
			{
				if ((object)bindingByTag.Get(i) == val)
				{
					flag = true;
					break;
				}
			}
		}
		CapturedVelocityCmPerSecond = velocityCmPerSecond;
		CapturedMotionInheritHandler = (flag ? MechaMotionInheritHandler : DefaultMotionInheritHandler);
	}

	private void ApplyCapturedSequenceMotion()
	{
		SequenceMotionInheritHandler capturedMotionInheritHandler = CapturedMotionInheritHandler;
		float capturedVelocityCmPerSecond = CapturedVelocityCmPerSecond;
		float capturedPitchBlendTime = CapturedPitchBlendTime;
		ClearCapturedSequenceMotion();
		if (capturedMotionInheritHandler == null || Model.DoNotHandlePlayerForControlEntityMode)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return;
		}
		UCharacterMovementComponent characterMovement = ((ACharacter)baseCharacter).CharacterMovement;
		if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
		{
			USceneComponent rootComponent = ((AActor)baseCharacter).RootComponent;
			if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
			{
				capturedMotionInheritHandler.Apply(baseCharacter, capturedVelocityCmPerSecond, capturedPitchBlendTime);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAllStopPromise_003Ed__39))]
	public override UniTask<bool> AllStopPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAllStopPromise_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAllStopPromise_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDestroy()
	{
		PredictSuppressor.Release();
		MechaMotionInheritHandler.Release();
		base.OnDestroy();
	}

	public bool ShouldDelayEndSwitchPose()
	{
		bool flag = IsPlayerSwitchTargetPending();
		TsBaseCharacter tsBaseCharacter = FindPendingSwitchNpc();
		if (!flag && tsBaseCharacter == null)
		{
			return false;
		}
		AActor item = (AActor)(object)(flag ? Global.BaseCharacter : tsBaseCharacter);
		Model.SwitchTargetWaitFrame++;
		if (Model.SwitchTargetWaitFrame > 10)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[SwitchPose] 等待实机显示超时，强制结束混出", new ReadOnlySpan<(string, object)>(("Actor", (object)item)));
			return false;
		}
		return true;
	}

	private bool IsPlayerSwitchTargetPending()
	{
		if (!Model.WaitSwitchTargetVisible || Model.DoNotHandlePlayerForControlEntityMode)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			TsBaseCharacter actor = characterActorComponent.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				CharacterAnimationComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAnimationComponent>();
				if (component == null || !component.IsTemporaryHidden)
				{
					DisableEntityHandle? disableActorHandle = characterActorComponent.DisableActorHandle;
					if (disableActorHandle != null && disableActorHandle.Empty)
					{
						return ((AActor)characterActorComponent.Actor).bHidden;
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private TsBaseCharacter? FindPendingSwitchNpc()
	{
		foreach (TsBaseCharacter switchingNpc in SwitchingNpcList)
		{
			if (((UnrealObject)switchingNpc).IsValid() && (((AActor)switchingNpc).bHidden || !((AActor)switchingNpc).WasRecentlyRenderedOnScreen(0.2f)))
			{
				return switchingNpc;
			}
		}
		return null;
	}

	private static AActor? FindBlendRoleByMesh(List<AActor> candidates, USkeletalMesh? targetMesh)
	{
		if (targetMesh == null)
		{
			return null;
		}
		foreach (AActor candidate in candidates)
		{
			USkeletalMeshComponent seqBlendMesh = SequenceUtils.GetSeqBlendMesh(candidate);
			if (seqBlendMesh != null && ((USkinnedMeshComponent)seqBlendMesh).SkeletalMesh == targetMesh)
			{
				return candidate;
			}
		}
		return null;
	}

	private static bool CanSwitchPose(USkeletalMeshComponent? fromComp, USkeletalMeshComponent? toComp, string stage)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMesh val = ((fromComp != null) ? ((USkinnedMeshComponent)fromComp).SkeletalMesh : null);
		USkeletalMesh val2 = ((toComp != null) ? ((USkinnedMeshComponent)toComp).SkeletalMesh : null);
		if (fromComp == null || toComp == null || val == null || val2 == null)
		{
			return false;
		}
		if (val == val2)
		{
			return true;
		}
		if (((UnrealUObject)val).GetFName() == ((UnrealUObject)val2).GetFName())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Stage", stage);
			buffer[1] = ("FromMesh", val);
			buffer[2] = ("ToMesh", val2);
			instance.Warn((ELogModule)115, (ELogAuthor)75, "[SwitchPose] 替身与实机mesh同名但非同一资产，跳过动作混合", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		USkeleton skeleton = val.Skeleton;
		if (skeleton != null && skeleton == val2.Skeleton)
		{
			return true;
		}
		int numBones = ((USkinnedMeshComponent)toComp).GetNumBones();
		int num = 0;
		FName val3 = FNameUtil.NONE;
		for (int i = 0; i < numBones; i++)
		{
			FName boneName = ((USkinnedMeshComponent)toComp).GetBoneName(i);
			if (((USkinnedMeshComponent)fromComp).GetBoneIndex(boneName) < 0)
			{
				if (num == 0)
				{
					val3 = boneName;
				}
				num++;
			}
		}
		if (numBones > 0 && num == 0)
		{
			return true;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer2 = default;
		buffer2[0] = ("Stage", stage);
		buffer2[1] = ("FromMesh", val);
		buffer2[2] = ("ToMesh", val2);
		buffer2[3] = ("FromSkeleton", skeleton);
		buffer2[4] = ("ToSkeleton", val2.Skeleton);
		buffer2[5] = ("ToBoneNum", numBones);
		buffer2[6] = ("MissingNum", num);
		buffer2[7] = ("FirstMissingBone", val3);
		instance2.Warn((ELogModule)115, (ELogAuthor)75, "[SwitchPose] 替身与实机骨骼不一致，跳过动作混合", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	public void EndSwitchPose()
	{
		Model.WaitSwitchTargetVisible = false;
		AActor val = Model.BlendOutCharacter;
		if (val == null)
		{
			val = Model.SeqMainCharacter;
		}
		AActor actor = val;
		if (!Model.DoNotHandlePlayerForControlEntityMode)
		{
			SequenceUtils.EndSeqSwitchPose(actor, (AActor?)(object)Global.BaseCharacter);
		}
		foreach (int key in PreLoadNpcMap.Keys)
		{
			if (!PreLoadNpcMap.TryGetValue(key, out TsBaseCharacter value) || !((UnrealObject)value).IsValid() || Model.BlendOutCharacters == null)
			{
				continue;
			}
			List<AActor>? blendOutCharacters = Model.BlendOutCharacters;
			USkeletalMeshComponent mesh = ((ACharacter)value).Mesh;
			AActor val2 = FindBlendRoleByMesh(blendOutCharacters, (mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null);
			if (value != null && val2 != null)
			{
				if (SequenceUtils.EndSeqSwitchPose(val2, (AActor?)(object)value))
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]EndSwitchPose 结束", new ReadOnlySpan<(string, object)>(("Actor", (object)value)));
				}
				else
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[NPC Blend]结束混合派发失败", new ReadOnlySpan<(string, object)>(("Actor", (object)value)));
				}
			}
		}
		PreLoadNpcMap.Clear();
		SwitchingNpcList.Clear();
		DeleteBindingActor();
		ApplyCapturedSequenceMotion();
		if (Promise != null)
		{
			Promise.SetResult(true);
			Promise = null;
		}
	}

	public void TeleportToFinal()
	{
		if (Model.DoNotHandlePlayerForControlEntityMode)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && Model.SequenceData.SaveFinalTransform)
		{
			Transform lastTransform = Model.GetLastTransform();
			if (lastTransform != null)
			{
				HandleFinalPos(characterActorComponent, lastTransform);
			}
			else
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "SequenceData内缺失FinalPos，联系演出进行后处理", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private Vector GetBlendOutActorLocation(Transform finalTrans)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Vector location = finalTrans.GetLocation();
		TEnumAsByte<EPlotSequenceType> 类型 = Model.SequenceData.类型;
		if (类型 != TEnumAsByte<EPlotSequenceType>.op_Implicit(EPlotSequenceType.过场) && 类型 != TEnumAsByte<EPlotSequenceType>.op_Implicit(EPlotSequenceType.其他))
		{
			return location;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		USkeletalMeshComponent val = ((baseCharacter != null) ? ((ACharacter)baseCharacter).Mesh : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return location;
		}
		FVector relativeLocation = ((USceneComponent)val).RelativeLocation;
		Vector val2 = Vector.Create((double)relativeLocation.X, (double)relativeLocation.Y, (double)relativeLocation.Z);
		finalTrans.GetRotation().RotateVector(val2, val2);
		return Vector.Create(location.X - val2.X, location.Y - val2.Y, location.Z - val2.Z);
	}

	private void HandleFinalPos(CharacterActorComponent actorComp, Transform finalTrans)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null && entityHandle.Valid)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.IsOnVehicle == true)
			{
				WorldEntity? entity2 = entityHandle.Entity;
				if (entity2 != null && (int)(((Entity)entity2).GetComponent<CharacterDriveVehicleComponent>()?.VehicleType).GetValueOrDefault() == 5)
				{
					Vector val = Vector.Create();
					AActor val2 = null;
					foreach (KeyValuePair<FName, AActor> item in Model.BindingActorMap)
					{
						FName key = item.Key;
						AActor value = item.Value;
						if (key == SequenceDefine.MOTOR_TAG)
						{
							val2 = value;
							break;
						}
					}
					if (val2 != null && ((UnrealObject)val2).IsValid() && val2 is BP_BaseVehicle_Seq_V2_C)
					{
						BP_BaseVehicle_Seq_V2_C bP_BaseVehicle_Seq_V2_C = val2 as BP_BaseVehicle_Seq_V2_C;
						finalTrans.GetRotation().GetForwardVector(val);
						val.MultiplyEqual((double)bP_BaseVehicle_Seq_V2_C.velocity);
					}
					FVectorDouble targetPosition = new FVectorDouble(finalTrans.GetLocation().X, finalTrans.GetLocation().Y, finalTrans.GetLocation().Z);
					ITeleportContextParam param = new ITeleportContextParam
					{
						ClientReason = "Sequence最终位置同步",
						TargetPosition = targetPosition,
						TargetRotation = (IRotator?)(object)finalTrans.GetRotation().Rotator((Rotator)null),
						TeleportMode = ETeleportMode.NoLoading,
						NeedWaitStreaming = !Model.SequenceData.SaveFinalTransform,
						TargetSpeed = (IVector?)(object)val
					};
					TeleportController.Instance.TeleportPlayerInVehicle(param);
					goto IL_0255;
				}
			}
		}
		Vector blendOutActorLocation = GetBlendOutActorLocation(finalTrans);
		if (!actorComp.FixBornLocation("Sequence最终位置同步", showLog: true, blendOutActorLocation) && Model.SequenceData.bIsForceFinalTrans)
		{
			actorComp.SetActorLocation(blendOutActorLocation.ToUeVector(false), "Sequence最终位置同步", sweep: false);
		}
		FRotator val3 = finalTrans.GetRotation().Rotator((Rotator)null).ToUeRotator();
		if (((EntityComponent)actorComp).Entity.GetComponent<CharacterJetFlightComponent>() != null && !(CapturedMotionInheritHandler is MechaSequenceMotionInheritHandler))
		{
			val3 = new FRotator(0f, val3.Yaw, 0f);
		}
		actorComp.SetActorRotation(val3, "Sequence最终位置同步", sweep: false);
		goto IL_0255;
		IL_0255:
		actorComp.ClearInput();
		FlowController.Instance.RequestPosition((IVector)(object)finalTrans.GetLocation(), (IRotator)(object)finalTrans.GetRotation().Rotator((Rotator)null));
		foreach (FName item2 in Model.NpcGroupPerform)
		{
			if (!SequenceModel.Instance.NpcRelationMap.TryGetValue(item2, out NpcRelation value2))
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Relation获取失败", default(ReadOnlySpan<(string, object)>));
			}
			else if (value2 == null)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Relation获取失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SeqNpcPerformStateManager.Instance.Restore(value2, "Sequence结束");
			}
		}
	}

	public override void End()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		ClearCapturedSequenceMotion();
		if (WaitBindingEntityTask != null)
		{
			WaitBindingEntityTask.Cancel();
		}
		if (CharacterLoading != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(CharacterLoading);
			CharacterLoading = -1;
		}
		if (MeshLoading != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MeshLoading);
			MeshLoading = -1;
		}
		if (BlendActionTimer != null)
		{
			BlendActionTimer.Remove();
			BlendActionTimer = null;
		}
		if (Promise != null)
		{
			Promise.SetResult(false);
		}
		Model.BeginSwitchFrame = 0f;
		Model.WaitSwitchTargetVisible = false;
		SwitchingNpcList.Clear();
		StopStartTransformBlendTick();
		Model.IsStartTransformBlending = false;
		Model.StartTransformBlendCallback = null;
		StartBlendHolding = false;
		StartBlendHoldTick = 0;
		if (PlotBlendController.Instance.HasUnexecutedBlendInfo)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "ActorAssistant.End: 执行未执行的Blend信息", default(ReadOnlySpan<(string, object)>));
			PlotBlendController instance = PlotBlendController.Instance;
			SequenceModel instance2 = SequenceModel.Instance;
			object sourceId;
			if (instance2 == null)
			{
				sourceId = null;
			}
			else
			{
				PlaySequenceData? config = instance2.Config;
				sourceId = ((config != null) ? config.Path : null);
			}
			instance.TryExecuteBlend((string?)sourceId);
		}
		CurDialogueUnison.Clear();
		ReleaseBindingEntity();
		HideBattleActor(valid: false);
		DeleteBindingActor();
		foreach (Entity item in SequenceModel.Instance.NeedHideNpcSet)
		{
			CreatureController.Instance.SetEntityEnable(item, enable: true, "显示NPC");
		}
		SequenceModel.Instance.NeedHideNpcSet.Clear();
		SequenceModel.Instance.PlotBindingVehicle = null;
	}

	private void MakeNpcMap()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Invalid comparison between Unknown and I4
		PreLoadNpcMap.Clear();
		SequenceModel.Instance.NeedHideNpcSet.Clear();
		NpcEntityMap.Clear();
		SequenceModel.Instance.PlotBindingVehicle = null;
		TArray<FName> 绑定角色标签 = Model.SequenceData.绑定角色标签;
		int num = 绑定角色标签.Num();
		if (num == 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			FName val = 绑定角色标签.Get(i);
			if (((object)val/*cast due to constrained. prefix*/).ToString().Contains("Perform_NPC"))
			{
				List<EntityHandle> outEntities = new List<EntityHandle>();
				CreatureModel.Instance.GetEntitiesWithTag(((object)val/*cast due to constrained. prefix*/).ToString(), ref outEntities);
				if (outEntities.Count != 1)
				{
					continue;
				}
				EntityHandle entityHandle = outEntities[0];
				WorldEntity? entity = entityHandle.Entity;
				CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
				if (creatureDataComponent == null)
				{
					continue;
				}
				WorldEntity? entity2 = entityHandle.Entity;
				AActor val2 = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<BaseActorComponent>()?.Owner);
				if (val2 == null || !((UnrealObject)val2).IsValid() || (!(val2 is BP_BaseNPC_C) && ((int)creatureDataComponent.GetMonsterMatchType().GetValueOrDefault() != 4 || !(val2 is TsBaseCharacter))))
				{
					continue;
				}
				TsBaseCharacter value = val2 as TsBaseCharacter;
				int pbDataId = creatureDataComponent.GetPbDataId();
				PreLoadNpcMap[pbDataId] = value;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				int entityId = CreatureModel.Instance.GetEntityId(creatureDataId);
				Entity val3 = EntitySystem.Instance.Get(entityId);
				if (val3 == null)
				{
					continue;
				}
				NpcEntityMap[pbDataId] = val3;
			}
			if (!(SequenceDefine.MOTOR_TAG == val))
			{
				continue;
			}
			List<EntityHandle> outEntities2 = new List<EntityHandle>();
			CreatureModel.Instance.GetEntitiesWithTag(((object)val/*cast due to constrained. prefix*/).ToString(), ref outEntities2);
			if (outEntities2.Count == 0)
			{
				EntityHandle entityHandle2 = SceneTeamModel.Instance?.GetCurrentEntity;
				object obj;
				if (entityHandle2 == null || !entityHandle2.Valid)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity3 = entityHandle2.Entity;
					obj = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterDriveVehicleComponent>() : null);
				}
				CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
				if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5 && characterDriveVehicleComponent.VehicleEntity != null)
				{
					EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(characterDriveVehicleComponent.VehicleEntity);
					if (handleByEntity != null)
					{
						outEntities2.Add(handleByEntity);
					}
				}
			}
			if (outEntities2.Count != 1)
			{
				continue;
			}
			EntityHandle entityHandle3 = outEntities2[0];
			WorldEntity? entity4 = entityHandle3.Entity;
			if (((entity4 != null) ? ((Entity)entity4).GetComponent<CreatureDataComponent>() : null) != null)
			{
				WorldEntity? entity5 = entityHandle3.Entity;
				AActor val4 = ((entity5 == null) ? null : ((Entity)entity5).GetComponent<BaseActorComponent>()?.Owner);
				if (val4 != null && ((UnrealObject)val4).IsValid() && val4 is TsBaseVehicle)
				{
					SequenceModel.Instance.PlotBindingVehicle = entityHandle3;
				}
			}
		}
	}

	private void CreateBindingActor()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		Model.BlendInCharacter = null;
		Model.BlendOutCharacter = null;
		TArray<TSubclassOf<AActor>> val = Model.SequenceData.GeneratedData?.BindingBP;
		if (val == null)
		{
			return;
		}
		Nullable val2 = Model.SequenceData.GeneratedData?.BlendInTag;
		TArray<FName> val3 = Model.SequenceData.GeneratedData?.BlendInTags;
		Nullable val4 = Model.SequenceData.GeneratedData?.BlendOutTag;
		TArray<FName> val5 = Model.SequenceData.GeneratedData?.BlendOutTags;
		int 葫芦状态 = Model.SequenceData.葫芦状态;
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			TSubclassOf<AActor> val6 = val.Get(i);
			AActor val7 = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, val6, ref MathUtils.Instance.DefaultTransformDouble, (ESpawnActorCollisionHandlingMethod)1, (AActor)null, (APawn)null, false);
			if (!ObjectUtils.IsValid((UObject)(object)val7))
			{
				Log instance = Log.Instance;
				UClassStackOnlyPtr val8 = val6.Get();
				(string, object) reference = ("Class", val8.ToUClass());
				instance.Warn((ELogModule)115, (ELogAuthor)27, "Seq绑定蓝图生成Actor失败", new ReadOnlySpan<(string, object)>(in reference));
				continue;
			}
			AActor val9 = val7;
			Nullable seqBindingTag = SequenceUtils.GetSeqBindingTag(val9);
			if (!seqBindingTag.HasValue)
			{
				continue;
			}
			FName value = seqBindingTag.Value;
			Model.BindingActorMap[value] = val7;
			FHitResult val10 = new FHitResult();
			val7.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val10, true);
			if (葫芦状态 > 0)
			{
				SequenceUtils.ApplySeqCostumeState(val9, 葫芦状态);
			}
			if (val2.HasValue)
			{
				Nullable val11 = val2;
				FName val12 = value;
				if (val11.HasValue && val11.GetValueOrDefault() == val12 && !FNameUtil.IsNothing(val2))
				{
					Model.BlendInCharacter = val9;
				}
			}
			if (val3 != null)
			{
				for (int j = 0; j < val3.Num(); j++)
				{
					FName val13 = val3.Get(j);
					if (val13 != FName.op_Implicit((string)null) && val13 == value && !FNameUtil.IsNothing(val13))
					{
						Model.BlendInCharacters?.Add(val9);
						break;
					}
				}
			}
			if (val4.HasValue)
			{
				Nullable val11 = val4;
				FName val12 = value;
				if (val11.HasValue && val11.GetValueOrDefault() == val12 && !FNameUtil.IsNothing(val4))
				{
					Model.BlendOutCharacter = val9;
				}
			}
			if (val5 == null)
			{
				continue;
			}
			for (int k = 0; k < val5.Num(); k++)
			{
				FName val14 = val5.Get(k);
				if (val14 != FName.op_Implicit((string)null) && val14 == value && !FNameUtil.IsNothing(val14))
				{
					Model.BlendOutCharacters?.Add(val9);
					break;
				}
			}
		}
	}

	private void DeleteBindingActor()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Model.BindingActorMap == null || Model.BindingActorMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<FName, AActor> item in Model.BindingActorMap)
		{
			AActor value = item.Value;
			FHitResult val = new FHitResult();
			value.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val, true);
			SequenceUtils.ClearSeqCostumeState(value);
			UKuroActorManager.DestroyActor(value);
		}
		Model.BindingActorMap.Clear();
		Model.SeqMainCharacter = null;
		Model.MainSeqCharacterMesh = null;
		Model.BlendInCharacter = null;
		Model.BlendOutCharacter = null;
		Model.BlendInCharacters = null;
		Model.BlendOutCharacters = null;
	}

	private void HideBattleActor(bool valid)
	{
		EntityHandle hidePlayerEntityHandle = Model.HidePlayerEntityHandle;
		if (valid)
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			WorldEntity worldEntity = getCurrentEntity?.Entity;
			if (hidePlayerEntityHandle == null && worldEntity != null)
			{
				Model.HidePlayerEntityHandle = getCurrentEntity;
				((Entity)worldEntity).DisableByKey((EEntityDisableKey)7, true);
				PlotController.Instance.HideSummonedEntity();
				if (!FollowingPlayerChangeWhileHide)
				{
					FollowingPlayerChangeWhileHide = true;
					EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRoleWhileHide);
				}
			}
			if (SequenceModel.Instance.PlotBindingVehicle?.Entity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)SequenceModel.Instance.PlotBindingVehicle.Entity, enable: false, "Plot hide vehicle");
			}
			return;
		}
		if (hidePlayerEntityHandle != null)
		{
			WorldEntity entity = hidePlayerEntityHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).EnableByKey((EEntityDisableKey)7, true);
			}
			Model.HidePlayerEntityHandle = null;
		}
		foreach (EntityHandle extraHidePlayerEntityHandle in Model.ExtraHidePlayerEntityHandles)
		{
			WorldEntity? entity2 = extraHidePlayerEntityHandle.Entity;
			if (entity2 != null)
			{
				((Entity)entity2).EnableByKey((EEntityDisableKey)7, true);
			}
		}
		Model.ExtraHidePlayerEntityHandles.Clear();
		if (FollowingPlayerChangeWhileHide)
		{
			FollowingPlayerChangeWhileHide = false;
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRoleWhileHide);
		}
		if (SequenceModel.Instance.PlotBindingVehicle?.Entity != null)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)SequenceModel.Instance.PlotBindingVehicle.Entity, enable: true, "Plot enable vehicle");
			SequenceModel.Instance.PlotBindingVehicle = null;
		}
	}

	private void OnBeforeChangeRoleWhileHide(EntityHandle newEntity, EntityHandle? lastEntity)
	{
		if (Model.HidePlayerEntityHandle == null || newEntity.Id == Model.HidePlayerEntityHandle.Id)
		{
			return;
		}
		foreach (EntityHandle extraHidePlayerEntityHandle in Model.ExtraHidePlayerEntityHandles)
		{
			if (extraHidePlayerEntityHandle.Id == newEntity.Id)
			{
				return;
			}
		}
		WorldEntity entity = newEntity.Entity;
		if (entity != null)
		{
			((Entity)entity).DisableByKey((EEntityDisableKey)7, true);
			Model.ExtraHidePlayerEntityHandles.Add(newEntity);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", newEntity.Id);
			buffer[1] = ("lastEntityId", lastEntity?.Id ?? (-1));
			instance.Info((ELogModule)115, (ELogAuthor)75, "[剧情隐藏实机] 换人后补隐藏新主控", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void WaitBindingEntities(Action<Dictionary<FName, List<EntityHandle>>?> callback)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<FName, List<EntityHandle>> tagAllEntityMap = new Dictionary<FName, List<EntityHandle>>();
		TArray<FName> 绑定角色标签 = Model.SequenceData.绑定角色标签;
		int num = 绑定角色标签.Num();
		if (num == 0)
		{
			callback?.Invoke(null);
			return;
		}
		List<long> list = new List<long>();
		for (int i = 0; i < num; i++)
		{
			List<EntityHandle> outEntities = new List<EntityHandle>();
			FName val = 绑定角色标签.Get(i);
			if (SequenceDefine.HERO_TAG == val || ((object)val/*cast due to constrained. prefix*/).ToString().Contains("Perform_NPC") || SequenceDefine.MOTOR_TAG == val)
			{
				continue;
			}
			outEntities.Clear();
			CreatureModel.Instance.GetEntitiesWithTag(((object)val/*cast due to constrained. prefix*/).ToString(), ref outEntities);
			if (outEntities.Count == 0)
			{
				continue;
			}
			tagAllEntityMap[val] = outEntities;
			foreach (EntityHandle item in outEntities)
			{
				CreatureDataComponent component = ((Entity)item.Entity).GetComponent<CreatureDataComponent>();
				list.Add(component.GetCreatureDataId());
			}
		}
		if (list.Count == 0)
		{
			callback?.Invoke(null);
			return;
		}
		WaitBindingEntityTask = WaitEntityTask.Create("ActorAssistant.WaitBindingEntities", list, (bool? waitResult) =>
		{
			if (waitResult == false)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "有需要绑定的实体，但实体创建失败了", default(ReadOnlySpan<(string, object)>));
			}
			WaitBindingEntityTask = null;
			callback?.Invoke(tagAllEntityMap);
		});
	}

	private void FilterNearestEntity(Dictionary<FName, List<EntityHandle>>? map)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (map == null)
		{
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		double? num = null;
		foreach (KeyValuePair<FName, List<EntityHandle>> item in map)
		{
			FName key = item.Key;
			List<EntityHandle> value = item.Value;
			num = null;
			if (value == null || value.Count == 0)
			{
				continue;
			}
			foreach (EntityHandle item2 in value)
			{
				if (item2 != null && item2.IsInit && item2 != null && item2.Valid)
				{
					double num2 = Vector.DistSquared(((Entity)item2.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy, val);
					if (!num.HasValue || num > num2)
					{
						Model.BindingEntityMap[key] = item2;
						num = num2;
					}
				}
			}
		}
		foreach (KeyValuePair<FName, EntityHandle> item3 in Model.BindingEntityMap)
		{
			_ = item3.Key;
			((Entity)item3.Value.Entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		}
	}

	private void ControlBindingEntity()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<FName, EntityHandle> item in Model.BindingEntityMap)
		{
			FName key = item.Key;
			EntityHandle value = item.Value;
			if (!value.Valid)
			{
				continue;
			}
			NpcSequencePerformController.Instance.ForceExitByEntity((Entity?)(object)value.Entity, "ActorAssistant.ControlBindingEntity");
			SequenceEntityInfo sequenceEntityInfo = new SequenceEntityInfo(-1, -1, (EMovementMode)0);
			Model.ControlEntityMap[value.Id] = sequenceEntityInfo;
			CharacterSkillComponent component = ((Entity)value.Entity).GetComponent<CharacterSkillComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.StopAllSkills("ActorAssistant.ControlBindingEntity");
			}
			BaseActorComponent component2 = ((Entity)value.Entity).GetComponent<BaseActorComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid)
			{
				if (!Model.IsControlEntity)
				{
					component2.SetCollisionEnable(enable: false, "Plot Sequence Binding");
					if (component2 is CharacterActorComponent)
					{
						((CharacterActorComponent)component2).Actor.CharRenderingComponent?.SetDisableFightDither(disable: true);
					}
				}
				component2.SetSequenceBinding(inEnable: true);
			}
			CharacterMovementSyncComponent component3 = ((Entity)value.Entity).GetComponent<CharacterMovementSyncComponent>();
			if (component3 != null && ((EntityComponent)component3).Valid)
			{
				sequenceEntityInfo.CacheMovementSync = component3.GetEnableMovementSync();
				component3.SetEnableMovementSync(enable: false, "ActorAssistant");
			}
			if (key == SequenceDefine.BOSS_TAG)
			{
				CharacterAnimationComponent component4 = ((Entity)value.Entity).GetComponent<CharacterAnimationComponent>();
				if (component4 != null && ((EntityComponent)component4).Valid)
				{
					component4.MainAnimInstance.Montage_Stop(0f, (UAnimMontage)null);
					component4.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Plot, enableAutoCancel: false);
				}
			}
			BaseMoveComponent component5 = ((Entity)value.Entity).GetComponent<BaseMoveComponent>();
			if (component5 != null && ((EntityComponent)component5).Valid)
			{
				component5.StopMove(isStop: true);
				sequenceEntityInfo.MoveCompDisableHandle = ((EntityComponent)component5).Disable("Plot Sequence Binding");
			}
			UeMovementTickManageComponent component6 = ((Entity)value.Entity).GetComponent<UeMovementTickManageComponent>();
			if (component6 != null && ((EntityComponent)component6).Valid)
			{
				sequenceEntityInfo.UeMoveCompDisableHandle = ((EntityComponent)component6).Disable("Plot Sequence Binding");
			}
			if (Model.IsControlEntity)
			{
				BaseAnimationComponent component7 = ((Entity)value.Entity).GetComponent<BaseAnimationComponent>();
				if (component7 != null && ((EntityComponent)component7).Valid)
				{
					component7.DisableHumanIk = true;
					sequenceEntityInfo.CacheDisableHumanIk = true;
				}
			}
			CharacterBuffComponent component8 = ((Entity)value.Entity).GetComponent<CharacterBuffComponent>();
			if (component8 != null && ((EntityComponent)component8).Valid)
			{
				component8.AddBuff(3037L, new AddBuffParam
				{
					InstigatorId = component8.CreatureDataId,
					Reason = "ActorAssistant.ControlBindingEntity"
				});
			}
			((Entity)value.Entity).GetComponent<CharacterAiComponent>()?.DisableAi("Plot Sequence Binding");
		}
	}

	private void ReleaseBindingEntity()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		ControllingEntity = false;
		if (Model.BindingEntityMap == null || Model.BindingEntityMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<FName, EntityHandle> item in Model.BindingEntityMap)
		{
			FName key = item.Key;
			EntityHandle value = item.Value;
			if (!Model.ControlEntityMap.TryGetValue(value.Id, out SequenceEntityInfo value2))
			{
				value2 = null;
			}
			if (value == null || !value.Valid)
			{
				continue;
			}
			BaseActorComponent component = ((Entity)value.Entity).GetComponent<BaseActorComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				if (!Model.IsControlEntity)
				{
					component.SetCollisionEnable(enable: true, "Plot Sequence Binding");
				}
				component.SetSequenceBinding(inEnable: false);
				if (component is CharacterActorComponent)
				{
					((CharacterActorComponent)component).ClearInput();
					if (!Model.IsControlEntity)
					{
						((CharacterActorComponent)component).Actor.CharRenderingComponent?.SetDisableFightDither(disable: false);
					}
					USkeletalMeshComponent mesh = ((ACharacter)((CharacterActorComponent)component).Actor).Mesh;
					if (mesh != null)
					{
						((UPrimitiveComponent)mesh).SetBoundsScale(1f);
					}
					UActorComponent componentByClass = ((AActor)((CharacterActorComponent)component).Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
					if (val != null)
					{
						UAnimInstance linkedAnimGraphInstanceByTag = val.GetLinkedAnimGraphInstanceByTag(SequenceDefine.ABP_Base_Name);
						if (linkedAnimGraphInstanceByTag != null)
						{
							linkedAnimGraphInstanceByTag.StopSlotAnimation(0.2f, SequenceDefine.ABP_Seq_Slot_Name);
						}
						else
						{
							UAnimInstance animInstance = val.GetAnimInstance();
							if (animInstance != null)
							{
								animInstance.Montage_Resume((UAnimMontage)null);
								animInstance.StopSlotAnimation(0.2f, SequenceDefine.ABP_Seq_Slot_Name);
							}
						}
					}
				}
			}
			if (key == SequenceDefine.BOSS_TAG)
			{
				CharacterAnimationComponent component2 = ((Entity)value.Entity).GetComponent<CharacterAnimationComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					component2.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.Plot);
					component2.ConsumeRootMotion();
				}
			}
			if (value2 != null && value2.CacheDisableHumanIk)
			{
				BaseAnimationComponent component3 = ((Entity)value.Entity).GetComponent<BaseAnimationComponent>();
				if (component3 != null && ((EntityComponent)component3).Valid)
				{
					component3.DisableHumanIk = false;
				}
			}
			if (!(key == SequenceDefine.HERO_TAG))
			{
				CharacterMovementSyncComponent component4 = ((Entity)value.Entity).GetComponent<CharacterMovementSyncComponent>();
				if (component4 != null && ((EntityComponent)component4).Valid && value2 != null && value2.CacheMovementSync)
				{
					component4.SetEnableMovementSync(enable: true, "ActorAssistant");
					component4.CollectSampleAndSend(immediately: true);
				}
			}
			if (WorldFunctionLibrary.GetEntityTypeByEntity(((ObjectBase)value.Entity).Id) == 1)
			{
				EntitySimplyMoveInfoPackagePush val2 = EntitySimplyMoveInfoPackagePush.Create();
				EntitySimplyMoveInfo val3 = EntitySimplyMoveInfo.Create();
				val3.EntityId = MathUtils.Instance.NumberToLong(component.CreatureData.GetCreatureDataId());
				val3.Location = component.ActorLocationProxy.ToProtocolVector();
				val3.Rotation = component.ActorRotationProxy.ToProtocolRotator();
				val2.MoveInfos.Add(val3);
				Net.Instance.Send((EPushMessageId)27962, (IMessage)(object)val2);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("实体ID", val3.EntityId);
				buffer[1] = ("X", val3.Location.X);
				buffer[2] = ("Y", val3.Location.Y);
				buffer[3] = ("Z", val3.Location.Z);
				instance.Info((ELogModule)97, (ELogAuthor)43, "向服务器同步NPC位置", (ReadOnlySpan<(string, object)>)buffer);
			}
			BaseMoveComponent component5 = ((Entity)value.Entity).GetComponent<BaseMoveComponent>();
			if (component5 != null && ((EntityComponent)component5).Valid && value2 != null && value2.MoveCompDisableHandle != -1)
			{
				component5.StopMove(isStop: false);
				((EntityComponent)component5).Enable((int?)value2.MoveCompDisableHandle, "[ActorAssistant.ReleaseBindingEntity] moveComp.Valid=true");
			}
			UeMovementTickManageComponent component6 = ((Entity)value.Entity).GetComponent<UeMovementTickManageComponent>();
			if (component6 != null && ((EntityComponent)component6).Valid && value2 != null && value2.UeMoveCompDisableHandle != -1)
			{
				((EntityComponent)component6).Enable((int?)value2.UeMoveCompDisableHandle, "[ActorAssistant.ReleaseBindingEntity] ueMoveComp.Valid=true");
			}
			CharacterBuffComponent component7 = ((Entity)value.Entity).GetComponent<CharacterBuffComponent>();
			if (component7 != null && ((EntityComponent)component7).Valid)
			{
				component7.RemoveBuff(3037L, -1, "ActorAssistant.ReleaseBindingEntity");
			}
			((Entity)value.Entity).GetComponent<CharacterAiComponent>()?.EnableAi("Plot Sequence Binding");
		}
		Model.BindingEntityMap.Clear();
	}

	private void HandleMainCharacter(Action<bool>? callback)
	{
		if (Model.DoNotHandlePlayerForControlEntityMode)
		{
			callback?.Invoke(obj: true);
			return;
		}
		if (!Model.SequenceData.NeedSwitchMainCharacter)
		{
			callback?.Invoke(obj: true);
			return;
		}
		CharacterLoading = PreloadModelNew.Instance.PlotAssetManager.GetAsset<UClass>(Model.GetPlayerBpClass(), (Action<UClass?, string>)((UClass? bpClass, string _) =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			CharacterLoading = -1;
			if (bpClass != null)
			{
				SequenceModel model = Model;
				UWorld world = Info.Instance.World;
				TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(bpClass);
				FTransformDouble val2 = new FTransformDouble(ref SequenceModel.Instance.HidePos);
				model.SeqMainCharacter = UKuroActorManager.D_SpawnActor((UObject)(object)world, val, ref val2, (ESpawnActorCollisionHandlingMethod)1, (AActor)null, (APawn)null, false);
				int 葫芦状态 = Model.SequenceData.葫芦状态;
				if (葫芦状态 > 0)
				{
					SequenceUtils.ApplySeqCostumeState(Model.SeqMainCharacter, 葫芦状态);
				}
				Model.BindingActorMap[SequenceDefine.HERO_TAG] = Model.SeqMainCharacter;
				TSoftObjectPtr<USkeletalMesh> seqMeshRef = SequenceUtils.GetSeqMeshRef(Model.SeqMainCharacter);
				if (seqMeshRef == (TSoftObjectPtr<USkeletalMesh>)null)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "剧情加载等待-主角Mesh-未取到MeshRef", new ReadOnlySpan<(string, object)>(("Actor", (object)Model.SeqMainCharacter)));
					callback?.Invoke(obj: true);
				}
				else
				{
					string path = ((FSoftObjectPtr)seqMeshRef).ToAssetPathName();
					MeshLoading = PreloadModelNew.Instance.PlotAssetManager.GetAsset<USkeletalMesh>(path, (Action<USkeletalMesh?, string>)((USkeletalMesh? skMesh, string text) =>
					{
						//IL_0030: Unknown result type (might be due to invalid IL or missing references)
						//IL_0035: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b6: Expected Obj, but got Unknown
						//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
						//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
						//IL_00da: Unknown result type (might be due to invalid IL or missing references)
						//IL_00df: Unknown result type (might be due to invalid IL or missing references)
						MeshLoading = -1;
						if (skMesh != null)
						{
							Model.MainSeqCharacterMesh = skMesh;
						}
						UActorComponent componentByClass = Model.SeqMainCharacter.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
						USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
						if (val3 != null)
						{
							((USkinnedMeshComponent)val3).SetSkeletalMesh(Model.MainSeqCharacterMesh, true);
							if (Model.GetType() == EPlotSequenceType.过场 || Model.GetType() == EPlotSequenceType.其他)
							{
								FHitResult val4 = new FHitResult();
								FTransformDouble val5 = ((USceneComponent)val3).D_GetRelativeTransform();
								Model.SeqMainCharacter.D_K2_AddActorWorldTransform(ref val5, false, ref val4, false);
								((USceneComponent)val3).D_K2_SetRelativeLocationAndRotation(Vector.ZeroVectorDouble, Rotator.ZeroRotator, false, ref val4, false);
							}
						}
						else
						{
							FlowController.Instance.LogError("网格体类型错误", default(ReadOnlySpan<(string, object)>));
						}
						callback?.Invoke(obj: true);
					}));
				}
			}
			else
			{
				callback?.Invoke(obj: false);
			}
		}));
	}

	private void LoadMouthAssetInternal()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (CurLoadMouthIndex >= PreLoadMouthAssetName.Count)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "预加载口型资源完成", default(ReadOnlySpan<(string, object)>));
			LoadMouthAnimPromise?.SetResult(true);
			return;
		}
		string textKey = PreLoadMouthAssetName[CurLoadMouthIndex];
		CurLoadMouthIndex++;
		if (StringUtils.IsEmpty(textKey))
		{
			LoadMouthAssetInternal();
			return;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(textKey, true);
		if (!config.HasValue)
		{
			LoadMouthAssetInternal();
			return;
		}
		string assetPath = PlotAudioModel.Instance.GetAudioMouthAnimName(config.Value);
		PlotAudio value = config.Value;
		if (!value.GenLipSync)
		{
			LoadMouthAssetInternal();
			return;
		}
		PreloadModelNew.Instance.PlotAssetManager.GetAsset<UAnimSequence>(assetPath, (Action<UAnimSequence?, string>)((UAnimSequence? anim, string _) =>
		{
			if (anim != null)
			{
				PreLoadMouthAssetMap[textKey] = anim;
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("textKey", textKey);
				buffer[1] = ("assetPath", assetPath);
				instance.Warn((ELogModule)115, (ELogAuthor)39, "预加载口型资源错误：有语音没口型", (ReadOnlySpan<(string, object)>)buffer);
			}
			LoadMouthAssetInternal();
		}));
	}

	[AsyncStateMachine(typeof(_003CBeginLoadMouthAssetPromise_003Ed__62))]
	public UniTask<bool> BeginLoadMouthAssetPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginLoadMouthAssetPromise_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginLoadMouthAssetPromise_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryApplyMouthAnim(string TextKey, List<int> characterIdList)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		SequenceModel model = Model;
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		model.TalkNpcList = ((curLevelSeqActor != null) ? curLevelSeqActor.GetBindingByTag(SequenceDefine.TALK_NPC_TAG, true) : null);
		StopMouthAnim();
		CurMouthAsset = null;
		CurDialogueUnison.Clear();
		if (!Model.IsControlEntity && Model.GetType() != EPlotSequenceType.站桩)
		{
			return;
		}
		if (!PreLoadMouthAssetMap.TryGetValue(TextKey, out UAnimSequence value))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "MouthAnim 没有口型资源", new ReadOnlySpan<(string, object)>(("TextKey", (object)TextKey)));
			return;
		}
		CurMouthAsset = value;
		FindApplyMouthAnim(characterIdList);
		if (CurDialogueUnison.Count == 0)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "MouthAnim 没有找到口型ABP", new ReadOnlySpan<(string, object)>(("ID", (object)characterIdList)));
			return;
		}
		foreach (UAnimInstance item in CurDialogueUnison)
		{
			item.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)CurMouthAsset, SequenceDefine.ABP_Mouth_Slot_Name, 0f, 0f, 1f, 1, -1f, 0f, false);
		}
	}

	public void FindApplyMouthAnim(List<int> characterIdList)
	{
		foreach (KeyValuePair<FName, AActor> item in Model.BindingActorMap)
		{
			AActor value = item.Value;
			if (value == null || !((UnrealObject)value).IsValid())
			{
				continue;
			}
			(int, int)? seqTalkId = SequenceUtils.GetSeqTalkId(value);
			if (seqTalkId.HasValue && (characterIdList.Contains(seqTalkId.Value.Item1) || characterIdList.Contains(seqTalkId.Value.Item2)) && ((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).GetObjectBindings((UObject)(object)value).Num() != 0)
			{
				UAnimInstance seqMouthAnimInstance = SequenceUtils.GetSeqMouthAnimInstance(value);
				if (seqMouthAnimInstance != null && ((UnrealObject)seqMouthAnimInstance).IsValid() && !CurDialogueUnison.Contains(seqMouthAnimInstance))
				{
					CurDialogueUnison.Add(seqMouthAnimInstance);
				}
			}
		}
		if (Model.TalkNpcList != null)
		{
			int num = Model.TalkNpcList.Num();
			for (int i = 0; i < num; i++)
			{
				UObject val = Model.TalkNpcList.Get(i);
				AActor val2 = (AActor)(object)((val is AActor) ? val : null);
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					continue;
				}
				(int, int)? seqTalkId2 = SequenceUtils.GetSeqTalkId(val2);
				if (seqTalkId2.HasValue && (characterIdList.Contains(seqTalkId2.Value.Item1) || characterIdList.Contains(seqTalkId2.Value.Item2)))
				{
					UAnimInstance seqMouthAnimInstance2 = SequenceUtils.GetSeqMouthAnimInstance(val2);
					if (seqMouthAnimInstance2 != null && ((UnrealObject)seqMouthAnimInstance2).IsValid() && !CurDialogueUnison.Contains(seqMouthAnimInstance2))
					{
						CurDialogueUnison.Add(seqMouthAnimInstance2);
					}
				}
			}
		}
		if (Model.IsControlEntity)
		{
			FindApplyControlEntityMouthAnim(characterIdList);
		}
	}

	private void FindApplyControlEntityMouthAnim(List<int> characterIdList)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		TMap<int, FName> val = Model.SequenceData?.实体说话人ID;
		if (val == null || val.Num() == 0)
		{
			return;
		}
		FName val2 = default;
		foreach (int characterId in characterIdList)
		{
			if (val.TryGetValue(characterId, ref val2) && !FNameUtil.IsNothing(val2))
			{
				EntityHandle handle = ((SequenceDefine.HERO_TAG == val2) ? SceneTeamModel.Instance.GetCurrentEntity : GetControlEntityBindingHandle(val2));
				TryAddControlEntityMouthAnim(handle, val2, characterId);
			}
		}
	}

	private EntityHandle? GetControlEntityBindingHandle(FName mouthEntityTag)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<FName, EntityHandle> item in Model.BindingEntityMap)
		{
			if (mouthEntityTag == item.Key)
			{
				return item.Value;
			}
		}
		return null;
	}

	private void TryAddControlEntityMouthAnim(EntityHandle? handle, FName mouthEntityTag, int talkerId)
	{
		if (handle == null || !handle.Valid || handle.Entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Tag", ((object)mouthEntityTag/*cast due to constrained. prefix*/).ToString());
			buffer[1] = ("TalkerId", talkerId);
			instance.Warn((ELogModule)115, (ELogAuthor)39, "MouthAnim ControlEntity 实体无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CharacterAnimationComponent component = ((Entity)handle.Entity).GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Tag", ((object)mouthEntityTag/*cast due to constrained. prefix*/).ToString());
			buffer2[1] = ("TalkerId", talkerId);
			instance2.Warn((ELogModule)115, (ELogAuthor)39, "MouthAnim ControlEntity 实体缺少动画组件", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		UAnimInstance mainAnimInstance = component.MainAnimInstance;
		if (mainAnimInstance == null || !((UnrealObject)mainAnimInstance).IsValid())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Tag", ((object)mouthEntityTag/*cast due to constrained. prefix*/).ToString());
			buffer3[1] = ("TalkerId", talkerId);
			instance3.Warn((ELogModule)115, (ELogAuthor)39, "MouthAnim ControlEntity 实体没有MainAnimInstance", (ReadOnlySpan<(string, object)>)buffer3);
		}
		else if (!CurDialogueUnison.Contains(mainAnimInstance))
		{
			CurDialogueUnison.Add(mainAnimInstance);
		}
	}

	public void StopMouthAnim()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (UAnimInstance item in CurDialogueUnison)
		{
			item.StopSlotAnimation(0f, SequenceDefine.ABP_Mouth_Slot_Name);
		}
		CurDialogueUnison.Clear();
	}

	public void CheckHideBattleCharacter()
	{
		if (!Model.DoNotHandlePlayerForControlEntityMode && (Model.SequenceData.HidePlayer || Model.SequenceData.NeedSwitchMainCharacter))
		{
			HideBattleActor(valid: true);
		}
		foreach (Entity item in SequenceModel.Instance.NeedHideNpcSet)
		{
			CreatureController.Instance.SetEntityEnable(item, enable: false, "隐藏NPC");
		}
	}

	public void PlayerHide()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (Model.BindingActorMap.TryGetValue(SequenceDefine.HERO_TAG, out AActor value) && ((UnrealObject)value).IsValid())
		{
			FHitResult val = new FHitResult();
			value.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val, true);
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "过场seq内不存在男女主，开始尝试隐藏", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void DebugPrintStartBlend(string text, FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceDefine.SHOW_SEAMLESS_SCREEN_DEBUG_INFO)
		{
			UWorld world = GlobalData.World;
			if (world != null)
			{
				UKismetSystemLibrary.PrintString((UObject)(object)world, "[StartTransformBlend] " + text, true, false, (Nullable)color, 10f);
			}
		}
	}

	public void StartTransformBlend(Action callback)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		BP_SequenceData_C sequenceData = Model.SequenceData;
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		if (currentSequence == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[StartTransformBlend] 找不到当前Sequence，跳过混合", default(ReadOnlySpan<(string, object)>));
			DebugPrintStartBlend("跳过：找不到当前Sequence", new FLinearColor(1f, 0f, 0f, 1f));
			callback();
			return;
		}
		Nullable val = sequenceData.GeneratedData?.BlendInTag;
		FName val2 = ((val.HasValue && !FNameUtil.IsNothing(val)) ? val.Value : SequenceDefine.HERO_TAG);
		Transform val3 = Transform.Create();
		FTransform val4 = val3.ToUeTransformOld();
		if (!UKuroSequenceRuntimeFunctionLibrary.GetFrameTransformByTag((UMovieSceneSequence)(object)currentSequence, val2, UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)currentSequence), ref val4))
		{
			DebugPrintStartBlend($"跳过：未读到第一帧 tag={val2}", new FLinearColor(1f, 0f, 0f, 1f));
			callback();
			return;
		}
		val3.FromUeTransform(ref val4);
		Transform val5 = val3;
		if (Model.RelativeTransform != null)
		{
			Transform val6 = Transform.Create();
			val3.ComposeTransforms(Model.RelativeTransform, val6);
			val5 = val6;
		}
		if (Model.GetType() == EPlotSequenceType.过场 || Model.GetType() == EPlotSequenceType.其他)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			float? num;
			if (baseCharacter == null)
			{
				num = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
				num = ((mesh != null) ? new float?(((USceneComponent)mesh).RelativeLocation.Z) : ((float?)null));
			}
			float? num2 = num;
			float valueOrDefault = num2.GetValueOrDefault();
			Transform val7 = Transform.Create((IQuat)(object)Rotator.Create(0f, 90f, 0f).Quaternion((Quat)null), (IVector)(object)Vector.Create(0.0, 0.0, (double)(0f - valueOrDefault)), (IVector)(object)Vector.OneVectorProxy);
			Transform val8 = Transform.Create();
			val7.ComposeTransforms(val5, val8);
			val5 = val8;
			DebugPrintStartBlend($"A级修正 yaw+90 meshRelZ={valueOrDefault:F1}", new FLinearColor(1f, 1f, 0f, 1f));
		}
		TsBaseCharacter? baseCharacter2 = Global.BaseCharacter;
		Nullable val9 = ((baseCharacter2 != null) ? new Nullable(((AActor)baseCharacter2).D_GetTransform()) : ((Nullable)null));
		if (!val9.HasValue)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "[StartTransformBlend] BaseCharacter为空，跳过混合", default(ReadOnlySpan<(string, object)>));
			DebugPrintStartBlend("跳过：BaseCharacter为空", new FLinearColor(1f, 0f, 0f, 1f));
			callback();
			return;
		}
		FTransformDouble value = val9.Value;
		StartBlendFromLocation = Vector.Create((IVector)(object)value.GetLocation());
		value = val9.Value;
		FQuat rotation = value.GetRotation();
		StartBlendFromRotation = Rotator.Create((IRotator)(object)rotation.Rotator());
		StartBlendToLocation = Vector.Create((IVector)(object)val5.GetLocation());
		StartBlendToRotation = Rotator.Create((IRotator)(object)val5.GetRotation().Rotator((Rotator)null));
		float num3 = sequenceData.StartTransformBlendTime * 1000f;
		if (sequenceData.AutoCalcStartTransformBlendTime)
		{
			TsBaseCharacter? baseCharacter3 = Global.BaseCharacter;
			Nullable val10;
			if (baseCharacter3 == null)
			{
				val10 = null;
			}
			else
			{
				UCharacterMovementComponent characterMovement = ((ACharacter)baseCharacter3).CharacterMovement;
				val10 = ((characterMovement != null) ? new Nullable(((UMovementComponent)characterMovement).Velocity) : ((Nullable)null));
			}
			Nullable val11 = val10;
			double num4 = (val11.HasValue ? Math.Sqrt(val11.Value.X * val11.Value.X + val11.Value.Y * val11.Value.Y) : 0.0);
			if (num4 >= 50.0)
			{
				double num5 = StartBlendToLocation.X - StartBlendFromLocation.X;
				double num6 = StartBlendToLocation.Y - StartBlendFromLocation.Y;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				num3 = (float)(MathUtils.Instance.Clamp(num7 / num4, 0.20000000298023224, 3.0) * 1000.0);
			}
		}
		if (num3 <= 0f)
		{
			DebugPrintStartBlend($"跳过：blendTime<=0 ({num3})", new FLinearColor(1f, 0f, 0f, 1f));
			callback();
			return;
		}
		Model.IsStartTransformBlending = true;
		Model.StartTransformBlendElapsed = 0f;
		Model.StartTransformBlendDuration = num3;
		Model.StartTransformBlendCallback = callback;
		StartBlendFirstTickPending = true;
		StartBlendHolding = false;
		StartBlendHoldTick = 0;
		StartBlendTicker = TickSystem.Instance.Add((Action<float>)((float delta) =>
		{
			TickStartTransformBlend(delta);
		}), "StartTransformBlend", (ETickingGroup)4, true, 0, false);
		StartBlendPreTicker = TickSystem.Instance.Add((Action<float>)((float delta) =>
		{
			PreWriteStartTransformBlend(delta);
		}), "StartTransformBlendPre", (ETickingGroup)4, true, 1, false);
		DebugPrintStartBlend($"开始混合 tag={val2} blendTime={num3:F0}ms from={StartBlendFromLocation} to={StartBlendToLocation} fromYaw={StartBlendFromRotation.Yaw:F1} toYaw={StartBlendToRotation.Yaw:F1}", new FLinearColor(0f, 1f, 0f, 1f));
	}

	public void TickStartTransformBlend(float delta)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		if (StartBlendFirstTickPending)
		{
			StartBlendFirstTickPending = false;
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			Nullable val = ((baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_GetTransform()) : ((Nullable)null));
			if (val.HasValue)
			{
				FTransformDouble value = val.Value;
				StartBlendFromLocation = Vector.Create((IVector)(object)value.GetLocation());
				value = val.Value;
				FQuat rotation = value.GetRotation();
				StartBlendFromRotation = Rotator.Create((IRotator)(object)rotation.Rotator());
			}
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				characterActorComponent.SetActorLocation(new FVectorDouble(StartBlendFromLocation.X, StartBlendFromLocation.Y, StartBlendFromLocation.Z), "[StartTransformBlend]", sweep: false);
				characterActorComponent.SetActorRotation(new FRotator(StartBlendFromRotation.Pitch, StartBlendFromRotation.Yaw, StartBlendFromRotation.Roll), "[StartTransformBlend]", sweep: false);
			}
			DebugPrintStartBlend($"首帧重采起点 from={StartBlendFromLocation}", new FLinearColor(1f, 1f, 1f, 1f));
		}
		else if ((StartBlendHolding ? 1f : Math.Min(Model.StartTransformBlendElapsed / Model.StartTransformBlendDuration, 1f)) >= 1f)
		{
			if (!StartBlendHolding)
			{
				StartBlendHolding = true;
				StartBlendHoldTick = 0;
				Model.IsStartTransformBlending = false;
				Action? startTransformBlendCallback = Model.StartTransformBlendCallback;
				Model.StartTransformBlendCallback = null;
				DebugPrintStartBlend($"混合完成 elapsed={Model.StartTransformBlendElapsed:F0}ms final={StartBlendToLocation} finalYaw={StartBlendToRotation.Yaw:F1}", new FLinearColor(0f, 1f, 1f, 1f));
				Model.TwiceAnimFlag = true;
				startTransformBlendCallback?.Invoke();
				Model.TwiceAnimFlag = false;
			}
			else
			{
				StartBlendHoldTick++;
				TsBaseCharacter? baseCharacter2 = Global.BaseCharacter;
				Nullable val2 = ((baseCharacter2 != null) ? new Nullable(((AActor)baseCharacter2).D_K2_GetActorLocation()) : ((Nullable)null));
				string value2 = ((!val2.HasValue) ? "null" : $"({val2.Value.X:F1}, {val2.Value.Y:F1}, {val2.Value.Z:F1})");
				AActor? blendInCharacter = Model.BlendInCharacter;
				Nullable val3 = ((blendInCharacter != null) ? new Nullable(blendInCharacter.D_K2_GetActorLocation()) : ((Nullable)null));
				string value3 = ((!val3.HasValue) ? "null" : $"({val3.Value.X:F1}, {val3.Value.Y:F1}, {val3.Value.Z:F1})");
				DebugPrintStartBlend($"保持中 tick={StartBlendHoldTick} state={Model.State} real={value2} seq={value3}", new FLinearColor(1f, 1f, 0f, 1f));
			}
			if (StartBlendHolding && (Model.State == ESequenceState.Playing || StartBlendHoldTick >= 5))
			{
				int startBlendHoldTick = StartBlendHoldTick;
				StopStartTransformBlendTick();
				StartBlendHolding = false;
				StartBlendHoldTick = 0;
				DebugPrintStartBlend($"结束保持 ticks={startBlendHoldTick} state={Model.State}", new FLinearColor(0f, 1f, 1f, 1f));
			}
		}
	}

	private void PreWriteStartTransformBlend(float delta)
	{
		if (!StartBlendFirstTickPending)
		{
			if (!StartBlendHolding)
			{
				Model.StartTransformBlendElapsed += delta;
			}
			ApplyStartTransformBlend(delta, "Pre");
		}
	}

	private void ApplyStartTransformBlend(float delta, string phase)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		float num = (StartBlendHolding ? 1f : Math.Min(Model.StartTransformBlendElapsed / Model.StartTransformBlendDuration, 1f));
		Vector startBlendFromLocation = StartBlendFromLocation;
		Vector startBlendToLocation = StartBlendToLocation;
		Rotator startBlendFromRotation = StartBlendFromRotation;
		Rotator startBlendToRotation = StartBlendToRotation;
		double num2 = startBlendFromLocation.X + (startBlendToLocation.X - startBlendFromLocation.X) * (double)num;
		double num3 = startBlendFromLocation.Y + (startBlendToLocation.Y - startBlendFromLocation.Y) * (double)num;
		double num4 = startBlendFromLocation.Z + (startBlendToLocation.Z - startBlendFromLocation.Z) * (double)num;
		float num5 = startBlendFromRotation.Pitch + Rotator.NormalizeAxis(startBlendToRotation.Pitch - startBlendFromRotation.Pitch) * num;
		float num6 = startBlendFromRotation.Yaw + Rotator.NormalizeAxis(startBlendToRotation.Yaw - startBlendFromRotation.Yaw) * num;
		float num7 = startBlendFromRotation.Roll + Rotator.NormalizeAxis(startBlendToRotation.Roll - startBlendFromRotation.Roll) * num;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			Nullable val = ((baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_K2_GetActorLocation()) : ((Nullable)null));
			if (val.HasValue)
			{
				_ = $"({val.Value.X:F1}, {val.Value.Y:F1}, {val.Value.Z:F1})";
			}
			if (val.HasValue)
			{
				Math.Sqrt((val.Value.X - num2) * (val.Value.X - num2) + (val.Value.Y - num3) * (val.Value.Y - num3) + (val.Value.Z - num4) * (val.Value.Z - num4));
			}
			characterActorComponent.SetActorLocation(new FVectorDouble(num2, num3, num4), "[StartTransformBlend]", sweep: false);
			characterActorComponent.SetActorRotation(new FRotator(num5, num6, num7), "[StartTransformBlend]", sweep: false);
		}
	}

	private void StopStartTransformBlendTick()
	{
		if (StartBlendPreTicker != null)
		{
			TickSystem.Instance.Remove(StartBlendPreTicker.Id);
			StartBlendPreTicker = null;
		}
		if (StartBlendTicker != null)
		{
			TickSystem.Instance.Remove(StartBlendTicker.Id);
			StartBlendTicker = null;
		}
	}
}
