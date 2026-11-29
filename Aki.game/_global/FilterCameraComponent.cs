using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FilterCameraComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseBlackScreen_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Photograph, "FilterCameraComponent", 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseBlackScreen_003Ed__22>(ref val2, ref this);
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
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "FilterCameraComponent");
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
	private struct _003COpenBlackScreen_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Photograph, ELoadingPerform.CameraFade, "FilterCameraComponent", 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBlackScreen_003Ed__21>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryOpenPhotograph_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FilterCameraComponent _003C_003E4__this;

		private bool _003Cresult_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterCameraComponent filterCameraComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				bool result2;
				switch (num)
				{
				default:
					if (!filterCameraComponent.CheckCanOpenPhotograph())
					{
						result = false;
					}
					else
					{
						filterCameraComponent.WidgetCameraActor = filterCameraComponent.GetWidgetCameraActor();
						if (filterCameraComponent.WidgetCameraActor == null)
						{
							result = false;
						}
						else
						{
							filterCameraComponent.FightCameraActor = filterCameraComponent.GetFightCameraActor();
							if (filterCameraComponent.FightCameraActor != null)
							{
								filterCameraComponent.StopAutoMoving();
								filterCameraComponent.AddEntityEvents();
								val3 = filterCameraComponent.OpenBlackScreen();
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryOpenPhotograph_003Ed__15>(ref val, ref this);
									return;
								}
								goto IL_00c9;
							}
							result = false;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0181:
					val3 = filterCameraComponent.CloseBlackScreen();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryOpenPhotograph_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_00c9:
					val.GetResult();
					filterCameraComponent.InitPhotographRelativeContent();
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroScreenFilterFrame 5", (APlayerController)null);
					UiLayer.Instance.SetLayerActive(ELayerType.HUD, show: false);
					UiTimeDilation.Instance.AddWaitSetTimeDilationTag("FilterCameraComponent");
					_003Cresult_003E5__2 = false;
					if (filterCameraComponent.OnOpenView != null)
					{
						val2 = filterCameraComponent.OnOpenView().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryOpenPhotograph_003Ed__15>(ref val2, ref this);
							return;
						}
						goto IL_0170;
					}
					goto IL_0181;
					IL_0170:
					result2 = val2.GetResult();
					_003Cresult_003E5__2 = result2;
					goto IL_0181;
				}
				val.GetResult();
				result = _003Cresult_003E5__2;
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

	public Nullable LastMoveVector;

	private BP_CineCamera_C? WidgetCameraActor;

	private ACameraActor? FightCameraActor;

	private UCineCameraComponent? WidgetCineCameraComponent;

	private readonly EUiViewName? ViewName;

	public UiCameraPhotographerComponent? PhotographerComponent;

	public readonly Dictionary<EPhotoSetupValueType, float> PhotographOptionMap = new Dictionary<EPhotoSetupValueType, float>();

	public int? EntityDisableId = 0;

	public EntityHandle? SetDisableEntity;

	private readonly List<ITagTask> Tasks = new List<ITagTask>();

	public bool CameraRotationLock;

	private float? ControlCameraRateInternal;

	public Func<UniTask<bool>>? OnOpenView;

	public float ControlCameraRate
	{
		get
		{
			if (!ControlCameraRateInternal.HasValue)
			{
				ControlCameraRateInternal = (float)ConfigCommonParamById.GetIntConfig("ControlCameraRate").Value / 100f;
			}
			return ControlCameraRateInternal.Value;
		}
	}

	public FilterCameraComponent(Func<UniTask<bool>> openView, EUiViewName name)
	{
		OnOpenView = openView;
		ViewName = name;
	}

	[AsyncStateMachine(typeof(_003CTryOpenPhotograph_003Ed__15))]
	public UniTask<bool> TryOpenPhotograph()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenPhotograph_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenPhotograph_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClosePhotograph()
	{
		ResetPhotographBeforeBlackScreen();
		ResetPhotographInBlackScreen();
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("FilterCameraComponent");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroScreenFilterFrame 60", (APlayerController)null);
		UiLayer.Instance.SetLayerActive(ELayerType.HUD, show: true);
	}

	public void ResetPhotograph()
	{
		ResetPhotographBeforeBlackScreen();
		ResetPhotographInBlackScreen();
	}

	private void ResetPhotographBeforeBlackScreen()
	{
		FightCameraActor = null;
		WidgetCameraActor = null;
		WidgetCineCameraComponent = null;
	}

	private void ResetPhotographInBlackScreen()
	{
		UiCameraModel.Instance.ClearDisplay();
		PhotographerComponent = null;
		ResetEntityEnable();
		PhotographOptionMap.Clear();
		RemoveEntityEvents();
		GetFightCameraLogicComponent()?.SetIsDitherEffectEnable(isEnable: true);
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			SeamlessTravelController instance = SeamlessTravelController.Instance;
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (!instance.WasRoleEntityInSeamlessTraveling((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null))
			{
				baseCharacter?.SetDitherEffect(0f, ECharacterDitherType.Fight);
			}
		}
	}

	public void RemoveEntityEvents()
	{
		foreach (ITagTask task in Tasks)
		{
			task.EndTask();
		}
		Tasks.Clear();
	}

	[AsyncStateMachine(typeof(_003COpenBlackScreen_003Ed__21))]
	private UniTask OpenBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBlackScreen_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBlackScreen_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseBlackScreen_003Ed__22))]
	private UniTask CloseBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseBlackScreen_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseBlackScreen_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopAutoMoving()
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
		if (entityById != null)
		{
			WorldEntity? entity = entityById.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<CharacterInputComponent>()?.InterruptAutoMoving("打开眼保护界面");
			}
		}
	}

	private void AddEntityEvents()
	{
		AddTagTask(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnTagChanged);
		AddTagTask(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"], OnTagChanged);
		AddTagTask(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"], OnTagChanged);
	}

	private void AddTagTask(int? tag, Action<int, bool> callback)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		BaseTagComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component != null)
		{
			ITagTask tagTask = component.ListenForTagAddOrRemove(tag, (int _1, bool _2) =>
			{
				callback(_1, _2);
			});
			if (tagTask != null)
			{
				Tasks.Add(tagTask);
			}
		}
	}

	private void OnTagChanged(int tagId, bool tagExists)
	{
		if (tagExists && UiManager.Instance.IsViewOpen(ViewName.Value))
		{
			UiManager.Instance.CloseView(ViewName.Value);
		}
	}

	private bool CheckCanOpenPhotograph()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return false;
		}
		if (PlotModel.Instance.IsInPlot)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在剧情中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在空中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在水中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在攀爬", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在战斗中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在技能中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.驾驶载具"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在驾驶载具", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.FilterSettingView) || UiManager.Instance.IsViewOpen(EUiViewName.EyeProtectView))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:已经在滤镜界面", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (SceneTeamModel.Instance.IsPhantomTeam || SceneTeamModel.Instance.HasPhantomRole())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:在声骸编队", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		WorldEntity? entity2 = getCurrentEntity.Entity;
		CharacterAnimationComponent characterAnimationComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterAnimationComponent>() : null);
		if (characterAnimationComponent == null)
		{
			return false;
		}
		if (!(characterAnimationComponent.MainAnimInstance is ABP_BaseRole_C))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFliterOpenTips");
			Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "无法设置滤镜:实体状态机找不到", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void InitPhotographRelativeContent()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		WidgetCameraActor = GetWidgetCameraActor();
		if (WidgetCameraActor == null)
		{
			return;
		}
		FightCameraActor = GetFightCameraActor();
		if (FightCameraActor != null)
		{
			WidgetCineCameraComponent = GetWidgetCameraComponent();
			GetFightCameraLogicComponent()?.SetIsDitherEffectEnable(isEnable: false);
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			baseCharacter?.SetDitherEffect(1f, ECharacterDitherType.Fight);
			Nullable val;
			if (baseCharacter == null)
			{
				val = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
				val = ((mesh != null) ? new Nullable(((USceneComponent)mesh).D_GetSocketLocation(PhotographDefine.SPAWN_SOCKET_NAME)) : ((Nullable)null));
			}
			Nullable val2 = val;
			FTransformDouble cameraInitializeTransform = ((AActor)FightCameraActor).D_GetTransform();
			Nullable location = val2;
			FQuat rotation = cameraInitializeTransform.GetRotation();
			FVector scale3D = cameraInitializeTransform.GetScale3D();
			UiCameraPhotographerComponent uiCameraPhotographerComponent = SpawnPhotographerComponent(location, rotation, FVectorDouble.op_Implicit(ref scale3D));
			if (WidgetCineCameraComponent != null)
			{
				WidgetCineCameraComponent.FocusSettings.ManualFocusDistance = 300f;
			}
			uiCameraPhotographerComponent?.SetPlayerSourceLocation(val2.Value);
			uiCameraPhotographerComponent?.SetCameraInitializeTransform(cameraInitializeTransform);
			uiCameraPhotographerComponent?.SetFov(60);
			PhotographerComponent = uiCameraPhotographerComponent;
			UiCameraModel.Instance.GetOrCreateCamera().Enter(0.5f, (EViewTargetBlendFunction)0);
			InitializeDefaultPhotographOption();
		}
	}

	private void InitializeDefaultPhotographOption()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoSetup> allPhotoSetupConfig = PhotographConfig.Instance.GetAllPhotoSetupConfig();
		if (allPhotoSetupConfig == null)
		{
			return;
		}
		foreach (PhotoSetup item in allPhotoSetupConfig)
		{
			PhotoSetup current = item;
			float value = -1f;
			switch (current.Type)
			{
			case 0:
				value = current.DefaultOptionIndex;
				break;
			case 1:
			{
				float[] array = current.ValueRange();
				if (array != null && array.Length > 2)
				{
					value = array[2];
				}
				break;
			}
			}
			SetPhotographOption((EPhotoSetupValueType)current.ValueType, value);
		}
	}

	private void SetPhotographOption(EPhotoSetupValueType setupValueType, float value)
	{
		if (PhotographOptionMap.ContainsKey(setupValueType))
		{
			PhotographOptionMap[setupValueType] = value;
		}
		else
		{
			PhotographOptionMap.Add(setupValueType, value);
		}
		switch (setupValueType)
		{
		case EPhotoSetupValueType.DepthOfFieldEnable:
			if (value == 1f)
			{
				if (PhotographOptionMap.TryGetValue(EPhotoSetupValueType.DepthOfFieldDistance, out var value3) && PhotographOptionMap.TryGetValue(EPhotoSetupValueType.DepthOfFieldRadius, out var value4) && WidgetCineCameraComponent != null)
				{
					WidgetCineCameraComponent.FocusSettings.ManualFocusDistance = value3;
					WidgetCineCameraComponent.CurrentAperture = value4;
				}
			}
			else if (WidgetCineCameraComponent != null)
			{
				WidgetCineCameraComponent.FocusSettings.ManualFocusDistance = 35f;
				WidgetCineCameraComponent.CurrentAperture = 0f;
			}
			break;
		case EPhotoSetupValueType.DepthOfFieldDistance:
		{
			if (PhotographOptionMap.TryGetValue(EPhotoSetupValueType.DepthOfFieldEnable, out var value5) && value5 == 1f && WidgetCineCameraComponent != null)
			{
				WidgetCineCameraComponent.FocusSettings.ManualFocusDistance = value;
			}
			break;
		}
		case EPhotoSetupValueType.DepthOfFieldRadius:
		{
			if (PhotographOptionMap.TryGetValue(EPhotoSetupValueType.DepthOfFieldEnable, out var value2) && value2 == 1f && WidgetCineCameraComponent != null)
			{
				WidgetCineCameraComponent.CurrentAperture = value;
			}
			break;
		}
		case EPhotoSetupValueType.MeshVisible:
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			bool flag = value == 1f;
			if (getCurrentEntity != null)
			{
				if (flag)
				{
					SetEntityEnable(getCurrentEntity, bEnable: true);
				}
				else
				{
					SetEntityEnable(getCurrentEntity, bEnable: false);
				}
			}
			break;
		}
		case EPhotoSetupValueType.PlayerNameVisible:
		case EPhotoSetupValueType.PlayerLookAtCamera:
			break;
		}
	}

	private BP_CineCamera_C? GetWidgetCameraActor()
	{
		WidgetCamera widgetCamera = CameraController.Instance.MainModel.WidgetCamera;
		if (widgetCamera == null)
		{
			return null;
		}
		WidgetCameraDisplayComponent component = ((Entity)widgetCamera).GetComponent<WidgetCameraDisplayComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component.CineCamera;
	}

	public ACameraActor? GetFightCameraActor()
	{
		FightCamera fightCamera = CameraController.Instance.MainModel.FightCamera;
		if (fightCamera == null)
		{
			return null;
		}
		FightCameraDisplayComponent component = ((Entity)fightCamera).GetComponent<FightCameraDisplayComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component.CameraActor;
	}

	private UCineCameraComponent? GetWidgetCameraComponent()
	{
		BP_CineCamera_C widgetCameraActor = WidgetCameraActor;
		if (widgetCameraActor == null || !((UnrealObject)widgetCameraActor).IsValid())
		{
			return null;
		}
		return ((ACineCameraActor)widgetCameraActor).GetCineCameraComponent();
	}

	private FightCameraLogicComponent? GetFightCameraLogicComponent()
	{
		FightCamera fightCamera = CameraController.Instance.MainModel.FightCamera;
		if (fightCamera == null)
		{
			return null;
		}
		return ((Entity)fightCamera).GetComponent<FightCameraLogicComponent>();
	}

	private UiCameraPhotographerComponent? SpawnPhotographerComponent(Nullable location, FQuat rotation, FVectorDouble scale)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!location.HasValue)
		{
			return null;
		}
		FTransformDouble actorTransform = new FTransformDouble();
		FVectorDouble value = location.Value;
		actorTransform.SetLocation(ref value);
		actorTransform.SetRotation(ref rotation);
		actorTransform.SetScale3D(ref scale);
		UiCameraModel instance = UiCameraModel.Instance;
		instance.SwitchMode(EUiCameraMode.Photographer);
		UiCameraPhotographerComponent component = instance.GetOrCreateCamera().GetMode<UiCameraPhotographerMode>().GetComponent<UiCameraPhotographerComponent>();
		component?.SetActorTransform(actorTransform);
		instance.GetOrCreateCamera().GetComponent<UiCameraDisplayComponent>()?.SetCameraFocalDistance(300f);
		return component;
	}

	private void SetEntityEnable(EntityHandle handle, bool bEnable)
	{
		if (handle == null || !handle.Valid)
		{
			return;
		}
		WorldEntity? entity = handle.Entity;
		if (entity == null || !((ObjectBase)entity).Valid || ((Entity)handle.Entity).Active == bEnable)
		{
			return;
		}
		if (bEnable)
		{
			if (SetDisableEntity != null && handle.Id == SetDisableEntity.Id)
			{
				if (EntityDisableId.HasValue)
				{
					((Entity)handle.Entity).Enable(EntityDisableId.Value, "FilterCameraComponent.SetEntityEnable");
				}
				EntityDisableId = null;
				SetDisableEntity = null;
			}
			else
			{
				ResetEntityEnable();
			}
		}
		else
		{
			if (SetDisableEntity != null)
			{
				ResetEntityEnable();
			}
			SetDisableEntity = handle;
			if (handle.Entity != null)
			{
				EntityDisableId = ((Entity)handle.Entity).Disable("[FilterCameraComponent.SetEntityEnable] bEnable为false");
			}
		}
	}

	private void ResetEntityEnable()
	{
		if (SetDisableEntity != null && EntityDisableId.HasValue)
		{
			WorldEntity? entity = SetDisableEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).Enable(EntityDisableId.Value, "FilterCameraComponent.ResetEntityEnable");
			}
		}
		EntityDisableId = null;
		SetDisableEntity = null;
	}

	public void OnDragMoved(ULGUIPointerEventData eventData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (TouchFingerManager.Instance.GetTouchFingerCount() <= 1 && eventData != null)
		{
			FVector pointerPosition = eventData.pointerPosition;
			if (LastMoveVector.HasValue)
			{
				float num = (pointerPosition.Y - LastMoveVector.Value.Y) * ControlCameraRate;
				float num2 = (LastMoveVector.Value.X - pointerPosition.X) * ControlCameraRate;
				PhotographerComponent?.AddCameraArmPitchInput(0f - num);
				PhotographerComponent?.AddCameraArmYawInput(0f - num2);
			}
			LastMoveVector = pointerPosition;
		}
	}

	public void OnDragBegin()
	{
		CameraRotationLock = true;
	}

	public void OnDragEnded()
	{
		LastMoveVector = null;
		CameraRotationLock = false;
	}

	public void OnInputUiLookUp(string axisName, float value)
	{
		if (Info.Instance.IsInGamepad() && !UiManager.Instance.IsViewOpen(EUiViewName.HelpView) && value != 0f)
		{
			PhotographerComponent?.AddCameraArmPitchInput(0f - value);
		}
	}

	public void OnInputUiTurn(string axisName, float value)
	{
		if (Info.Instance.IsInGamepad() && !UiManager.Instance.IsViewOpen(EUiViewName.HelpView) && value != 0f)
		{
			PhotographerComponent?.AddCameraArmYawInput(value);
		}
	}
}
