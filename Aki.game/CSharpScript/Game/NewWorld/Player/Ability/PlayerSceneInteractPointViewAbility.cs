using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.LevelGamePlay.SceneInteract.View;
using CSharpScript.Game.NewWorld.Player.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Player.Ability;

public class PlayerSceneInteractPointViewAbility : LevelEntityAbilityBase, IStaticVariableResetter
{
	private class SceneInteractPointViewCreateInfo
	{
		public string ResourceId;

		public Func<SceneInteractPointViewBase> CreateView;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryActivateInteractPoint_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayerSceneInteractPointViewAbility _003C_003E4__this;

		public ESceneInteractType interactType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayerSceneInteractPointViewAbility playerSceneInteractPointViewAbility = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				if (playerSceneInteractPointViewAbility.InteractPoint == null)
				{
					SceneInteractPointViewCreateInfo sceneInteractPointViewCreateInfo = interactPointViewCreateInfos.GetValueOrDefault(interactType) ?? interactPointViewCreateInfos[ESceneInteractType.None];
					playerSceneInteractPointViewAbility.CurrentInteractType = interactType;
					playerSceneInteractPointViewAbility.InteractPoint = sceneInteractPointViewCreateInfo.CreateView();
					playerSceneInteractPointViewAbility.InteractPoint.UpdateTargetLocation(playerSceneInteractPointViewAbility.TargetLocation);
					UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
					UniTask val2 = playerSceneInteractPointViewAbility.InteractPoint.CreateThenShowByResourceIdAsync(sceneInteractPointViewCreateInfo.ResourceId, battleViewUnit, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryActivateInteractPoint_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				}
				goto end_IL_000e;
				IL_00e5:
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

	private static Dictionary<ESceneInteractType, SceneInteractPointViewCreateInfo> interactPointViewCreateInfos;

	protected SceneInteractPointViewBase? InteractPoint;

	protected Vector? TargetLocation;

	private ESceneInteractType? CurrentInteractType;

	public override bool NeedTickInternal => true;

	static PlayerSceneInteractPointViewAbility()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PlayerSceneInteractPointViewAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool ShouldActivate(Entity entity)
	{
		return ShouldShowInteractPoint(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !ShouldShowInteractPoint(entity);
	}

	public override void OnActivated(Entity entity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CacheTargetLocation(entity);
		UniTaskExtensions.Forget(TryActivateInteractPoint(GetBestInteractType(entity)));
	}

	public override void OnDeactivated(Entity entity)
	{
		CacheTargetLocation(entity);
		TryDeactivateInteractPoint();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CacheTargetLocation(entity);
		ESceneInteractType bestInteractType = GetBestInteractType(entity);
		if (CurrentInteractType.HasValue && CurrentInteractType != bestInteractType)
		{
			TryDeactivateInteractPoint();
			UniTaskExtensions.Forget(TryActivateInteractPoint(bestInteractType));
		}
		else if (InteractPoint != null && TargetLocation != null)
		{
			InteractPoint.UpdateTargetLocation(TargetLocation);
			InteractPoint.RefreshPosition();
		}
	}

	private bool ShouldShowInteractPoint(Entity entity)
	{
		if (SceneInteractPointManager.Instance.PointSize == 0)
		{
			return false;
		}
		return entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint() != null;
	}

	private ISceneInteractPoint? GetBestInteractPoint(Entity entity)
	{
		return entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint();
	}

	private ESceneInteractType GetBestInteractType(Entity entity)
	{
		return GetBestInteractPoint(entity)?.GetInteractType() ?? ESceneInteractType.None;
	}

	private void CacheTargetLocation(Entity entity)
	{
		TargetLocation = GetBestInteractPoint(entity)?.GetLocation();
	}

	[AsyncStateMachine(typeof(_003CTryActivateInteractPoint_003Ed__16))]
	private UniTask TryActivateInteractPoint(ESceneInteractType interactType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryActivateInteractPoint_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.interactType = interactType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryActivateInteractPoint_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryDeactivateInteractPoint()
	{
		if (InteractPoint != null)
		{
			InteractPoint.Destroy();
			InteractPoint = null;
		}
		CurrentInteractType = null;
	}

	public static void CreateStaticDefaultValue()
	{
		interactPointViewCreateInfos = new Dictionary<ESceneInteractType, SceneInteractPointViewCreateInfo>
		{
			[ESceneInteractType.None] = new SceneInteractPointViewCreateInfo
			{
				ResourceId = "UiItem_Gousuo",
				CreateView = () => new SceneInteractPointView()
			},
			[ESceneInteractType.FoxJumping] = new SceneInteractPointViewCreateInfo
			{
				ResourceId = "UiItem_TrackedMarkJump",
				CreateView = () => new SceneInteractTrackedMarkJumpView()
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		interactPointViewCreateInfos = null;
	}
}
