using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarZheZhi : SpecialEnergyBarSlot
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarZheZhi _003C_003E4__this;

		private SpecialEnergyBarZheZhiSlotItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarZheZhi specialEnergyBarZheZhi = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarZheZhiSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__4>(ref val2, ref this);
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
				specialEnergyBarZheZhi.SlotItemList.Add(_003Citem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	[StaticVariableRuleIgnore]
	private static readonly float[] ExtraEnergyEffectParams = new float[3] { 0.1f, 0.3f, 0.6f };

	private readonly List<EntityHandle> SummonedList = new List<EntityHandle>();

	private int SummonedEnableCount;

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__4))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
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
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "折枝能量条读取伴生物实体时异常", new ReadOnlySpan<(string, object)>(("creatureDataId", (object)customServerEntityIds[i])));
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
			WorldEntity? entity = summoned.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null)
			{
				ITagTask tagTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1ZhezhiMd10011.状态.飞鹤可触发"], OnSummonedTagChange);
				if (tagTask != null)
				{
					TagTaskList.Add(tagTask);
				}
			}
		}
	}

	private void OnSummonedTagChange(int tagId, bool bTagExists)
	{
		UpdateSummonedEnableCount();
		RefreshBarPercent();
	}

	private void UpdateSummonedEnableCount()
	{
		SummonedEnableCount = 0;
		foreach (EntityHandle summoned in SummonedList)
		{
			WorldEntity? entity = summoned.Entity;
			BaseTagComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (obj != null && obj.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1ZhezhiMd10011.状态.飞鹤可触发"]))
			{
				SummonedEnableCount++;
			}
		}
	}

	protected override void OnStart()
	{
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			(SlotItemList[i] as SpecialEnergyBarZheZhiSlotItem).SetEffectItemNiagaraParam("Color_Offset", ExtraEnergyEffectParams[i]);
		}
		UpdateSummonedEnableCount();
		base.OnStart();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarZheZhiSlotItem specialEnergyBarZheZhiSlotItem = SlotItemList[i] as SpecialEnergyBarZheZhiSlotItem;
			if (i < SummonedEnableCount)
			{
				specialEnergyBarZheZhiSlotItem.UpdatePercent(0f, fullEffectEnable: false, ignoreUseEffect: true);
				specialEnergyBarZheZhiSlotItem.SetEffectItemVisible(value: true);
			}
			else
			{
				specialEnergyBarZheZhiSlotItem.UpdatePercent(curPercent * (float)SlotNum - (float)(i - SummonedEnableCount), keyEnable, ignoreUseEffect: true);
				specialEnergyBarZheZhiSlotItem.SetEffectItemVisible(value: false);
			}
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
