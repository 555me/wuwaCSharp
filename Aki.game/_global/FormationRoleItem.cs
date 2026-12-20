using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FormationRoleItem : FormationSlotBase
{
	private enum EChildType
	{
		ChooseButton,
		PanelAdd,
		PanelRole,
		PanelLock,
		PanelPreView,
		PanelPlatform,
		SignalSprite,
		PlayerPosItem,
		PlayerPosSprite,
		PanelWaitState,
		PanelWait,
		PanelDead,
		TrialItem,
		PanelElement,
		LevelTxt,
		NameTxt,
		ModeToggle,
		PanelDragProgress,
		DragProgressItem,
		PanelTop,
		PlatformTex,
		PSIdTxt,
		DragItem,
		DragStateItem,
		PanelLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDragAvatarItemAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FormationRoleItem _003C_003E4__this;

		private FormationRoleDragAvatarItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationRoleItem formationRoleItem = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0059;
				}
				if (formationRoleItem.DragAvatarItem != null)
				{
					result = formationRoleItem.DragAvatarItem.IsStart;
				}
				else
				{
					if (!formationRoleItem.IsDestroyOrDestroying && !formationRoleItem.IsPendingDestroy)
					{
						_003Citem_003E5__2 = new FormationRoleDragAvatarItem();
						formationRoleItem.DragAvatarItem = _003Citem_003E5__2;
						goto IL_0059;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0059:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003Citem_003E5__2.CreateByPathAsync("/Game/Aki/UI/UIResources/UiTeam/Prefabs/UiItem_TeamRoleSlotC.UiItem_TeamRoleSlotC", formationRoleItem.GetItem(23));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDragAvatarItemAsync_003Ed__66>(ref val2, ref this);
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
					if (formationRoleItem.IsDestroyOrDestroying || formationRoleItem.IsPendingDestroy || _003Citem_003E5__2.IsDestroyOrDestroying || _003Citem_003E5__2.IsPendingDestroy)
					{
						formationRoleItem.DestroyDragAvatarItem();
						result = false;
					}
					else
					{
						_003Citem_003E5__2.SetUiActive(visibility: false);
						result = true;
					}
				}
				catch
				{
					formationRoleItem.DestroyDragAvatarItem();
					if (!formationRoleItem.IsDestroyOrDestroying && !formationRoleItem.IsPendingDestroy)
					{
						throw;
					}
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<List<ISlotExtension>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationRoleItem formationRoleItem = _003C_003E4__this;
			try
			{
				Awaiter<List<ISlotExtension>> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0131;
					}
					List<UniTask> list = new List<UniTask> { ((UiPanelBase)formationRoleItem).OnBeforeStartAsync() };
					formationRoleItem.ModeToggleItem = new TeamRoleSelectSkillBranchItem();
					formationRoleItem.ModeToggleItem.SwitchBranchHandler = formationRoleItem.SkillBranchToggleHandler.SwitchBranchHandler;
					list.Add(formationRoleItem.ModeToggleItem.CreateThenShowByActorAsync(((UActorComponent)formationRoleItem.GetItem(16)).GetOwner()));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = SlotExtensionRegistry.AttachAll(formationRoleItem, formationRoleItem.Position).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISlotExtension>>, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_0131;
				IL_0131:
				List<ISlotExtension> result = val.GetResult();
				formationRoleItem.Extensions = result;
				UUIItem? item = formationRoleItem.GetItem(24);
				formationRoleItem.PanelLayoutBaseOffset = ((item != null) ? new Nullable(item.GetAnchorOffset()) : ((Nullable)null));
				UUIItem? item2 = formationRoleItem.GetItem(17);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UUIItem? item3 = formationRoleItem.GetItem(9);
				if (item3 != null)
				{
					item3.SetUIActive(false);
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
	private struct _003CRefreshAndWaitModelLoaded_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long?> _003C_003Et__builder;

		public FormationRoleItem _003C_003E4__this;

		public IRoleSlotDisplayData data;

		private Awaiter<long?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationRoleItem formationRoleItem = _003C_003E4__this;
			long? result;
			try
			{
				Awaiter<long?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				FormationRoleItem formationRoleItem2 = _003C_003E4__this;
				formationRoleItem.ResolvePendingModelLoad();
				UniTaskCompletionSource<long?> source;
				bool isRefreshing;
				if (data.ConfigId != 0)
				{
					source = new UniTaskCompletionSource<long?>();
					isRefreshing = true;
					formationRoleItem.PendingModelLoadResolve = Finish;
					formationRoleItem.RefreshRoleData(data);
					isRefreshing = false;
					val = source.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<long?>, _003CRefreshAndWaitModelLoaded_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				formationRoleItem.RefreshRoleData(data);
				result = 0L;
				goto end_IL_000e;
				IL_00e6:
				result = val.GetResult();
				end_IL_000e:
				void Finish(long? finishTimeMs)
				{
					formationRoleItem2.PendingModelLoadResolve = null;
					UniTaskCompletionSource<long?> val2 = source;
					long? num2;
					if (finishTimeMs.HasValue)
					{
						num2 = (isRefreshing ? new long?(0L) : finishTimeMs);
					}
					else
					{
						num2 = null;
					}
					val2.TrySetResult(num2);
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

	private const string FORMATION_3D_DEPLOY_EFFECT_ID = "Formation3DDeploy";

	private const string FORMATION_3D_HOVER_EFFECT_ID = "Formation3DHover";

	private bool IsDeadInternal;

	private TsUiSceneRoleActor? SceneRoleActor;

	private MiniElementItem? MiniElementItem;

	private TeamRoleSelectSkillBranchItem? ModeToggleItem;

	private readonly FormationSkillBranchToggleHandler SkillBranchToggleHandler;

	private Action<long?>? PendingModelLoadResolve;

	private int RoleRefreshSerial;

	private bool InDragMode;

	private bool IsExChangeCandidate;

	private FormationRoleDragAvatarItem? DragAvatarItem;

	private bool IsHovering;

	private int HoverEffectHandle;

	private int DeployEffectHandle;

	private bool IsRoleModelLoading;

	private bool IsRoleSelectPreviewMode;

	private bool NeedDeployEffectOnNextRefresh;

	private Nullable PanelLayoutBaseOffset;

	private LevelSequencePlayer? StartSequencePlayer;

	private LevelSequencePlayer? CloseSequencePlayer;

	private bool IsSlotVisible = true;

	private bool NeedStartSequenceOnRoleChanged;

	private Action<int>? NearMipPreloadRequested;

	private Action<int>? NearMipPreloadInvalidated;

	protected override string LogTag { get; } = "FormationRoleItem";

	private FormationRoleDragAvatarItem? ReadyDragAvatarItem
	{
		get
		{
			FormationRoleDragAvatarItem dragAvatarItem = DragAvatarItem;
			if (dragAvatarItem == null || !dragAvatarItem.IsStart)
			{
				return null;
			}
			return dragAvatarItem;
		}
	}

	public bool IsModelLoading
	{
		get
		{
			TsUiSceneRoleActor? sceneRoleActor = SceneRoleActor;
			if (sceneRoleActor == null)
			{
				return false;
			}
			return sceneRoleActor.Model?.CheckGetComponent<UiModelDataComponent>()?.GetModelLoadState() == EUiModelLoadState.IsLoading;
		}
	}

	public FormationRoleItem(int position, IFormationProvider provider)
		: base(position, provider)
	{
		SkillBranchToggleHandler = new FormationSkillBranchToggleHandler(() => ModeToggleItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIArtText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickChooseButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SceneRoleActor = UiSceneManager.Instance.InitRoleFormationActor(EUiModelUseWay.RoleInFormation);
		SceneRoleActor.Model.CheckGetComponent<UiFormationRoleDataComponent>().Position = Position;
		SceneRoleActor.Model.CheckGetComponent<UiRoleOrnamentComponent>().FollowRoleVisibility = true;
		SetModelLoadingAnchor();
		EventSystem.Instance.Add<int>(EEventName.WeaponRoleEquipChanged, OnRoleWeaponChanged);
		EventSystem.Instance.Add<int, int>(EEventName.FightWeaponSkinChange, OnRoleWeaponSkinChanged);
		EventSystem.Instance.Add(EEventName.OnOrnamentChange, (Action)OnRoleOrnamentChanged);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, SkillBranchToggleHandler.OnRoleSkillBranchChanged);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, SkillBranchToggleHandler.OnRoleSkillBranchChanged);
		BindDragCallbacks(GetDraggable(22));
		BindHoverCallbacks();
		StartSequencePlayer = new LevelSequencePlayer(RootItem);
		CloseSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetFormation3DViewActive(bool active)
	{
		UiModelBase uiModelBase = SceneRoleActor?.Model;
		if (!active)
		{
			InvalidateNearMipPreload();
			ResolvePendingModelLoad();
			RoleRefreshSerial++;
			IsRoleModelLoading = false;
			SetModelLoadingActive(active: false);
			if (uiModelBase != null)
			{
				UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
			}
		}
		uiModelBase?.CheckGetComponent<UiFormationRoleLoadComponent>()?.SetFormation3DViewActive(active);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		IsHovering = false;
		StopFormation3DHoverEffect();
		StopFormation3DDeployEffect();
	}

	protected override void OnBeforeDestroy()
	{
		SetFormation3DViewActive(active: false);
		ResolvePendingModelLoad();
		UnbindHoverCallbacks();
		IsHovering = false;
		StopFormation3DHoverEffect();
		StopFormation3DDeployEffect();
		EventSystem.Instance.Remove<int>(EEventName.WeaponRoleEquipChanged, OnRoleWeaponChanged);
		EventSystem.Instance.Remove<int, int>(EEventName.FightWeaponSkinChange, OnRoleWeaponSkinChanged);
		EventSystem.Instance.Remove(EEventName.OnOrnamentChange, (Action)OnRoleOrnamentChanged);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, SkillBranchToggleHandler.OnRoleSkillBranchChanged);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, SkillBranchToggleHandler.OnRoleSkillBranchChanged);
		base.OnBeforeDestroy();
		UiSceneManager.Instance.DestroyRoleFormationActor(SceneRoleActor);
		SkillBranchToggleHandler.Clear();
		ModeToggleItem = null;
		DestroyDragAvatarItem();
		StartSequencePlayer?.Clear();
		StartSequencePlayer = null;
		CloseSequencePlayer?.Clear();
		CloseSequencePlayer = null;
	}

	public void DestroyDragAvatarItem()
	{
		FormationRoleDragAvatarItem dragAvatarItem = DragAvatarItem;
		DragAvatarItem = null;
		if (dragAvatarItem != null && !dragAvatarItem.IsDestroyOrDestroying)
		{
			dragAvatarItem.Destroy();
		}
	}

	public void SetSlotVisibleWithSequence(bool visible, bool immediateHide = false)
	{
		if (IsSlotVisible == visible)
		{
			return;
		}
		IsSlotVisible = visible;
		if (!visible)
		{
			StartSequencePlayer?.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			if (immediateHide)
			{
				CloseSequencePlayer?.PlayLevelSequenceByName("Close", blockClick: false, null, bJumpToLastFrame: true);
			}
			else
			{
				CloseSequencePlayer?.PlayLevelSequenceByName("Close");
			}
		}
		else
		{
			SetUiActive(visibility: true);
			PlayStartSequence();
		}
	}

	private void PlayStartSequence()
	{
		CloseSequencePlayer?.StopSequenceByKey("Close");
		LevelSequencePlayer? startSequencePlayer = StartSequencePlayer;
		if (startSequencePlayer != null && startSequencePlayer.IsPlayingSequence("Start"))
		{
			StartSequencePlayer.ReplaySequenceByKey("Start");
		}
		else
		{
			StartSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void RequestStartSequenceOnRoleChanged()
	{
		NeedStartSequenceOnRoleChanged = true;
	}

	private void OnRoleWeaponChanged(int roleId)
	{
		if (IsSelfSlot && ConfigId == roleId)
		{
			(SceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>())?.RefreshWeaponByRole();
		}
	}

	private void OnRoleWeaponSkinChanged(int roleId, int modelId)
	{
		OnRoleWeaponChanged(roleId);
	}

	public void RefreshRoleOrnaments()
	{
		if (IsSelfSlot && ConfigId.HasValue)
		{
			((SceneRoleActor?.Model)?.CheckGetComponent<UiRoleOrnamentComponent>())?.RefreshModels();
		}
	}

	private void OnRoleOrnamentChanged()
	{
		UiModelDataComponent? uiModelDataComponent = (SceneRoleActor?.Model)?.CheckGetComponent<UiModelDataComponent>();
		if (uiModelDataComponent != null && uiModelDataComponent.GetVisible())
		{
			RefreshRoleOrnaments();
		}
	}

	public override void Refresh(IRoleSlotDisplayData data)
	{
		if (ConfigId != data.ConfigId || SkinId != data.SkinId)
		{
			ResolvePendingModelLoad();
		}
		RefreshRoleData(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshAndWaitModelLoaded_003Ed__47))]
	public UniTask<long?> RefreshAndWaitModelLoaded(IRoleSlotDisplayData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAndWaitModelLoaded_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<long?>.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAndWaitModelLoaded_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRoleData(IRoleSlotDisplayData data)
	{
		if (data.ConfigId == 0)
		{
			ResetRole();
			return;
		}
		bool flag = ConfigId != data.ConfigId || SkinId != data.SkinId;
		if (flag)
		{
			InvalidateNearMipPreload();
		}
		if (NeedStartSequenceOnRoleChanged && IsSlotVisible && ConfigId != data.ConfigId)
		{
			PlayStartSequence();
		}
		NeedStartSequenceOnRoleChanged = false;
		bool flag2 = ConfigId != data.ConfigId && !InDragMode;
		int refreshSerial = ++RoleRefreshSerial;
		bool flag3 = NeedDeployEffectOnNextRefresh || (flag && !IsRoleSelectPreviewMode);
		NeedDeployEffectOnNextRefresh = false;
		if (flag2 | flag3)
		{
			StopFormation3DHoverEffect();
		}
		RefreshRoleDataInternal(data, flag3, flag2, refreshSerial);
	}

	private void RefreshRoleDataInternal(IRoleSlotDisplayData data, bool needPlayDeployEffect, bool needRoleChangeEffect, int refreshSerial)
	{
		ConfigId = data.ConfigId;
		SkinId = data.SkinId;
		PlayerInternal = data.PlayerId;
		OnlineIndex = data.OnlineIndex;
		IsSelfSlot = data.IsSelf;
		IsThirdPartyVisibleInternal = data.IsThirdPartyVisible;
		RefreshPanelAdd();
		GetItem(4).SetUIActive(true);
		((UUIItem)GetSprite(6)).SetUIActive(false);
		RefreshDeadState(data.IsDead);
		RefreshDeadStateForSpecialTrialRole(data.ConfigId, data.CanUseSpecialTrialRole);
		GetItem(3).SetUIActive(false);
		RefreshOnlineState(data.OnlineIndex, data.PlayerId, data.IsSelf);
		RefreshThirdPartyItem(data.ThirdPartyOnlineId);
		RefreshModeToggle(data.ConfigId, data.SkillBranch);
		RefreshElement(data.ConfigId);
		RefreshName(data.Name);
		RefreshLevel(data.Level);
		RefreshInfoPanelOffset(data.ConfigId, data.SkinId);
		SlotExtensionRegistry.InvokeRefresh(Extensions, data);
		FormationRoleEquip formationRoleEquip = ((!data.IsSelf) ? data.Equip : null);
		UiRoleOrnamentComponent ornamentComponent = SceneRoleActor.Model.CheckGetComponent<UiRoleOrnamentComponent>();
		if (formationRoleEquip != null)
		{
			OrnamentModelContext[] array;
			if (formationRoleEquip.DressList.Length != 0)
			{
				int[] dressList = formationRoleEquip.DressList;
				array = new OrnamentModelContext[dressList.Length];
				for (int i = 0; i < dressList.Length; i++)
				{
					array[i] = UiModelUtil.BuildOrnamentModelContext(data.SkinId, dressList[i]);
				}
			}
			else
			{
				array = new OrnamentModelContext[1]
				{
					new OrnamentModelContext
					{
						ModelId = 0,
						HideInUi = true,
						OrnamentUiBuff = new List<long>(),
						EquipTags = new List<string>()
					}
				};
			}
			ornamentComponent?.SetPendingContexts(array);
		}
		UiFormationRoleLoadComponent uiFormationRoleLoadComponent = SceneRoleActor.Model.CheckGetComponent<UiFormationRoleLoadComponent>();
		IsRoleModelLoading = true;
		uiFormationRoleLoadComponent.UseMipRequest = Formation3DLoadSettings.IsMipRequestEnabled();
		int? meshStreamingTimeoutMs = (uiFormationRoleLoadComponent.IsFormation3DOptimizationActive ? Formation3DLoadSettings.GetMeshStreamingTimeoutMs() : ((int?)null));
		if (data.IsSelf)
		{
			uiFormationRoleLoadComponent.LoadModelByRoleDataId(data.ConfigId, data.SkinId, waitMeshStreaming: true, OnModelLoadFinish, meshStreamingTimeoutMs);
		}
		else
		{
			uiFormationRoleLoadComponent.LoadModelByRoleConfigId(data.ConfigId, data.SkinId, waitMeshStreaming: true, OnModelLoadFinish, meshStreamingTimeoutMs);
		}
		if (formationRoleEquip != null && formationRoleEquip.WeaponId > 0)
		{
			UiRoleWeaponComponent uiRoleWeaponComponent = SceneRoleActor.Model.CheckGetComponent<UiRoleWeaponComponent>();
			TeammateWeaponSnapshotData teammateWeaponSnapshotData = new TeammateWeaponSnapshotData(formationRoleEquip.WeaponId, formationRoleEquip.WeaponBreachLevel);
			teammateWeaponSnapshotData.SetRoleId(data.ConfigId);
			int weaponSkinId = ((formationRoleEquip.WeaponSkinId > 0) ? formationRoleEquip.WeaponSkinId : (-1));
			int num = uiRoleWeaponComponent?.GetWeaponCount() ?? 0;
			uiRoleWeaponComponent?.RefreshWeaponCase();
			uiRoleWeaponComponent?.SetWeaponByWeaponData(teammateWeaponSnapshotData, weaponSkinId);
			if (num == 0)
			{
				uiRoleWeaponComponent?.AttachWeaponToRole();
			}
		}
		void OnModelLoadFinish()
		{
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			UiModelBase uiModelBase = SceneRoleActor?.Model;
			if (PendingModelLoadResolve != null && ConfigId == data.ConfigId && SkinId == data.SkinId)
			{
				EUiModelLoadState? eUiModelLoadState = uiModelBase?.CheckGetComponent<UiModelDataComponent>()?.GetModelLoadState();
				if (eUiModelLoadState != EUiModelLoadState.IsLoading)
				{
					UiRoleDataComponent uiRoleDataComponent = uiModelBase?.CheckGetComponent<UiRoleDataComponent>();
					int? num2 = ((!data.IsSelf) ? uiRoleDataComponent?.RoleConfigId : uiRoleDataComponent?.RoleDataId);
					USkeletalMeshComponent val = uiModelBase?.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
					bool flag = !IsDestroyOrDestroying && eUiModelLoadState == EUiModelLoadState.LoadComplete && val != null && num2 == data.ConfigId;
					PendingModelLoadResolve(flag ? new long?(DateTimeOffset.Now.ToUnixTimeMilliseconds()) : ((long?)null));
				}
			}
			if (!IsDestroyOrDestroying && uiModelBase != null && refreshSerial == RoleRefreshSerial)
			{
				IsRoleModelLoading = false;
				UiRoleOrnamentComponent uiRoleOrnamentComponent = ornamentComponent;
				if (uiRoleOrnamentComponent != null && uiRoleOrnamentComponent.HasPendingContexts())
				{
					ornamentComponent.RefreshModels(ornamentComponent.ConsumePendingContexts());
				}
				USkeletalMeshComponent val2 = uiModelBase.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
				if (val2 != null)
				{
					((USkinnedMeshComponent)val2).SetMaxLOD(1);
					((USkinnedMeshComponent)val2).SetOverrideMaxlod(true);
					((USkinnedMeshComponent)val2).SetEnableMaxLod(true);
					((USkinnedMeshComponent)val2).SetForcedLOD(0);
					val2.Play(true);
				}
				if (Position == 1)
				{
					int valueOrDefault = ConfigCommonParamById.GetIntConfig("Formation3DPos1ReflectOffset").GetValueOrDefault();
					FVector value = new FVector(0f, 0f, (float)valueOrDefault);
					uiModelBase.CheckGetComponent<UiModelDataComponent>()?.SetPlanarReflectionRenderOffset(enable: true, value);
				}
				UiModelUtil.Instance.SetVisible(uiModelBase, !InDragMode);
				if (data.IsSelf && !InDragMode)
				{
					ornamentComponent?.RefreshModels();
				}
				if (needRoleChangeEffect && !InDragMode)
				{
					UiRoleUtils.PlayRoleChangeEffect(SceneRoleActor);
				}
				if (needPlayDeployEffect)
				{
					PlayFormation3DDeployEffect();
				}
				PlayFormation3DHoverEffect();
			}
		}
	}

	public override void ResetRole()
	{
		InvalidateNearMipPreload();
		ResolvePendingModelLoad();
		RoleRefreshSerial++;
		IsRoleModelLoading = false;
		NeedDeployEffectOnNextRefresh = false;
		NeedStartSequenceOnRoleChanged = false;
		SetModelLoadingActive(active: false);
		StopFormation3DHoverEffect();
		StopFormation3DDeployEffect();
		UiModelBase model = SceneRoleActor.Model;
		ConfigId = null;
		SkinId = null;
		PlayerInternal = null;
		OnlineIndex = null;
		IsSelfSlot = false;
		IsDeadInternal = false;
		IsThirdPartyVisibleInternal = false;
		RefreshPanelAdd();
		GetItem(3).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(19).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		RefreshInfoPanelOffset(null, null);
		RefreshThirdPartyItem(null);
		SkillBranchToggleHandler.Clear();
		SlotExtensionRegistry.InvokeRefresh(Extensions, FormationDefine.CreateEmptySlotDisplayData());
		UiModelUtil.Instance.SetVisible(model, visible: false);
	}

	private void RefreshPanelAdd()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!ConfigId.HasValue && !InDragMode);
		}
	}

	private void ResolvePendingModelLoad()
	{
		PendingModelLoadResolve?.Invoke(null);
	}

	private void SetModelLoadingActive(bool active)
	{
		(SceneRoleActor?.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingActive(active);
	}

	public void SetModelLoadingAnchor(UUIItem? anchor = null)
	{
		(SceneRoleActor?.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetFollowUiItem(anchor ?? GetRootItem());
	}

	public void SetRoleSelectPreviewMode(bool isPreview)
	{
		IsRoleSelectPreviewMode = isPreview;
		if (isPreview)
		{
			IsHovering = false;
			StopFormation3DHoverEffect();
		}
	}

	public void RequestDeployEffectOnNextRefresh()
	{
		NeedDeployEffectOnNextRefresh = true;
	}

	private void RefreshModeToggle(int roleId, IRoleSlotDisplayData.SkillBranchData? branch)
	{
		SkillBranchToggleHandler.Refresh(roleId, IsDeadInternal ? null : branch);
	}

	private void RefreshElement(int configId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
		if (!roleConfig.HasValue)
		{
			UUIItem? item = GetItem(13);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem item2 = GetItem(13);
		if (item2 != null)
		{
			RoleInfo value = roleConfig.Value;
			int elementId = value.ElementId;
			item2.SetUIActive(true);
			if (MiniElementItem == null)
			{
				MiniElementItem = new MiniElementItem(elementId, item2, ((UActorComponent)item2).GetOwner());
			}
			MiniElementItem.RefreshMiniElement(elementId);
		}
	}

	private void RefreshInfoPanelOffset(int? roleId, int? skinId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		int? num;
		if (!RoleUtils.IsTrialRole(roleId.GetValueOrDefault()))
		{
			num = null;
		}
		else
		{
			TrialRoleConfig instance = TrialRoleConfig.Instance;
			if (instance == null)
			{
				num = null;
			}
			else
			{
				Nullable trialRoleConfig = instance.GetTrialRoleConfig(roleId.GetValueOrDefault());
				if (!trialRoleConfig.HasValue)
				{
					num = null;
				}
				else
				{
					TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
					num = valueOrDefault.ParentId;
				}
			}
		}
		int? num2 = num;
		Nullable val = FormationConfig.Instance?.GetFormationMotionConfigByRoleIdAndPosition((num2.HasValue && num2.GetValueOrDefault() > 0) ? num2.Value : roleId.GetValueOrDefault(), Position, skinId.GetValueOrDefault());
		Nullable panelLayoutBaseOffset = PanelLayoutBaseOffset;
		object offset;
		if (!val.HasValue)
		{
			offset = null;
		}
		else
		{
			FormationMotion valueOrDefault2 = val.GetValueOrDefault();
			offset = valueOrDefault2.GetOffsetBottomUIArray();
		}
		ApplyPanelOffset(EChildType.PanelLayout, panelLayoutBaseOffset, (IReadOnlyList<int>?)offset);
	}

	private void ApplyPanelOffset(EChildType childType, Nullable baseOffset, IReadOnlyList<int>? offset)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (baseOffset.HasValue)
		{
			FVector2D value = baseOffset.Value;
			UUIItem? item = GetItem((int)childType);
			if (item != null)
			{
				item.SetAnchorOffset(new FVector2D(value.X + (float)GetOffsetValue(offset, 0), value.Y + (float)GetOffsetValue(offset, 1)));
			}
		}
	}

	private static int GetOffsetValue(IReadOnlyList<int>? values, int index)
	{
		if (values == null || values.Count <= index)
		{
			return 0;
		}
		return values[index];
	}

	private void RefreshDeadState(bool isDead)
	{
		IsDeadInternal = isDead;
		GetItem(11).SetUIActive(isDead);
	}

	private void RefreshDeadStateForSpecialTrialRole(int roleId, bool canUseSpecialTrialRole)
	{
		if (RoleUtils.IsSpecialTrialRole(roleId) && canUseSpecialTrialRole)
		{
			RefreshDeadState(Provider.ResolveSpecialTrialDeadState(roleId));
		}
	}

	private void RefreshOnlineState(int onlineIndex, int playerId, bool isSelf)
	{
		bool flag = onlineIndex > 0;
		GetItem(19).SetUIActive(flag && IsThirdPartyVisibleInternal);
		GetItem(7).SetUIActive(flag);
		if (!flag)
		{
			OnlineIndex = onlineIndex;
			PlayerInternal = playerId;
			return;
		}
		string resourceId = StringUtils.Format(isSelf ? "SP_Online{0}PIcon_Self" : "SP_Online{0}PIcon", new string[1] { onlineIndex.ToString() });
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(8), setSize: false);
		OnlineIndex = onlineIndex;
		PlayerInternal = playerId;
	}

	public void RefreshThirdPartyItem(string? onlineId)
	{
		if (!IsThirdPartyVisibleInternal)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUITexture? texture = GetTexture(20);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		bool num = onlineId != null && onlineId != "";
		UUIText text = GetText(21);
		UUITexture texture2 = GetTexture(20);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		if (!num)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "CrossNetworkPlayer_Name");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlatformPcPhoneWhite" + ELogoSize.Medium.ToValue());
			SetTextureByPath(resourcePath, texture2);
			return;
		}
		if (text != null)
		{
			text.SetText(onlineId, true);
		}
		string thirdPartyWhiteLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyWhiteLogoTexturePath(ELogoSize.Medium);
		SetTextureByPath(thirdPartyWhiteLogoTexturePath, texture2);
	}

	[AsyncStateMachine(typeof(_003CCreateDragAvatarItemAsync_003Ed__66))]
	public UniTask<bool> CreateDragAvatarItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDragAvatarItemAsync_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDragAvatarItemAsync_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDragShowProgress(float fill)
	{
		SetDragProgressFill(fill);
	}

	protected override void OnDragShowEnd()
	{
		SetDragProgressFill(0f);
		IsExChangeCandidate = false;
		ReadyDragAvatarItem?.SetExchangeState(active: false);
		ReadyDragAvatarItem?.SetBgVisible(ConfigId.GetValueOrDefault() > 0);
	}

	protected override void OnEnterMoveState()
	{
		AudioSystem.Instance.PostEvent("play_ui_team3d_role_ball_cursor");
	}

	private void SetDragProgressFill(float value)
	{
		GetItem(17).SetUIActive(value > 0f);
		GetSprite(18).SetFillAmount(value);
	}

	public override void ShowOtherItemUpState()
	{
		if (IsSelfSlot && !StartDrag)
		{
			if (!IsExChangeCandidate)
			{
				IsExChangeCandidate = true;
				AudioSystem.Instance.PostEvent("play_ui_team3d_role_select");
			}
			ReadyDragAvatarItem?.SetExchangeState(active: true);
			ReadyDragAvatarItem?.SetBgVisible(visible: false);
		}
	}

	public override void RefreshLockItemState(bool isDrag)
	{
		InDragMode = isDrag;
		if (isDrag)
		{
			EnterDragDisplayMode();
		}
		else
		{
			ExitDragDisplayMode();
		}
	}

	private void EnterDragDisplayMode()
	{
		StopFormation3DHoverEffect();
		StopFormation3DDeployEffect();
		if (SceneRoleActor?.Model != null)
		{
			UiModelUtil.Instance.SetVisible(SceneRoleActor.Model, visible: false);
		}
		RefreshPanelAdd();
		GetItem(4).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(19).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		ModeToggleItem?.SetUiActive(visibility: false);
		FormationRoleDragAvatarItem readyDragAvatarItem = ReadyDragAvatarItem;
		if (readyDragAvatarItem == null)
		{
			return;
		}
		if (StartDrag)
		{
			readyDragAvatarItem.SetUiActive(visibility: false);
			return;
		}
		readyDragAvatarItem.SetUiActive(visibility: true);
		readyDragAvatarItem.ResetStates();
		readyDragAvatarItem.SetHeadVisible(visible: true);
		readyDragAvatarItem.SetBgVisible(ConfigId.GetValueOrDefault() > 0);
		if (!ConfigId.HasValue || ConfigId == 0 || !IsSelfSlot)
		{
			readyDragAvatarItem.SetLockState(active: true);
		}
		else
		{
			readyDragAvatarItem.RefreshRoleIcon(ConfigId.GetValueOrDefault(), SkinId.GetValueOrDefault());
		}
	}

	private void ExitDragDisplayMode()
	{
		ReadyDragAvatarItem?.ResetStates();
		ReadyDragAvatarItem?.SetUiActive(visibility: false);
		bool flag = ConfigId.GetValueOrDefault() > 0;
		if (flag && SceneRoleActor?.Model != null)
		{
			UiModelUtil.Instance.SetVisible(SceneRoleActor.Model, visible: true);
		}
		RefreshPanelAdd();
		GetItem(4).SetUIActive(flag);
		GetItem(13).SetUIActive(flag);
		GetItem(19).SetUIActive(OnlineIndex.GetValueOrDefault() > 0 && IsThirdPartyVisibleInternal);
		GetItem(11).SetUIActive(IsDeadInternal);
		GetItem(3).SetUIActive(false);
		SkillBranchToggleHandler.ApplyLastDto();
		PlayFormation3DHoverEffect();
	}

	private void BindHoverCallbacks()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			button.OnPointEnterCallBack.Bind((Action)OnChooseButtonPointEnter);
		}
		if (button != null)
		{
			button.OnPointExitCallBack.Bind((Action)OnChooseButtonPointExit);
		}
	}

	private void UnbindHoverCallbacks()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
	}

	private void OnChooseButtonPointEnter()
	{
		IsHovering = true;
		RequestNearMipOnHover();
		PlayFormation3DHoverEffect();
	}

	private void OnChooseButtonPointExit()
	{
		IsHovering = false;
		StopFormation3DHoverEffect();
	}

	private void PlayFormation3DDeployEffect()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		StopFormation3DDeployEffect();
		TsUiSceneRoleActor sceneRoleActor = SceneRoleActor;
		if (sceneRoleActor == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)108, "PlayFormation3DDeployEffect roleActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelBase model = sceneRoleActor.Model;
		if (model == null)
		{
			return;
		}
		UiModelEffectComponent effectComponent = model.CheckGetComponent<UiModelEffectComponent>();
		USkeletalMeshComponent val = model.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (effectComponent == null || val == null)
		{
			return;
		}
		int refreshSerial = RoleRefreshSerial;
		UiModelEffectPlayContext context = new UiModelEffectPlayContext
		{
			EffectPath = EffectUtil.GetEffectPath("Formation3DDeploy"),
			AttachTargetComponent = (USceneComponent?)(object)val,
			SocketName = CharacterNameDefines.Instance.ROOT,
			IsForceShow = false,
			Callback = (ELoadEffectResult result, int handle) =>
			{
				if (refreshSerial != RoleRefreshSerial)
				{
					effectComponent.StopEffect(handle);
				}
			}
		};
		DeployEffectHandle = effectComponent.PlayEffectByContext(context);
	}

	private void StopFormation3DDeployEffect()
	{
		int deployEffectHandle = DeployEffectHandle;
		DeployEffectHandle = 0;
		if (deployEffectHandle != 0)
		{
			(SceneRoleActor?.Model?.CheckGetComponent<UiModelEffectComponent>())?.StopEffect(deployEffectHandle);
		}
	}

	private void PlayFormation3DHoverEffect()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (!IsHovering || IsRoleSelectPreviewMode || InDragMode || IsRoleModelLoading || ConfigId.GetValueOrDefault() == 0 || HoverEffectHandle != 0)
		{
			return;
		}
		UiModelBase uiModelBase = SceneRoleActor?.Model;
		if (uiModelBase != null)
		{
			UiModelEffectComponent uiModelEffectComponent = uiModelBase.CheckGetComponent<UiModelEffectComponent>();
			USkeletalMeshComponent val = uiModelBase.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
			if (uiModelEffectComponent != null && val != null)
			{
				string effectPath = EffectUtil.GetEffectPath("Formation3DHover");
				UiModelEffectPlayContext context = new UiModelEffectPlayContext
				{
					EffectPath = effectPath,
					AttachTargetComponent = (USceneComponent?)(object)val,
					SocketName = CharacterNameDefines.Instance.ROOT
				};
				HoverEffectHandle = uiModelEffectComponent.PlayEffectByContext(context);
			}
		}
	}

	private void StopFormation3DHoverEffect()
	{
		int hoverEffectHandle = HoverEffectHandle;
		HoverEffectHandle = 0;
		if (hoverEffectHandle != 0)
		{
			(SceneRoleActor?.Model?.CheckGetComponent<UiModelEffectComponent>())?.StopEffect(hoverEffectHandle);
		}
	}

	protected override UUISprite? GetPingSprite()
	{
		return GetSprite(6);
	}

	protected override UUIText? GetNameText()
	{
		return GetText(15);
	}

	protected override UUIArtText? GetLevelArtText()
	{
		return GetArtText(14);
	}

	public override AActor? GetTrialRoleItemOwner()
	{
		UUIItem? item = GetItem(12);
		if (item == null)
		{
			return null;
		}
		return ((UActorComponent)item).GetOwner();
	}

	public override AActor GetRoleItemOwner()
	{
		return ((UActorComponent)GetItem(2)).GetOwner();
	}

	public override AActor? GetLikeItemOwner()
	{
		return null;
	}

	public override UUIItem? GetChooseButtonRoot()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	public override AActor? GetSkillBranchToggleItemOwner()
	{
		return null;
	}

	public void OnHandleLoadScene()
	{
		SetFormation3DViewActive(active: true);
		SceneRoleActor.Model.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag($"RoleCase{Position}");
	}

	public void OnHandleReleaseScene()
	{
		SetFormation3DViewActive(active: false);
		ResolvePendingModelLoad();
		RoleRefreshSerial++;
		IsRoleModelLoading = false;
		IsHovering = false;
		StopFormation3DHoverEffect();
		StopFormation3DDeployEffect();
		SetModelLoadingActive(active: false);
		UiModelBase model = SceneRoleActor.Model;
		UiModelUtil.Instance.SetVisible(model, visible: false);
	}

	public void SetNearMipPreloadCallbacks(Action<int>? request, Action<int>? invalidate)
	{
		NearMipPreloadRequested = request;
		NearMipPreloadInvalidated = invalidate;
	}

	private void RequestNearMipOnHover()
	{
		if (Info.Instance.IsPcInputModel() && IsSlotVisible && !InDragMode)
		{
			NearMipPreloadRequested?.Invoke(Position);
		}
	}

	private void InvalidateNearMipPreload()
	{
		NearMipPreloadInvalidated?.Invoke(Position);
	}

	public string? GetNearMipBodyKey()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		UiRoleDataComponent uiRoleDataComponent = SceneRoleActor?.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent == null)
		{
			return null;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(uiRoleDataComponent.RoleConfigId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		if (uiRoleDataComponent.RoleSkinId > 0)
		{
			return RoleSkinModel.Instance.GetRoleSkinData(uiRoleDataComponent.RoleSkinId)?.GetRoleBody();
		}
		RoleInfo value = roleConfig.Value;
		return value.RoleBody;
	}

	public TargetMipRequest? CreateNearMipPreloadRequest(TargetMipRequestView view)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase uiModelBase = SceneRoleActor?.Model;
		UiModelDataComponent data = uiModelBase?.CheckGetComponent<UiModelDataComponent>();
		UiFormationRoleLoadComponent uiFormationRoleLoadComponent = uiModelBase?.CheckGetComponent<UiFormationRoleLoadComponent>();
		UiModelActorComponent actor = uiModelBase?.CheckGetComponent<UiModelActorComponent>();
		USkeletalMeshComponent mainMesh = actor?.MainMeshComponent;
		UiModelDataComponent uiModelDataComponent = data;
		TArray<USkeletalMeshComponent> components;
		TArray<USkeletalMesh> meshes;
		HashSet<USkeletalMesh> uniqueMeshes;
		Dictionary<USkeletalMeshComponent, USkeletalMesh> expectedMeshes;
		if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete && uiFormationRoleLoadComponent != null && uiFormationRoleLoadComponent.UseFormation3DMipRequest)
		{
			USkeletalMeshComponent val = mainMesh;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				components = new TArray<USkeletalMeshComponent>();
				meshes = new TArray<USkeletalMesh>();
				uniqueMeshes = new HashSet<USkeletalMesh>();
				expectedMeshes = new Dictionary<USkeletalMeshComponent, USkeletalMesh>();
				Add((USceneComponent?)(object)mainMesh);
				if (actor?.ChildMeshComponentList != null)
				{
					foreach (USkeletalMeshComponent childMeshComponent in actor.ChildMeshComponentList)
					{
						Add((USceneComponent?)(object)childMeshComponent);
					}
				}
				if (actor?.DecorationMeshComponentList != null)
				{
					foreach (USkeletalMeshComponent decorationMeshComponent in actor.DecorationMeshComponentList)
					{
						Add((USceneComponent?)(object)decorationMeshComponent);
					}
				}
				TArray<USceneComponent> val2 = new TArray<USceneComponent>();
				((USceneComponent)mainMesh).GetChildrenComponents(true, ref val2);
				Enumerator<USceneComponent> enumerator2 = val2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						USceneComponent current3 = enumerator2.Current;
						Add(current3);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
				if (components.Count == 0)
				{
					return null;
				}
				return new TargetMipRequest(meshes, $"NearView Position={Position} Role={ConfigId} Skin={SkinId}", () => view, ResolveComponents);
			}
		}
		return null;
		void Add(USceneComponent? component)
		{
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((component is USkeletalMeshComponent) ? component : null);
			if (val3 != null && ((UnrealObject)val3).IsValid() && ((USceneComponent)val3).IsVisible())
			{
				USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)val3).SkeletalMesh;
				if (skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid() && !expectedMeshes.ContainsKey(val3))
				{
					components.Add(val3);
					expectedMeshes.Add(val3, ((USkinnedMeshComponent)val3).SkeletalMesh);
					if (uniqueMeshes.Add(((USkinnedMeshComponent)val3).SkeletalMesh))
					{
						meshes.Add(((USkinnedMeshComponent)val3).SkeletalMesh);
					}
				}
			}
		}
		TArray<USkeletalMeshComponent>? ResolveComponents()
		{
			if (IsDestroyOrDestroying || actor?.MainMeshComponent != mainMesh || data.GetModelLoadState() != EUiModelLoadState.LoadComplete)
			{
				return null;
			}
			foreach (KeyValuePair<USkeletalMeshComponent, USkeletalMesh> item in expectedMeshes)
			{
				if (!((UnrealObject)item.Key).IsValid() || ((USkinnedMeshComponent)item.Key).SkeletalMesh != item.Value)
				{
					return null;
				}
			}
			return components;
		}
	}
}
