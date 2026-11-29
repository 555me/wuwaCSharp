using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleViewViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleActor_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleViewViewModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleViewViewModel roleViewViewModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				}
				if (!roleViewViewModel.IsNeedLoadRole)
				{
					roleViewViewModel.TsUiSceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
					int roleId = roleViewViewModel.RoleId;
					RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
					if (roleDataById != null)
					{
						int roleSkinId = roleDataById.GetRoleSkinId();
						UiRoleDataComponent component = roleViewViewModel.TsUiSceneRoleActor.Model.GetComponent<UiRoleDataComponent>();
						if (component.RoleConfigId != roleId || component.RoleSkinId != roleSkinId)
						{
							RoleController.Instance.OnSelectedRoleChange(roleId, roleDataById.GetRoleSkinId());
						}
					}
				}
				else if (roleViewViewModel.TsUiSceneRoleActor == null && !roleViewViewModel.IsLoadRole)
				{
					roleViewViewModel.IsLoadRole = true;
					roleViewViewModel.TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
					RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(roleViewViewModel.RoleId);
					UniTask val2 = RoleController.Instance.RefreshUiSceneRoleActorAsync(roleViewViewModel.TsUiSceneRoleActor, roleViewViewModel.RoleId, roleInstanceById.GetRoleSkinId());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleActor_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_013e;
				}
				goto end_IL_000e;
				IL_013e:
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

	public int RoleId;

	public int WeaponIncId;

	public bool IsNeedLoadRole;

	public ERoleViewSource Source;

	public TsUiSceneRoleActor? TsUiSceneRoleActor;

	public RoleStatePlayContext? RoleStatePlayContextOnShow;

	public RoleStatePlayContext? RoleStatePlayContextOnHide;

	public bool NeedShowOnViewPlayingStartSequence;

	public bool NeedHideOnViewPlayingCloseSequence;

	private bool IsLoadRole;

	private int FloorEffect;

	public ERoleFadeCurveDefine FadeInCurveId = ERoleFadeCurveDefine.None;

	public ERoleFadeCurveDefine FadeOutCurveId = ERoleFadeCurveDefine.None;

	public RoleViewViewModel(int roleId, bool isNeedLoadRole, ERoleViewSource source = ERoleViewSource.Normal)
	{
		RoleId = roleId;
		IsNeedLoadRole = isNeedLoadRole;
		Source = source;
	}

	[AsyncStateMachine(typeof(_003CInitRoleActor_003Ed__14))]
	public UniTask InitRoleActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleActor_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleActor_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleLoadScene(Action? callback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(InitRoleActor(), (Action)(() =>
		{
			callback?.Invoke();
		}));
		LoadFloorEffect();
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	public void ShowActor()
	{
		UiSceneManager.Instance.ShowRoleSystemRoleActor();
		if (FadeOutCurveId != ERoleFadeCurveDefine.None)
		{
			UiModelUtil.Instance.ModelFadeOut(TsUiSceneRoleActor.Model, FadeOutCurveId);
		}
		if (RoleStatePlayContextOnShow != null)
		{
			RoleController.Instance.PlayRoleMontage(RoleStatePlayContextOnShow.RoleState, RoleStatePlayContextOnShow.ReLoop, RoleStatePlayContextOnShow.ReLoopFromLoopToStart, RoleStatePlayContextOnShow.WaitLaseStateEnd);
		}
	}

	public void HideActor()
	{
		if (FadeInCurveId != ERoleFadeCurveDefine.None)
		{
			UiModelUtil.Instance.ModelFadeIn(TsUiSceneRoleActor.Model, FadeInCurveId, () =>
			{
				UiSceneManager.Instance.HideRoleSystemRoleActor();
			});
		}
		else
		{
			UiSceneManager.Instance.HideRoleSystemRoleActor();
		}
		if (RoleStatePlayContextOnHide != null)
		{
			RoleController.Instance.PlayRoleMontage(RoleStatePlayContextOnHide.RoleState, RoleStatePlayContextOnHide.ReLoop, RoleStatePlayContextOnHide.ReLoopFromLoopToStart, RoleStatePlayContextOnHide.WaitLaseStateEnd);
		}
	}

	private void LoadFloorEffect()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor actorByTag = UiSceneManager.Instance.GetActorByTag("RoleFloorCase");
		if (actorByTag != null)
		{
			FloorEffect = EffectUtil.SpawnUiEffect("RoleSystemFloorEffect", "[RoleRootView.LoadFloorEffect]", actorByTag.D_GetTransform(), new EffectContext(null, (UObject?)(object)actorByTag)).GetValueOrDefault();
		}
	}

	public void HandleReleaseScene()
	{
		HideActor();
		if (EffectSystem.Instance.IsValid(FloorEffect))
		{
			EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleRootView.HandleReleaseScene]", immediately: false);
		}
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
		TsUiSceneRoleActor = null;
		UiSceneManager.Instance.ClearUiSequenceFrame();
		IsNeedLoadRole = true;
		IsLoadRole = false;
	}
}
