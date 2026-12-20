using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeTabView : UiTabViewBase
{
	private class EMotorTechTreeComponent
	{
		public const int PnlSkillTip = 0;

		public const int SkillFirstItem = 1;

		public const int SkillSubLayout = 2;

		public const int PnlSkillSubListItem = 3;

		public const int NotActivatedTreeItem = 4;

		public const int BtnSwitch = 5;

		public const int ActivateTreeItem = 6;

		public const int TabLayout = 7;

		public const int TabItem = 8;

		public const int SkillCommonStyleItem = 9;

		public const int SkillCommonStyleDoubleItem = 10;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnClickNode_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass34_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass34_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InfoPanel.RefreshAsync(obj.treeNode);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickNode_003Eb__0_003Ed>(ref val2, ref this);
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
					if (obj._003C_003E4__this.CanPlayChangeTween)
					{
						obj._003C_003E4__this.InfoPanel.PlayChangeTween();
					}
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

		public MotorcycleTechTreeTabView _003C_003E4__this;

		public MotorTechTreeNode treeNode;

		[AsyncStateMachine(typeof(_003C_003COnClickNode_003Eb__0_003Ed))]
		internal UniTask _003COnClickNode_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleTechTreeTabView.TabComponent = new TabComponent<MotorcycleTreeTypeTabItem>(((ULGUIBehaviour)motorcycleTechTreeTabView.GetHorizontalLayout(7)).RootUIComp.Get(), motorcycleTechTreeTabView.InitTreeTabItem, motorcycleTechTreeTabView.ToggleCallBack, motorcycleTechTreeTabView.GetItem(8));
					motorcycleTechTreeTabView.NodeLayout = new GenericLayout<MotorcycleTechTreeNodeListItem, IMotorTechNodeListData>((UUILayoutBase)(object)motorcycleTechTreeTabView.GetHorizontalLayout(2), motorcycleTechTreeTabView.InitListItem);
					motorcycleTechTreeTabView.ComStyleItem = new MotorcycleTechTreeComStyleItem();
					motorcycleTechTreeTabView.ComStyleDoubleItem = new MotorcycleTechTreeComStyleItem2();
					motorcycleTechTreeTabView.FirstNodeItem = new MotorcycleTechTreeFirstNodeItem();
					motorcycleTechTreeTabView.InfoPanel = new MotorcycleTechTreeInfoPanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						motorcycleTechTreeTabView.ComStyleItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeTabView.GetItem(9)).GetOwner()),
						motorcycleTechTreeTabView.ComStyleDoubleItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeTabView.GetItem(10)).GetOwner()),
						motorcycleTechTreeTabView.FirstNodeItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeTabView.GetItem(1)).GetOwner()),
						motorcycleTechTreeTabView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeTabView.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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
				motorcycleTechTreeTabView.ComStyleItem.SetNodeClick(motorcycleTechTreeTabView.OnClickNode);
				motorcycleTechTreeTabView.FirstNodeItem.OnClickToggleBack = motorcycleTechTreeTabView.OnClickNode;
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
	private struct _003COnNodeUpdateAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		public bool isPlayNodeTween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017c;
					}
					List<UniTask> list = new List<UniTask>();
					MotorTechTreeNode motorTechTreeNode = null;
					motorTechTreeNode = MotorcycleDevelopModel.Instance.GetTechNodeById(motorcycleTechTreeTabView.FirstNodeItem.Node.NodeId);
					list.Add(motorcycleTechTreeTabView.FirstNodeItem.RefreshNodeAsyncByData(motorTechTreeNode));
					list.Add(motorcycleTechTreeTabView.RefreshCommonNodeList());
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnNodeUpdateAsync_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<MotorcycleTechTreeNodeItem>.Enumerator enumerator = motorcycleTechTreeTabView.ExclusiveNodeItemList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						MotorcycleTechTreeNodeItem current = enumerator.Current;
						MotorTechTreeNode motorTechTreeNode = MotorcycleDevelopModel.Instance.GetTechNodeById(current.Node.NodeId);
						current.RefreshNodeData(motorTechTreeNode);
						if (isPlayNodeTween)
						{
							current.PlayNodeSequence();
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = motorcycleTechTreeTabView.InfoPanel.RefreshAsync(motorcycleTechTreeTabView.CurrentSelectNode);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnNodeUpdateAsync_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_017c;
				IL_017c:
				val.GetResult();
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
	private struct _003COnTabItemUpdateAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> activatedTreeTypeList = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
					List<CommonTabItemData> list = new List<CommonTabItemData>();
					List<int>.Enumerator enumerator = activatedTreeTypeList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							MotorcycleTreeTypeTabItemData motorcycleTreeTypeTabItemData = new MotorcycleTreeTypeTabItemData();
							bool isFinish = MotorcycleDevelopModel.Instance.GetCurTreeType() == current;
							motorcycleTreeTypeTabItemData.IsFinish = isFinish;
							motorcycleTreeTypeTabItemData.TreeType = current;
							list.Add(motorcycleTreeTypeTabItemData);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = motorcycleTechTreeTabView.TabComponent.RefreshTabItemAsync(list, resetSelect: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnTabItemUpdateAsync_003Ed__29>(ref val2, ref this);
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
	private struct _003COnTabUpdateAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		private List<CommonTabItemData> _003CtabDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0217;
					}
					List<int> activatedTreeTypeList = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
					_003CtabDataList_003E5__2 = new List<CommonTabItemData>();
					List<int>.Enumerator enumerator = activatedTreeTypeList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							MotorcycleTreeTypeTabItemData motorcycleTreeTypeTabItemData = new MotorcycleTreeTypeTabItemData();
							bool isFinish = MotorcycleDevelopModel.Instance.GetCurTreeType() == current;
							motorcycleTreeTypeTabItemData.IsFinish = isFinish;
							motorcycleTreeTypeTabItemData.TreeType = current;
							_003CtabDataList_003E5__2.Add(motorcycleTreeTypeTabItemData);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = motorcycleTechTreeTabView.TabComponent.RefreshTabItemAsync(_003CtabDataList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnTabUpdateAsync_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				Dictionary<int, MotorcycleTreeTypeTabItem> tabItemMap = motorcycleTechTreeTabView.TabComponent.GetTabItemMap();
				for (int i = 0; i < _003CtabDataList_003E5__2.Count; i++)
				{
					MotorcycleTreeTypeTabItem motorcycleTreeTypeTabItem = tabItemMap[i];
					MotorcycleTreeTypeTabItemData motorcycleTreeTypeTabItemData2 = _003CtabDataList_003E5__2[i] as MotorcycleTreeTypeTabItemData;
					motorcycleTreeTypeTabItem.BindRedDot(ERedDotName.MotorcycleTreeTypeTechTab, motorcycleTreeTypeTabItemData2.TreeType);
					motorcycleTreeTypeTabItem.BindNewRedDot(ERedDotName.MotorcycleTreeTypeTechTabNew, motorcycleTreeTypeTabItemData2.TreeType);
				}
				int num2 = 0;
				for (int j = 0; j < _003CtabDataList_003E5__2.Count; j++)
				{
					if ((_003CtabDataList_003E5__2[j] as MotorcycleTreeTypeTabItemData).TreeType == motorcycleTechTreeTabView.SelectedTreeType)
					{
						num2 = j;
						break;
					}
				}
				motorcycleTechTreeTabView.TabComponent.SelectToggleByIndex(num2, bIgnored: true);
				if (motorcycleTechTreeTabView.IsFirstInitTab)
				{
					val2 = motorcycleTechTreeTabView.RefreshUiAsync(num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnTabUpdateAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0217;
				}
				goto end_IL_000e;
				IL_0217:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabDataList_003E5__2 = null;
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
	private struct _003CRefreshAllNodes_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		private MotorcycleDevelopModel _003Cmodel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0150;
					}
					List<UniTask> list = new List<UniTask>();
					_003Cmodel_003E5__2 = MotorcycleDevelopModel.Instance;
					list.Add(motorcycleTechTreeTabView.RefreshCommonNodeList());
					int nodeId = _003Cmodel_003E5__2.FindTechNodeIdByCoord(new int[2], motorcycleTechTreeTabView.SelectedTreeType);
					MotorTechTreeNode techNodeById = _003Cmodel_003E5__2.GetTechNodeById(nodeId);
					list.Add(motorcycleTechTreeTabView.FirstNodeItem.RefreshNodeAsyncByData(techNodeById));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAllNodes_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<IMotorTechNodeListData> exclusiveNodeParamList = _003Cmodel_003E5__2.GetExclusiveNodeParamList(motorcycleTechTreeTabView.SelectedTreeType);
				val2 = motorcycleTechTreeTabView.NodeLayout.RefreshByDataAsync(exclusiveNodeParamList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAllNodes_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_0150;
				IL_0150:
				val.GetResult();
				motorcycleTechTreeTabView.FirstNodeItem.SelectNode();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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
	private struct _003CRefreshCommonNodeList_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				int[] commonTechNodeIdList = MotorcycleDevelopModel.Instance.GetCommonTechNodeIdList(motorcycleTechTreeTabView.SelectedTreeType);
				MotorTechTree value = MotorConfig.Instance.GetMotorTechTreeConfig(motorcycleTechTreeTabView.SelectedTreeType).Value;
				int comUiType = value.ComUiType;
				UniTask val2;
				if (comUiType == 1)
				{
					motorcycleTechTreeTabView.ComStyleDoubleItem.SetUiActive(visibility: false);
					motorcycleTechTreeTabView.ComStyleItem.SetUiActive(visibility: true);
					val2 = motorcycleTechTreeTabView.ComStyleItem.RefreshCommonNodeItemAsync(commonTechNodeIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCommonNodeList_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				if (comUiType == 2)
				{
					motorcycleTechTreeTabView.ComStyleDoubleItem.SetUiActive(visibility: true);
					motorcycleTechTreeTabView.ComStyleItem.SetUiActive(visibility: false);
					val2 = motorcycleTechTreeTabView.ComStyleDoubleItem.RefreshCommonNodeItemAsync(commonTechNodeIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCommonNodeList_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_015a;
				}
				goto end_IL_000e;
				IL_015a:
				val.GetResult();
				motorcycleTechTreeTabView.ComStyleDoubleItem.SetNodeClick(motorcycleTechTreeTabView.OnClickNode);
				goto end_IL_000e;
				IL_00d0:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshUiAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeTabView _003C_003E4__this;

		public int selectIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeTabView motorcycleTechTreeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> activatedTreeTypeList = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
					motorcycleTechTreeTabView.SelectedTreeType = activatedTreeTypeList[selectIndex];
					MotorcycleDevelopModel.Instance.UpdateSelectedTreeType(motorcycleTechTreeTabView.SelectedTreeType);
					motorcycleTechTreeTabView.ExclusiveNodeItemList = new List<MotorcycleTechTreeNodeItem>();
					motorcycleTechTreeTabView.RefreshActivateTreeTypeBtn();
					motorcycleTechTreeTabView.RefreshCurrencyItemList();
					UniTask val = motorcycleTechTreeTabView.RefreshAllNodes();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshUiAsync_003Ed__36>(ref val2, ref this);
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
				motorcycleTechTreeTabView.IsFirstInitTab = false;
				if (MotorcycleDevelopModel.Instance.RedDotHasNewTechTree(motorcycleTechTreeTabView.SelectedTreeType))
				{
					MotorcycleDevelopModel.Instance.UpdateTechTreeNewUnlocked(motorcycleTechTreeTabView.SelectedTreeType, isNew: false);
					EventSystem.Instance.Emit(EEventName.MotorDevelopTreeTypeRedDotUpdate);
					EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
				}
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

	private TabComponent<MotorcycleTreeTypeTabItem>? TabComponent;

	private GenericLayout<MotorcycleTechTreeNodeListItem, IMotorTechNodeListData>? NodeLayout;

	private MotorcycleTechTreeComStyleItem? ComStyleItem;

	private MotorcycleTechTreeComStyleItem2? ComStyleDoubleItem;

	private MotorcycleTechTreeFirstNodeItem? FirstNodeItem;

	private List<MotorcycleTechTreeNodeItem> ExclusiveNodeItemList = new List<MotorcycleTechTreeNodeItem>();

	private MotorcycleTechTreeInfoPanel? InfoPanel;

	private UUIExtendToggle? CurrentSelectToggle;

	private MotorTechTreeNode? CurrentSelectNode;

	private int SelectedTreeType;

	private bool IsFirstInitTab = true;

	private bool CanPlayChangeTween;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	private bool IsLockByTime => MotorcycleDevelopModel.Instance.IsSwitchTechTreeTimeLocked();

	private bool IsLockByPlayerStatus => MotorcycleDevelopModel.Instance.IsSwitchTechTreePlayerLocked();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnBtnSwitchClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SelectedTreeType = MotorcycleDevelopModel.Instance.GetSelectedTreeType();
		if (SelectedTreeType == 0)
		{
			SelectedTreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
		}
		OnTabUpdateAsync();
		MotorcycleUiModelUtil.Instance.ShowMotorLoadingIcon(GetModelHandle?.Invoke(), isShow: false);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDevelopTechTreeUpdate, (Delegate)new Action<bool>(OnTechTreeNodeUpdate));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopTechTreeUpdate, (Delegate)new Action<bool>(OnTechTreeNodeUpdate));
	}

	protected override void OnBeforeHide()
	{
		CanPlayChangeTween = false;
	}

	private void OnTechTreeNodeUpdate(bool isUpdateNode)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RefreshCurrencyItemList();
		if (isUpdateNode)
		{
			OnNodeUpdateAsync(isPlayNodeTween: false);
			return;
		}
		OnTabItemUpdateAsync();
		RefreshActivateTreeTypeBtn();
	}

	[AsyncStateMachine(typeof(_003COnNodeUpdateAsync_003Ed__28))]
	private UniTask OnNodeUpdateAsync(bool isPlayNodeTween)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnNodeUpdateAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isPlayNodeTween = isPlayNodeTween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnNodeUpdateAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnTabItemUpdateAsync_003Ed__29))]
	private UniTask OnTabItemUpdateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnTabItemUpdateAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTabItemUpdateAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnTabUpdateAsync_003Ed__30))]
	private UniTask OnTabUpdateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnTabUpdateAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTabUpdateAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MotorcycleTechTreeNodeListItem InitListItem()
	{
		return new MotorcycleTechTreeNodeListItem
		{
			OnAfterRefreshOneNode = OnAfterRefreshOneNode
		};
	}

	private MotorcycleTreeTypeTabItem InitTreeTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleTreeTypeTabItem();
	}

	private void OnAfterRefreshOneNode(MotorcycleTechTreeNodeItem nodeItem)
	{
		if (nodeItem != null)
		{
			nodeItem.OnClickToggleBack = OnClickNode;
			ExclusiveNodeItemList.Add(nodeItem);
		}
	}

	private void OnClickNode(MotorTechTreeNode treeNode, UUIExtendToggle toggle)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.treeNode = treeNode;
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		CurrentSelectNode = CS_0024_003C_003E8__locals4.treeNode;
		new UiAsyncTask("UpdateNodeInfoPanel", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass34_0._003C_003COnClickNode_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass34_0._003C_003COnClickNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass34_0._003C_003COnClickNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	private void ToggleCallBack(int index)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsFirstInitTab)
		{
			switch (index)
			{
			case 1:
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MotorTechTab2");
				break;
			case 2:
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MotorTechTab3");
				break;
			}
			RefreshUiAsync(index);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshUiAsync_003Ed__36))]
	private UniTask RefreshUiAsync(int selectIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshUiAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectIndex = selectIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshUiAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshActivateTreeTypeBtn()
	{
		bool flag = MotorcycleDevelopModel.Instance.GetCurTreeType() == SelectedTreeType;
		GetItem(4).SetUIActive(!flag);
		GetItem(6).SetUIActive(flag);
	}

	private void RefreshCurrencyItemList()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (MotorcycleDevelopModel.Instance.IsAllNodeMaxLevel(SelectedTreeType))
		{
			MotorDevelopRootData p = new MotorDevelopRootData
			{
				Currency = Array.Empty<int>()
			};
			EventSystem.Instance.Emit(EEventName.MotorDevelopRootUpdate, p);
			return;
		}
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(SelectedTreeType);
		if (motorTechTreeConfig.HasValue)
		{
			MotorDevelopRootData motorDevelopRootData = new MotorDevelopRootData();
			int[] array = new int[1];
			MotorTechTree value = motorTechTreeConfig.Value;
			array[0] = value.TpItemId;
			motorDevelopRootData.Currency = array;
			MotorDevelopRootData p2 = motorDevelopRootData;
			EventSystem.Instance.Emit(EEventName.MotorDevelopRootUpdate, p2);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCommonNodeList_003Ed__39))]
	private UniTask RefreshCommonNodeList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCommonNodeList_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCommonNodeList_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshAllNodes_003Ed__40))]
	private UniTask RefreshAllNodes()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAllNodes_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAllNodes_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnSwitchClick()
	{
		if (IsLockByTime)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorBike_TechTree_ChangeFail_Time");
		}
		else
		{
			if (IsLockByPlayerStatus)
			{
				return;
			}
			MotorcycleDevelopController.Instance.RequestMotorTechTreeSwitch(SelectedTreeType, () =>
			{
				int? intConfig = ConfigCommonParamById.GetIntConfig("SwitchMotorTechTreeCD");
				if (intConfig.HasValue)
				{
					MotorcycleDevelopModel.Instance.StartSwitchTechTreeLockTimer(intConfig.Value);
				}
			});
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		if (text == "ComNode")
		{
			int index = int.Parse(configParams[1]);
			MotorcycleTechTreeComNodeItem motorcycleTechTreeComNodeItem = ComStyleItem?.GetGuideNodeItem(index);
			if (motorcycleTechTreeComNodeItem != null)
			{
				UUIItem rootItem = motorcycleTechTreeComNodeItem.GetRootItem();
				if (rootItem == null)
				{
					return null;
				}
				return new UUIItem[2] { rootItem, rootItem };
			}
		}
		if (text == "ComNode2")
		{
			int index2 = int.Parse(configParams[1]);
			MotorcycleTechTreeComNodeItem motorcycleTechTreeComNodeItem2 = ComStyleDoubleItem?.GetGuideNodeItem(index2);
			if (motorcycleTechTreeComNodeItem2 != null)
			{
				UUIItem rootItem2 = motorcycleTechTreeComNodeItem2.GetRootItem();
				if (rootItem2 == null)
				{
					return null;
				}
				return new UUIItem[2] { rootItem2, rootItem2 };
			}
		}
		if (text == "moto_skill_tab")
		{
			int index3 = int.Parse(configParams[1]);
			UUIItem val = (TabComponent?.GetTabItemByIndex(index3))?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
