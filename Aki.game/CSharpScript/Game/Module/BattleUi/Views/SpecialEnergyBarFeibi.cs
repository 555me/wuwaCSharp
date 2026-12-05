using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarFeibi : SpecialEnergyBarBase
{
	private enum EChildType
	{
		BlueItem,
		YellowItem,
		SlotBarItemBlue,
		SlotBarItemYellow,
		BarTextureBlue,
		BarTextureYellow,
		CoreBlue,
		CoreYellow,
		BgBlueItem,
		BgYellowItem,
		NormalItem,
		BarTextureNormal,
		KeyItem,
		AnimAwakeIn,
		AnimAwakeOut,
		AnimBurst
	}

	private enum EState
	{
		Normal,
		Yellow,
		Blue
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFeibi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFeibi specialEnergyBarFeibi = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0132;
					}
					specialEnergyBarFeibi.BarItemYellow = new SpecialEnergyBarFeibiSlot();
					specialEnergyBarFeibi.BarItemYellow.InitData(specialEnergyBarFeibi.RoleData, specialEnergyBarFeibi.YellowConfig);
					val2 = specialEnergyBarFeibi.BarItemYellow.InitByActorAsync(((UActorComponent)specialEnergyBarFeibi.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__14>(ref val, ref this);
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
				specialEnergyBarFeibi.BarItemBlue = new SpecialEnergyBarFeibiSlot();
				specialEnergyBarFeibi.BarItemBlue.InitData(specialEnergyBarFeibi.RoleData, specialEnergyBarFeibi.BlueConfig);
				val2 = specialEnergyBarFeibi.BarItemBlue.InitByActorAsync(((UActorComponent)specialEnergyBarFeibi.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0132;
				IL_0132:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFeibi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFeibi specialEnergyBarFeibi = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarFeibi.InitBarItem(),
						specialEnergyBarFeibi.InitKeyItem(specialEnergyBarFeibi.GetItem(12))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private const int YELLOW_CONFIG_ID = 150602;

	private const int BLUE_CONFIG_ID = 150603;

	private SpecialEnergyBarInfo? YellowConfig;

	private SpecialEnergyBarInfo? BlueConfig;

	private SpecialEnergyBarFeibiSlot? BarItemYellow;

	private SpecialEnergyBarFeibiSlot? BarItemBlue;

	private EState CurState;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		YellowConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(150602);
		BlueConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(150603);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1FeibiMd10011.逻辑.延奏标识1"], OnTagChange);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1FeibiMd10011.逻辑.延奏标识2"], OnTagChange);
	}

	private void OnTagChange(int tagId, bool tagExist)
	{
		RefreshState();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__14))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(13);
		InitTweenAnim(14);
		RefreshState(isStart: true);
		RefreshBarPercent(isStart: true);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		switch (CurState)
		{
		case EState.Normal:
		{
			UUITexture? texture2 = GetTexture(11);
			if (texture2 != null)
			{
				texture2.SetFillAmount(curPercent);
			}
			RefreshKeyEnable(isStart);
			break;
		}
		case EState.Yellow:
		{
			UUITexture? texture3 = GetTexture(5);
			if (texture3 != null)
			{
				texture3.SetFillAmount(curPercent);
			}
			break;
		}
		case EState.Blue:
		{
			UUITexture? texture = GetTexture(4);
			if (texture != null)
			{
				texture.SetFillAmount(curPercent);
			}
			break;
		}
		}
	}

	protected override void OnKeyEnableChanged()
	{
		RefreshKeyEnable();
	}

	private void RefreshKeyEnable(bool isStart = false)
	{
		bool keyEnable = GetKeyEnable();
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	private void RefreshState(bool isStart = false)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1FeibiMd10011.逻辑.延奏标识1"]))
		{
			SetState(EState.Yellow, isStart);
		}
		else
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1FeibiMd10011.逻辑.延奏标识2"]))
			{
				SetState(EState.Blue, isStart);
			}
			else
			{
				SetState(EState.Normal, isStart);
			}
		}
		if (!isStart)
		{
			RefreshBarPercent();
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		CurState = state;
		switch (CurState)
		{
		case EState.Normal:
		{
			UUIItem? item5 = GetItem(10);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(1);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			UUIItem? item7 = GetItem(0);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(12);
			if (item8 != null)
			{
				item8.SetUIActive(true);
			}
			if (!isStart)
			{
				StopTweenAnim(13);
				PlayTweenAnim(14);
			}
			break;
		}
		case EState.Yellow:
		{
			UUIItem? item9 = GetItem(10);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
			UUIItem? item10 = GetItem(1);
			if (item10 != null)
			{
				item10.SetUIActive(true);
			}
			UUIItem? item11 = GetItem(0);
			if (item11 != null)
			{
				item11.SetUIActive(false);
			}
			UUIItem? item12 = GetItem(12);
			if (item12 != null)
			{
				item12.SetUIActive(false);
			}
			if (!isStart)
			{
				StopTweenAnim(14);
				PlayTweenAnim(13);
			}
			break;
		}
		case EState.Blue:
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(0);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(12);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			if (!isStart)
			{
				StopTweenAnim(14);
				PlayTweenAnim(13);
			}
			break;
		}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemYellow?.Tick(delta);
		BarItemBlue?.Tick(delta);
	}
}
