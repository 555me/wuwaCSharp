using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class SpecialEnergyBarKaTiXiYaSlot : SpecialEnergyBarBase
{
	private enum EChildType
	{
		EmptyItem11,
		EmptyItem12,
		EmptyItem13,
		FullEffect21,
		FullEffect22,
		FullEffect23,
		SwordIcon11,
		SwordIcon12,
		SwordIcon13,
		SwordIcon21,
		SwordIcon22,
		SwordIcon23,
		FullEffect31,
		FullEffect32,
		FullEffect33,
		CollectEffect1,
		CollectEffect2,
		CollectEffect3,
		CollectInEffect1,
		CollectOutEffect1,
		CollectInEffect2,
		CollectOutEffect2,
		CollectInEffect3,
		CollectOutEffect3,
		CollectAllItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKaTiXiYaSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarKaTiXiYaSlot specialEnergyBarKaTiXiYaSlot = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (specialEnergyBarKaTiXiYaSlot.UiKeyItem != null)
				{
					UniTask val2 = specialEnergyBarKaTiXiYaSlot.InitKeyItem(specialEnergyBarKaTiXiYaSlot.UiKeyItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				goto end_IL_000e;
				IL_0073:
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

	[StaticVariableRuleIgnore]
	private static readonly int[] NormalTagIds = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.幻影剑_水驻场"],
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.幻影剑_风驻场"],
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.幻影剑_重力驻场"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] CollectTagIds = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.拥有幻影剑_水"],
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.拥有幻影剑_风"],
		GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.拥有幻影剑_重力"]
	};

	private const int SLOT_NUM = 3;

	private const int COLLECT_EFFECT_DURATION = 800;

	private const int COLLECT_IN_EFFECT_DURATION = 1000;

	private const int COLLECT_OUT_EFFECT_DURATION = 500;

	private readonly List<bool> NormalTagStateList = new List<bool>();

	private readonly List<bool> CollectTagStateList = new List<bool>();

	private readonly List<List<UUIItem>> EnergyItemList = new List<List<UUIItem>>();

	private readonly List<List<UUIItem>> SwordItemList = new List<List<UUIItem>>();

	private readonly List<UUIItem> CollectEffectList = new List<UUIItem>();

	private readonly List<double> CollectEffectEndTime;

	private bool IsAnyEffectPlaying;

	public UUIItem? UiKeyItem;

	protected override void OnRegisterComponent()
	{
		int num = 25;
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
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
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
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		num2++;
		span[num2] = (16, typeof(UUINiagara));
		num2++;
		span[num2] = (17, typeof(UUINiagara));
		num2++;
		span[num2] = (18, typeof(UUINiagara));
		num2++;
		span[num2] = (19, typeof(UUINiagara));
		num2++;
		span[num2] = (20, typeof(UUINiagara));
		num2++;
		span[num2] = (21, typeof(UUINiagara));
		num2++;
		span[num2] = (22, typeof(UUINiagara));
		num2++;
		span[num2] = (23, typeof(UUINiagara));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		List<List<UUIItem>> energyItemList = EnergyItemList;
		int num = 3;
		List<UUIItem> list = new List<UUIItem>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<UUIItem> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GetItem(0);
		num2++;
		span[num2] = GetItem(1);
		num2++;
		span[num2] = GetItem(2);
		energyItemList.Add(list);
		List<List<UUIItem>> energyItemList2 = EnergyItemList;
		num2 = 3;
		List<UUIItem> list2 = new List<UUIItem>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = (UUIItem)(object)GetUiNiagara(3);
		num++;
		span[num] = (UUIItem)(object)GetUiNiagara(4);
		num++;
		span[num] = (UUIItem)(object)GetUiNiagara(5);
		energyItemList2.Add(list2);
		List<List<UUIItem>> energyItemList3 = EnergyItemList;
		num = 3;
		List<UUIItem> list3 = new List<UUIItem>(num);
		CollectionsMarshal.SetCount(list3, num);
		span = CollectionsMarshal.AsSpan(list3);
		num2 = 0;
		span[num2] = GetItem(12);
		num2++;
		span[num2] = GetItem(13);
		num2++;
		span[num2] = GetItem(14);
		energyItemList3.Add(list3);
		List<List<UUIItem>> swordItemList = SwordItemList;
		num2 = 3;
		List<UUIItem> list4 = new List<UUIItem>(num2);
		CollectionsMarshal.SetCount(list4, num2);
		span = CollectionsMarshal.AsSpan(list4);
		num = 0;
		span[num] = GetItem(6);
		num++;
		span[num] = GetItem(7);
		num++;
		span[num] = GetItem(8);
		swordItemList.Add(list4);
		List<List<UUIItem>> swordItemList2 = SwordItemList;
		num = 3;
		List<UUIItem> list5 = new List<UUIItem>(num);
		CollectionsMarshal.SetCount(list5, num);
		span = CollectionsMarshal.AsSpan(list5);
		num2 = 0;
		span[num2] = GetItem(9);
		num2++;
		span[num2] = GetItem(10);
		num2++;
		span[num2] = GetItem(11);
		swordItemList2.Add(list5);
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(15));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(16));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(17));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(18));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(20));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(22));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(15));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(16));
		CollectEffectList.Add((UUIItem)(object)GetUiNiagara(17));
		RefreshState(isStart: true);
		ListenTags();
	}

	private void ListenTags()
	{
		int[] normalTagIds = NormalTagIds;
		foreach (int tagId in normalTagIds)
		{
			ListenForTagAddOrRemoveChanged(tagId, OnNormalTagChange);
		}
		normalTagIds = CollectTagIds;
		foreach (int tagId2 in normalTagIds)
		{
			ListenForTagAddOrRemoveChanged(tagId2, OnCollectTagChange);
		}
	}

	private void OnNormalTagChange(int tagId, bool tagExist)
	{
		int num = Array.IndexOf(NormalTagIds, tagId);
		if (num >= 0 && NormalTagStateList[num] != tagExist)
		{
			NormalTagStateList[num] = tagExist;
			RefreshState();
			if (tagExist)
			{
				PlayCollectEffect(3 + num, 1000);
			}
			else
			{
				PlayCollectEffect(6 + num, 500);
			}
		}
	}

	private void OnCollectTagChange(int tagId, bool tagExist)
	{
		int num = Array.IndexOf(CollectTagIds, tagId);
		if (num >= 0 && CollectTagStateList[num] != tagExist)
		{
			CollectTagStateList[num] = tagExist;
			RefreshState();
			if (tagExist)
			{
				PlayCollectEffect(num, 800);
			}
		}
	}

	private void RefreshState(bool isStart = false)
	{
		if (TagComponent == null)
		{
			return;
		}
		if (isStart)
		{
			int[] normalTagIds = NormalTagIds;
			foreach (int tagId in normalTagIds)
			{
				NormalTagStateList.Add(TagComponent.HasTag(tagId));
			}
			normalTagIds = CollectTagIds;
			foreach (int tagId2 in normalTagIds)
			{
				CollectTagStateList.Add(TagComponent.HasTag(tagId2));
			}
		}
		bool enable = false;
		bool uIActive = true;
		for (int j = 0; j < 3; j++)
		{
			bool flag = NormalTagStateList[j];
			bool flag2 = CollectTagStateList[j];
			int num = 0;
			if (flag2)
			{
				num = 2;
			}
			else if (flag)
			{
				num = 1;
				enable = true;
			}
			else
			{
				uIActive = false;
			}
			for (int k = 0; k < 3; k++)
			{
				EnergyItemList[k][j].SetUIActive(k == num);
			}
			SwordItemList[0][j].SetUIActive(num == 0);
			SwordItemList[1][j].SetUIActive(num != 0);
		}
		KeyItem?.RefreshKeyEnable(enable, isStart);
		UUIItem? item = GetItem(24);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void PlayCollectEffect(int index, int duration)
	{
		UUIItem val = CollectEffectList[index];
		if (val != null)
		{
			val.SetUIActive(true);
			CollectEffectEndTime[index] = Time.Instance.Now + (double)duration;
			IsAnyEffectPlaying = true;
		}
	}

	protected override void RefreshVisible()
	{
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (!IsAnyEffectPlaying)
		{
			return;
		}
		IsAnyEffectPlaying = false;
		for (int i = 0; i < CollectEffectEndTime.Count; i++)
		{
			double num = CollectEffectEndTime[i];
			if (num > 0.0 && num < Time.Instance.Now)
			{
				CollectEffectList[i].SetUIActive(false);
				CollectEffectEndTime[i] = 0.0;
			}
			else
			{
				IsAnyEffectPlaying = true;
			}
		}
	}

	public SpecialEnergyBarKaTiXiYaSlot()
	{
		int num = 9;
		List<double> list = new List<double>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<double> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		num2++;
		span[num2] = 0.0;
		span[num2 + 1] = 0.0;
		CollectEffectEndTime = list;
		base._002Ector();
	}
}
