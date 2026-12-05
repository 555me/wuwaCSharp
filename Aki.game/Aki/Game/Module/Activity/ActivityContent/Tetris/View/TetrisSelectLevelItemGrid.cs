using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisSelectLevelItemGrid : GridProxyAbstract<TetrisSelectGroupData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisSelectLevelItemGrid _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisSelectLevelItemGrid tetrisSelectLevelItemGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisSelectLevelItemGrid.ItemDetailPanel = new TetrisSelectLevelItemDetailPanel();
					UniTask val = tetrisSelectLevelItemGrid.ItemDetailPanel.CreateThenShowByActorAsync(((UActorComponent)tetrisSelectLevelItemGrid.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private TetrisSelectGroupData? LevelData;

	private TetrisSelectLevelItemDetailPanel? ItemDetailPanel;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(TetrisSelectGroupData data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		LevelData = data;
		int num = data.ChallengeIds[0];
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(num);
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (TetrisUtils.IsActivityEggLevel(levelConfig) && tetrisData != null && !tetrisData.CheckPreChallengeComplete(num))
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			return;
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIActive(true);
		}
		RefreshPanel();
		ItemDetailPanel.Refresh(data);
	}

	private void RefreshPanel()
	{
		if (LevelData.GroupId % 2 == 0)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(1);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	public void PlayAnim(string sequenceName)
	{
		ItemDetailPanel.PlayAnim(sequenceName);
	}

	public UUIItem GetGridItem()
	{
		return GetItem(0);
	}
}
