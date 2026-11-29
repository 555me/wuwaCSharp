using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameWeatherViewComponent : DiceGameEntityViewComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayExplicitAnimAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameWeatherViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public string motion;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameWeatherViewComponent diceGameWeatherViewComponent = _003C_003E4__this;
			try
			{
				float playbackSpeed = default;
				if (num != 0)
				{
					playbackSpeed = DiceGameMatchModel.Instance.PlaybackSpeed;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGameWeatherViewComponent.CheckViewValid(cancellationToken);
						_ = diceGameWeatherViewComponent.Panel;
						Func<string, float, UniTask>? playMotion = diceGameWeatherViewComponent.PlayMotion;
						_003Cversion_003E5__2 = diceGameWeatherViewComponent.ViewBindingVersion;
						UniTask val = playMotion(motion, playbackSpeed);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayExplicitAnimAsync_003Ed__12>(ref val2, ref this);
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
					diceGameWeatherViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity animation failed Operation={"Weather/" + motion} View={diceGameWeatherViewComponent.GetType().Name} Entity={diceGameWeatherViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGameWeatherViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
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

	private UiPanelBase? Panel;

	private UUIItem? AnimPerformItem;

	private Func<string, float, UniTask>? PlayMotion;

	private Action<bool>? SetPreActivationMotion;

	private bool PreActivated;

	public override Type[] Dependencies => new Type[1] { typeof(DiceGameWeatherDataComponent) };

	internal void Bind(UiPanelBase panel, UUIItem? animPerformItem, Func<string, float, UniTask> playMotion, Action<bool> setPreActivation)
	{
		if (Panel != panel || AnimPerformItem != animPerformItem)
		{
			SetPreActivation(active: false);
			InvalidateViewBinding();
			Panel = panel;
			AnimPerformItem = animPerformItem;
			PlayMotion = playMotion;
			SetPreActivationMotion = setPreActivation;
		}
	}

	internal override bool IsViewValid()
	{
		if (Panel != null && !Panel.IsDestroyOrDestroying)
		{
			return PlayMotion != null;
		}
		return false;
	}

	internal void UnbindFrom(UiPanelBase panel)
	{
		if (Panel == panel)
		{
			Unbind();
		}
	}

	internal override void Unbind()
	{
		SetPreActivation(active: false);
		InvalidateViewBinding();
		Panel = null;
		AnimPerformItem = null;
		PlayMotion = null;
		SetPreActivationMotion = null;
	}

	protected override FVector2D GetAnimPerformPositionInternal()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIItem animPerformItem = AnimPerformItem;
		if (animPerformItem == null || !((UnrealObject)animPerformItem).IsValid())
		{
			throw new InvalidOperationException("Weather animation anchor is unavailable.");
		}
		return DiceGameUtil.ConvertItemToCanvasPosition(animPerformItem, UiLayer.Instance.UiRootItem);
	}

	[AsyncStateMachine(typeof(_003CPlayExplicitAnimAsync_003Ed__12))]
	internal UniTask PlayExplicitAnimAsync(string motion, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayExplicitAnimAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.motion = motion;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayExplicitAnimAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal override void SetPreActivation(bool active)
	{
		if (PreActivated != active)
		{
			PreActivated = active;
			SetPreActivationMotion?.Invoke(active);
		}
	}

	internal override UniTask PlayActivateAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlayExplicitAnimAsync("WeatherActivate", cancellationToken);
	}

	internal override void RefreshData()
	{
		if (Panel is DiceGameWeatherItem { IsDestroyOrDestroying: false } diceGameWeatherItem)
		{
			diceGameWeatherItem.RefreshWeatherIcon();
		}
		RefreshCounter();
	}

	internal void RefreshCounter()
	{
		if (Panel is DiceGameWeatherItem { IsDestroyOrDestroying: false } diceGameWeatherItem)
		{
			diceGameWeatherItem.RefreshCounter();
		}
		else
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] weather counter panel missing Entity={OwnerEntity.GetComponent<DiceGameWeatherDataComponent>()?.IncId}", default(ReadOnlySpan<(string, object)>));
		}
		DiceGameWeatherDataComponent component = OwnerEntity.GetComponent<DiceGameWeatherDataComponent>();
		if (component != null)
		{
			DiceGameBattlePopups.RefreshWeatherPopup(component);
		}
	}
}
