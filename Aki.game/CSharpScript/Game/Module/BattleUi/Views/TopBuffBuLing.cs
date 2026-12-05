using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopBuffBuLing : TopBuffContainer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnInitAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopBuffBuLing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopBuffBuLing topBuffBuLing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 4; i++)
					{
						TopBuffItemBuLing topBuffItemBuLing = new TopBuffItemBuLing();
						list.Add(topBuffItemBuLing.CreateByResourceIdAsync("UiItem_BuffItemBuLing", topBuffBuLing.ParentItem));
						topBuffBuLing.ItemList.Add(topBuffItemBuLing);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnInitAsync_003Ed__4>(ref val2, ref this);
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
				topBuffBuLing.AddEvents();
				topBuffBuLing.RefreshItemList(isInit: true);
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
	private static readonly int[] TagIds = new int[8]
	{
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A1"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A2"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A3"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A4"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B1"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B2"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B3"],
		GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B4"]
	};

	private bool Dirty;

	private readonly List<TopBuffItemBuLing> ItemList = new List<TopBuffItemBuLing>();

	private int LastCount;

	[AsyncStateMachine(typeof(_003COnInitAsync_003Ed__4))]
	protected override UniTask OnInitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnInitAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInitAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetVisible(bool visible)
	{
		foreach (TopBuffItemBuLing item in ItemList)
		{
			item.SetVisible(0, visible);
		}
	}

	private void AddEvents()
	{
		int[] tagIds = TagIds;
		foreach (int tagId in tagIds)
		{
			ListenForTagAddOrRemoveChanged(tagId, OnTagCountChange);
		}
	}

	private void RemoveEvents()
	{
	}

	private void OnTagCountChange(int tagId, bool tagExist)
	{
		Dirty = true;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (Dirty)
		{
			RefreshItemList();
			Dirty = false;
		}
		foreach (TopBuffItemBuLing item in ItemList)
		{
			item.TickHiding(delta);
		}
	}

	private void RefreshItemList(bool isInit = false)
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent == null)
		{
			foreach (TopBuffItemBuLing item in ItemList)
			{
				item.Refresh(0, 0, 0, !isInit);
			}
			return;
		}
		int count = ItemList.Count;
		int[] array = new int[4];
		for (int i = 0; i < TagIds.Length; i++)
		{
			int tagId = TagIds[i];
			if (baseTagComponent.HasTag(tagId))
			{
				array[i % 4] = ((i < 4) ? 1 : 2);
			}
		}
		int num = 0;
		int[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j] > 0)
			{
				num++;
			}
		}
		if (LastCount == 4 && num == 4)
		{
			TopBuffItemBuLing topBuffItemBuLing = ListExtensions.Shift<TopBuffItemBuLing>((IList<TopBuffItemBuLing>)ItemList);
			ItemList.Add(topBuffItemBuLing);
			topBuffItemBuLing.GetRootItem().SetHierarchyIndex(ItemList[2].GetRootItem().GetHierarchyIndex());
		}
		int num2 = -1;
		if (LastCount - num == 2)
		{
			num2 = num;
		}
		LastCount = num;
		for (int k = 0; k < num; k++)
		{
			int state = 0;
			switch (num)
			{
			case 0:
				state = 0;
				break;
			case 1:
				state = 2;
				break;
			default:
				if (num - k <= 2)
				{
					state = 1;
				}
				break;
			}
			ItemList[k].Refresh(array[k], state, 0, !isInit);
		}
		for (int l = num; l < count; l++)
		{
			if (num2 != -1)
			{
				if (l == num2)
				{
					ItemList[l].Refresh(0, 0, 1, !isInit);
				}
				else if (l == num2 + 1)
				{
					ItemList[l].Refresh(0, 0, 2, !isInit);
				}
				else
				{
					ItemList[l].Refresh(0, 0, 0, !isInit);
				}
			}
			else
			{
				ItemList[l].Refresh(0, 0, 0, !isInit);
			}
		}
	}

	protected override void OnDestroy()
	{
		RemoveEvents();
		foreach (TopBuffItemBuLing item in ItemList)
		{
			item.Destroy();
		}
	}
}
