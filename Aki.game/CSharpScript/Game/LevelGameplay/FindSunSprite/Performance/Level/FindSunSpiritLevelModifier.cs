using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.Level;

public class FindSunSpiritLevelModifier
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritLevelModifier _003C_003E4__this;

		public string levelPrefabPath;

		public Vector location;

		public Rotator rotation;

		public bool isSelected;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritLevelModifier findSunSpiritLevelModifier = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				FindSunSpiritLevelModifier findSunSpiritLevelModifier2 = _003C_003E4__this;
				findSunSpiritLevelModifier.PrefabPath = levelPrefabPath;
				findSunSpiritLevelModifier.Location.DeepCopy(location);
				findSunSpiritLevelModifier.Rotation.DeepCopy(rotation);
				findSunSpiritLevelModifier.CurrentState = (isSelected ? EModifierStateType.Selected : EModifierStateType.Common);
				TimerHandle? triggerHandle = findSunSpiritLevelModifier.TriggerHandle;
				if (triggerHandle != null)
				{
					triggerHandle.Remove();
				}
				findSunSpiritLevelModifier.TriggerHandle = null;
				if (findSunSpiritLevelModifier.LevelHandleId <= 0)
				{
					CustomPromise<object?> promise = new CustomPromise<object>();
					findSunSpiritLevelModifier.LevelHandleId = SceneInteractionManager.Get().CreateSceneInteractionLevel(findSunSpiritLevelModifier.PrefabPath, (EKuroSceneInteractionState)0, findSunSpiritLevelModifier.Location.ToUeVector(false), findSunSpiritLevelModifier.Rotation.ToUeRotator(), () =>
					{
						//IL_002d: Unknown result type (might be due to invalid IL or missing references)
						promise.SetResult((object)null);
						SceneInteractionManager.Get().SwitchSceneInteractionToState(findSunSpiritLevelModifier2.LevelHandleId, findSunSpiritLevelModifier2.GetLevelState(findSunSpiritLevelModifier2.CurrentState), needTransition: false, force: false);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CRefreshAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				AActor sceneInteractionMainActor = SceneInteractionManager.Get().GetSceneInteractionMainActor(findSunSpiritLevelModifier.LevelHandleId);
				if (sceneInteractionMainActor != null && ((UnrealObject)sceneInteractionMainActor).IsValid())
				{
					sceneInteractionMainActor.D_K2_SetActorLocationAndRotation(findSunSpiritLevelModifier.Location.ToUeVector(false), findSunSpiritLevelModifier.Rotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
				}
				goto end_IL_000e;
				IL_017a:
				val.GetResult();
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

	private string PrefabPath = "";

	private int LevelHandleId;

	private readonly Vector Location = Vector.Create();

	private readonly Rotator Rotation = Rotator.Create();

	private EModifierStateType CurrentState;

	private EModifierStateType? LastStateCache;

	private TimerHandle? TriggerHandle;

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public UniTask RefreshAsync(string levelPrefabPath, bool isSelected, Vector location, Rotator rotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelPrefabPath = levelPrefabPath;
		obj.isSelected = isSelected;
		obj.location = location;
		obj.rotation = rotation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		TimerHandle? triggerHandle = TriggerHandle;
		if (triggerHandle != null)
		{
			triggerHandle.Remove();
		}
		TriggerHandle = null;
		SceneInteractionManager.Get().DestroySceneInteraction(LevelHandleId);
	}

	public void ResetState(bool isSelected)
	{
		TimerHandle? triggerHandle = TriggerHandle;
		if (triggerHandle != null)
		{
			triggerHandle.Remove();
		}
		TriggerHandle = null;
		UpdateState(isSelected ? EModifierStateType.Selected : EModifierStateType.Common);
	}

	public void UpdateSelect(bool isSelected)
	{
		EModifierStateType eModifierStateType = (isSelected ? EModifierStateType.Selected : EModifierStateType.Common);
		if (CurrentState == EModifierStateType.Trigger)
		{
			LastStateCache = eModifierStateType;
		}
		else
		{
			UpdateState(eModifierStateType);
		}
	}

	public void Trigger(int duration)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (CurrentState == EModifierStateType.Trigger)
		{
			return;
		}
		UpdateState(EModifierStateType.Trigger);
		TriggerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TriggerHandle = null;
			if (LastStateCache.HasValue)
			{
				UpdateState(LastStateCache.Value);
				LastStateCache = null;
			}
			else
			{
				UpdateState(EModifierStateType.Selected);
			}
		}), (float)duration, (Stat)null, (string)null, true, 1f);
	}

	private void UpdateState(EModifierStateType type)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CurrentState = type;
		SceneInteractionManager.Get().SwitchSceneInteractionToState(LevelHandleId, GetLevelState(type), needTransition: false, force: false);
	}

	private EKuroSceneInteractionState GetLevelState(EModifierStateType type)
	{
		return type switch
		{
			EModifierStateType.Common => (EKuroSceneInteractionState)0, 
			EModifierStateType.Selected => (EKuroSceneInteractionState)1, 
			EModifierStateType.Trigger => (EKuroSceneInteractionState)2, 
			_ => (EKuroSceneInteractionState)0, 
		};
	}
}
