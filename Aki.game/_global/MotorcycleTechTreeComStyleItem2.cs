using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeComStyleItem2 : UiPanelBase
{
	private static class EMotorTreeComStyleItemComponent
	{
		public const int LeftLayout = 0;

		public const int LeftItem = 1;

		public const int RightLayout = 2;

		public const int RightItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCommonNodeItemAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeComStyleItem2 _003C_003E4__this;

		public int[] nodeIds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeComStyleItem2 motorcycleTechTreeComStyleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleTechTreeComStyleItem.LeftDataList = new List<MotorTechTreeNode>();
					motorcycleTechTreeComStyleItem.RightDataList = new List<MotorTechTreeNode>();
					for (int i = 0; i < nodeIds.Length; i++)
					{
						int nodeId = nodeIds[i];
						MotorTechTreeNode techNodeById = MotorcycleDevelopModel.Instance.GetTechNodeById(nodeId);
						if (techNodeById != null)
						{
							if (motorcycleTechTreeComStyleItem.LeftDataList.Count < 4)
							{
								motorcycleTechTreeComStyleItem.LeftDataList.Add(techNodeById);
							}
							else
							{
								motorcycleTechTreeComStyleItem.RightDataList.Add(techNodeById);
							}
						}
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						motorcycleTechTreeComStyleItem.LeftLayout.RefreshByDataAsync(motorcycleTechTreeComStyleItem.LeftDataList),
						motorcycleTechTreeComStyleItem.RightLayout.RefreshByDataAsync(motorcycleTechTreeComStyleItem.RightDataList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCommonNodeItemAsync_003Ed__11>(ref val2, ref this);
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

	private const int LEFT_NODE_MAX_COUNT = 4;

	private GenericLayout<MotorcycleTechTreeComNodeItem, MotorTechTreeNode>? LeftLayout;

	private GenericLayout<MotorcycleTechTreeComNodeItem, MotorTechTreeNode>? RightLayout;

	private List<MotorTechTreeNode> LeftDataList = new List<MotorTechTreeNode>();

	private List<MotorTechTreeNode> RightDataList = new List<MotorTechTreeNode>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LeftLayout = new GenericLayout<MotorcycleTechTreeComNodeItem, MotorTechTreeNode>((UUILayoutBase)(object)GetVerticalLayout(0), InitComNodeItem);
		RightLayout = new GenericLayout<MotorcycleTechTreeComNodeItem, MotorTechTreeNode>((UUILayoutBase)(object)GetVerticalLayout(2), InitComNodeItem);
	}

	private MotorcycleTechTreeComNodeItem InitComNodeItem()
	{
		return new MotorcycleTechTreeComNodeItem();
	}

	public void SetNodeClick(Action<MotorTechTreeNode, UUIExtendToggle> nodeClick)
	{
		List<MotorcycleTechTreeComNodeItem> list = LeftLayout?.GetLayoutItemList();
		List<MotorcycleTechTreeComNodeItem> list2 = RightLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].OnClickToggleBack = nodeClick;
			}
		}
		if (list2 != null)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				list2[j].OnClickToggleBack = nodeClick;
			}
		}
	}

	public MotorcycleTechTreeComNodeItem? GetGuideNodeItem(int index)
	{
		List<MotorcycleTechTreeComNodeItem> list = LeftLayout?.GetLayoutItemList();
		if (list != null && index < list.Count)
		{
			return list[index];
		}
		int num = index - (list?.Count ?? 0);
		List<MotorcycleTechTreeComNodeItem> list2 = RightLayout?.GetLayoutItemList();
		if (list2 != null && num >= 0 && num < list2.Count)
		{
			return list2[num];
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CRefreshCommonNodeItemAsync_003Ed__11))]
	public UniTask RefreshCommonNodeItemAsync(int[] nodeIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCommonNodeItemAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nodeIds = nodeIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCommonNodeItemAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
