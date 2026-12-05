using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeFirstNodeItem : UiPanelBase
{
	private class EMotorTreeFirstItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int LevelLayout = 2;

		public const int LevelItem = 3;

		public const int RedDotItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshNodeAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeFirstNodeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeFirstNodeItem motorcycleTechTreeFirstNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = motorcycleTechTreeFirstNodeItem.RefreshNodeAsyncByData(motorcycleTechTreeFirstNodeItem.Node);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNodeAsync_003Ed__6>(ref val2, ref this);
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
	private struct _003CRefreshNodeAsyncByData_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorTechTreeNode treeNode;

		public MotorcycleTechTreeFirstNodeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeFirstNodeItem motorcycleTechTreeFirstNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d9;
				}
				if (treeNode != null)
				{
					motorcycleTechTreeFirstNodeItem.Node = treeNode;
					Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(treeNode.NodeId);
					if (motorTechConfig.HasValue)
					{
						EMotorTechTreeNodeStatus status = motorcycleTechTreeFirstNodeItem.Node.Status;
						bool flag = status == EMotorTechTreeNodeStatus.Activated;
						bool flag2 = status == EMotorTechTreeNodeStatus.CanUnlock;
						bool flag3 = MotorcycleDevelopModel.Instance.IsPreNodeActivated(treeNode);
						motorcycleTechTreeFirstNodeItem.GetItem(4).SetUIActive(false);
						bool flag4 = MotorcycleDevelopModel.Instance.CanUpgradeNode(treeNode);
						MotorTech value;
						if (flag2)
						{
							motorcycleTechTreeFirstNodeItem.GetItem(4).SetUIActive(flag3 & flag4);
						}
						else if (flag)
						{
							int nodeLevel = treeNode.NodeLevel;
							value = motorTechConfig.Value;
							bool flag5 = nodeLevel >= value.GetTechLvArray().Length;
							motorcycleTechTreeFirstNodeItem.GetItem(4).SetUIActive(!flag5 & flag4);
						}
						int nodeLevel2 = treeNode.NodeLevel;
						List<IMotorTechLevelPoint> list = new List<IMotorTechLevelPoint>();
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							value = motorTechConfig.Value;
							if (num3 >= value.GetTechLvArray().Length)
							{
								break;
							}
							MotorTechLevelPoint item = new MotorTechLevelPoint
							{
								TargetLevel = num2 + 1,
								CurLevel = nodeLevel2
							};
							list.Add(item);
							num2++;
						}
						List<UniTask> list2 = new List<UniTask>();
						value = motorTechConfig.Value;
						list2.Add(motorcycleTechTreeFirstNodeItem.SetTextureAsync(value.Icon, motorcycleTechTreeFirstNodeItem.GetTexture(1)));
						list2.Add(motorcycleTechTreeFirstNodeItem.LevelLayout.RefreshByDataAsync(list));
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNodeAsyncByData_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_01d9;
					}
				}
				goto end_IL_000e;
				IL_01d9:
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

	public MotorTechTreeNode? Node;

	private GenericLayout<MotorcycleTechTreeLevelItem, IMotorTechLevelPoint>? LevelLayout;

	public Action<MotorTechTreeNode, UUIExtendToggle>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnTechTreeNodeClick)) };
	}

	protected override void OnStart()
	{
		LevelLayout = new GenericLayout<MotorcycleTechTreeLevelItem, IMotorTechLevelPoint>((UUILayoutBase)(object)GetHorizontalLayout(2), InitLevelItem);
	}

	[AsyncStateMachine(typeof(_003CRefreshNodeAsync_003Ed__6))]
	public UniTask RefreshNodeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNodeAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNodeAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNodeAsyncByData_003Ed__7))]
	public UniTask RefreshNodeAsyncByData(MotorTechTreeNode? treeNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNodeAsyncByData_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.treeNode = treeNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNodeAsyncByData_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MotorcycleTechTreeLevelItem InitLevelItem()
	{
		return new MotorcycleTechTreeLevelItem();
	}

	public void SelectNode()
	{
		OnSelectTechTreeNode();
	}

	private void OnTechTreeNodeClick(EToggleState toggleState)
	{
		OnSelectTechTreeNode();
	}

	private void OnSelectTechTreeNode()
	{
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}
}
