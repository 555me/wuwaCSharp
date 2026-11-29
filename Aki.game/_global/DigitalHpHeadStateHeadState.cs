using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DigitalHpHeadStateHeadState : UiPanelBase, IPanelTickInterface
{
	private static class EComponentDefine
	{
		public const int Self = 0;

		public const int SpriteShieldBar = 1;

		public const int ArtTextHpNum = 2;

		public const int ShieldBarLine = 3;

		public const int ShieldBarDivider = 4;

		public const int ShieldRootItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DigitalHpHeadStateHeadState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DigitalHpHeadStateHeadState digitalHpHeadStateHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = digitalHpHeadStateHeadState.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DigitalHpHeadStateHeadState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DigitalHpHeadStateHeadState digitalHpHeadStateHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)digitalHpHeadStateHeadState).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				digitalHpHeadStateHeadState.HpText = digitalHpHeadStateHeadState.GetArtText(2);
				digitalHpHeadStateHeadState.ShieldBarLine = digitalHpHeadStateHeadState.GetItem(3);
				digitalHpHeadStateHeadState.ShieldBar = digitalHpHeadStateHeadState.GetSprite(1);
				digitalHpHeadStateHeadState.ShieldBarDivider = digitalHpHeadStateHeadState.GetSprite(4);
				digitalHpHeadStateHeadState.RefreshHeadStateRotation();
				UUIArtText? hpText = digitalHpHeadStateHeadState.HpText;
				if (hpText != null)
				{
					hpText.SetText(MotorcycleUtil.CompactNumberFormat(digitalHpHeadStateHeadState.Hp));
				}
				if (digitalHpHeadStateHeadState.DamageAbsorption > 0)
				{
					digitalHpHeadStateHeadState.GetItem(5).SetUIActive(true);
					digitalHpHeadStateHeadState.InitShieldBarDivider();
					UUISprite? shieldBar = digitalHpHeadStateHeadState.ShieldBar;
					if (shieldBar != null)
					{
						shieldBar.SetFillAmount(Math.Min((float)digitalHpHeadStateHeadState.DamageAbsorption / (float)digitalHpHeadStateHeadState.MaxDamageAbsorptionCount, 1f));
					}
				}
				else
				{
					digitalHpHeadStateHeadState.GetItem(5).SetUIActive(false);
				}
				digitalHpHeadStateHeadState.DigitScroll.Init(digitalHpHeadStateHeadState.Hp, digitalHpHeadStateHeadState.Hp, 500f);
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

	private const int DAMAGEABSORPTION_PERCELL = 5;

	private const int MIN_CELL_COUNT = 1;

	private const int SCROLL_DURATION = 500;

	private const float DEFAULT_SCALE = 2.5f;

	private int Hp = -1;

	private int DamageAbsorption = -1;

	protected UUIArtText? HpText;

	protected UUIItem? ShieldBarLine;

	protected UUISprite? ShieldBar;

	protected UUISprite? ShieldBarDivider;

	protected int DividerCount;

	protected int MaxDamageAbsorptionCount;

	protected LevelSequencePlayer? SequencePlayer;

	private readonly DigitScroll DigitScroll = new DigitScroll();

	protected virtual string GetResourceId()
	{
		return "UiItem_BattleHpMonster";
	}

	public void CreateHeadStateView(USceneComponent parentComponent, FKSC_HeadHpContext headInfo)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = GetResourceId();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		double a = headInfo.Shield / 5;
		DividerCount = Math.Max(1, (int)Math.Ceiling(a));
		MaxDamageAbsorptionCount = DividerCount * 5;
		Hp = headInfo.CurHp;
		DamageAbsorption = headInfo.Shield;
		UniTaskExtensions.Forget(CreateThenShowByPathAsync(resourcePath, (UUIItem)parentComponent));
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(RootItem);
		RootItem.SetUIItemScale(new FVector(2.5f, 2.5f, 2.5f));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__21))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		UiManager.Instance.RemoveTickView(this);
	}

	protected void InitShieldBarDivider()
	{
		if (ShieldBarDivider != null && DividerCount > 1)
		{
			float width = ((UUIItem)ShieldBarDivider).GetWidth();
			float num = width * 0.5f;
			UUIItem item = GetItem(3);
			float num2 = (item.GetWidth() - width) / (float)DividerCount;
			for (int i = 1; i < DividerCount; i++)
			{
				num += num2;
				LguiUtil.Instance.CopyItem((UUIItem)(object)ShieldBarDivider, (USceneComponent?)(object)item).SetAnchorOffsetX(num);
			}
		}
	}

	public void UpdateByHeadInfo(FKSC_HeadHpContext headInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateHeadStateLocation(headInfo.Location);
		UpdateHpText(headInfo.CurHp);
		UpdateShieldBar(headInfo.Shield);
	}

	protected void UpdateHpText(float newHp)
	{
		float num = DigitScroll.SetTarget(newHp);
		if (num != 0f)
		{
			UiManager.Instance.AddTickView(this);
		}
		if (num < 0f)
		{
			SequencePlayer.PlaySequencePurely("Hit");
		}
	}

	protected void UpdateShieldBar(float newShield)
	{
		if (DamageAbsorption != (int)newShield)
		{
			DamageAbsorption = (int)newShield;
			UUISprite? shieldBar = ShieldBar;
			if (shieldBar != null)
			{
				shieldBar.SetFillAmount(Math.Min(newShield / (float)MaxDamageAbsorptionCount, 1f));
			}
			if (newShield <= 0f)
			{
				GetItem(5).SetUIActive(false);
			}
		}
	}

	private void UpdateHeadStateLocation(FVectorDouble location)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.FromUeVector(ref location);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeLocation(commonTempVector.ToUeVectorOld());
		}
	}

	protected void RefreshHeadStateRotation()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
		commonTempRotator.Yaw = cameraRotator.Yaw + 90f;
		commonTempRotator.Roll = cameraRotator.Pitch - 90f;
		commonTempRotator.Pitch = 0f;
		UUIItem? rootItem = RootItem;
		FRotator val = commonTempRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}

	public void Tick(float delta)
	{
		if (!DigitScroll.IsFinished())
		{
			float num = DigitScroll.Tick(delta);
			UUIArtText? hpText = HpText;
			if (hpText != null)
			{
				hpText.SetText(MotorcycleUtil.CompactNumberFormat((float)Math.Floor(num)));
			}
		}
		else
		{
			UiManager.Instance.RemoveTickView(this);
		}
	}

	public void AfterTick(float delta)
	{
	}
}
