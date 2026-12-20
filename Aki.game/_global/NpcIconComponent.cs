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

public class NpcIconComponent : IGameBudgetManagedObject, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddNpcIconAsync_003Ed__62 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddNpcIconAsync_003Ed__62>(ref val, ref this);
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
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddNpcIconAsync_003Ed__62>(ref val, ref this);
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
	private struct _003CCreateNpcIcon_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NpcIconComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NpcIconComponent npcIconComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					npcIconComponent.Path = UiResourceConfig.Instance.GetResourcePath("UiItem_NPCIcon_Prefab");
					npcIconComponent.IsCreating = true;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = npcIconComponent.DoCreateNpcIcon().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateNpcIcon_003Ed__63>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						npcIconComponent.IsCreating = false;
					}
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
	private struct _003CDoCreateNpcIcon_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NpcIconComponent _003C_003E4__this;

		private UiPoolActor _003CpoolActor_003E5__2;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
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
						goto IL_01d0;
					}
					val2 = UiActorPool.Instance.GetAsync(npcIconComponent.Path, UiLayer.Instance.WorldSpaceUiRootItem).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CDoCreateNpcIcon_003Ed__64>(ref val2, ref this);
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
				_003CpoolActor_003E5__2 = result;
				if (_003CpoolActor_003E5__2?.Actor == null)
				{
					result2 = false;
				}
				else
				{
					npcIconComponent.UiPoolActor = _003CpoolActor_003E5__2;
					if (!npcIconComponent.IsDestroy)
					{
						UPrimitiveComponent attachToMeshComponent = npcIconComponent.Data.GetAttachToMeshComponent();
						UKuroAttachLibrary.SetSkipParentTransformUpdate(npcIconComponent.UiPoolActor.Actor.RootComponent, false, false);
						npcIconComponent.IsSkippingParentTransform = false;
						npcIconComponent.IsTransformSuspended = false;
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoCreateNpcIcon_003Ed__64>(ref val, ref this);
							return;
						}
						goto IL_01d0;
					}
					npcIconComponent.UiPoolActor = null;
					UiActorPool.Instance.RecycleAsync(_003CpoolActor_003E5__2, npcIconComponent.Path);
					result2 = false;
				}
				goto end_IL_000e;
				IL_01d0:
				val.GetResult();
				if (npcIconComponent.IsDestroy)
				{
					npcIconComponent.DestroyHeadView(_003CpoolActor_003E5__2);
					result2 = false;
				}
				else
				{
					npcIconComponent.HeadView.BeforeShowContentCallback = npcIconComponent.ResumeTransformUpdates;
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
				_003CpoolActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpoolActor_003E5__2 = null;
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

	private bool IsTransformSuspended;

	private bool IsCreating;

	private bool IsSkippingParentTransform;

	private float NoContentMillSeconds;

	private const float SUSPEND_DELAY_MILLSECONDS = 300f;

	private const float HEAD_INFO_FORCE_REFRESH_MILLSECONDS = 200f;

	private float HeadInfoRefreshCountdown;

	private bool IsBudgetEnabled = true;

	private bool IsSelfVisibleInner;

	private bool IsNpcVisibleInner = true;

	private Action? NpcIconCreateCallback;

	private bool IsInteractionSpotVisible;

	private GCHandle GameBudgetGCHandle;

	public static bool IsPoolEnabled;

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

	static NpcIconComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsPoolEnabled = true;
	}

	public static void ResetStaticDefaultValue()
	{
		IsPoolEnabled = true;
	}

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
			instance.Warn((ELogModule)173, (ELogAuthor)37, "NpcIconComponent RegisterTick: 重复注册Tick", (ReadOnlySpan<(string, object)>)buffer);
			UnregisterTick();
		}
		if (!GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		TsGameBudgetGroupConfigCache tsHUDTickConfig = GameBudgetAllocatorConfigCreator.Instance.TsHUDTickConfig;
		GameBudgetInterfaceController instance2 = GameBudgetInterfaceController.Instance;
		FName groupName = ((TsGameBudgetGroupConfig)tsHUDTickConfig).GroupName;
		ESignificanceGroup significanceGroup = ((TsGameBudgetGroupConfig)tsHUDTickConfig).SignificanceGroup;
		UPrimitiveComponent? attachToMeshComponent = Data.GetAttachToMeshComponent();
		GameBudgetManagedTokenInternal = instance2.RegisterTick(groupName, significanceGroup, (IGameBudgetManagedObject)(object)this, ((attachToMeshComponent != null) ? ((UActorComponent)attachToMeshComponent).GetOwner() : null) ?? UiPoolActor?.Actor, true, true, true, true);
		if (GameBudgetManagedTokenInternal != 0)
		{
			UKuroGameBudgetAllocatorCSharpInterface.UpdatePerformanceActor(ref ((TsGameBudgetGroupConfig)tsHUDTickConfig).GroupName, GameBudgetManagedTokenInternal.Value, UiPoolActor?.Actor);
		}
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
		IsBudgetEnabled = enable;
		SetRootItemState(enable);
		if (!enable)
		{
			SuspendTransformUpdates();
			return;
		}
		MarkHeadInfoDirty();
		NpcIconComponentView? headView = HeadView;
		if (headView != null && headView.HasVisibleContent())
		{
			ResumeTransformUpdates();
		}
	}

	public void SetInteractionSpotVisible(bool isVisible)
	{
		if (IsInteractionSpotVisible != isVisible)
		{
			MarkHeadInfoDirty();
		}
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
		MarkHeadInfoDirty();
	}

	[AsyncStateMachine(typeof(_003CAddNpcIconAsync_003Ed__62))]
	public UniTask<bool> AddNpcIconAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddNpcIconAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddNpcIconAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateNpcIcon_003Ed__63))]
	protected UniTask<bool> CreateNpcIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateNpcIcon_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateNpcIcon_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoCreateNpcIcon_003Ed__64))]
	private UniTask<bool> DoCreateNpcIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoCreateNpcIcon_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoCreateNpcIcon_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterNpcIconCreateCallback(Action callback)
	{
		NpcIconCreateCallback = callback;
	}

	public void SetCharacterIconLocation()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!IsTransformSuspended)
		{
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
		if (IsDestroy || HeadView == null)
		{
			return;
		}
		if (!IsBudgetEnabled || !Data.CanTick(deltaTime))
		{
			SuspendTransformUpdates();
			return;
		}
		int num;
		if (!isForce)
		{
			num = (IsVisible ? 1 : 0);
			if (num == 0)
			{
				goto IL_0044;
			}
		}
		else
		{
			num = 1;
		}
		TickDialogueText(deltaTime);
		goto IL_0044;
		IL_0044:
		float cameraDistanceSquared = GetCameraDistanceSquared();
		TickHeadInfo(cameraDistanceSquared, deltaTime);
		if (num == 0 || !HeadView.HasVisibleContent())
		{
			NoContentMillSeconds += deltaTime;
			if (NoContentMillSeconds >= 300f)
			{
				SuspendTransformUpdates();
			}
			return;
		}
		NoContentMillSeconds = 0f;
		ResumeTransformUpdates();
		if (!IsTransformSuspended)
		{
			RefreshHeadStateFollow();
			if (IsFollowingHeadState)
			{
				FollowHeadStateHook();
			}
			else
			{
				SetHeadWorldScale3D(cameraDistanceSquared);
			}
			UpdateCharacterIconRotation();
		}
	}

	private float GetCameraDistanceSquared()
	{
		return (float)Vector.DistSquared(CameraModel.Instance.MainModel.CameraLocation, Data.GetSelfLocation());
	}

	private void SetSkipParentTransform(bool skip, bool syncOnRestore = false)
	{
		if (IsSkippingParentTransform != skip)
		{
			UiPoolActor? uiPoolActor = UiPoolActor;
			object obj;
			if (uiPoolActor == null)
			{
				obj = null;
			}
			else
			{
				AActor? actor = uiPoolActor.Actor;
				obj = ((actor != null) ? actor.RootComponent : null);
			}
			USceneComponent val = (USceneComponent)obj;
			if (val != null)
			{
				IsSkippingParentTransform = skip;
				UKuroAttachLibrary.SetSkipParentTransformUpdate(val, skip, syncOnRestore);
				HeadView?.InvalidateRotationCache();
			}
		}
	}

	private void SuspendTransformUpdates()
	{
		if (!IsTransformSuspended && UiPoolActor?.Actor != null)
		{
			IsTransformSuspended = true;
			SetSkipParentTransform(skip: true);
		}
	}

	private void ResumeTransformUpdates()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!IsTransformSuspended || !IsBudgetEnabled || IsDestroy || HeadView == null)
		{
			return;
		}
		UiPoolActor? uiPoolActor = UiPoolActor;
		object obj;
		if (uiPoolActor == null)
		{
			obj = null;
		}
		else
		{
			AActor? actor = uiPoolActor.Actor;
			obj = ((actor != null) ? actor.RootComponent : null);
		}
		if (obj != null)
		{
			IsTransformSuspended = false;
			NoContentMillSeconds = 0f;
			DistanceSquare = -1f;
			MarkHeadInfoDirty();
			IsFollowingHeadState = Data.TryGetHeadStateFollowData(HeadStateFollowData);
			if (IsFollowingHeadState)
			{
				HeadView.InitItemLocation(HeadStateFollowData.Location.ToUeVector(false), 60.0);
				HeadView.SetHeadWorldScale3D(HeadStateFollowData.Scale, force: true);
			}
			else
			{
				SetSkipParentTransform(skip: false, syncOnRestore: true);
				SetCharacterIconLocation();
				HeadView.SetHeadWorldScale3D(NpcIconConfig.Instance.GetHeadStateScaleValue(GetCameraDistanceSquared()), force: true);
			}
			HeadView.SetDialogWorldScale3D(Data.GetDialogWorldScale3D());
			UpdateCharacterIconRotation();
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
		SetSkipParentTransform(IsFollowingHeadState);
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

	private void UpdateCharacterIconRotation()
	{
		if (HeadView != null)
		{
			Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
			HeadView.UpdateRotation(cameraRotator.Yaw, cameraRotator.Pitch, IsSkippingParentTransform);
		}
	}

	private void TickHeadItem(float cameraDistanceSquare)
	{
		bool headItemState = Data.IsInHeadItemShowRange(cameraDistanceSquare, MaxShowRangeDisSquared, NpcIconConfig.Instance.NpcIconHeadInfoLimitMinDistanceSquared) && !IsInteractionSpotVisible;
		SetHeadItemState(headItemState);
		TickQuestTrackCellState();
		if (RemoveMillSeconds > 0f && (DistanceSquare < (float)NpcIconConfig.Instance.NpcIconHeadInfoLimitMinDistanceSquared || (double)DistanceSquare > MaxShowRangeDisSquared))
		{
			HideDialogueText();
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
				PendingShowHeadInfoName = false;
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

	private void TickHeadInfo(float cameraDistanceSquare, float deltaTime)
	{
		HeadInfoRefreshCountdown -= deltaTime;
		if (!MathUtils.Instance.IsNearlyEqual((double)DistanceSquare, (double)cameraDistanceSquare, (double?)null) || !(HeadInfoRefreshCountdown > 0f))
		{
			HeadInfoRefreshCountdown = 200f;
			DistanceSquare = cameraDistanceSquare;
			TickHeadItem(cameraDistanceSquare);
			TickHeadItemName(cameraDistanceSquare);
			TickHeadQuestInfo(cameraDistanceSquare);
		}
	}

	public void MarkHeadInfoDirty()
	{
		HeadInfoRefreshCountdown = 0f;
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
		PendingShowHeadInfoName = false;
		SetSkipParentTransform(skip: false);
		IsTransformSuspended = false;
		if (IsCreating)
		{
			UnregisterTick();
			return;
		}
		UiPoolActor uiPoolActor = UiPoolActor;
		UiPoolActor = null;
		Data = null;
		if (uiPoolActor != null)
		{
			AActor? actor = uiPoolActor.Actor;
			if (actor != null)
			{
				actor.DetachRootComponentFromParent(true);
			}
		}
		DestroyHeadView(uiPoolActor);
		UnregisterTick();
	}

	private void DestroyHeadView(UiPoolActor? poolActor)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		string path = Path;
		NpcIconComponentView headView = HeadView;
		HeadView = null;
		if (headView != null)
		{
			UiModel.Instance.RemoveNpcIconViewUnit(headView);
			bool flag = (headView.KeepActorOnDestroy = IsPoolEnabled && poolActor != null);
			headView.Destroy();
			if (flag)
			{
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(headView.DeadPromise.Promise, (Action)(() =>
				{
					UiActorPool.Instance.RecycleAsync(poolActor, path);
				})));
			}
		}
		else if (poolActor != null)
		{
			UiActorPool.Instance.RecycleAsync(poolActor, path);
		}
	}
}
