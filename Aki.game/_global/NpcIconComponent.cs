using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Define;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NpcIconComponent : IGameBudgetManagedObject
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddNpcIconAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NpcIconComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NpcIconComponent CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0114;
					}
					if (UiManager.Instance.IsInited)
					{
						goto IL_00bf;
					}
					CS_0024_003C_003E8__locals7.CustomPromise = new UniTaskCompletionSource<bool>();
					CS_0024_003C_003E8__locals7.ReCreateHeadView = () =>
					{
						CS_0024_003C_003E8__locals7.CustomPromise.TrySetResult(false);
						EventSystem.Instance.Remove(EEventName.UiManagerInit, CS_0024_003C_003E8__locals7.ReCreateHeadView);
					};
					EventSystem.Instance.Add(EEventName.UiManagerInit, CS_0024_003C_003E8__locals7.ReCreateHeadView);
					val = CS_0024_003C_003E8__locals7.CustomPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddNpcIconAsync_003Ed__51>(ref val, ref this);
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
				goto IL_00bf;
				IL_0114:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00bf:
				val = CS_0024_003C_003E8__locals7.CreateNpcIcon().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddNpcIconAsync_003Ed__51>(ref val, ref this);
					return;
				}
				goto IL_0114;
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
	private struct _003CCreateNpcIcon_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NpcIconComponent _003C_003E4__this;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NpcIconComponent npcIconComponent = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter val;
				Awaiter<UiPoolActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0192;
					}
					npcIconComponent.Path = UiResourceConfig.Instance.GetResourcePath("UiItem_NPCIcon_Prefab");
					val2 = UiActorPool.Instance.GetAsync(npcIconComponent.Path, UiLayer.Instance.WorldSpaceUiRootItem).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CCreateNpcIcon_003Ed__52>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val2.GetResult();
				npcIconComponent.UiPoolActor = result;
				if (!npcIconComponent.IsDestroy)
				{
					UPrimitiveComponent attachToMeshComponent = npcIconComponent.Data.GetAttachToMeshComponent();
					npcIconComponent.UiPoolActor.Actor.K2_AttachToComponent((USceneComponent)(object)attachToMeshComponent, FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)0, (EAttachmentRule)1, false, true);
					npcIconComponent.UiPoolActor.Actor.SetActorHiddenInGame(false);
					npcIconComponent.HeadView = new NpcIconComponentView();
					UiModel.Instance.AddNpcIconViewUnit(npcIconComponent.HeadView);
					UniTask val3 = npcIconComponent.HeadView.CreateByActorAsync(npcIconComponent.UiPoolActor.Actor);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateNpcIcon_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0192;
				}
				UiActorPool.Instance.RecycleAsync(npcIconComponent.UiPoolActor, npcIconComponent.Path);
				result2 = false;
				goto end_IL_000e;
				IL_0192:
				val.GetResult();
				if (npcIconComponent.IsDestroy)
				{
					result2 = false;
				}
				else
				{
					npcIconComponent.HeadView.SetHeadInfoNameState(bState: false);
					npcIconComponent.HeadView.SetDialogueActive(bActive: false);
					npcIconComponent.HeadView.SetDialogWorldScale3D(npcIconComponent.Data.GetDialogWorldScale3D());
					npcIconComponent.RegisterTick();
					npcIconComponent.NpcIconCreateCallback?.Invoke();
					npcIconComponent.Tick(Time.Instance.DeltaTime * 1000f, isForce: true);
					result2 = true;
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
			_003C_003Et__builder.SetResult(result2);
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

	private const double NAME_ABOVE_HEADSTATE_OFFSET = 60.0;

	private UiPoolActor? UiPoolActor;

	private string Path = "";

	protected NpcIconComponentView? HeadView;

	private INpcIconFunction? Data;

	private float RemoveMillSeconds = -1f;

	private double MaxShowRangeDisSquared;

	public float MaxShowQuestDisSquared;

	private readonly float MaxShowTrackEffectDisSquared;

	private UniTaskCompletionSource<bool>? CustomPromise;

	private Action? ReCreateHeadView;

	private float DistanceSquare;

	private bool PendingShowHeadInfoName;

	private bool IsDestroy;

	private uint? GameBudgetManagedTokenInternal;

	private int EntityPbDataId;

	private bool QuestMarkOccupied;

	private bool IsPlayerInfoIconReady;

	private readonly Vector TmpVector = Vector.Create();

	private readonly HeadStateFollowData HeadStateFollowData = new HeadStateFollowData();

	private bool IsFollowingHeadState;

	private bool IsSelfVisibleInner;

	private bool IsNpcVisibleInner = true;

	private Action? NpcIconCreateCallback;

	private bool IsInteractionSpotVisible;

	private GCHandle GameBudgetGCHandle;

	private bool IsSelfVisible
	{
		get
		{
			return IsSelfVisibleInner;
		}
		set
		{
			IsSelfVisibleInner = value;
		}
	}

	private bool IsNpcVisible
	{
		get
		{
			return IsNpcVisibleInner;
		}
		set
		{
			IsNpcVisibleInner = value;
		}
	}

	private bool IsVisible
	{
		get
		{
			if (!IsSelfVisible)
			{
				return IsNpcVisible;
			}
			return true;
		}
	}

	public bool HasScheduledAfterTick => true;

	public bool HasOnEnabledChange => true;

	public bool HasOnWasRecentlyRenderedOnScreenChange => true;

	public NpcIconComponent(INpcIconFunction data)
	{
		Data = data;
		MaxShowRangeDisSquared = NpcIconConfig.Instance.NpcIconHeadInfoLimitMaxDistanceSquared;
	}

	public void RegisterTick()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (GameBudgetManagedTokenInternal.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcIconComponent", GetType().Name);
			buffer[1] = ("Path", Path);
			instance.Warn((ELogModule)170, (ELogAuthor)37, "NpcIconComponent RegisterTick: 重复注册Tick", (ReadOnlySpan<(string, object)>)buffer);
			UnregisterTick();
		}
		if (!GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		TsGameBudgetGroupConfigCache tsHUDTickConfig = GameBudgetAllocatorConfigCreator.Instance.TsHUDTickConfig;
		GameBudgetManagedTokenInternal = GameBudgetInterfaceController.Instance.RegisterTick(((TsGameBudgetGroupConfig)tsHUDTickConfig).GroupName, ((TsGameBudgetGroupConfig)tsHUDTickConfig).SignificanceGroup, (IGameBudgetManagedObject)(object)this, UiPoolActor?.Actor, true, true, true, true);
	}

	public void UnregisterTick()
	{
		if (GameBudgetManagedTokenInternal.HasValue)
		{
			GameBudgetInterfaceController.Instance.UnregisterTick((IGameBudgetManagedObject)(object)this);
			GameBudgetManagedTokenInternal = null;
		}
		if (GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle.Free();
		}
	}

	public void ScheduledTick(float deltaSeconds, int deltaFrames, float distance)
	{
	}

	public void ScheduledAfterTick(float deltaSeconds, int deltaFrames, float distance)
	{
		Tick(deltaSeconds * 1000f);
	}

	public void OnEnabledChange(bool enable, float distance)
	{
		SetRootItemState(enable);
	}

	public void SetInteractionSpotVisible(bool isVisible)
	{
		IsInteractionSpotVisible = isVisible;
	}

	public void OnWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
		IsSelfVisible = wasRecentlyRenderedOnScreen;
	}

	public GCHandle GetGCHandle()
	{
		return GameBudgetGCHandle;
	}

	public void OnNpcWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
		IsNpcVisible = wasRecentlyRenderedOnScreen;
	}

	public void SetupCheckRange(double maxDisSquared)
	{
		MaxShowRangeDisSquared = maxDisSquared;
	}

	[AsyncStateMachine(typeof(_003CAddNpcIconAsync_003Ed__51))]
	public UniTask<bool> AddNpcIconAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddNpcIconAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddNpcIconAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateNpcIcon_003Ed__52))]
	protected UniTask<bool> CreateNpcIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateNpcIcon_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateNpcIcon_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterNpcIconCreateCallback(Action callback)
	{
		NpcIconCreateCallback = callback;
	}

	public void SetCharacterIconLocation()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent attachToMeshComponent = Data.GetAttachToMeshComponent();
		if (attachToMeshComponent is UStaticMeshComponent)
		{
			Vector tmpVector = TmpVector;
			FVectorDouble val = ((USceneComponent)attachToMeshComponent).D_K2_GetComponentLocation();
			tmpVector.FromUeVector(ref val);
		}
		else
		{
			Data.GetAttachToLocation(TmpVector);
		}
		double addOffsetZ = Data.GetAddOffsetZ();
		double offsetZ = (double)(Data.IsShowPlayerInfo() ? NpcIconConfig.Instance.GetPlayerInfoIconLocationOffsetZ() : NpcIconConfig.Instance.GetNpcIconLocationOffsetZ()) + addOffsetZ;
		HeadView.InitItemLocation(TmpVector.ToUeVector(false), offsetZ);
	}

	public void SetCharacterName(string? headName)
	{
		HeadView?.SetNpcName(headName);
	}

	public void SetCharacterSecondName(string? name)
	{
		HeadView?.SetNpcSecondName(name);
	}

	public void SetCharacterFunctionIcon(string? path)
	{
		HeadView?.SetFunctionIcon(path);
	}

	public void SetNpcQuest(string? path)
	{
		HeadView?.SetNpcQuestIcon(path);
	}

	public void SetHeadItemState(bool bState)
	{
		HeadView?.SetHeadItemState(bState);
	}

	public void SetQuestTrackCellState(bool bState)
	{
		HeadView?.SetQuestTrackCellState(bState);
	}

	public void SetRootItemState(bool bState)
	{
		HeadView?.SetRootItemState(bState);
	}

	public bool GetRootItemState()
	{
		return HeadView?.GetRootItemState() ?? false;
	}

	public void SetHeadInfoNameState(bool bState)
	{
		HeadView?.SetHeadInfoNameState(bState);
	}

	public bool GetHeadInfoNameState()
	{
		return HeadView?.GetHeadInfoNameState() ?? false;
	}

	public void SetQuestInfoState(bool bState)
	{
		HeadView?.SetNpcQuestIconState(bState);
	}

	public void SetQuestTrackEffectState(bool bState)
	{
		HeadView?.SetTrackEffectState(bState);
	}

	public void SetEntityPbDataId(int id)
	{
		EntityPbDataId = id;
	}

	public void SetDialogueText(string text, float removeSeconds = -1f, bool redDot = false)
	{
		RemoveMillSeconds = removeSeconds * 1000f;
		HeadView?.SetDialogueActive(bActive: true, redDot);
		HeadView?.SetDialogueText(text);
		if (redDot)
		{
			SetTargetTracking(active: true);
		}
	}

	public void HideDialogueText()
	{
		RemoveMillSeconds = -1f;
		HeadView?.SetDialogueActive(bActive: false);
		SetTargetTracking(active: false);
	}

	public void UpdateDialogWorldScale()
	{
		HeadView?.SetDialogWorldScale3D(Data.GetDialogWorldScale3D());
	}

	public bool IsDialogueTextActive()
	{
		return HeadView?.GetDialogueActive() ?? false;
	}

	public bool IsHeadIconActive()
	{
		return HeadView?.GetHeadIconActive() ?? false;
	}

	public bool IsHeadItemActive()
	{
		return HeadView?.GetHeadItemState() ?? false;
	}

	private void SetTargetTracking(bool active)
	{
		ITrackData trackData = TrackModel.Instance.IsTargetTracking(EntityPbDataId);
		if (trackData != null && QuestMarkOccupied)
		{
			TrackController.Instance.SetTrackMarkOccupied(ETrackSource.Quest, trackData.Id, active);
			QuestMarkOccupied = active;
		}
	}

	protected void TickDialogueText(float deltaTime)
	{
		if (!(RemoveMillSeconds < 0f))
		{
			RemoveMillSeconds -= deltaTime;
			if (RemoveMillSeconds <= 0f)
			{
				HideDialogueText();
			}
		}
	}

	public void Tick(float deltaTime, bool isForce = false)
	{
		if (Data.CanTick(deltaTime) && (isForce || IsVisible))
		{
			RefreshHeadStateFollow();
			UpdateHeadInfoRotationAndScale();
			TickDialogueText(deltaTime);
			if (IsFollowingHeadState)
			{
				FollowHeadStateHook();
			}
		}
	}

	private void RefreshHeadStateFollow()
	{
		bool isFollowingHeadState = IsFollowingHeadState;
		if (Data.TryGetHeadStateFollowData(HeadStateFollowData))
		{
			IsFollowingHeadState = true;
		}
		else
		{
			IsFollowingHeadState = false;
		}
		if (isFollowingHeadState && !IsFollowingHeadState)
		{
			SetCharacterIconLocation();
			DistanceSquare = -1f;
		}
	}

	private void FollowHeadStateHook()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		HeadView.InitItemLocation(HeadStateFollowData.Location.ToUeVector(false), 60.0);
		HeadView.SetHeadWorldScale3D(HeadStateFollowData.Scale);
	}

	private void UpdateHeadInfoRotationAndScale()
	{
		double num = Vector.DistSquared(CameraModel.Instance.MainModel.CameraLocation, Data.GetSelfLocation());
		TickHeadInfo((float)num);
		UpdateCharacterIconRotation();
	}

	private void UpdateCharacterIconRotation()
	{
		if (HeadView != null)
		{
			Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
			HeadView.UpdateRotation(cameraRotator.Yaw, cameraRotator.Pitch);
		}
	}

	private void TickHeadItem(float cameraDistanceSquare)
	{
		bool flag = Data.IsInHeadItemShowRange(cameraDistanceSquare, MaxShowRangeDisSquared, NpcIconConfig.Instance.NpcIconHeadInfoLimitMinDistanceSquared) && !IsInteractionSpotVisible;
		SetHeadItemState(flag);
		TickQuestTrackCellState();
		if (RemoveMillSeconds > 0f && (DistanceSquare < (float)NpcIconConfig.Instance.NpcIconHeadInfoLimitMinDistanceSquared || (double)DistanceSquare > MaxShowRangeDisSquared))
		{
			HideDialogueText();
		}
		if (flag)
		{
			SetHeadWorldScale3D(cameraDistanceSquare);
		}
	}

	private void TickQuestTrackCellState()
	{
		if (IsInteractionSpotVisible)
		{
			SetQuestTrackCellState(bState: true);
			return;
		}
		ITrackData trackData = TrackModel.Instance.IsTargetTracking(EntityPbDataId);
		bool flag = MarkItemUtil.CanShowTrackMark(trackData);
		bool flag2 = trackData != null && trackData.TrackSource == ETrackSource.Quest;
		SetQuestTrackCellState(flag2);
		if (!flag2 && HeadView != null)
		{
			HeadView.ForceHideDialog = flag;
			HeadView.ForceHideRootItem = flag;
		}
	}

	private bool IsInHeadItemNameShowRange(float distance)
	{
		int npcIconHeadInfoNameLimitDistance = NpcIconConfig.Instance.GetNpcIconHeadInfoNameLimitDistance();
		return distance <= (float)(npcIconHeadInfoNameLimitDistance * npcIconHeadInfoNameLimitDistance);
	}

	private bool IsInPlayerInfoNameShowRange(float distance)
	{
		int playerInfoNameLimitDistance = NpcIconConfig.Instance.GetPlayerInfoNameLimitDistance();
		return distance <= (float)(playerInfoNameLimitDistance * playerInfoNameLimitDistance);
	}

	private bool IsInPlayerInfoIconShowRange(float distance)
	{
		int playerInfoIconLimitDistance = NpcIconConfig.Instance.GetPlayerInfoIconLimitDistance();
		return distance < (float)(playerInfoIconLimitDistance * playerInfoIconLimitDistance);
	}

	private void TickHeadItemName(float cameraDistanceSquare)
	{
		if (Data.IsShowPlayerInfo())
		{
			bool nameTextState = IsInPlayerInfoNameShowRange(cameraDistanceSquare);
			bool playerInfoIconState = IsInPlayerInfoIconShowRange(cameraDistanceSquare);
			SetNameTextState(nameTextState);
			SetPlayerInfoIconState(playerInfoIconState);
			SetHeadInfoNameState(bState: true);
		}
		else
		{
			if (!Data.IsShowNameInfo())
			{
				return;
			}
			bool flag = IsInHeadItemNameShowRange(cameraDistanceSquare);
			bool headInfoNameState = GetHeadInfoNameState();
			if (flag == headInfoNameState)
			{
				return;
			}
			if (flag)
			{
				if (PendingShowHeadInfoName)
				{
					return;
				}
				PendingShowHeadInfoName = true;
				TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)0, false, (Action<float>)((float deltaTime) =>
				{
					if (PendingShowHeadInfoName)
					{
						PendingShowHeadInfoName = false;
						SetHeadInfoNameState(bState: true);
					}
				}));
			}
			else
			{
				SetHeadInfoNameState(flag);
			}
		}
	}

	private bool IsInHeadQuestShowRange(float distance)
	{
		if (MaxShowQuestDisSquared == 0f)
		{
			return true;
		}
		return distance <= MaxShowQuestDisSquared * MaxShowQuestDisSquared;
	}

	private bool IsInTrackEffectShowRange(float distance)
	{
		if (MaxShowTrackEffectDisSquared == 0f)
		{
			return true;
		}
		return distance <= MaxShowTrackEffectDisSquared * MaxShowTrackEffectDisSquared;
	}

	private void TickHeadQuestInfo(float cameraDistanceSquare)
	{
		if (Data.IsShowQuestInfo())
		{
			bool questInfoState = IsInHeadQuestShowRange(cameraDistanceSquare);
			SetQuestInfoState(questInfoState);
			bool questTrackEffectState = IsInTrackEffectShowRange(cameraDistanceSquare);
			SetQuestTrackEffectState(questTrackEffectState);
		}
	}

	private void TickHeadInfo(float cameraDistanceSquare)
	{
		if (DistanceSquare != cameraDistanceSquare)
		{
			DistanceSquare = cameraDistanceSquare;
			TickHeadItem(cameraDistanceSquare);
			TickHeadItemName(cameraDistanceSquare);
			TickHeadQuestInfo(cameraDistanceSquare);
		}
	}

	private void SetHeadWorldScale3D(float cameraDistance)
	{
		float headStateScaleValue = NpcIconConfig.Instance.GetHeadStateScaleValue(cameraDistance);
		HeadView?.SetHeadWorldScale3D(headStateScaleValue);
	}

	public void SetPlayerInfoIcon(string? path)
	{
		IsPlayerInfoIconReady = false;
		HeadView?.SetPlayerInfoIcon(path, (bool result) =>
		{
			IsPlayerInfoIconReady = result;
		});
	}

	public void SetPlayerInfoIconState(bool bState)
	{
		if (IsPlayerInfoIconReady)
		{
			HeadView?.SetPlayerInfoItemState(bState);
		}
	}

	public void SetNameTextState(bool bState)
	{
		HeadView?.SetNameTextItemState(bState);
	}

	public void Destroy()
	{
		IsDestroy = true;
		bool flag = false;
		if (HeadView != null)
		{
			flag = true;
			UiModel.Instance.RemoveNpcIconViewUnit(HeadView);
			HeadView.Destroy();
			HeadView = null;
		}
		if (UiPoolActor != null)
		{
			AActor? actor = UiPoolActor.Actor;
			if (actor != null)
			{
				actor.DetachRootComponentFromParent(true);
			}
			if (!flag)
			{
				UiActorPool.Instance.RecycleAsync(UiPoolActor, Path);
			}
			UiPoolActor = null;
			Data = null;
		}
		UnregisterTick();
	}
}
