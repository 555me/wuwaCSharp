using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class LordGymController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterLordGymDungeon_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LordGymController _003C_003E4__this;

		private int _003CentryId_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymController lordGymController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				_003CentryId_003E5__2 = LordGymModel.Instance.EntryChallengeId;
				if (_003CentryId_003E5__2 != 0)
				{
					val = lordGymController.LordGymBeginRequest(_003CentryId_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterLordGymDungeon_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				result = false;
				goto end_IL_000e;
				IL_0084:
				bool result2 = val.GetResult();
				if (result2)
				{
					LordGymModel.Instance.LastChallengeLordEntranceId = _003CentryId_003E5__2;
				}
				result = result2;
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
	private struct _003CLoadLordModelByEntranceId_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool autoPlayMaterialAnimation;

		public LordGymController _003C_003E4__this;

		public int entranceId;

		public bool playBossAudio;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				}
				bool autoPlayMaterialAnimation = this.autoPlayMaterialAnimation;
				LordGymController lordGymController = _003C_003E4__this;
				int entranceId = this.entranceId;
				bool playBossAudio = this.playBossAudio;
				if (UiSceneManager.Instance.GetLordSkeletalHandle() != null)
				{
					Nullable entranceConf = LordGymConfig.Instance.GetLordGymEntranceConfig(entranceId);
					if (entranceConf.HasValue)
					{
						LordGymEntrance value = entranceConf.Value;
						int meshId = value.MeshId;
						SkeletalObserverHandle lordSkeletalHandle = UiSceneManager.Instance.GetLordSkeletalHandle();
						if (lordSkeletalHandle != null)
						{
							UiModelBase model = lordSkeletalHandle.Model;
							if (model.CheckGetComponent<UiModelDataComponent>().ModelConfigId != meshId)
							{
								UiModelAnimationComponent animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
								UiModelLoadComponent loadComponent = model.CheckGetComponent<UiModelLoadComponent>();
								UiModelActorComponent actorComponent = model.CheckGetComponent<UiModelActorComponent>();
								value = entranceConf.Value;
								string standAnimPath = value.StandAnim;
								value = entranceConf.Value;
								string lordChangeMaterialController = value.LordChangeMaterialController;
								value = entranceConf.Value;
								string lordIdleMaterialController = value.LordIdleMaterialController;
								value = entranceConf.Value;
								string lordStartMaterialController = value.LordStartMaterialController;
								List<string> list = new List<string> { standAnimPath };
								if (!StringUtils.IsBlank(lordChangeMaterialController))
								{
									list.Add(lordChangeMaterialController);
								}
								if (!StringUtils.IsBlank(lordIdleMaterialController))
								{
									list.Add(lordIdleMaterialController);
								}
								if (!StringUtils.IsBlank(lordStartMaterialController))
								{
									list.Add(lordStartMaterialController);
								}
								CustomPromise promise = new CustomPromise();
								Action loadFinishCallBack = () =>
								{
									//IL_0017: Unknown result type (might be due to invalid IL or missing references)
									//IL_001c: Unknown result type (might be due to invalid IL or missing references)
									//IL_0030: Unknown result type (might be due to invalid IL or missing references)
									//IL_0035: Unknown result type (might be due to invalid IL or missing references)
									//IL_0040: Unknown result type (might be due to invalid IL or missing references)
									//IL_0045: Unknown result type (might be due to invalid IL or missing references)
									//IL_0059: Unknown result type (might be due to invalid IL or missing references)
									//IL_005e: Unknown result type (might be due to invalid IL or missing references)
									//IL_0069: Unknown result type (might be due to invalid IL or missing references)
									//IL_006e: Unknown result type (might be due to invalid IL or missing references)
									//IL_0082: Unknown result type (might be due to invalid IL or missing references)
									//IL_0087: Unknown result type (might be due to invalid IL or missing references)
									//IL_009f: Unknown result type (might be due to invalid IL or missing references)
									//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
									//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
									//IL_00b0: Expected Obj, but got Unknown
									//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
									promise.SetResult();
									LordGymModel instance = LordGymModel.Instance;
									LordGymEntrance value2 = entranceConf.Value;
									float[] locationArray = value2.GetLocationArray();
									instance.CacheLocation = new FVector(locationArray[0], locationArray[1], locationArray[2]);
									value2 = entranceConf.Value;
									float[] rotatorArray = value2.GetRotatorArray();
									instance.CacheRotator = new FRotator(rotatorArray[0], rotatorArray[1], rotatorArray[2]);
									value2 = entranceConf.Value;
									float[] zoomArray = value2.GetZoomArray();
									instance.CacheScale = new FVector(zoomArray[0], zoomArray[1], zoomArray[2]);
									instance.CacheTransform = new FTransform(ref instance.CacheRotator, ref instance.CacheLocation, ref instance.CacheScale);
									FHitResult sweepHitResult = new FHitResult();
									actorComponent.SetAllMeshComponentRelativeTransform(instance.CacheTransform, bSweep: false, ref sweepHitResult);
									UObject? obj = loadComponent?.GetLoadedResource(standAnimPath);
									UAnimationAsset val2 = (UAnimationAsset)(object)((obj is UAnimationAsset) ? obj : null);
									if (val2 == null)
									{
										Log.Instance.Error((ELogModule)40, (ELogAuthor)44, "[LordGym] 道馆界面待机动画预加载失败", default(ReadOnlySpan<(string, object)>));
									}
									animationComponent.PlayAnimation(val2);
									if (autoPlayMaterialAnimation)
									{
										lordGymController.PlayLordModelMaterialAnimationByEntranceId(entranceId, model, loadComponent, playBossAudio);
									}
								};
								loadComponent?.LoadModelByModelId(meshId, waitMeshStreaming: true, loadFinishCallBack, list);
								UniTask promise2 = promise.Promise;
								val = promise2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLordModelByEntranceId_003Ed__43>(ref val, ref this);
									return;
								}
								goto IL_022d;
							}
						}
					}
				}
				goto end_IL_0007;
				IL_022d:
				val.GetResult();
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLordModelByEntranceIdInternal_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool autoPlayMaterialAnimation;

		public LordGymController _003C_003E4__this;

		public int entranceId;

		public string bossAudioEvent;

		public bool playBossAudio;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Expected Obj, but got Unknown
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0239;
				}
				bool autoPlayMaterialAnimation = this.autoPlayMaterialAnimation;
				LordGymController lordGymController = _003C_003E4__this;
				int entranceId = this.entranceId;
				string bossAudioEvent = this.bossAudioEvent;
				bool playBossAudio = this.playBossAudio;
				if (UiSceneManager.Instance.GetLordSkeletalHandle() != null)
				{
					Nullable entranceConf = LordGymConfig.Instance.GetLordGymEntranceConfig(entranceId);
					if (entranceConf.HasValue)
					{
						LordGymEntrance value = entranceConf.Value;
						int meshId = value.MeshId;
						SkeletalObserverHandle lordSkeletalHandle = UiSceneManager.Instance.GetLordSkeletalHandle();
						if (lordSkeletalHandle != null)
						{
							UiModelBase model = lordSkeletalHandle.Model;
							if (model.CheckGetComponent<UiModelDataComponent>().ModelConfigId != meshId)
							{
								UiModelAnimationComponent animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
								UiModelLoadComponent loadComponent = model.CheckGetComponent<UiModelLoadComponent>();
								UiModelActorComponent actorComponent = model.CheckGetComponent<UiModelActorComponent>();
								value = entranceConf.Value;
								string standAnimPath = value.StandAnim;
								value = entranceConf.Value;
								string lordChangeMaterialController = value.LordChangeMaterialController;
								value = entranceConf.Value;
								string lordIdleMaterialController = value.LordIdleMaterialController;
								value = entranceConf.Value;
								string lordStartMaterialController = value.LordStartMaterialController;
								List<string> list = new List<string> { standAnimPath };
								if (!StringUtils.IsBlank(lordChangeMaterialController))
								{
									list.Add(lordChangeMaterialController);
								}
								if (!StringUtils.IsBlank(lordIdleMaterialController))
								{
									list.Add(lordIdleMaterialController);
								}
								if (!StringUtils.IsBlank(lordStartMaterialController))
								{
									list.Add(lordStartMaterialController);
								}
								CustomPromise promise = new CustomPromise();
								Action loadFinishCallBack = () =>
								{
									//IL_0017: Unknown result type (might be due to invalid IL or missing references)
									//IL_001c: Unknown result type (might be due to invalid IL or missing references)
									//IL_0030: Unknown result type (might be due to invalid IL or missing references)
									//IL_0035: Unknown result type (might be due to invalid IL or missing references)
									//IL_0040: Unknown result type (might be due to invalid IL or missing references)
									//IL_0045: Unknown result type (might be due to invalid IL or missing references)
									//IL_0059: Unknown result type (might be due to invalid IL or missing references)
									//IL_005e: Unknown result type (might be due to invalid IL or missing references)
									//IL_0069: Unknown result type (might be due to invalid IL or missing references)
									//IL_006e: Unknown result type (might be due to invalid IL or missing references)
									//IL_0082: Unknown result type (might be due to invalid IL or missing references)
									//IL_0087: Unknown result type (might be due to invalid IL or missing references)
									//IL_009f: Unknown result type (might be due to invalid IL or missing references)
									//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
									//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
									//IL_00b0: Expected Obj, but got Unknown
									//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
									promise.SetResult();
									LordGymModel instance = LordGymModel.Instance;
									LordGymEntrance value2 = entranceConf.Value;
									float[] locationArray = value2.GetLocationArray();
									instance.CacheLocation = new FVector(locationArray[0], locationArray[1], locationArray[2]);
									value2 = entranceConf.Value;
									float[] rotatorArray = value2.GetRotatorArray();
									instance.CacheRotator = new FRotator(rotatorArray[0], rotatorArray[1], rotatorArray[2]);
									value2 = entranceConf.Value;
									float[] zoomArray = value2.GetZoomArray();
									instance.CacheScale = new FVector(zoomArray[0], zoomArray[1], zoomArray[2]);
									instance.CacheTransform = new FTransform(ref instance.CacheRotator, ref instance.CacheLocation, ref instance.CacheScale);
									FHitResult sweepHitResult = new FHitResult();
									actorComponent.SetAllMeshComponentRelativeTransform(instance.CacheTransform, bSweep: false, ref sweepHitResult);
									UObject? obj = loadComponent?.GetLoadedResource(standAnimPath);
									UAnimationAsset val2 = (UAnimationAsset)(object)((obj is UAnimationAsset) ? obj : null);
									if (val2 == null)
									{
										Log.Instance.Error((ELogModule)40, (ELogAuthor)121, "[LordGym] 道馆界面待机动画预加载失败", default(ReadOnlySpan<(string, object)>));
									}
									animationComponent.PlayAnimation(val2);
									if (autoPlayMaterialAnimation)
									{
										lordGymController.PlayLordModelMaterialAnimationInternal(entranceId, bossAudioEvent, model, loadComponent, playBossAudio);
									}
								};
								loadComponent?.LoadModelByModelId(meshId, waitMeshStreaming: true, loadFinishCallBack, list);
								UniTask promise2 = promise.Promise;
								val = promise2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLordModelByEntranceIdInternal_003Ed__45>(ref val, ref this);
									return;
								}
								goto IL_0239;
							}
						}
					}
				}
				goto end_IL_0007;
				IL_0239:
				val.GetResult();
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLordGymBeginRequest_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int lordId;

		public LordGymController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymController lordGymController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LordGymBeginRequest val = LordGymBeginRequest.Create();
					val.LoadGymId = lordId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15943, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CLordGymBeginRequest_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LordGymBeginResponse val3 = (LordGymBeginResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15943);
					result = false;
				}
				else
				{
					lordGymController.OnLordGymBegin(lordId);
					result = true;
				}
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
	private struct _003CLordGymInfoRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int timeoutMs;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LordGymInfoRequest val = LordGymInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20473, (IMessage)(object)val, timeoutMs).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CLordGymInfoRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LordGymInfoResponse val3 = (LordGymInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					if (val3.UnlockLoadGymIds != null && val3.UnlockLoadGymIds.Count > 0)
					{
						LordGymModel.Instance.UnLockLordGym = new List<int>((IEnumerable<int>)val3.UnlockLoadGymIds);
						LordGymModel.Instance.UnLockLordGym.Sort((int a, int b) => a - b);
					}
					if (val3.ReadLoadGymIds != null && val3.ReadLoadGymIds.Count > 0)
					{
						LordGymModel.Instance.ReadLoadGymIds = new List<int>((IEnumerable<int>)val3.ReadLoadGymIds);
					}
					if (val3.LordGymPassRecords != null && val3.LordGymPassRecords.Count > 0)
					{
						IEnumerator<LordGymPassRecord> enumerator = val3.LordGymPassRecords.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								LordGymPassRecord current = enumerator.Current;
								LordGymModel.Instance.LordGymRecord[current.LoadGymId] = current;
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					LordGymModel.Instance.UpdateLordGymGroupInfos((val3.LordGymGroupInfos == null) ? null : new List<LordGymGroupInfo>((IEnumerable<LordGymGroupInfo>)val3.LordGymGroupInfos));
					if (val3.EntranceInfos != null)
					{
						LordGymModel.Instance.PhraseEntranceInfo(new List<LordGymEntranceInfo>((IEnumerable<LordGymEntranceInfo>)val3.EntranceInfos));
					}
					result = true;
				}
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
	private struct _003COpenLordGymEntrance_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LordGymController _003C_003E4__this;

		public int entranceEntityId;

		public int lordEntranceId;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymController lordGymController = _003C_003E4__this;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010d;
					}
					val2 = lordGymController.LordGymInfoRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLordGymEntrance_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				LordGymModel.Instance.EntranceEntityId = entranceEntityId;
				LordGymModel.Instance.LastChallengeEntryFromGuide = false;
				val = UiManager.Instance.OpenViewAsync(EUiViewName.LordGymEntranceView, lordEntranceId).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLordGymEntrance_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_010d;
				IL_010d:
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenLordGymLordEntranceSelectView_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entranceEntityId;

		public int lordEntranceSetId;

		public bool isPlaySpecialSequence;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					LordGymModel.Instance.EntranceEntityId = entranceEntityId;
					LordGymModel.Instance.EntranceSetId = lordEntranceSetId;
					LordGymModel.Instance.LastChallengeEntryFromGuide = false;
					LordGymLordEntranceSelectViewParam param = new LordGymLordEntranceSelectViewParam
					{
						EntranceSetId = lordEntranceSetId,
						IsPlaySpecialSequence = isPlaySpecialSequence
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.LordGymLordEntranceSelectView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLordGymLordEntranceSelectView_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenLordGymViaGuide_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LordGymController _003C_003E4__this;

		public ELordGymVersion version;

		public int entranceId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymController lordGymController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				int lordGymGuideEntranceId = lordGymController.GetLordGymGuideEntranceId(version);
				if (lordGymGuideEntranceId != 0)
				{
					LordGymModel instance = LordGymModel.Instance;
					instance.EntranceEntityId = entranceId;
					instance.EntryChallengeId = 0;
					instance.LastChallengeEntryFromGuide = true;
					val = InstanceDungeonEntranceController.Instance.EnterEntrance(lordGymGuideEntranceId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLordGymViaGuide_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				result = false;
				goto end_IL_000e;
				IL_00a5:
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
	private struct _003CReadLordGym_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int lordGymId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LordGymModel.Instance.ReadLordGym(lordGymId);
					LordGymReadRequest val = LordGymReadRequest.Create();
					val.LoadGymId = lordGymId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28555, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReadLordGym_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private const float TIME_TO_REVIVE = 3000f;

	private TimerHandle? ChallengeFailViewDelayHandle;

	private static LordGymController? _Instance;

	public static LordGymController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		OnRemoveEvents();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15962, (Action<IMessage, CallbackStatus>)OnLordGymUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)17021, (Action<IMessage, CallbackStatus>)OnLordGymLevelPlayResultNotify);
		Net.Instance.Register((ENotifyMessageId)18023, (Action<IMessage, CallbackStatus>)OnLordGymGroupInfoUpdateNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15962);
		Net.Instance.UnRegister((ENotifyMessageId)17021);
		Net.Instance.UnRegister((ENotifyMessageId)18023);
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)WorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)WorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	private void WorldDone()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		LordGymModel.Instance.InitNewLordGymEntranceIdRecord();
		UniTaskExtensions.Forget<bool>(LordGymInfoRequest());
	}

	private void OnWorldDoneAndCloseLoading()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (IsInLordGymDungeon() && !IsStakeStart())
		{
			UniTaskExtensions.Forget<bool>(EnterLordGymDungeon());
		}
	}

	[AsyncStateMachine(typeof(_003CLordGymInfoRequest_003Ed__10))]
	public UniTask<bool> LordGymInfoRequest(int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLordGymInfoRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLordGymInfoRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLordGymBeginRequest_003Ed__11))]
	public UniTask<bool> LordGymBeginRequest(int lordId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLordGymBeginRequest_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.lordId = lordId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLordGymBeginRequest_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnLordGymBegin(int lordId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		LordGymModel instance = LordGymModel.Instance;
		instance.CurrentChallengeLordGymId = lordId;
		instance.IsCurrentChallengeFromGuide = instance.LastChallengeEntryFromGuide;
		if (!LordGymModel.Instance.GetLordGymHasRead(lordId))
		{
			UniTaskExtensions.Forget(ReadLordGym(lordId));
		}
	}

	private void OnLordGymUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LordGymUnlockNotify val = (LordGymUnlockNotify)msg;
		if (val != null)
		{
			LordGymModel.Instance.FirstUnLockLordGym = new List<int>((IEnumerable<int>)val.UnlockLoadGymIds);
		}
	}

	private void OnLordGymGroupInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LordGymGroupInfoUpdateNotify val = (LordGymGroupInfoUpdateNotify)msg;
		if (val != null)
		{
			LordGymModel.Instance.UpdateLordGymGroupInfos((val.LordGymGroupInfos == null) ? null : new List<LordGymGroupInfo>((IEnumerable<LordGymGroupInfo>)val.LordGymGroupInfos));
		}
	}

	[AsyncStateMachine(typeof(_003COpenLordGymEntrance_003Ed__15))]
	public UniTask<bool> OpenLordGymEntrance(int lordEntranceId, int entranceEntityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLordGymEntrance_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.lordEntranceId = lordEntranceId;
		obj.entranceEntityId = entranceEntityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLordGymEntrance_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenLordGymLordEntranceSelectView_003Ed__16))]
	public UniTask<bool> OpenLordGymLordEntranceSelectView(int lordEntranceSetId, int entranceEntityId = 0, bool isPlaySpecialSequence = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLordGymLordEntranceSelectView_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.lordEntranceSetId = lordEntranceSetId;
		obj.entranceEntityId = entranceEntityId;
		obj.isPlaySpecialSequence = isPlaySpecialSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLordGymLordEntranceSelectView_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenGymUnlockTipView(int lordGymId)
	{
		UiManager.Instance.OpenView(EUiViewName.LordGymUnlockTipView, lordGymId);
		LordGymModel.Instance.FirstUnLockLordGym = new List<int>();
	}

	[AsyncStateMachine(typeof(_003CReadLordGym_003Ed__18))]
	public UniTask ReadLordGym(int lordGymId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReadLordGym_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.lordGymId = lordGymId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReadLordGym_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetLordGymGuideEntranceId(ELordGymVersion version)
	{
		return version switch
		{
			ELordGymVersion.First => 3927, 
			ELordGymVersion.Second => 3926, 
			ELordGymVersion.Third => 3924, 
			ELordGymVersion.Third5 => 3925, 
			ELordGymVersion.Fourth => 4100, 
			_ => 0, 
		};
	}

	[AsyncStateMachine(typeof(_003COpenLordGymViaGuide_003Ed__20))]
	public UniTask<bool> OpenLordGymViaGuide(ELordGymVersion version, int entranceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLordGymViaGuide_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj.entranceId = entranceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLordGymViaGuide_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterLordGymDungeon_003Ed__21))]
	public UniTask<bool> EnterLordGymDungeon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterLordGymDungeon_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterLordGymDungeon_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<IRewardExploreConfirmButton> BuildGuideReturnButtons(int? nextId, int returnEntranceId)
	{
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_GymReturnToLordGym1.0_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(returnEntranceId));
			}
		};
		if (nextId.HasValue && nextId.Value != 0 && LordGymModel.Instance.GetLordGymIsUnLock(nextId.Value))
		{
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_GymContinueChallenge_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					LordGymModel.Instance.EntryChallengeId = nextId.Value;
					UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
				}
			};
			return new List<IRewardExploreConfirmButton> { item, item2 };
		}
		return new List<IRewardExploreConfirmButton> { item };
	}

	private void OnLordGymLevelPlayResultNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LordGymLevelPlayResultNotify val = (LordGymLevelPlayResultNotify)msg;
		if (val != null)
		{
			LordGymModel instance = LordGymModel.Instance;
			bool isDeadInChallenge = instance.IsDeadInChallenge;
			instance.IsDeadInChallenge = false;
			int loadGymId = val.LordGymPassRecord.LoadGymId;
			if (loadGymId != 0)
			{
				instance.LordGymRecord[loadGymId] = val.LordGymPassRecord;
			}
			bool isCurrentChallengeFromGuide = instance.IsCurrentChallengeFromGuide;
			instance.IsCurrentChallengeFromGuide = false;
			if (!val.IsSuccess)
			{
				HandlePlayResultFail(val, isCurrentChallengeFromGuide, isDeadInChallenge);
			}
			else
			{
				HandlePlayResultSuccess(val, loadGymId, isCurrentChallengeFromGuide);
			}
		}
	}

	private void HandlePlayResultFail(LordGymLevelPlayResultNotify data, bool isFromGuide, bool isDeadInChallenge)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int failLoadGymId = data.FailLoadGymId;
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(failLoadGymId);
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value = lordGymConfig.Value;
		ELordGymVersion version = (ELordGymVersion)value.Version;
		LordGymChallengeFailViewParam param = new LordGymChallengeFailViewParam
		{
			LordId = failLoadGymId,
			Version = version,
			IsFromGuide = isFromGuide
		};
		switch (version)
		{
		case ELordGymVersion.First:
			if (isFromGuide)
			{
				HandleFirstGuideFail(param, isDeadInChallenge);
			}
			break;
		case ELordGymVersion.Second:
			if (isFromGuide)
			{
				HandleSecondGuideFail(param, isDeadInChallenge);
			}
			break;
		case ELordGymVersion.Third:
			HandleThirdFail(param, isDeadInChallenge);
			break;
		case ELordGymVersion.Third5:
			HandleThird5Fail(param, isDeadInChallenge);
			break;
		case ELordGymVersion.Fourth:
			HandleFourthFail(param, isDeadInChallenge);
			break;
		}
	}

	private void HandleFirstGuideFail(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		GameAudioController.Instance.CleanAudioOnSysSettlement();
		UiManager.Instance.OpenView(EUiViewName.LordGymChallengeFailView, param);
	}

	private void HandleSecondGuideFail(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		GameAudioController.Instance.CleanAudioOnSysSettlement();
		UiManager.Instance.OpenView(EUiViewName.LordGymChallengeFailView, param);
	}

	private void HandleThirdFail(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		OpenChallengeFailViewWithReviveDelay(param, isDeadInChallenge);
	}

	private void HandleThird5Fail(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		OpenChallengeFailViewWithReviveDelay(param, isDeadInChallenge);
	}

	private void HandleFourthFail(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		OpenChallengeFailViewWithReviveDelay(param, isDeadInChallenge);
	}

	private void OpenChallengeFailViewWithReviveDelay(LordGymChallengeFailViewParam param, bool isDeadInChallenge)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		Action open = () =>
		{
			ChallengeFailViewDelayHandle = null;
			GameAudioController.Instance.CleanAudioOnSysSettlement();
			UiManager.Instance.OpenView(EUiViewName.LordGymChallengeFailView, param);
		};
		if (isDeadInChallenge)
		{
			ChallengeFailViewDelayHandle = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
			{
				open();
			}), 3000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			open();
		}
	}

	private void HandlePlayResultSuccess(LordGymLevelPlayResultNotify data, int gymId, bool isFromGuide)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		GameAudioController.Instance.CleanAudioOnSysSettlement();
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(gymId);
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value = lordGymConfig.Value;
		ELordGymVersion version = (ELordGymVersion)value.Version;
		int? nextId = LordGymModel.Instance.GetNextGymId(gymId);
		List<IRewardExploreConfirmButton> buttonInfoList = BuildSuccessButtonList(version, isFromGuide, nextId);
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (ItemData itemData in data.ItemDatas)
		{
			RewardItemData item = new RewardItemData(itemData.ItemId, itemData.Count, (itemData.ItemIncId != 0) ? new int?(itemData.ItemIncId) : ((int?)null));
			list.Add(item);
		}
		RewardExploreRecordData exploreRecordInfo = new RewardExploreRecordData
		{
			TitleTextId = "LordGym_TimeTitle",
			Record = TimeUtil.Instance.GetTimeString(data.PassTime),
			IsNewRecord = data.IsNewRecord
		};
		bool needShowUnlockTip = nextId.HasValue && nextId.Value != 0 && !LordGymModel.Instance.GetLordGymHasRead(nextId.Value) && LordGymModel.Instance.GetLordGymIsUnLock(nextId.Value);
		ItemRewardController.Instance.OpenExploreRewardViewNew(new ExploreRewardViewData
		{
			ConfigId = 3011,
			IsSuccess = true,
			RewardItemDataList = list,
			ExploreRecordInfo = exploreRecordInfo,
			ButtonInfoList = buttonInfoList,
			OnCloseCallback = () =>
			{
				if (needShowUnlockTip)
				{
					UiManager.Instance.OpenView(EUiViewName.LordGymUnlockTipView, nextId.Value);
				}
			},
			IsBagFull = data.IsPkgFull
		});
	}

	private List<IRewardExploreConfirmButton> BuildSuccessButtonList(ELordGymVersion version, bool isFromGuide, int? nextId)
	{
		switch (version)
		{
		case ELordGymVersion.First:
			if (!isFromGuide)
			{
				return BuildFirstWorldSuccessButtons();
			}
			return BuildFirstGuideSuccessButtons(nextId);
		case ELordGymVersion.Second:
			if (!isFromGuide)
			{
				return BuildSecondWorldSuccessButtons(nextId);
			}
			return BuildSecondGuideSuccessButtons(nextId);
		case ELordGymVersion.Third:
			return BuildThirdSuccessButtons(nextId);
		case ELordGymVersion.Third5:
			return BuildThird5SuccessButtons(nextId);
		case ELordGymVersion.Fourth:
			return BuildFourthSuccessButtons(nextId);
		default:
			return BuildFirstWorldSuccessButtons();
		}
	}

	private List<IRewardExploreConfirmButton> BuildFirstGuideSuccessButtons(int? nextId)
	{
		return BuildGuideReturnButtons(nextId, 3927);
	}

	private List<IRewardExploreConfirmButton> BuildFirstWorldSuccessButtons()
	{
		return new List<IRewardExploreConfirmButton>
		{
			new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_45_ButtonText_1",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true
			}
		};
	}

	private List<IRewardExploreConfirmButton> BuildSecondGuideSuccessButtons(int? nextId)
	{
		return BuildGuideReturnButtons(nextId, 3926);
	}

	private List<IRewardExploreConfirmButton> BuildSecondWorldSuccessButtons(int? nextId)
	{
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_GymReturnToWorld_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true
		};
		if (nextId.HasValue && nextId.Value != 0 && LordGymModel.Instance.GetLordGymIsUnLock(nextId.Value))
		{
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_GymContinueChallenge_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget<bool>(LordGymBeginRequest(nextId.Value));
				}
			};
			return new List<IRewardExploreConfirmButton> { item, item2 };
		}
		RewardExploreConfirmButtonData item3 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_GymReturnToLordGym_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				int entranceSetId = LordGymModel.Instance.EntranceSetId;
				if (entranceSetId > 0)
				{
					LordGymLordEntranceSelectViewParam param = new LordGymLordEntranceSelectViewParam
					{
						EntranceSetId = entranceSetId,
						IsPlaySpecialSequence = false
					};
					UiManager.Instance.OpenView(EUiViewName.LordGymLordEntranceSelectView, param);
				}
			}
		};
		return new List<IRewardExploreConfirmButton> { item, item3 };
	}

	private List<IRewardExploreConfirmButton> BuildThirdSuccessButtons(int? nextId)
	{
		return BuildThirdLikeSuccessButtons(nextId, 3924, "ChanllengeBackToCockpit");
	}

	private List<IRewardExploreConfirmButton> BuildThird5SuccessButtons(int? nextId)
	{
		return BuildThirdLikeSuccessButtons(nextId, 3925, "Text_GymReturnToLordGym3.5_Text");
	}

	private List<IRewardExploreConfirmButton> BuildFourthSuccessButtons(int? nextId)
	{
		return BuildThirdLikeSuccessButtons(nextId, 4100, "Text_GymReturnToLordGym4.0_Text");
	}

	private List<IRewardExploreConfirmButton> BuildThirdLikeSuccessButtons(int? nextId, int entranceId, string returnTextId)
	{
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = returnTextId,
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(entranceId));
			}
		};
		if (nextId.HasValue && nextId.Value != 0 && LordGymModel.Instance.GetLordGymIsUnLock(nextId.Value))
		{
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_GymContinueChallenge_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					//IL_0089: Unknown result type (might be due to invalid IL or missing references)
					//IL_0058: Unknown result type (might be due to invalid IL or missing references)
					//IL_007c: Unknown result type (might be due to invalid IL or missing references)
					LordGymModel.Instance.EntryChallengeId = nextId.Value;
					if (IsStakeStart())
					{
						InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
						LordGymEnterCtx val = LordGymEnterCtx.Create();
						val.LordId = LordGymModel.Instance.EntryChallengeId;
						InstanceDungeonModel.Instance.InstanceEnterContentText.LordGymEnterCtx = val;
						UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.EnterInstanceDungeon(useLastEnterRoleList: true), (Action<bool>)((bool bSuccess) =>
						{
							if (bSuccess)
							{
								int entryChallengeId = LordGymModel.Instance.EntryChallengeId;
								OnLordGymBegin(entryChallengeId);
								LordGymModel.Instance.LastChallengeLordEntranceId = entryChallengeId;
							}
						}));
					}
					else
					{
						UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
					}
				}
			};
			return new List<IRewardExploreConfirmButton> { item, item2 };
		}
		RewardExploreConfirmButtonData item3 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_GymReturnToWorld_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			}
		};
		return new List<IRewardExploreConfirmButton> { item, item3 };
	}

	public bool IsInEntranceEntity()
	{
		int entranceEntityId = LordGymModel.Instance.EntranceEntityId;
		if (entranceEntityId == 0)
		{
			return true;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entranceEntityId);
		if (entityById == null || !entityById.IsInit)
		{
			return true;
		}
		WorldEntity? entity = entityById.Entity;
		return ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<PawnPerceptionComponent>()?.IsInInteractRange) == true;
	}

	public void CreateLordModelByEntranceId()
	{
		SkeletalObserverHandle lordSkeletalHandle = UiSceneManager.Instance.GetLordSkeletalHandle();
		if (lordSkeletalHandle != null)
		{
			UiModelUtil.Instance.SetTransformByTag(lordSkeletalHandle.Model, "MonsterCase");
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLordModelByEntranceId_003Ed__43))]
	public UniTask LoadLordModelByEntranceId(int entranceId, bool autoPlayMaterialAnimation = true, bool playBossAudio = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLordModelByEntranceId_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entranceId = entranceId;
		obj.autoPlayMaterialAnimation = autoPlayMaterialAnimation;
		obj.playBossAudio = playBossAudio;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLordModelByEntranceId_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayLordModelMaterialAnimationByEntranceId(int entranceId, UiModelBase? model = null, UiModelLoadComponent? loadComponent = null, bool playBossAudio = true, bool isStart = false)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (UiSceneManager.Instance.GetLordSkeletalHandle() == null)
		{
			return;
		}
		if (playBossAudio)
		{
			AudioSystem.Instance.PostEvent("play_ui_daoguan_3_1_efx_boss");
		}
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(entranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		string lordStartMaterialController = value.LordStartMaterialController;
		value = lordGymEntranceConfig.Value;
		string lordChangeMaterialController = value.LordChangeMaterialController;
		value = lordGymEntranceConfig.Value;
		string lordIdleMaterialController = value.LordIdleMaterialController;
		string text = ((isStart && !StringUtils.IsBlank(lordStartMaterialController)) ? lordStartMaterialController : lordChangeMaterialController);
		SkeletalObserverHandle lordSkeletalHandle = UiSceneManager.Instance.GetLordSkeletalHandle();
		UiModelBase uiModelBase = model ?? lordSkeletalHandle.Model;
		UiModelLoadComponent uiModelLoadComponent = loadComponent ?? uiModelBase.CheckGetComponent<UiModelLoadComponent>();
		UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = uiModelBase.CheckGetComponent<UiModelRenderingMaterialComponent>();
		if (!StringUtils.IsBlank(text))
		{
			UObject loadedResource = uiModelLoadComponent.GetLoadedResource(text);
			value = lordGymEntranceConfig.Value;
			if (value.IsGroup)
			{
				if (loadedResource is PD_CharacterControllerDataGroup_C data)
				{
					uiModelRenderingMaterialComponent?.AddRenderingMaterialGroup(data);
				}
			}
			else if (loadedResource is PD_CharacterControllerData_C data2)
			{
				uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data2);
			}
		}
		if (StringUtils.IsBlank(lordIdleMaterialController))
		{
			return;
		}
		UObject loadedResource2 = uiModelLoadComponent.GetLoadedResource(lordIdleMaterialController);
		value = lordGymEntranceConfig.Value;
		if (value.IsGroup)
		{
			if (loadedResource2 is PD_CharacterControllerDataGroup_C data3)
			{
				uiModelRenderingMaterialComponent?.AddRenderingMaterialGroup(data3);
			}
		}
		else if (loadedResource2 is PD_CharacterControllerData_C data4)
		{
			uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data4);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLordModelByEntranceIdInternal_003Ed__45))]
	private UniTask LoadLordModelByEntranceIdInternal(int entranceId, string bossAudioEvent, bool autoPlayMaterialAnimation = true, bool playBossAudio = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLordModelByEntranceIdInternal_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entranceId = entranceId;
		obj.bossAudioEvent = bossAudioEvent;
		obj.autoPlayMaterialAnimation = autoPlayMaterialAnimation;
		obj.playBossAudio = playBossAudio;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLordModelByEntranceIdInternal_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayLordModelMaterialAnimationInternal(int entranceId, string bossAudioEvent, UiModelBase? model = null, UiModelLoadComponent? loadComponent = null, bool playBossAudio = true, bool isStart = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (UiSceneManager.Instance.GetLordSkeletalHandle() == null)
		{
			return;
		}
		if (playBossAudio)
		{
			AudioSystem.Instance.PostEvent(bossAudioEvent);
		}
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(entranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		string lordStartMaterialController = value.LordStartMaterialController;
		value = lordGymEntranceConfig.Value;
		string lordChangeMaterialController = value.LordChangeMaterialController;
		value = lordGymEntranceConfig.Value;
		string lordIdleMaterialController = value.LordIdleMaterialController;
		string text = ((isStart && !StringUtils.IsBlank(lordStartMaterialController)) ? lordStartMaterialController : lordChangeMaterialController);
		SkeletalObserverHandle lordSkeletalHandle = UiSceneManager.Instance.GetLordSkeletalHandle();
		UiModelBase uiModelBase = model ?? lordSkeletalHandle.Model;
		UiModelLoadComponent uiModelLoadComponent = loadComponent ?? uiModelBase.CheckGetComponent<UiModelLoadComponent>();
		UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = uiModelBase.CheckGetComponent<UiModelRenderingMaterialComponent>();
		if (!StringUtils.IsBlank(text))
		{
			UObject loadedResource = uiModelLoadComponent.GetLoadedResource(text);
			value = lordGymEntranceConfig.Value;
			if (value.IsGroup)
			{
				if (loadedResource is PD_CharacterControllerDataGroup_C data)
				{
					uiModelRenderingMaterialComponent?.AddRenderingMaterialGroup(data);
				}
			}
			else if (loadedResource is PD_CharacterControllerData_C data2)
			{
				uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data2);
			}
		}
		if (StringUtils.IsBlank(lordIdleMaterialController))
		{
			return;
		}
		UObject loadedResource2 = uiModelLoadComponent.GetLoadedResource(lordIdleMaterialController);
		value = lordGymEntranceConfig.Value;
		if (value.IsGroup)
		{
			if (loadedResource2 is PD_CharacterControllerDataGroup_C data3)
			{
				uiModelRenderingMaterialComponent?.AddRenderingMaterialGroup(data3);
			}
		}
		else if (loadedResource2 is PD_CharacterControllerData_C data4)
		{
			uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data4);
		}
	}

	public UniTask LoadLordModelByEntranceIdThird5(int entranceId, bool autoPlayMaterialAnimation = true, bool playBossAudio = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return LoadLordModelByEntranceIdInternal(entranceId, "play_ui_daoguan_3_5_efx_boss", autoPlayMaterialAnimation, playBossAudio);
	}

	public void PlayLordModelMaterialAnimationByEntranceIdThird5(int entranceId, UiModelBase? model = null, UiModelLoadComponent? loadComponent = null, bool playBossAudio = true, bool isStart = false)
	{
		PlayLordModelMaterialAnimationInternal(entranceId, "play_ui_daoguan_3_5_efx_boss", model, loadComponent, playBossAudio, isStart);
	}

	public UniTask LoadLordModelByEntranceIdFourth(int entranceId, bool autoPlayMaterialAnimation = true, bool playBossAudio = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return LoadLordModelByEntranceIdInternal(entranceId, "play_ui_daoguan_3_5_efx_boss", autoPlayMaterialAnimation, playBossAudio);
	}

	public void PlayLordModelMaterialAnimationByEntranceIdFourth(int entranceId, UiModelBase? model = null, UiModelLoadComponent? loadComponent = null, bool playBossAudio = true, bool isStart = false)
	{
		PlayLordModelMaterialAnimationInternal(entranceId, "play_ui_daoguan_3_5_efx_boss", model, loadComponent, playBossAudio, isStart);
	}

	public bool IsInLordGymDungeon()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (!instanceDungeon.HasValue)
		{
			return false;
		}
		InstanceDungeon value = instanceDungeon.Value;
		return value.InstSubType == 48;
	}

	public bool IsInLordGymThird5Dungeon()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (instanceDungeon.HasValue)
		{
			InstanceDungeon value = instanceDungeon.Value;
			if (value.InstSubType == 48)
			{
				IReadOnlyList<LordGymEntranceSet> configList = ConfigLordGymEntranceSetAll.GetConfigList(true);
				if (configList == null)
				{
					return false;
				}
				Nullable val = null;
				foreach (LordGymEntranceSet item in configList)
				{
					LordGymEntranceSet current = item;
					int dungeonId = current.DungeonId;
					value = instanceDungeon.Value;
					if (dungeonId == value.Id)
					{
						val = current;
						break;
					}
				}
				if (!val.HasValue)
				{
					return false;
				}
				LordGymEntranceSet valueOrDefault = val.GetValueOrDefault();
				return valueOrDefault.Id == 200104;
			}
		}
		return false;
	}

	public bool IsInLordGymFourthDungeon()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (instanceDungeon.HasValue)
		{
			InstanceDungeon value = instanceDungeon.Value;
			if (value.InstSubType == 48)
			{
				IReadOnlyList<LordGymEntranceSet> configList = ConfigLordGymEntranceSetAll.GetConfigList(true);
				if (configList == null)
				{
					return false;
				}
				Nullable val = null;
				foreach (LordGymEntranceSet item in configList)
				{
					LordGymEntranceSet current = item;
					int dungeonId = current.DungeonId;
					value = instanceDungeon.Value;
					if (dungeonId == value.Id)
					{
						val = current;
						break;
					}
				}
				if (!val.HasValue)
				{
					return false;
				}
				LordGymEntranceSet valueOrDefault = val.GetValueOrDefault();
				return valueOrDefault.Id == 200106;
			}
		}
		return false;
	}

	public bool IsStakeStart()
	{
		return IsInLordGymFourthDungeon();
	}

	public void ClearChallengeFailViewDelay()
	{
		if (ChallengeFailViewDelayHandle != null)
		{
			TimerSystem.FlowTimeInstance.Remove(ChallengeFailViewDelayHandle);
			ChallengeFailViewDelayHandle = null;
		}
	}

	public static LordGymController GetOrCreateInstance()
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
		_Instance = new LordGymController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LordGymController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
