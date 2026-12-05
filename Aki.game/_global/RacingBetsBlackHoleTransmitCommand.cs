using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;
using CSharpScript.Game.Module.RacingBets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsBlackHoleTransmitCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsBlackHoleTransmitCommand _003C_003E4__this;

		private List<IChessTransmitData> _003CtransmitDataList_003E5__2;

		private List<int> _003CsourcePointIds_003E5__3;

		private List<int> _003CtargetPointIds_003E5__4;

		private StackableChessboardPoint _003CtargetPoint_003E5__5;

		private double _003CorganZ_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0514: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBlackHoleTransmitCommand racingBetsBlackHoleTransmitCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03aa;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0530;
				}
				RacingBetsBlackHoleTransmitCommand racingBetsBlackHoleTransmitCommand2 = _003C_003E4__this;
				int? num2 = RacingBetsModel.Instance.GetRacingBetsSeasonData()?.Id;
				UniTask val2;
				if (!num2.HasValue)
				{
					Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "无法获取当前赛季ID", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					int pointTotal = RacingBetsConfig.Instance.GetPointTotal(num2.Value);
					_003CtransmitDataList_003E5__2 = new List<IChessTransmitData>();
					_003CsourcePointIds_003E5__3 = new List<int>();
					_003CtargetPointIds_003E5__4 = new List<int>();
					IEnumerator<RacingBetsTransmitData> enumerator = racingBetsBlackHoleTransmitCommand.TransmitAction.Data.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RacingBetsTransmitData current = enumerator.Current;
							int dangoId = current.DangoId;
							int sortId = ((current.Point - 1) % pointTotal + pointTotal) % pointTotal + 1;
							int value = RacingBetsConfig.Instance.GetPointIdBySortId(num2.Value, sortId).Value;
							int high = current.High;
							int? num3 = (ChessModel.Instance?.GetChessItem(dangoId))?.GetCurrentPoint()?.GetId();
							if (num3.HasValue)
							{
								_003CsourcePointIds_003E5__3.Add(num3.Value);
							}
							_003CtargetPointIds_003E5__4.Add(value);
							_003CtransmitDataList_003E5__2.Add(new ChessTransmitData
							{
								ItemId = dangoId,
								TargetPointId = value,
								High = high
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (_003CtargetPointIds_003E5__4.Count == 0)
					{
						Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：目标点位列表为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						int firstTargetPointId = _003CtargetPointIds_003E5__4[0];
						_003CtargetPoint_003E5__5 = ChessModel.Instance?.GetChessboardPoint(firstTargetPointId) as StackableChessboardPoint;
						if (_003CtargetPoint_003E5__5 == null)
						{
							Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：目标点位不存在", new ReadOnlySpan<(string, object)>(("targetPointId", (object)firstTargetPointId)));
						}
						else
						{
							StackableChessItem headItem = _003CtargetPoint_003E5__5.GetHeadItem();
							if (headItem == null)
							{
								Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：目标点位没有团子", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								int id = headItem.GetId();
								int dungeonDangoEntityId = RacingBetsModel.Instance.GetDungeonDangoEntityId(id);
								EntityHandle? entityHandle = CreatureModel.Instance?.GetEntity(dungeonDangoEntityId);
								object obj;
								if (entityHandle == null)
								{
									obj = null;
								}
								else
								{
									WorldEntity? entity = entityHandle.Entity;
									obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
								}
								BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
								if (baseActorComponent != null)
								{
									Vector pointLocation = _003CtargetPoint_003E5__5.GetPointLocation();
									_003CorganZ_003E5__6 = pointLocation.Z;
									AudioSystem.Instance.PostEvent("play_ui_fx_spl_rsnt_blackhole_sink");
									val2 = racingBetsBlackHoleTransmitCommand.PhaseSink(baseActorComponent, _003CorganZ_003E5__6, (float t) =>
									{
										racingBetsBlackHoleTransmitCommand2.OnEffectRefresh(firstTargetPointId, t);
									});
									val = val2.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__4>(ref val, ref this);
										return;
									}
									goto IL_03aa;
								}
								Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：无法获取当前 HeadItem 的 ActorComponent", default(ReadOnlySpan<(string, object)>));
							}
						}
					}
				}
				goto end_IL_000e;
				IL_0530:
				val.GetResult();
				List<int> list = new List<int>(_003CsourcePointIds_003E5__3);
				list.AddRange(_003CtargetPointIds_003E5__4);
				RacingBetsModel.Instance?.RefreshPointsDynamicEffects(list);
				goto end_IL_000e;
				IL_03aa:
				val.GetResult();
				ChessController.Instance.BatchTeleportItemsToPointSorted(_003CtransmitDataList_003E5__2);
				StackableChessItem headItem2 = _003CtargetPoint_003E5__5.GetHeadItem();
				if (headItem2 == null)
				{
					Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：重排后无法获取新的 HeadItem", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					int id2 = headItem2.GetId();
					int dungeonDangoEntityId2 = RacingBetsModel.Instance.GetDungeonDangoEntityId(id2);
					EntityHandle? entityHandle2 = CreatureModel.Instance?.GetEntity(dungeonDangoEntityId2);
					object obj2;
					if (entityHandle2 == null)
					{
						obj2 = null;
					}
					else
					{
						WorldEntity? entity2 = entityHandle2.Entity;
						obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
					}
					BaseActorComponent baseActorComponent2 = (BaseActorComponent)obj2;
					if (baseActorComponent2 != null)
					{
						Vector actorLocationProxy = baseActorComponent2.ActorLocationProxy;
						double z = actorLocationProxy.Z;
						int valueOrDefault = ConfigCommonParamById.GetIntConfig("RacingBetsBlankHoleFallHeight").GetValueOrDefault();
						double num4 = _003CorganZ_003E5__6 + (double)valueOrDefault;
						baseActorComponent2.SetActorLocationAndRotation(new FVectorDouble(actorLocationProxy.X, actorLocationProxy.Y, num4), baseActorComponent2.ActorRotationProxy.ToUeRotator(), "BlackHolePlaceAbove");
						val2 = racingBetsBlackHoleTransmitCommand.PhaseFall(baseActorComponent2, z);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0530;
					}
					Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "黑洞传送：无法获取新 HeadItem 的 ActorComponent", default(ReadOnlySpan<(string, object)>));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtransmitDataList_003E5__2 = null;
				_003CsourcePointIds_003E5__3 = null;
				_003CtargetPointIds_003E5__4 = null;
				_003CtargetPoint_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtransmitDataList_003E5__2 = null;
			_003CsourcePointIds_003E5__3 = null;
			_003CtargetPointIds_003E5__4 = null;
			_003CtargetPoint_003E5__5 = null;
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
	private struct _003CPhaseFall_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseActorComponent headActorComp;

		public double targetZ;

		public RacingBetsBlackHoleTransmitCommand _003C_003E4__this;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Expected Obj, but got Unknown
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				BaseActorComponent headActorComp;
				double targetZ;
				CustomPromise<UniTaskVoid> promise;
				TimerHandle timerHandle;
				if (num != 1)
				{
					headActorComp = this.headActorComp;
					targetZ = this.targetZ;
					RacingBetsBlackHoleTransmitCommand racingBetsBlackHoleTransmitCommand = _003C_003E4__this;
					double fallStartZ = headActorComp.ActorLocationProxy.Z;
					promise = new CustomPromise<UniTaskVoid>();
					timerHandle = null;
					int fallTime = ConfigCommonParamById.GetIntConfig("RacingBetsBlankHoleFallTime").GetValueOrDefault();
					if (fallTime <= 0 || fallStartZ <= targetZ)
					{
						Vector actorLocationProxy = headActorComp.ActorLocationProxy;
						FinishFall(actorLocationProxy.X, actorLocationProxy.Y);
						val = promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPhaseFall_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0116;
					}
					UCurveFloat blankHoleFallCurve = DangoGlobalModel.Instance?.Config?.BlankHoleFallCurve;
					float elapsedMs = 0f;
					timerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float deltaTime) =>
					{
						//IL_002e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0034: Unknown result type (might be due to invalid IL or missing references)
						//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
						//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
						if (racingBetsBlackHoleTransmitCommand.IsAborted)
						{
							if (timerHandle != null)
							{
								TimerSystem.GameplayTimeInstance.Remove(timerHandle);
							}
							promise.SetResult(default(UniTaskVoid));
						}
						else
						{
							elapsedMs += deltaTime;
							float num2 = Math.Min(1f, elapsedMs / (float)fallTime);
							float num3 = ((blankHoleFallCurve != null) ? blankHoleFallCurve.GetFloatValue(num2) : num2);
							double num4 = fallStartZ + (targetZ - fallStartZ) * (double)num3;
							Vector actorLocationProxy2 = headActorComp.ActorLocationProxy;
							if (num2 >= 1f)
							{
								FinishFall(actorLocationProxy2.X, actorLocationProxy2.Y);
							}
							else
							{
								headActorComp.SetActorLocationAndRotation(new FVectorDouble(actorLocationProxy2.X, actorLocationProxy2.Y, num4), headActorComp.ActorRotationProxy.ToUeRotator(), "BlackHoleFall");
							}
						}
					}), 20f, 1f, (Stat)null, (string)null, true);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPhaseFall_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto end_IL_0007;
				IL_0116:
				val.GetResult();
				end_IL_0007:
				void FinishFall(double locX, double locY)
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					//IL_005f: Unknown result type (might be due to invalid IL or missing references)
					headActorComp.SetActorLocationAndRotation(new FVectorDouble(locX, locY, targetZ), headActorComp.ActorRotationProxy.ToUeRotator(), "BlackHoleFall");
					if (timerHandle != null)
					{
						TimerSystem.GameplayTimeInstance.Remove(timerHandle);
					}
					promise.SetResult(default(UniTaskVoid));
				}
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
	private struct _003CPhaseSink_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseActorComponent headActorComp;

		public Action<float> onProgress;

		public RacingBetsBlackHoleTransmitCommand _003C_003E4__this;

		public double organZ;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Expected Obj, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				}
				BaseActorComponent headActorComp;
				Action<float> onProgress;
				double sinkTargetZ;
				CustomPromise<UniTaskVoid> promise;
				TimerHandle timerHandle;
				if (num != 1)
				{
					headActorComp = this.headActorComp;
					onProgress = this.onProgress;
					RacingBetsBlackHoleTransmitCommand racingBetsBlackHoleTransmitCommand = _003C_003E4__this;
					double sinkStartZ = headActorComp.ActorLocationProxy.Z;
					int valueOrDefault = ConfigCommonParamById.GetIntConfig("RacingBetsBlankHoleSinkDepth").GetValueOrDefault();
					sinkTargetZ = organZ - (double)valueOrDefault;
					promise = new CustomPromise<UniTaskVoid>();
					timerHandle = null;
					int sinkTime = ConfigCommonParamById.GetIntConfig("RacingBetsBlankHoleSinkTime").GetValueOrDefault();
					if (sinkTime <= 0 || sinkStartZ <= sinkTargetZ)
					{
						Vector actorLocationProxy = headActorComp.ActorLocationProxy;
						FinishSink(actorLocationProxy.X, actorLocationProxy.Y);
						val = promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPhaseSink_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_013b;
					}
					float elapsedMs = 0f;
					timerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float deltaTime) =>
					{
						//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
						//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
						//IL_002e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0034: Unknown result type (might be due to invalid IL or missing references)
						if (racingBetsBlackHoleTransmitCommand.IsAborted)
						{
							if (timerHandle != null)
							{
								TimerSystem.GameplayTimeInstance.Remove(timerHandle);
							}
							promise.SetResult(default(UniTaskVoid));
						}
						else
						{
							elapsedMs += deltaTime;
							float num2 = Math.Min(1f, elapsedMs / (float)sinkTime);
							double num3 = sinkStartZ + (sinkTargetZ - sinkStartZ) * (double)num2;
							Vector actorLocationProxy2 = headActorComp.ActorLocationProxy;
							if (num2 >= 1f)
							{
								FinishSink(actorLocationProxy2.X, actorLocationProxy2.Y);
							}
							else
							{
								headActorComp.SetActorLocationAndRotation(new FVectorDouble(actorLocationProxy2.X, actorLocationProxy2.Y, num3), headActorComp.ActorRotationProxy.ToUeRotator(), "BlackHoleSink");
								onProgress?.Invoke(num2);
							}
						}
					}), 20f, 1f, (Stat)null, (string)null, true);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPhaseSink_003Ed__5>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto end_IL_0007;
				IL_013b:
				val.GetResult();
				end_IL_0007:
				void FinishSink(double locX, double locY)
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_006f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0075: Unknown result type (might be due to invalid IL or missing references)
					headActorComp.SetActorLocationAndRotation(new FVectorDouble(locX, locY, sinkTargetZ), headActorComp.ActorRotationProxy.ToUeRotator(), "BlackHoleSink");
					onProgress?.Invoke(1f);
					if (timerHandle != null)
					{
						TimerSystem.GameplayTimeInstance.Remove(timerHandle);
					}
					promise.SetResult(default(UniTaskVoid));
				}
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

	private RacingBetsDangoActionBlackHoleTransmit TransmitAction;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.BlackHole;

	public void Init(RacingBetsDangoActionBlackHoleTransmit transmitAction)
	{
		TransmitAction = transmitAction;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__4))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhaseSink_003Ed__5))]
	private UniTask PhaseSink(BaseActorComponent headActorComp, double organZ, Action<float>? onProgress = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPhaseSink_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.headActorComp = headActorComp;
		obj.organZ = organZ;
		obj.onProgress = onProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhaseSink_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhaseFall_003Ed__6))]
	private UniTask PhaseFall(BaseActorComponent headActorComp, double targetZ)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPhaseFall_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.headActorComp = headActorComp;
		obj.targetZ = targetZ;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhaseFall_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEffectRefresh(int pointId, float value)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IRacingBetsEffectData racingBetsEffectData = RacingBetsModel.Instance?.GetPointEffectByType(pointId, ERacingBetsEffectType.Default);
		if (racingBetsEffectData != null)
		{
			int handle = racingBetsEffectData.Handle;
			EffectSystem.Instance.GetNiagaraComponent(handle).SetNiagaraVariableFloat("Dissolve", value);
		}
	}

	public override string LogInfo()
	{
		return "RacingBetsBlackHoleTransmitCommand";
	}
}
