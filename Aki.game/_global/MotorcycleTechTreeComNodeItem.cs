using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeComNodeItem : GridProxyAbstract<MotorTechTreeNode>
{
	private class EMotorTreeComItemComponent
	{
		public const int TogItem = 0;

		public const int ActivateBgItem = 1;

		public const int TexIconActivate = 2;

		public const int LockBgItem = 3;

		public const int TexIconLock = 4;

		public const int LockItem = 5;

		public const int RedDotItem = 6;

		public const int LevelLayout = 7;

		public const int TopUnlockItem = 8;

		public const int ActivateBgIcon = 9;

		public const int TopLockItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshNodeAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeComNodeItem _003C_003E4__this;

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
			MotorcycleTechTreeComNodeItem motorcycleTechTreeComNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = motorcycleTechTreeComNodeItem.RefreshNodeAsyncByData(motorcycleTechTreeComNodeItem.Node);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNodeAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CRefreshNodeAsyncByData_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorTechTreeNode treeNode;

		public MotorcycleTechTreeComNodeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeComNodeItem motorcycleTechTreeComNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0294;
				}
				if (treeNode != null)
				{
					motorcycleTechTreeComNodeItem.Node = treeNode;
					Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(treeNode.NodeId);
					if (motorTechConfig.HasValue)
					{
						EMotorTechTreeNodeStatus status = treeNode.Status;
						bool uIActive = status == EMotorTechTreeNodeStatus.Lock;
						bool flag = status == EMotorTechTreeNodeStatus.Activated;
						bool flag2 = status == EMotorTechTreeNodeStatus.CanUnlock;
						bool flag3 = MotorcycleDevelopModel.Instance.IsPreNodeActivated(treeNode);
						UUIItem item = motorcycleTechTreeComNodeItem.GetItem(8);
						UUISprite sprite = motorcycleTechTreeComNodeItem.GetSprite(9);
						UUITexture texture = motorcycleTechTreeComNodeItem.GetTexture(2);
						UUIItem item2 = motorcycleTechTreeComNodeItem.GetItem(6);
						item.SetUIActive(false);
						((UUIItem)sprite).SetUIActive(false);
						Nullable val2 = ((UUIItem)texture).changeColor;
						((UUIItem)texture).SetChangeColor(false, ref val2);
						item2.SetUIActive(false);
						motorcycleTechTreeComNodeItem.GetItem(10).SetUIActive(uIActive);
						motorcycleTechTreeComNodeItem.GetItem(5).SetUIActive(uIActive);
						bool flag4 = MotorcycleDevelopModel.Instance.CanUpgradeNode(treeNode);
						MotorTech value;
						if (flag2)
						{
							item.SetUIActive(true);
							((UUIItem)sprite).SetUIActive(false);
							item2.SetUIActive(flag3 & flag4);
						}
						else if (flag)
						{
							int nodeLevel = treeNode.NodeLevel;
							value = motorTechConfig.Value;
							bool flag5 = nodeLevel >= value.GetTechLvArray().Length;
							item.SetUIActive(true);
							((UUIItem)sprite).SetUIActive(true);
							val2 = ((UUIItem)texture).changeColor;
							((UUIItem)texture).SetChangeColor(true, ref val2);
							item2.SetUIActive(!flag5 & flag4);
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
							MotorTechLevelPoint item3 = new MotorTechLevelPoint
							{
								TargetLevel = num2 + 1,
								CurLevel = nodeLevel2
							};
							list.Add(item3);
							num2++;
						}
						List<UniTask> list2 = new List<UniTask>();
						value = motorTechConfig.Value;
						list2.Add(motorcycleTechTreeComNodeItem.SetTextureAsync(value.Icon, motorcycleTechTreeComNodeItem.GetTexture(2)));
						value = motorTechConfig.Value;
						list2.Add(motorcycleTechTreeComNodeItem.SetTextureAsync(value.Icon, motorcycleTechTreeComNodeItem.GetTexture(4)));
						list2.Add(motorcycleTechTreeComNodeItem.LevelLayout.RefreshByDataAsync(list));
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNodeAsyncByData_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_0294;
					}
				}
				goto end_IL_000e;
				IL_0294:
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
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnTechTreeNodeClick)) };
	}

	protected override void OnStart()
	{
		LevelLayout = new GenericLayout<MotorcycleTechTreeLevelItem, IMotorTechLevelPoint>((UUILayoutBase)(object)GetHorizontalLayout(7), InitLevelItem);
	}

	public override void Refresh(MotorTechTreeNode data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshNodeAsyncByData(data));
	}

	[AsyncStateMachine(typeof(_003CRefreshNodeAsync_003Ed__7))]
	public UniTask RefreshNodeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNodeAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNodeAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNodeAsyncByData_003Ed__8))]
	public UniTask RefreshNodeAsyncByData(MotorTechTreeNode? treeNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNodeAsyncByData_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.treeNode = treeNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNodeAsyncByData_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MotorcycleTechTreeLevelItem InitLevelItem()
	{
		return new MotorcycleTechTreeLevelItem();
	}

	public void SelectNode()
	{
		InvokeOnClickToggleBack();
	}

	private void OnTechTreeNodeClick(EToggleState toggleState)
	{
		InvokeOnClickToggleBack();
	}

	private void InvokeOnClickToggleBack()
	{
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}
}
