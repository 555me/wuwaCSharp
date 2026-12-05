using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuoKeKe : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotBarItem,
		GhostItem1,
		GhostItem2,
		GhostItem3,
		GhostEffectItem1,
		GhostEffectItem2,
		GhostEffectItem3,
		AniGhostIn,
		AniGhostOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuoKeKe _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuoKeKe specialEnergyBarLuoKeKe = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLuoKeKe.BarItem = new SpecialEnergyBarSlot();
					specialEnergyBarLuoKeKe.BarItem.InitData(specialEnergyBarLuoKeKe.RoleData, specialEnergyBarLuoKeKe.Config);
					UniTask val = specialEnergyBarLuoKeKe.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarLuoKeKe.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__14>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuoKeKe _003C_003E4__this;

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
			SpecialEnergyBarLuoKeKe specialEnergyBarLuoKeKe = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarLuoKeKe.InitBarItem();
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

	private const int NUM = 3;

	private const double EFFECT_TIME = 1000.0;

	[StaticVariableRuleIgnore]
	private static readonly int[] GhostTags = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1LuokekeMd10011.状态标识.灵感1层"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1LuokekeMd10011.状态标识.灵感2层"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1LuokekeMd10011.状态标识.灵感3层"]
	};

	private SpecialEnergyBarSlot? BarItem;

	private readonly List<UUIItem> GhostItemList = new List<UUIItem>();

	private readonly List<UUIItem> GhostEffectItemList = new List<UUIItem>();

	private bool IsAnyEffectPlaying;

	private double EffectFinishTime;

	private bool IsInGhost;

	private int LastGhostCount;

	private int LastVisibleGhostCount;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	private void UpdateIsGhost()
	{
		IsInGhost = false;
		int[] ghostTags = GhostTags;
		foreach (int tagId in ghostTags)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(tagId))
			{
				IsInGhost = true;
				break;
			}
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		int[] ghostTags = GhostTags;
		foreach (int tagId in ghostTags)
		{
			ListenForTagAddOrRemoveChanged(tagId, OnGhostTagChange);
		}
	}

	private void OnGhostTagChange(int tagId, bool bTagExists)
	{
		if (bTagExists)
		{
			IsInGhost = true;
		}
		else
		{
			UpdateIsGhost();
		}
		RefreshGhostEffectItem();
	}

	protected override void OnStart()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		UpdateIsGhost();
		for (int i = 0; i < 3; i++)
		{
			GhostItemList.Add(GetItem(1 + i));
			GhostEffectItemList.Add(GetItem(4 + i));
			GhostEffectItemList[i].SetUIActive(false);
		}
		RefreshGhostEffectItem(isStart: true);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshGhostEffectItem();
	}

	private void RefreshGhostEffectItem(bool isStart = false)
	{
		int num = (int)Math.Floor(PercentMachine.GetCurPercent() * 3f);
		int num2 = (IsInGhost ? num : 0);
		if (LastVisibleGhostCount != num2)
		{
			if (num2 > LastVisibleGhostCount)
			{
				for (int i = 0; i < 3; i++)
				{
					bool flag = i < num2;
					GhostItemList[i].SetUIActive(flag);
					if (isStart & flag)
					{
						GhostItemList[i].SetAlpha(1f);
					}
				}
				if (!isStart)
				{
					StopTweenAnim(8);
					PlayTweenAnim(7);
				}
			}
			else if (!isStart)
			{
				StopTweenAnim(7);
				PlayTweenAnim(8);
			}
			if (IsInGhost)
			{
				for (int j = 0; j < 3; j++)
				{
					BarItem.SetFullEffectVisible(j, visible: false);
				}
			}
			else
			{
				for (int k = 0; k < 3; k++)
				{
					bool visible = k < num;
					BarItem.SetFullEffectVisible(k, visible);
				}
			}
			LastVisibleGhostCount = num2;
		}
		if (LastGhostCount == num)
		{
			return;
		}
		if (num < LastGhostCount)
		{
			for (int l = num; l < LastGhostCount; l++)
			{
				GhostEffectItemList[l].SetUIActive(true);
				EffectFinishTime = Time.Instance.Now + 1000.0;
				IsAnyEffectPlaying = true;
			}
		}
		LastGhostCount = num;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		if (!IsAnyEffectPlaying || !(EffectFinishTime <= Time.Instance.Now))
		{
			return;
		}
		foreach (UUIItem ghostEffectItem in GhostEffectItemList)
		{
			ghostEffectItem.SetUIActive(false);
		}
		IsAnyEffectPlaying = false;
	}
}
