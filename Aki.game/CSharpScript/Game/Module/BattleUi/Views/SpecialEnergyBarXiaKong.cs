using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXiaKong : SpecialEnergyBarBase
{
	private enum EState
	{
		Normal,
		Light
	}

	private enum EChildType
	{
		SlotBarItemNormal,
		ItemMid1,
		ItemMid2,
		ItemLeft,
		ItemRight,
		ItemLight,
		ItemBgLeft,
		ItemBgRight,
		AniLightIn,
		AniLightOut,
		AniLeftIn,
		AniLeftOut,
		AniRightIn,
		AniRightOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXiaKong _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXiaKong specialEnergyBarXiaKong = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarXiaKong.BarItemNormal = new SpecialEnergyBarSlot();
					specialEnergyBarXiaKong.BarItemNormal.InitData(specialEnergyBarXiaKong.RoleData, specialEnergyBarXiaKong.Config);
					specialEnergyBarXiaKong.BarItemNormal.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarXiaKong.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarXiaKong.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__20>(ref val2, ref this);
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

		public SpecialEnergyBarXiaKong _003C_003E4__this;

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
			SpecialEnergyBarXiaKong specialEnergyBarXiaKong = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarXiaKong.InitBarItem();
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

	private const int SUMMON_NUM = 3;

	private const int MAX_NUM = 2;

	private SpecialEnergyBarSlot? BarItemNormal;

	private EState CurState;

	private readonly List<EntityHandle> SummonedList = new List<EntityHandle>();

	private int SummonedEnableCount;

	private bool ExistTag1;

	private bool ExistTag2;

	private bool ExistUltraTag;

	protected override void OnRegisterComponent()
	{
		int num = 14;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		CreatureDataComponent creatureDataComponent = RoleData?.CreatureDataComponent;
		if (creatureDataComponent == null)
		{
			return;
		}
		IList<long> customServerEntityIds = creatureDataComponent.CustomServerEntityIds;
		for (int i = 0; i < 3 && i <= customServerEntityIds.Count - 1; i++)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(customServerEntityIds[i]);
			if (entity == null || !entity.IsInit)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "夏空能量条读取幻影实体时异常", new ReadOnlySpan<(string, object)>(("creatureDataId", (object)entity)));
			}
			else
			{
				SummonedList.Add(entity);
			}
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		foreach (EntityHandle summoned in SummonedList)
		{
			EventSystem.Instance.AddWithTarget<int, bool>(summoned, EEventName.OnSetActorHidden, OnSummonedHidden);
		}
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.逻辑.乐器.鼓"], OnTag1Change);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.逻辑.乐器.琴"], OnTag2Change);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.技能.大招"], OnUltraTagChange);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		foreach (EntityHandle summoned in SummonedList)
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(summoned, EEventName.OnSetActorHidden, OnSummonedHidden);
		}
	}

	private void OnSummonedHidden(int entityId, bool active)
	{
		UpdateSummonedEnableCount();
	}

	private void OnTag1Change(int tagId, bool tagExist)
	{
		ExistTag1 = tagExist;
		UpdateSummonedEnableCount();
	}

	private void OnTag2Change(int tagId, bool tagExist)
	{
		ExistTag2 = tagExist;
		UpdateSummonedEnableCount();
	}

	private void OnUltraTagChange(int tagId, bool tagExist)
	{
		ExistUltraTag = tagExist;
		UpdateSummonedEnableCount();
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__20))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		OnBarPercentChanged();
		ExistTag1 = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.逻辑.乐器.鼓"]) ?? false;
		ExistTag2 = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.逻辑.乐器.琴"]) ?? false;
		ExistUltraTag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XiakongMd10011.技能.大招"]) ?? false;
		UpdateSummonedEnableCount(isStart: true);
	}

	protected override void OnBarPercentChanged()
	{
		SetState(GetKeyEnable() ? EState.Light : EState.Normal);
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state != CurState || isStart)
		{
			CurState = state;
			switch (CurState)
			{
			case EState.Normal:
				StopTweenAnim(8);
				PlayTweenAnim(9);
				break;
			case EState.Light:
				StopTweenAnim(9);
				PlayTweenAnim(8);
				break;
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
	}

	private void UpdateSummonedEnableCount(bool isStart = false)
	{
		int num = 0;
		if (ExistUltraTag)
		{
			if (ExistTag1)
			{
				num++;
			}
			if (ExistTag2)
			{
				num++;
			}
		}
		else
		{
			foreach (EntityHandle summoned in SummonedList)
			{
				WorldEntity? entity = summoned.Entity;
				BaseActorComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
				if (obj != null && obj.DisableActorHandle.Empty)
				{
					num++;
				}
			}
			num = Math.Min(num, 2);
		}
		if (SummonedEnableCount == num && !isStart)
		{
			return;
		}
		if (num > SummonedEnableCount)
		{
			for (int i = SummonedEnableCount; i < num; i++)
			{
				switch (i)
				{
				case 0:
					StopTweenAnim(11);
					PlayTweenAnim(10);
					break;
				case 1:
					StopTweenAnim(13);
					PlayTweenAnim(12);
					break;
				}
			}
		}
		else
		{
			for (int num2 = SummonedEnableCount - 1; num2 >= num; num2--)
			{
				switch (num2)
				{
				case 0:
					StopTweenAnim(10);
					PlayTweenAnim(11);
					break;
				case 1:
					StopTweenAnim(12);
					PlayTweenAnim(13);
					break;
				}
			}
		}
		SummonedEnableCount = num;
	}
}
