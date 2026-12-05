using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

[TickController(0)]
public class SeamlessTravelController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__11_0;

		public static Action _003C_003E9__32_0;

		public static Action _003C_003E9__32_1;

		internal void _003CPostOpenLevel_003Eb__11_0(float _)
		{
			GlobalData.World.SetSeamlessTravelMidpointPause(false);
		}

		internal void _003C_002Ector_003Eb__32_0()
		{
			SeamlessTravelModel instance = SeamlessTravelModel.Instance;
			if (instance.IsSeamlessTravel)
			{
				instance.EnterTransitionMapPromise?.SetResult(value: true);
			}
		}

		internal void _003C_002Ector_003Eb__32_1()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			SeamlessTravelModel seamlessTravelModel = SeamlessTravelModel.Instance;
			if (!seamlessTravelModel.IsSeamlessTravel)
			{
				return;
			}
			seamlessTravelModel.EnterDestinationMapPromise?.SetResult(value: true);
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载]进入目标地图并重新设置位置", default(ReadOnlySpan<(string, object)>));
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent != null && seamlessTravelModel.UseTreadmill)
			{
				Vector commonTempVector = MathUtils.Instance.CommonTempVector;
				FVectorDouble location = characterActorComponent.CreatureData.GetLocation();
				commonTempVector.DeepCopy(ref location);
				SeamlessTravelContext? config = seamlessTravelModel.Config;
				if (config == null || !config.IsTeleportInPlace)
				{
					commonTempVector.Z += 2000000.0;
				}
				seamlessTravelModel.SeamlessTravelTreadmill.ResetLockOnLocation(commonTempVector);
				characterActorComponent.TeleportAndFindStandLocation(MathUtils.Instance.CommonTempVector);
				CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
				Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板隐形(开始)]", default(ReadOnlySpan<(string, object)>));
				seamlessTravelModel.SeamlessTravelTreadmill.DisappearEffect(() =>
				{
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板隐形(完成)]", default(ReadOnlySpan<(string, object)>));
					seamlessTravelModel.TransitionFloorUnloadedPromise.SetResult(value: true);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public SeamlessTravelModel seamlessTravelModel;

		internal void _003CEndSeamlessTravel_003Eb__0(bool result)
		{
			seamlessTravelModel.ScreenEffectEndedPromise?.SetResult(value: true);
		}

		internal void _003CEndSeamlessTravel_003Eb__1(bool result)
		{
			seamlessTravelModel.PostProcessBlendedOutPromise?.SetResult(result);
		}

		internal void _003CEndSeamlessTravel_003Eb__2(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效End(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.SceneEffectEndedPromise?.SetResult(result);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public SeamlessTravelController _003C_003E4__this;

		public SeamlessTravelModel seamlessTravelModel;

		public Action<long> _003C_003E9__5;

		internal void _003CEnableSeamlessTravel_003Eb__5(long entityServerId)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityServerId);
			if (entity != null)
			{
				_003C_003E4__this.SetupSeamlessTravelEntity(entity);
			}
		}

		internal void _003CEnableSeamlessTravel_003Eb__0(bool res)
		{
			seamlessTravelModel.MeshAssetLoadedPromise?.SetResult(res);
		}

		internal void _003CEnableSeamlessTravel_003Eb__1(bool res)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:保持运动状态开始]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.SeamlessTravelKeepMovementMode?.AppearEffect();
		}

		internal void _003CEnableSeamlessTravel_003Eb__6(bool res)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:风筝资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
			TArray<AActor> val = new TArray<AActor>();
			seamlessTravelModel.SeamlessTravelKeepKite.GetSeamlessTravelActors(val);
			Enumerator<AActor> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AActor current = enumerator.Current;
					_003C_003E4__this.AddSeamlessTravelActor(current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载]伪风筝显形", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.SeamlessTravelKeepKite?.AppearEffect();
			seamlessTravelModel.SeamlessTravelKeepMovementMode?.CheckAndKeepMoveState();
			seamlessTravelModel.KiteInitPromise?.SetResult(res);
		}

		internal void _003CEnableSeamlessTravel_003Eb__2(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:屏幕特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.EffectAssetLoadedPromise?.SetResult(result);
		}

		internal void _003CEnableSeamlessTravel_003Eb__3(bool result)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
			TArray<AActor> val = new TArray<AActor>();
			seamlessTravelModel.SeamlessTravelPostProcess.GetSeamlessTravelActors(val);
			Enumerator<AActor> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AActor current = enumerator.Current;
					_003C_003E4__this.AddSeamlessTravelActor(current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			seamlessTravelModel.PostProcessAssetLoadedPromise?.SetResult(result);
		}

		internal void _003CEnableSeamlessTravel_003Eb__4(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.SceneEffectAssetLoadedPromise?.SetResult(result);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public SeamlessTravelModel seamlessTravelModel;

		internal void _003CPreLeaveLevel_003Eb__0(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:屏幕特效展开(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.ScreenEffectStartedPromise?.SetResult(result);
		}

		internal void _003CPreLeaveLevel_003Eb__1(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理混入(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.PostProcessBlendedInPromise?.SetResult(result);
		}

		internal void _003CPreLeaveLevel_003Eb__3()
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板显形(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.TransitionFloorLoadedPromise.SetResult(value: true);
		}

		internal void _003CPreLeaveLevel_003Eb__2(bool result)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效Start(完成)]", default(ReadOnlySpan<(string, object)>));
			seamlessTravelModel.SceneEffectStartedPromise?.SetResult(result);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnableSeamlessTravel_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SeamlessTravelController _003C_003E4__this;

		private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

		public bool isPreEnable;

		public SeamlessTravelContext context;

		private APlayerController _003Ccontroller_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0544: Unknown result type (might be due to invalid IL or missing references)
			//IL_054a: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			SeamlessTravelController seamlessTravelController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass4_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003Ccontroller_003E5__2 = Global.PlayerController;
				APlayerController val2 = _003Ccontroller_003E5__2;
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					if (SceneTeamModel.Instance.LoadTeamPromise != null)
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待当前正在加载的编队(开始)]", default(ReadOnlySpan<(string, object)>));
						val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnableSeamlessTravel_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_010c;
					}
					goto IL_0134;
				}
				Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "[开启无缝加载:失败]PlayerController无效", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_010c:
				val.GetResult();
				Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待当前正在加载的编队(完成)]", default(ReadOnlySpan<(string, object)>));
				goto IL_0134;
				IL_0178:
				_003C_003E8__1.seamlessTravelModel.Config = context;
				_003C_003E8__1.seamlessTravelModel.CreatePromise();
				_003C_003E8__1.seamlessTravelModel.IsSeamlessTravel = true;
				_003C_003E8__1.seamlessTravelModel.SeamlessTravelPlayerEntityHandle = SceneTeamModel.Instance.GetCurrentEntity;
				List<EntityHandle>.Enumerator enumerator = SceneTeamModel.Instance.GetTeamEntities().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						EntityHandle current = enumerator.Current;
						seamlessTravelController.SetupSeamlessTravelEntity(current);
						CreatureDataComponent component = ((Entity)current.Entity).GetComponent<CreatureDataComponent>();
						component.VisionServerEntityIds.ForEach((long entityServerId) =>
						{
							EntityHandle entity3 = CreatureModel.Instance.GetEntity(entityServerId);
							if (entity3 != null)
							{
								_003C_003E8__1._003C_003E4__this.SetupSeamlessTravelEntity(entity3);
							}
						});
						IList<long> customServerEntityIds = component.CustomServerEntityIds;
						if (customServerEntityIds.Count > 0)
						{
							IEnumerator<long> enumerator2 = customServerEntityIds.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									long current2 = enumerator2.Current;
									EntityHandle entity = CreatureModel.Instance.GetEntity(current2);
									if (entity != null)
									{
										seamlessTravelController.SetupSeamlessTravelEntity(entity);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator2?.Dispose();
								}
							}
						}
						if (component.VisionControlCreatureDataId.HasValue)
						{
							EntityHandle entity2 = CreatureModel.Instance.GetEntity(component.VisionControlCreatureDataId.Value);
							if (entity2 != null)
							{
								seamlessTravelController.SetupSeamlessTravelEntity(entity2);
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E8__1.seamlessTravelModel.SeamlessTravelController = _003Ccontroller_003E5__2;
				ACameraActor cameraActor = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraActor;
				_003Ccontroller_003E5__2.bUseSeamlessCameraActor = true;
				_003Ccontroller_003E5__2.SeamlessCameraActor = (AActor)(object)cameraActor;
				seamlessTravelController.AddSeamlessTravelActor((AActor?)(object)cameraActor);
				_003C_003E8__1.seamlessTravelModel.SeamlessTravelCamera = cameraActor;
				_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Clear();
				bool? flag = InputDistributeModel.Instance?.IsAllowFightMoveInput();
				bool? flag2 = InputDistributeModel.Instance?.IsAllowFightCameraRotationInput();
				bool? flag3 = InputDistributeModel.Instance?.IsAllowFightCameraZoomInput();
				if (flag != true && flag2 != true && flag3 != true)
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Add("UiInputRoot.MouseInputTag");
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Add("UiInputRoot.Navigation");
				}
				else
				{
					if (flag == true)
					{
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Add("FightInputRoot.FightInput.AxisInput.MoveInput");
					}
					if (flag2 == true)
					{
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Add("FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation");
					}
					if (flag3 == true)
					{
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelInputDistributeTags.Add("FightInputRoot.FightInput.AxisInput.CameraInput.CameraZoom");
					}
				}
				WorldEntity worldEntity = _003C_003E8__1.seamlessTravelModel.SeamlessTravelPlayerEntityHandle?.Entity;
				_003C_003E8__1.seamlessTravelModel.UseTreadmill = false;
				_003C_003E8__1.seamlessTravelModel.UseKeepKite = false;
				_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode = false;
				Nullable val3 = null;
				byte? b = null;
				if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
				{
					KeepMovementStateFeatures? keepMovementStateFeatures = context.KeepMovementStateFeatures;
					if (keepMovementStateFeatures != null && keepMovementStateFeatures.KeepKite)
					{
						RoleSceneInteractComponent roleSceneInteractComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<RoleSceneInteractComponent>() : null);
						if (roleSceneInteractComponent != null && roleSceneInteractComponent.GetIsHooking())
						{
							GrapplingHookPointComponent? currentTarget = roleSceneInteractComponent.GetCurrentTarget();
							if (currentTarget != null && (int)currentTarget.GetHookInteractType().GetValueOrDefault() == 3)
							{
								_003C_003E8__1.seamlessTravelModel.UseKeepKite = true;
							}
						}
					}
					if (_003C_003E8__1.seamlessTravelModel.UseKeepKite)
					{
						_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode = true;
						val3 = (EMovementMode)6;
						b = (byte)10;
					}
					else if (context.KeepMovementStateFeatures != null)
					{
						(EMovementMode, byte)? currentKeepableMovementMode = SeamlessTravelKeepMovementMode.GetCurrentKeepableMovementMode(context);
						if (currentKeepableMovementMode.HasValue)
						{
							_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode = true;
							val3 = currentKeepableMovementMode.Value.Item1;
							b = currentKeepableMovementMode.Value.Item2;
						}
					}
					if (_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode)
					{
						_003C_003E8__1.seamlessTravelModel.UseTreadmill = false;
					}
					else
					{
						_003C_003E8__1.seamlessTravelModel.UseTreadmill = true;
					}
				}
				if (_003C_003E8__1.seamlessTravelModel.UseTreadmill)
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelTreadmill = new SeamlessTravelTreadmill();
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelTreadmill.Init(context, (bool res) =>
					{
						_003C_003E8__1.seamlessTravelModel.MeshAssetLoadedPromise?.SetResult(res);
					});
				}
				if (_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode)
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode = new SeamlessTravelKeepMovementMode();
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode.SetInitDataWithTargetMode(val3.Value, b.Value);
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode?.Init(context, (bool res) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:保持运动状态开始]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode?.AppearEffect();
					});
				}
				if (_003C_003E8__1.seamlessTravelModel.UseKeepKite)
				{
					WorldEntity worldEntity2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<RoleSceneInteractComponent>() : null)?.GetCurrentTargetEntity()?.Entity;
					if (worldEntity2 != null && ((ObjectBase)worldEntity2).Valid && worldEntity != null && ((ObjectBase)worldEntity).Valid)
					{
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite = new SeamlessTravelKeepKite();
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite.SetInitData((Entity)(object)worldEntity2, (Entity)(object)worldEntity);
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:风筝资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite.Init(context, (bool res) =>
						{
							//IL_0038: Unknown result type (might be due to invalid IL or missing references)
							//IL_003d: Unknown result type (might be due to invalid IL or missing references)
							Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:风筝资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
							TArray<AActor> val4 = new TArray<AActor>();
							_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite.GetSeamlessTravelActors(val4);
							Enumerator<AActor> enumerator3 = val4.GetEnumerator();
							try
							{
								while (enumerator3.MoveNext())
								{
									AActor current3 = enumerator3.Current;
									_003C_003E8__1._003C_003E4__this.AddSeamlessTravelActor(current3);
								}
							}
							finally
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
							Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载]伪风筝显形", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite?.AppearEffect();
							_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode?.CheckAndKeepMoveState();
							_003C_003E8__1.seamlessTravelModel.KiteInitPromise?.SetResult(res);
						});
					}
					else
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("HookTargetEntityValid", worldEntity2 != null && ((ObjectBase)worldEntity2).Valid);
						buffer[1] = ("TargetEntityValid", worldEntity != null && ((ObjectBase)worldEntity).Valid);
						instance.Info((ELogModule)209, (ELogAuthor)40, "风筝表现失败，关联实体出错", (ReadOnlySpan<(string, object)>)buffer);
						_003C_003E8__1.seamlessTravelModel.UseKeepKite = false;
					}
				}
				if (!string.IsNullOrEmpty(context?.EffectPath))
				{
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:屏幕特效资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelScreenEffect = new SeamlessTravelScreenEffect();
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelScreenEffect.Init(context, (bool result2) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:屏幕特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.EffectAssetLoadedPromise?.SetResult(result2);
					});
				}
				if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.TransitionWeatherDaPath))
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelPostProcess = new SeamlessTravelPostProcess();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelPostProcess.Init(_003C_003E8__1.seamlessTravelModel.Config, (bool result2) =>
					{
						//IL_0038: Unknown result type (might be due to invalid IL or missing references)
						//IL_003d: Unknown result type (might be due to invalid IL or missing references)
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
						TArray<AActor> val4 = new TArray<AActor>();
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelPostProcess.GetSeamlessTravelActors(val4);
						Enumerator<AActor> enumerator3 = val4.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								AActor current3 = enumerator3.Current;
								_003C_003E8__1._003C_003E4__this.AddSeamlessTravelActor(current3);
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
						_003C_003E8__1.seamlessTravelModel.PostProcessAssetLoadedPromise?.SetResult(result2);
					});
				}
				if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.SceneEffectDaPath))
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelSceneEffect = new SeamlessTravelSceneEffect();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelSceneEffect.Init(_003C_003E8__1.seamlessTravelModel.Config, (bool result2) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SceneEffectAssetLoadedPromise?.SetResult(result2);
					});
				}
				BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.Seamless, new List<EBattleUiChild>
				{
					EBattleUiChild.Joystick,
					EBattleUiChild.ScreenEffect
				});
				((ControllerBase)seamlessTravelController).ResumeTick();
				Log.Instance.Info((ELogModule)209, (ELogAuthor)30, "[无缝加载:开启无缝加载模式]", default(ReadOnlySpan<(string, object)>));
				result = true;
				goto end_IL_000e;
				IL_0134:
				_003C_003E8__1.seamlessTravelModel = SeamlessTravelModel.Instance;
				if (isPreEnable)
				{
					_003C_003E8__1.seamlessTravelModel.HasPreEnableSeamlessTravel = true;
					goto IL_0178;
				}
				if (!_003C_003E8__1.seamlessTravelModel.HasPreEnableSeamlessTravel)
				{
					goto IL_0178;
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ccontroller_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ccontroller_003E5__2 = null;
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
	private struct _003CEndSeamlessTravel_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SeamlessTravelController _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SeamlessTravelController seamlessTravelController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022f;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
				_003C_003E8__1.seamlessTravelModel = SeamlessTravelModel.Instance;
				SeamlessTravelModel seamlessTravelModel = _003C_003E8__1.seamlessTravelModel;
				if (seamlessTravelModel == null || seamlessTravelModel.SeamlessTravelPlayerTeamHandles?.Count != 0)
				{
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:开始结束]", default(ReadOnlySpan<(string, object)>));
					LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)3);
					if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.EffectPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载]屏幕特效结束(开始)", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelScreenEffect?.DisappearEffect((bool result) =>
						{
							_003C_003E8__1.seamlessTravelModel.ScreenEffectEndedPromise?.SetResult(value: true);
						});
					}
					if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.TransitionWeatherDaPath))
					{
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelPostProcess?.DisappearEffect((bool result) =>
						{
							_003C_003E8__1.seamlessTravelModel.PostProcessBlendedOutPromise?.SetResult(result);
						});
					}
					if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.SceneEffectDaPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效End(开始)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SeamlessTravelSceneEffect?.DisappearEffect((bool result) =>
						{
							Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效End(完成)]", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1.seamlessTravelModel.SceneEffectEndedPromise?.SetResult(result);
						});
					}
					UniTask val2 = seamlessTravelController.EndSeamlessTravelWaitEnd();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndSeamlessTravel_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_022f;
				}
				goto end_IL_000e;
				IL_022f:
				val.GetResult();
				if (_003C_003E8__1.seamlessTravelModel.UseKeepKite)
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepKite?.DisappearEffect();
				}
				if (_003C_003E8__1.seamlessTravelModel.UseKeepMovementMode)
				{
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelKeepMovementMode?.DisappearEffect();
				}
				seamlessTravelController.FinishSeamlessTravel();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CEndSeamlessTravelWaitEnd_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private SeamlessTravelModel _003CseamlessTravelModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					_003CseamlessTravelModel_003E5__2 = SeamlessTravelModel.Instance;
					if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.EffectPath))
					{
						val = _003CseamlessTravelModel_003E5__2.ScreenEffectEndedPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndSeamlessTravelWaitEnd_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00a3;
					}
					goto IL_00ab;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00a3:
					val.GetResult();
					goto IL_00ab;
					IL_00ab:
					if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.TransitionWeatherDaPath))
					{
						val = _003CseamlessTravelModel_003E5__2.PostProcessBlendedOutPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndSeamlessTravelWaitEnd_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_012a;
					}
					goto IL_0132;
					IL_0132:
					if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.SceneEffectDaPath))
					{
						val = _003CseamlessTravelModel_003E5__2.SceneEffectEndedPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndSeamlessTravelWaitEnd_003Ed__15>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_0007;
					IL_012a:
					val.GetResult();
					goto IL_0132;
				}
				val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CseamlessTravelModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CseamlessTravelModel_003E5__2 = null;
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
	private struct _003CPostOpenLevel_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private SeamlessTravelModel _003CseamlessTravelModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected Obj, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				_003CseamlessTravelModel_003E5__2 = SeamlessTravelModel.Instance;
				if (_003CseamlessTravelModel_003E5__2.IsSeamlessTravel)
				{
					if (_003CseamlessTravelModel_003E5__2.Config.LeastTime > 0f)
					{
						GlobalData.World.SetSeamlessTravelMidpointPause(true);
					}
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:进入过渡场景(开始)]", default(ReadOnlySpan<(string, object)>));
					val = _003CseamlessTravelModel_003E5__2.EnterTransitionMapPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPostOpenLevel_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				result = false;
				goto end_IL_0007;
				IL_00cf:
				val.GetResult();
				Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:进入过渡场景(完成)]", default(ReadOnlySpan<(string, object)>));
				if (_003CseamlessTravelModel_003E5__2.Config.LeastTime > 0f)
				{
					TimerSystemInstance instance = TimerSystem.Instance;
					TTimerAction val2 = _003C_003Ec._003C_003E9__11_0;
					if (val2 == null)
					{
						TTimerAction val3 = (float _) =>
						{
							GlobalData.World.SetSeamlessTravelMidpointPause(false);
						};
						_003C_003Ec._003C_003E9__11_0 = val3;
						val2 = val3;
					}
					instance.Delay(val2, _003CseamlessTravelModel_003E5__2.Config.LeastTime * 1000f, (Stat)null, (string)null, true, 1f);
				}
				result = true;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CseamlessTravelModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CseamlessTravelModel_003E5__2 = null;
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
	private struct _003CPreLeaveLevel_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		public SeamlessTravelController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_068d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_069a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0652: Unknown result type (might be due to invalid IL or missing references)
			//IL_0657: Unknown result type (might be due to invalid IL or missing references)
			//IL_065b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0660: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_0677: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_04be: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0588: Unknown result type (might be due to invalid IL or missing references)
			//IL_058d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0596: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SeamlessTravelController seamlessTravelController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				CharacterActorComponent component;
				Vector commonTempVector;
				SeamlessTravelContext? config;
				UniTask val3;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
					_003C_003E8__1.seamlessTravelModel = SeamlessTravelModel.Instance;
					SeamlessTravelModel seamlessTravelModel = _003C_003E8__1.seamlessTravelModel;
					if (seamlessTravelModel != null && seamlessTravelModel.IsSeamlessTravel)
					{
						if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.EffectPath))
						{
							Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待屏幕特效资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
							val2 = _003C_003E8__1.seamlessTravelModel.EffectAssetLoadedPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevel_003Ed__7>(ref val2, ref this);
								return;
							}
							goto IL_0114;
						}
						goto IL_0186;
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033f;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_050c;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05df;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_05df:
					val2.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待场景特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效Start(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelSceneEffect?.AppearEffect((bool result) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:场景特效Start(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.SceneEffectStartedPromise?.SetResult(result);
					});
					goto IL_0651;
					IL_033f:
					val2.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待地板资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
					seamlessTravelController.AddSeamlessTravelActor(_003C_003E8__1.seamlessTravelModel.SeamlessTravelTreadmill.GetFloorActor());
					component = ((Entity)_003C_003E8__1.seamlessTravelModel.SeamlessTravelPlayerEntityHandle.Entity).GetComponent<CharacterActorComponent>();
					commonTempVector = MathUtils.Instance.CommonTempVector;
					commonTempVector.DeepCopy(component.ActorLocationProxy);
					config = _003C_003E8__1.seamlessTravelModel.Config;
					if (config == null || !config.IsTeleportInPlace)
					{
						commonTempVector.Z += 2000000.0;
					}
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelTreadmill.ResetLockOnLocation(commonTempVector);
					component.TeleportAndFindStandLocation(commonTempVector);
					CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板显形(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelTreadmill.AppearEffect(() =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板显形(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.TransitionFloorLoadedPromise.SetResult(value: true);
					});
					goto IL_0471;
					IL_0533:
					if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.SceneEffectDaPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待场景特效资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
						val2 = _003C_003E8__1.seamlessTravelModel.SceneEffectAssetLoadedPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevel_003Ed__7>(ref val2, ref this);
							return;
						}
						goto IL_05df;
					}
					goto IL_0651;
					IL_050c:
					val2.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待风筝初始化(完成)]", default(ReadOnlySpan<(string, object)>));
					goto IL_0533;
					IL_0471:
					if (_003C_003E8__1.seamlessTravelModel.UseKeepKite)
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待风筝初始化(开始)]", default(ReadOnlySpan<(string, object)>));
						val2 = _003C_003E8__1.seamlessTravelModel.KiteInitPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevel_003Ed__7>(ref val2, ref this);
							return;
						}
						goto IL_050c;
					}
					goto IL_0533;
					IL_0232:
					val2.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待后处理资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理混入(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelPostProcess?.AppearEffect((bool result) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:后处理混入(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.PostProcessBlendedInPromise?.SetResult(result);
					});
					goto IL_02a4;
					IL_0651:
					val3 = seamlessTravelController.PreLeaveLevelWaitEnd();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreLeaveLevel_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_0114:
					val2.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待屏幕特效资产加载(完成)]", default(ReadOnlySpan<(string, object)>));
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:屏幕特效展开(开始)]", default(ReadOnlySpan<(string, object)>));
					_003C_003E8__1.seamlessTravelModel.SeamlessTravelScreenEffect?.AppearEffect((bool result) =>
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:屏幕特效展开(完成)]", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.seamlessTravelModel.ScreenEffectStartedPromise?.SetResult(result);
					});
					goto IL_0186;
					IL_02a4:
					if (_003C_003E8__1.seamlessTravelModel.UseTreadmill)
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待地板资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
						val2 = _003C_003E8__1.seamlessTravelModel.MeshAssetLoadedPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevel_003Ed__7>(ref val2, ref this);
							return;
						}
						goto IL_033f;
					}
					goto IL_0471;
					IL_0186:
					if (!string.IsNullOrEmpty(_003C_003E8__1.seamlessTravelModel.Config?.TransitionWeatherDaPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待后处理资产加载(开始)]", default(ReadOnlySpan<(string, object)>));
						val2 = _003C_003E8__1.seamlessTravelModel.PostProcessAssetLoadedPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevel_003Ed__7>(ref val2, ref this);
							return;
						}
						goto IL_0232;
					}
					goto IL_02a4;
				}
				val.GetResult();
				Log.Instance.Info((ELogModule)209, (ELogAuthor)30, "[无缝加载:PreLeaveLevel完成]", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPreLeaveLevelWaitEnd_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SeamlessTravelController _003C_003E4__this;

		private SeamlessTravelModel _003CseamlessTravelModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SeamlessTravelController seamlessTravelController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				List<AActor> arr;
				List<AActor>.Enumerator enumerator;
				switch (num)
				{
				default:
					if (SeamlessTravelModel.Instance.IsSeamlessTravel)
					{
						_003CseamlessTravelModel_003E5__2 = SeamlessTravelModel.Instance;
						SeamlessTravelModel seamlessTravelModel = _003CseamlessTravelModel_003E5__2;
						if (seamlessTravelModel != null && seamlessTravelModel.IsSeamlessTravel)
						{
							if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.EffectPath))
							{
								Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待屏幕特效展开(开始)]", default(ReadOnlySpan<(string, object)>));
								val = _003CseamlessTravelModel_003E5__2.ScreenEffectStartedPromise.Promise.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevelWaitEnd_003Ed__8>(ref val, ref this);
									return;
								}
								goto IL_0101;
							}
							goto IL_0179;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0245:
					if (_003CseamlessTravelModel_003E5__2.UseTreadmill)
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待地板显形(开始)]", default(ReadOnlySpan<(string, object)>));
						val = _003CseamlessTravelModel_003E5__2.TransitionFloorLoadedPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevelWaitEnd_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_02d9;
					}
					goto IL_0300;
					IL_0300:
					if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.SceneEffectDaPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待场景特效Start(开始)]", default(ReadOnlySpan<(string, object)>));
						val = _003CseamlessTravelModel_003E5__2.SceneEffectStartedPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevelWaitEnd_003Ed__8>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0101:
					val.GetResult();
					arr = new List<AActor>();
					_003CseamlessTravelModel_003E5__2.SeamlessTravelScreenEffect.GetSeamlessTravelActors(ref arr);
					enumerator = arr.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							AActor current = enumerator.Current;
							seamlessTravelController.AddSeamlessTravelActor(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待屏幕特效展开(完成)]", default(ReadOnlySpan<(string, object)>));
					goto IL_0179;
					IL_0179:
					if (!string.IsNullOrEmpty(_003CseamlessTravelModel_003E5__2.Config?.TransitionWeatherDaPath))
					{
						Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待后处理混入(开始)]", default(ReadOnlySpan<(string, object)>));
						val = _003CseamlessTravelModel_003E5__2.PostProcessBlendedInPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreLeaveLevelWaitEnd_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_021e;
					}
					goto IL_0245;
					IL_021e:
					val.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)40, "[无缝加载:等待后处理混入(完成)]", default(ReadOnlySpan<(string, object)>));
					goto IL_0245;
					IL_02d9:
					val.GetResult();
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待地板显形(完成)]", default(ReadOnlySpan<(string, object)>));
					goto IL_0300;
				}
				val.GetResult();
				TArray<AActor> val2 = new TArray<AActor>();
				_003CseamlessTravelModel_003E5__2.SeamlessTravelSceneEffect.GetSeamlessTravelActors(val2);
				Enumerator<AActor> enumerator2 = val2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						AActor current2 = enumerator2.Current;
						seamlessTravelController.AddSeamlessTravelActor(current2);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:等待场景特效Start(完成)]", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CseamlessTravelModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CseamlessTravelModel_003E5__2 = null;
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

	private readonly Action EnterTransitionMap = () =>
	{
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		if (instance.IsSeamlessTravel)
		{
			instance.EnterTransitionMapPromise?.SetResult(value: true);
		}
	};

	private readonly Action EnterDestinationMap = () =>
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		SeamlessTravelModel seamlessTravelModel = SeamlessTravelModel.Instance;
		if (seamlessTravelModel.IsSeamlessTravel)
		{
			seamlessTravelModel.EnterDestinationMapPromise?.SetResult(value: true);
			Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载]进入目标地图并重新设置位置", default(ReadOnlySpan<(string, object)>));
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent != null && seamlessTravelModel.UseTreadmill)
			{
				Vector commonTempVector = MathUtils.Instance.CommonTempVector;
				FVectorDouble location = characterActorComponent.CreatureData.GetLocation();
				commonTempVector.DeepCopy(ref location);
				SeamlessTravelContext? config = seamlessTravelModel.Config;
				if (config == null || !config.IsTeleportInPlace)
				{
					commonTempVector.Z += 2000000.0;
				}
				seamlessTravelModel.SeamlessTravelTreadmill.ResetLockOnLocation(commonTempVector);
				characterActorComponent.TeleportAndFindStandLocation(MathUtils.Instance.CommonTempVector);
				CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
				Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板隐形(开始)]", default(ReadOnlySpan<(string, object)>));
				seamlessTravelModel.SeamlessTravelTreadmill.DisappearEffect(() =>
				{
					Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:地板隐形(完成)]", default(ReadOnlySpan<(string, object)>));
					seamlessTravelModel.TransitionFloorUnloadedPromise.SetResult(value: true);
				});
			}
		}
	};

	private static SeamlessTravelController? _Instance;

	public static SeamlessTravelController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.OnEnterTransitionMap, EnterTransitionMap);
		EventSystem.Instance.Add(EEventName.EndTravelMap, EnterDestinationMap);
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnEnterTransitionMap, EnterTransitionMap);
		EventSystem.Instance.Remove(EEventName.EndTravelMap, EnterDestinationMap);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (SeamlessTravelModel.Instance?.SeamlessTravelTreadmill != null)
		{
			SeamlessTravelModel.Instance?.SeamlessTravelTreadmill.Tick(delta);
		}
		if (SeamlessTravelModel.Instance?.SeamlessTravelKeepKite != null)
		{
			SeamlessTravelModel.Instance?.SeamlessTravelKeepKite.Tick(delta);
		}
		if (SeamlessTravelModel.Instance?.SeamlessTravelKeepMovementMode != null)
		{
			SeamlessTravelModel.Instance?.SeamlessTravelKeepMovementMode.Tick(delta);
		}
		if (SeamlessTravelModel.Instance?.SeamlessTravelPostProcess != null)
		{
			SeamlessTravelModel.Instance?.SeamlessTravelPostProcess.Tick(delta);
		}
	}

	public bool StartTravel(string levelName)
	{
		if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			return false;
		}
		APlayerController seamlessTravelController = SeamlessTravelModel.Instance.SeamlessTravelController;
		if (seamlessTravelController == null || !((UnrealObject)seamlessTravelController).IsValid())
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "[无缝加载:失败]PlayerController无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Log.Instance.Info((ELogModule)209, (ELogAuthor)30, "[无缝加载:开始]", default(ReadOnlySpan<(string, object)>));
		LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)4, (ELoadModeReason)3);
		SeamlessTravelModel.Instance.InSeamlessTraveling = true;
		if (SeamlessTravelModel.Instance.SeamlessEndHandle != null)
		{
			TimerSystem.Instance.Remove(SeamlessTravelModel.Instance.SeamlessEndHandle);
			SeamlessTravelModel.Instance.SeamlessEndHandle = null;
		}
		WorldGlobal.PlayerClientTravel(seamlessTravelController, levelName);
		return true;
	}

	[AsyncStateMachine(typeof(_003CEnableSeamlessTravel_003Ed__4))]
	public UniTask<bool> EnableSeamlessTravel(SeamlessTravelContext context, bool isPreEnable = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnableSeamlessTravel_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj.isPreEnable = isPreEnable;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnableSeamlessTravel_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetupSeamlessTravelEntity(EntityHandle entityHandle)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
		if (component?.Owner == null || SeamlessTravelModel.Instance.IsSeamlessTravelActor(component.Owner))
		{
			return;
		}
		AddSeamlessTravelActor(component.Owner);
		instance.SeamlessTravelPlayerTeamHandles.Add(entityHandle);
		TArray<UActorComponent> val = component.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			if (val2 is USkeletalMeshComponent)
			{
				((FTickFunction)val2.PrimaryComponentTick).bStartWithTickEnabled = false;
			}
		}
		Nullable val3 = component?.CreatureData.GetEntityType();
		if ((int)val3.GetValueOrDefault() != 5)
		{
			if ((int)val3.GetValueOrDefault() == 2)
			{
				CharacterAiComponent component2 = ((Entity)entityHandle.Entity).GetComponent<CharacterAiComponent>();
				instance.SeamlessTravelTeamDefaultController.Add((AController)(object)component2.TsAiController);
				AddSeamlessTravelActor((AActor?)(object)component2.TsAiController);
			}
			else
			{
				CharacterActorComponent component3 = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>();
				instance.SeamlessTravelTeamDefaultController.Add(component3.DefaultController);
				AddSeamlessTravelActor((AActor?)(object)component3.DefaultController);
			}
		}
	}

	public void AddSeamlessTravelActor(AActor? actor)
	{
		SeamlessTravelModel.Instance.AddSeamlessTravelActor(actor);
	}

	[AsyncStateMachine(typeof(_003CPreLeaveLevel_003Ed__7))]
	public UniTask PreLeaveLevel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreLeaveLevel_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreLeaveLevel_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreLeaveLevelWaitEnd_003Ed__8))]
	public UniTask PreLeaveLevelWaitEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreLeaveLevelWaitEnd_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreLeaveLevelWaitEnd_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PostLeaveLevel()
	{
		if (SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)30, "[无缝加载:PostLeaveLevel完成]", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool PreOpenLevel()
	{
		return true;
	}

	[AsyncStateMachine(typeof(_003CPostOpenLevel_003Ed__11))]
	public UniTask<bool> PostOpenLevel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPostOpenLevel_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostOpenLevel_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PostLoadedLevel()
	{
		if (SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			Log.Instance.Info((ELogModule)209, (ELogAuthor)30, "[无缝加载:PostLoadedLevel完成]", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool SetCurrentEntityAction(InstanceDungeon config)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			return false;
		}
		if (Global.BaseCharacter?.CharacterActorComponent == null)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		FVectorDouble location = characterActorComponent.CreatureData.GetLocation();
		commonTempVector.DeepCopy(ref location);
		Rotator val = Rotator.Create((float)config.GetBornRotationArray()[0], (float)config.GetBornRotationArray()[2], (float)config.GetBornRotationArray()[1]);
		float num = val.Yaw - characterActorComponent.ActorRotationProxy.Yaw;
		characterActorComponent.SetInputRotator((IRotator)(object)val);
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		if (instance != null && instance.UseKeepMovementMode)
		{
			characterActorComponent.TeleportTo(commonTempVector.ToUeVector(false), val.ToUeRotator(), "[无缝加载SetCurrentEntityAction:传送玩家(不贴地修正)]");
		}
		else
		{
			characterActorComponent.TeleportAndFindStandLocation(commonTempVector);
			characterActorComponent.SetActorRotation(val.ToUeRotator(), "[无缝加载SetCurrentEntityAction:修正朝向]", sweep: false);
		}
		Vector val2 = Vector.Create();
		Rotator.Create(0f, num, 0f).Quaternion((Quat)null).RotateVector(characterActorComponent.ActorVelocityProxy, val2);
		characterActorComponent.MoveComp.SetForceSpeed((IVector)(object)val2);
		Rotator cameraRotation = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraRotation;
		float num2 = MathUtils.Instance.WrapAngle(cameraRotation.Yaw + num);
		FRotator rotation = new FRotator(cameraRotation.Pitch, num2, cameraRotation.Roll);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(rotation);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
		Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:修正到目标位置和朝向]", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	[AsyncStateMachine(typeof(_003CEndSeamlessTravel_003Ed__14))]
	public UniTask EndSeamlessTravel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndSeamlessTravel_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndSeamlessTravel_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndSeamlessTravelWaitEnd_003Ed__15))]
	public UniTask EndSeamlessTravelWaitEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEndSeamlessTravelWaitEnd_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndSeamlessTravelWaitEnd_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FinishSeamlessTravel()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		if (instance != null && instance.SeamlessTravelPlayerTeamHandles?.Count == 0)
		{
			return;
		}
		foreach (EntityHandle seamlessTravelPlayerTeamHandle in instance.SeamlessTravelPlayerTeamHandles)
		{
			WorldEntity? entity = seamlessTravelPlayerTeamHandle.Entity;
			TArray<UActorComponent> val = ((AActor)((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>().Actor : null)).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			int num = val.Num();
			for (int i = 0; i < num; i++)
			{
				UActorComponent val2 = val.Get(i);
				if (val2 is USkeletalMeshComponent)
				{
					((FTickFunction)val2.PrimaryComponentTick).bStartWithTickEnabled = true;
				}
			}
		}
		instance.SeamlessEndHandle = null;
		instance.SeamlessTravelPlayerTeamHandles.Clear();
		instance.SeamlessTravelController.bUseSeamlessCameraActor = false;
		instance.SeamlessTravelController.SeamlessCameraActor = null;
		instance.SeamlessTravelController = null;
		instance.SeamlessTravelTeamDefaultController.Clear();
		instance.SeamlessTravelCamera = null;
		instance.SeamlessTravelScreenEffect?.Destroy();
		instance.SeamlessTravelScreenEffect = null;
		instance.SeamlessTravelTreadmill?.Destroy();
		instance.SeamlessTravelTreadmill = null;
		instance.SeamlessTravelKeepKite?.Destroy();
		instance.SeamlessTravelKeepKite = null;
		instance.SeamlessTravelKeepMovementMode?.Destroy();
		instance.SeamlessTravelKeepMovementMode = null;
		instance.SeamlessTravelPostProcess?.Destroy();
		instance.SeamlessTravelPostProcess = null;
		instance.SeamlessTravelSceneEffect?.Destroy();
		instance.SeamlessTravelSceneEffect = null;
		((ControllerBase)this).PauseTick();
		instance.Config = null;
		instance.HasPreEnableSeamlessTravel = false;
		instance.ClearPromise();
		instance.ClearSeamlessTravelActor();
		instance.SeamlessTravelInputDistributeTags.Clear();
		instance.InSeamlessTraveling = false;
		instance.IsSeamlessTravel = false;
		EventSystem.Instance.Emit(EEventName.SeamlessTravelUIRefresh);
		EventSystem.Instance.Emit(EEventName.SeamlessTravelFinishBeforeShowUI);
		BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.Seamless);
		InputDistributeController.Instance.RefreshInputTag();
		Log.Instance.Info((ELogModule)209, (ELogAuthor)51, "[无缝加载:完成]", default(ReadOnlySpan<(string, object)>));
	}

	public bool WasRoleEntityInSeamlessTraveling(Entity? entity)
	{
		if (entity == null)
		{
			return false;
		}
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		if (instance == null || !instance.IsSeamlessTravel)
		{
			return false;
		}
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		return WasRoleInSeamlessTraveling(component.GetCreatureDataId());
	}

	public bool WasRoleInSeamlessTraveling(long creatureDataId)
	{
		SeamlessTravelModel instance = SeamlessTravelModel.Instance;
		if (instance == null || !instance.IsSeamlessTravel)
		{
			return false;
		}
		foreach (EntityHandle seamlessTravelPlayerTeamHandle in instance.SeamlessTravelPlayerTeamHandles)
		{
			if (!seamlessTravelPlayerTeamHandle.Valid)
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)4, "[无缝加载:需要保留的实体被删除！]", new ReadOnlySpan<(string, object)>(("EntityId", (object)seamlessTravelPlayerTeamHandle.Id)));
			}
			else if (((Entity)seamlessTravelPlayerTeamHandle.Entity).GetComponent<CreatureDataComponent>().GetCreatureDataId() == creatureDataId)
			{
				return true;
			}
		}
		return false;
	}

	public void SeamlessTravelingRefreshData(Entity entity)
	{
		entity.GetComponent<BaseAttributeComponent>()?.SeamlessTravelingRefresh();
		entity.GetComponent<BaseBuffComponent>()?.SeamlessTravelingRefresh();
	}

	public static SeamlessTravelController GetOrCreateInstance()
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
		_Instance = new SeamlessTravelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SeamlessTravelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
