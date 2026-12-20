using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayRoleView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateFxView_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayRoleView dropCatchGameplayRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dropCatchGameplayRoleView.FxView = new DropCatchGameplayRoleFxView();
					UniTask val = dropCatchGameplayRoleView.FxView.CreateThenShowByResourceIdAsync(EDropCatchResourceId.RoleFx.ToEnumString(), dropCatchGameplayRoleView.GetItem(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFxView_003Ed__17>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayRoleView dropCatchGameplayRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dropCatchGameplayRoleView.RefreshSpine();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CRefreshSpine_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayRoleView dropCatchGameplayRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0189;
				}
				if (dropCatchGameplayRoleView.OpenParam != null)
				{
					IDropCatchGameplayRoleViewParams dropCatchGameplayRoleViewParams = dropCatchGameplayRoleView.OpenParam as IDropCatchGameplayRoleViewParams;
					Nullable dropCatchRoleById = DropCatchConfig.Instance.GetDropCatchRoleById(dropCatchGameplayRoleViewParams.RoleId);
					if (dropCatchRoleById.HasValue)
					{
						DropCatchRole value = dropCatchRoleById.Value;
						float[] roleSizeBias = value.RoleSizeBiasNew();
						value = dropCatchRoleById.Value;
						float item = value.RoleSize(0);
						value = dropCatchRoleById.Value;
						Tuple<float, float> roleSize = new Tuple<float, float>(item, value.RoleSize(1));
						value = dropCatchRoleById.Value;
						float[] bowlSizeBias = value.BowlSizeBiasNew();
						value = dropCatchRoleById.Value;
						float item2 = value.BowlSize(0);
						value = dropCatchRoleById.Value;
						dropCatchGameplayRoleView.UpdateDebugSize(roleSizeBias, roleSize, bowlSizeBias, new Tuple<float, float>(item2, value.BowlSize(1)));
						value = dropCatchRoleById.Value;
						dropCatchGameplayRoleView.BowlSpineScaleX = value.BowlSpineScaleX;
						value = dropCatchRoleById.Value;
						string spineAtlasPath = value.SpineAtlasPath;
						value = dropCatchRoleById.Value;
						UniTask val2 = dropCatchGameplayRoleView.SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, dropCatchGameplayRoleView.GetSpine(0));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSpine_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_0189;
					}
					Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "RoleConfig not found", new ReadOnlySpan<(string, object)>(("RoleId", (object)dropCatchGameplayRoleViewParams.RoleId)));
				}
				goto end_IL_000e;
				IL_0189:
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

	private readonly int ROLE_FX_OFFSET = 12;

	private readonly Dictionary<EDropCatchRoleAnimState, EDropCatchRoleAnimState> StateToAnimName = new Dictionary<EDropCatchRoleAnimState, EDropCatchRoleAnimState>
	{
		{
			EDropCatchRoleAnimState.IdleBowlLeft,
			EDropCatchRoleAnimState.IdleLeft
		},
		{
			EDropCatchRoleAnimState.IdleLeft,
			EDropCatchRoleAnimState.IdleLeft
		},
		{
			EDropCatchRoleAnimState.IdleBowlRight,
			EDropCatchRoleAnimState.IdleRight
		},
		{
			EDropCatchRoleAnimState.IdleRight,
			EDropCatchRoleAnimState.IdleRight
		},
		{
			EDropCatchRoleAnimState.WalkBowlLeft,
			EDropCatchRoleAnimState.WalkLeft
		},
		{
			EDropCatchRoleAnimState.WalkLeft,
			EDropCatchRoleAnimState.WalkLeft
		},
		{
			EDropCatchRoleAnimState.WalkBowlRight,
			EDropCatchRoleAnimState.WalkRight
		},
		{
			EDropCatchRoleAnimState.WalkRight,
			EDropCatchRoleAnimState.WalkRight
		}
	};

	private readonly Dictionary<EDropCatchRoleAnimState, EMorningSpecialAnimState> StateToMorningSpecialAnimName = new Dictionary<EDropCatchRoleAnimState, EMorningSpecialAnimState>
	{
		{
			EDropCatchRoleAnimState.IdleBowlLeft,
			EMorningSpecialAnimState.IdleNothingLeft
		},
		{
			EDropCatchRoleAnimState.IdleLeft,
			EMorningSpecialAnimState.IdleNothingLeft
		},
		{
			EDropCatchRoleAnimState.IdleBowlRight,
			EMorningSpecialAnimState.IdleNothingRight
		},
		{
			EDropCatchRoleAnimState.IdleRight,
			EMorningSpecialAnimState.IdleNothingRight
		},
		{
			EDropCatchRoleAnimState.WalkBowlLeft,
			EMorningSpecialAnimState.WalkNothingLeft
		},
		{
			EDropCatchRoleAnimState.WalkLeft,
			EMorningSpecialAnimState.WalkNothingLeft
		},
		{
			EDropCatchRoleAnimState.WalkBowlRight,
			EMorningSpecialAnimState.WalkNothingRight
		},
		{
			EDropCatchRoleAnimState.WalkRight,
			EMorningSpecialAnimState.WalkNothingRight
		}
	};

	private readonly HashSet<EDropCatchRoleAnimState> BowlStates = new HashSet<EDropCatchRoleAnimState>
	{
		EDropCatchRoleAnimState.IdleBowlLeft,
		EDropCatchRoleAnimState.IdleBowlRight,
		EDropCatchRoleAnimState.WalkBowlLeft,
		EDropCatchRoleAnimState.WalkBowlRight
	};

	private readonly HashSet<EDropCatchRoleAnimState> LeftStates = new HashSet<EDropCatchRoleAnimState>
	{
		EDropCatchRoleAnimState.IdleLeft,
		EDropCatchRoleAnimState.IdleBowlLeft,
		EDropCatchRoleAnimState.WalkLeft,
		EDropCatchRoleAnimState.WalkBowlLeft
	};

	private DropCatchGameplayRoleFxView? FxView;

	public Action<double>? PosChangeCallback;

	private float BowlSpineScaleX;

	private readonly Vector Scale = Vector.Create(0.0, 0.32199999690055847, 0.32199999690055847);

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(USpineSkeletonAnimationComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(USpineSkeletonAnimationComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	private void UpdateBowlScaleX(float scaleX)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Scale.X = scaleX;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIItemScale(Scale.ToUeVectorOld());
		}
	}

	public void UpdateRolePos(Vector2D pos)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAnchorOffset(pos.ToUeVector2D(false));
		PosChangeCallback?.Invoke(pos.X);
	}

	public void PlayAnimation(EDropCatchRoleAnimState state)
	{
		string text = StateToAnimName[state].ToEnumString();
		if ((OpenParam as IDropCatchGameplayRoleViewParams).RoleId == 3)
		{
			text = StateToMorningSpecialAnimName[state].ToEnumString();
		}
		USpineSkeletonAnimationComponent? spine = GetSpine(0);
		if (spine != null)
		{
			spine.SetAnimation(0, text, true);
		}
		if (BowlStates.Contains(state))
		{
			USpineSkeletonAnimationComponent? spine2 = GetSpine(3);
			if (spine2 != null)
			{
				spine2.SetAnimation(0, state.ToEnumString(), true);
			}
			UpdateBowlScaleX(BowlSpineScaleX);
		}
		else
		{
			UpdateBowlScaleX(0f);
		}
		UpdateFxOffset(state);
	}

	public DropCatchGameplayRoleFxView? GetFxView()
	{
		return FxView;
	}

	[AsyncStateMachine(typeof(_003CCreateFxView_003Ed__17))]
	public UniTask CreateFxView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFxView_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFxView_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSpine_003Ed__18))]
	public UniTask RefreshSpine()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpine_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpine_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateFxOffset(EDropCatchRoleAnimState state)
	{
		if (LeftStates.Contains(state))
		{
			DropCatchGameplayRoleFxView? fxView = FxView;
			if (fxView != null)
			{
				fxView.GetRootItem().SetAnchorOffsetX((float)ROLE_FX_OFFSET);
			}
		}
		else
		{
			DropCatchGameplayRoleFxView? fxView2 = FxView;
			if (fxView2 != null)
			{
				fxView2.GetRootItem().SetAnchorOffsetX((float)(-ROLE_FX_OFFSET));
			}
		}
	}

	public void SetChangeColor(bool useChangeColor, string hexColor, float? duration = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		FColor color = FColor.FromHex(hexColor);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			bool flag = useChangeColor;
			Nullable val = color;
			item.SetChangeColor(flag, ref val);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			bool flag2 = useChangeColor;
			Nullable val = color;
			item2.SetChangeColor(flag2, ref val);
		}
		ClearTimer();
		if (!duration.HasValue)
		{
			return;
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				bool flag3 = !useChangeColor;
				Nullable val2 = color;
				item3.SetChangeColor(flag3, ref val2);
			}
			UUIItem? item4 = GetItem(4);
			if (item4 != null)
			{
				bool flag4 = !useChangeColor;
				Nullable val2 = color;
				item4.SetChangeColor(flag4, ref val2);
			}
		}), duration.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
		}
		TimerHandle = null;
	}

	protected override void OnBeforeHide()
	{
		FxView?.ResetView();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}

	private void UpdateDebugSize(float[] roleSizeBias, Tuple<float, float> roleSize, float[] bowlSizeBias, Tuple<float, float> bowlSize)
	{
		if (!DropCatchGameplayController.Instance.EnableDebug)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetAnchorOffsetX(roleSizeBias[0]);
		}
		UUIItem? item6 = GetItem(5);
		if (item6 != null)
		{
			item6.SetAnchorOffsetY(roleSizeBias[1]);
		}
		UUIItem? item7 = GetItem(5);
		if (item7 != null)
		{
			item7.SetWidth(roleSize.Item1);
		}
		UUIItem? item8 = GetItem(5);
		if (item8 != null)
		{
			item8.SetHeight(roleSize.Item2);
		}
		UUIItem? item9 = GetItem(6);
		if (item9 != null)
		{
			item9.SetAnchorOffsetX(bowlSizeBias[0]);
		}
		UUIItem? item10 = GetItem(6);
		if (item10 != null)
		{
			item10.SetAnchorOffsetY(bowlSizeBias[1]);
		}
		UUIItem? item11 = GetItem(6);
		if (item11 != null)
		{
			item11.SetWidth(bowlSize.Item1);
		}
		UUIItem? item12 = GetItem(6);
		if (item12 != null)
		{
			item12.SetHeight(bowlSize.Item2);
		}
	}
}
