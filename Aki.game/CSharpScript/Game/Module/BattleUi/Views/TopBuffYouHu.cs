using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopBuffYouHu : TopBuffContainer
{
	private enum EItemVisible
	{
		Default,
		Tag
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnInitAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopBuffYouHu _003C_003E4__this;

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
			TopBuffYouHu topBuffYouHu = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 4; i++)
					{
						TopBuffItemYouHu topBuffItemYouHu = new TopBuffItemYouHu();
						list.Add(topBuffItemYouHu.CreateByResourceIdAsync("UiItem_BuffItemYouhu", topBuffYouHu.ParentItem));
						topBuffYouHu.ItemList.Add(topBuffItemYouHu);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnInitAsync_003Ed__3>(ref val2, ref this);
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
				topBuffYouHu.AddEvents();
				topBuffYouHu.RefreshItemList();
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
	private static readonly int[] TagIds = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.如意"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.鼎"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.编钟"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.面具"]
	};

	private readonly List<TopBuffItemYouHu> ItemList = new List<TopBuffItemYouHu>();

	[AsyncStateMachine(typeof(_003COnInitAsync_003Ed__3))]
	protected override UniTask OnInitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnInitAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInitAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetVisible(bool visible)
	{
		foreach (TopBuffItemYouHu item in ItemList)
		{
			item.SetVisible(0, visible);
		}
	}

	private void AddEvents()
	{
		int[] tagIds = TagIds;
		foreach (int tagId in tagIds)
		{
			ListenForTagCountChanged(tagId, OnTagCountChange);
		}
	}

	private void RemoveEvents()
	{
	}

	private void OnTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshItemList();
	}

	private void RefreshItemList()
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent == null)
		{
			foreach (TopBuffItemYouHu item in ItemList)
			{
				item.SetVisible(1, bVisible: false);
			}
			return;
		}
		int num = 0;
		int count = ItemList.Count;
		int[] tagIds = TagIds;
		foreach (int tagId in tagIds)
		{
			int tagCount = baseTagComponent.GetTagCount(tagId);
			for (int j = 0; j < tagCount; j++)
			{
				ItemList[num].RefreshByTag(tagId);
				ItemList[num].SetVisible(1, bVisible: true);
				num++;
				if (num >= count)
				{
					return;
				}
			}
		}
		for (int k = num; k < count; k++)
		{
			ItemList[k].SetVisible(1, bVisible: false);
		}
	}

	protected override void OnDestroy()
	{
		RemoveEvents();
		foreach (TopBuffItemYouHu item in ItemList)
		{
			item.Destroy();
		}
	}
}
