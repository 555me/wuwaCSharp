using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionTipsView : UiPanelBase
{
	private class EChildType
	{
		public const int AniIn = 0;

		public const int AniOut = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InteractionTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InteractionTipsView interactionTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					interactionTipsView.TweenAnimPlayer.StopTweenAnim(0);
					UniTask val = interactionTipsView.TweenAnimPlayer.PlayTweenAnimAsync(1);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__11>(ref val2, ref this);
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

	private AActor? OwnerActor;

	private Entity? OwnerEntity;

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private readonly Vector Offset = Vector.Create();

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly Vector2D LastScreenPosition = Vector2D.Create();

	private bool IsEnable;

	private int TickId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		TweenAnimPlayer.InitTweenAnim(0, GetItem(0));
		TweenAnimPlayer.InitTweenAnim(1, GetItem(1));
		AddTick();
	}

	protected override void OnBeforeShow()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
		TweenAnimPlayer.StopTweenAnim(1);
		TweenAnimPlayer.PlayTweenAnim(0);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__11))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTick();
	}

	public void SetEnable(bool b)
	{
		IsEnable = b;
		Update();
	}

	private void AddTick()
	{
		TickId = TickSystem.Instance.Add((Action<float>)OnTick, "InteractionTipsView", (ETickingGroup)0, true, 0, true).Id;
	}

	private void RemoveTick()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	private void OnTick(float delta)
	{
		Update();
	}

	private void Update()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerActor == null || !IsEnable)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			return;
		}
		if (OwnerEntity == null || !SceneItemCaptureController.IsVisible(OwnerEntity))
		{
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(false);
			}
			return;
		}
		APlayerController? playerController = Global.PlayerController;
		FTransformDouble val = OwnerActor.D_GetTransform();
		FVectorDouble val2 = Offset.ToUeVector(false);
		FVectorDouble val3 = val.TransformPositionNoScale(ref val2);
		FVector2D val4 = new FVector2D();
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val3, ref val4, false))
		{
			if (RootItem.IsUIActiveSelf())
			{
				RootItem.SetUIActive(false);
			}
			return;
		}
		if (!RootItem.IsUIActiveSelf())
		{
			RootItem.SetUIActive(true);
			TweenAnimPlayer.StopTweenAnim(1);
			TweenAnimPlayer.PlayTweenAnim(0);
		}
		Vector2D screenPosition = ScreenPosition;
		screenPosition.Set((double)val4.X, (double)val4.Y);
		if (!LastScreenPosition.Equals(screenPosition, 0.10000000149011612))
		{
			LastScreenPosition.DeepCopy(screenPosition);
			screenPosition.MultiplyEqual((double)BattleUiModel.Instance.ScreenPositionScale).AdditionEqual(BattleUiModel.Instance.ScreenPositionOffset).MultiplyEqual(Vector2D.Create(1.0, -1.0));
			RootItem.SetAnchorOffset(screenPosition.ToUeVector2D(false));
		}
	}

	public void SetOwnerEntity(Entity? entity)
	{
		OwnerEntity = entity;
		OwnerActor = ((entity == null) ? null : entity.GetComponent<BaseActorComponent>()?.Owner);
	}

	public void SetOffset(Vector offset)
	{
		Offset.DeepCopy(offset);
	}

	public void DestroySelf(Action callback = null)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		Destroy(callback);
	}
}
