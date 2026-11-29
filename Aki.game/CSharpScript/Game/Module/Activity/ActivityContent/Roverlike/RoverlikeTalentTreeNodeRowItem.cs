using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeNodeRowItem : GridProxyAbstract<RoverlikeTalentTreeNodeRowData>
{
	private class EComponentDefine
	{
		public const int ItemNodeList = 0;

		public const int ItemLineList = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeNodeRowItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeNodeRowItem roverlikeTalentTreeNodeRowItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeTalentTreeNodeRowItem.NodeList = new RoverlikeTalentTreeNodeGroupItem();
					roverlikeTalentTreeNodeRowItem.LineList = new RoverlikeTalentTreeLineGroupItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeTalentTreeNodeRowItem.NodeList.CreateThenShowByActorAsync(((UActorComponent)roverlikeTalentTreeNodeRowItem.GetItem(0)).GetOwner()),
						roverlikeTalentTreeNodeRowItem.LineList.CreateThenShowByActorAsync(((UActorComponent)roverlikeTalentTreeNodeRowItem.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeNodeRowItem _003C_003E4__this;

		public RoverlikeTalentTreeNodeRowData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeNodeRowItem roverlikeTalentTreeNodeRowItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeTalentTreeNodeRowItem.RefreshVersion++;
					UniTask val = roverlikeTalentTreeNodeRowItem.RefreshInternalAsync(data, roverlikeTalentTreeNodeRowItem.RefreshVersion);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val2, ref this);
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
	private struct _003CRefreshInternalAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeNodeRowItem _003C_003E4__this;

		public RoverlikeTalentTreeNodeRowData data;

		public int version;

		private RoverlikeTalentTreeData _003CtreeData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeNodeRowItem roverlikeTalentTreeNodeRowItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				_003CtreeData_003E5__2 = roverlikeTalentTreeNodeRowItem.TreeData;
				if (_003CtreeData_003E5__2 != null && roverlikeTalentTreeNodeRowItem.NodeList != null)
				{
					UniTask val2 = roverlikeTalentTreeNodeRowItem.NodeList.EnsureNodeItemsAsync(data.NodeList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInternalAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				goto end_IL_000e;
				IL_009d:
				val.GetResult();
				if (version == roverlikeTalentTreeNodeRowItem.RefreshVersion)
				{
					roverlikeTalentTreeNodeRowItem.ResetAllLines();
					roverlikeTalentTreeNodeRowItem.ResetAllNodes();
					roverlikeTalentTreeNodeRowItem.RefreshAllDots();
					List<RoverlikeTalentNodeData>.Enumerator enumerator = data.NodeList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoverlikeTalentNodeData current = enumerator.Current;
							roverlikeTalentTreeNodeRowItem.NodeList.GetNodeItem(current.Index)?.SetNodeActive(isActive: true);
							roverlikeTalentTreeNodeRowItem.NodeList.GetNodeItem(current.Index)?.Refresh(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Dictionary<int, bool> dictionary = ((data.Row < _003CtreeData_003E5__2.LineActiveMap.Count) ? _003CtreeData_003E5__2.LineActiveMap[data.Row] : null);
					if (dictionary != null)
					{
						Dictionary<int, bool>.Enumerator enumerator2 = dictionary.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								KeyValuePair<int, bool> current2 = enumerator2.Current;
								int key = current2.Key;
								bool value = current2.Value;
								UUIItem? solidLineByIndex = roverlikeTalentTreeNodeRowItem.GetSolidLineByIndex(key);
								UUIItem dashedLineByIndex = roverlikeTalentTreeNodeRowItem.GetDashedLineByIndex(key);
								if (solidLineByIndex != null)
								{
									solidLineByIndex.SetUIActive(value);
								}
								if (dashedLineByIndex != null)
								{
									dashedLineByIndex.SetUIActive(!value);
								}
								List<int>.Enumerator enumerator3 = roverlikeTalentTreeNodeRowItem.LineList.GetDotNodeIndicesByLineId(key).GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										int current3 = enumerator3.Current;
										UUIItem lockDotByIndex = roverlikeTalentTreeNodeRowItem.LineList.GetLockDotByIndex(current3);
										UUIItem unlockDotByIndex = roverlikeTalentTreeNodeRowItem.LineList.GetUnlockDotByIndex(current3);
										if (!_003CtreeData_003E5__2.IsDotVisible(data.Row, current3))
										{
											if (lockDotByIndex != null)
											{
												lockDotByIndex.SetUIActive(false);
											}
											if (unlockDotByIndex != null)
											{
												unlockDotByIndex.SetUIActive(false);
											}
										}
										else
										{
											if (lockDotByIndex != null)
											{
												lockDotByIndex.SetUIActive(!value);
											}
											if (unlockDotByIndex != null)
											{
												unlockDotByIndex.SetUIActive(value);
											}
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					RoverlikeTalentNodeData curSelectNode = _003CtreeData_003E5__2.CurSelectNode;
					if (curSelectNode != null && data.NodeList.Contains(curSelectNode))
					{
						curSelectNode.SetNodeToggleState?.Invoke(arg1: true, arg2: false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtreeData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtreeData_003E5__2 = null;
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

	private RoverlikeTalentTreeNodeGroupItem NodeList;

	private RoverlikeTalentTreeLineGroupItem LineList;

	private int RefreshVersion;

	private RoverlikeTalentTreeData? TreeData => RoverlikeActivityController.Instance.GetCurrentActivityData()?.TalentTreeData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoverlikeTalentTreeNodeRowData data, bool isSelected, int gridIndex)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		RefreshVersion++;
		UniTaskExtensions.Forget(RefreshInternalAsync(data, RefreshVersion));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__9))]
	public override UniTask RefreshAsync(RoverlikeTalentTreeNodeRowData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshInternalAsync_003Ed__10))]
	private UniTask RefreshInternalAsync(RoverlikeTalentTreeNodeRowData data, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshInternalAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshInternalAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override object GetKey(RoverlikeTalentTreeNodeRowData data, int displayIndex)
	{
		return data.Row;
	}

	private void ResetAllLines()
	{
		foreach (UUIItem allLine in LineList.GetAllLines())
		{
			allLine.SetUIActive(false);
		}
		foreach (UUIItem allLine2 in NodeList.GetAllLines())
		{
			allLine2.SetUIActive(false);
		}
	}

	private void ResetAllNodes()
	{
		for (int i = 0; i < 6; i++)
		{
			NodeList.GetNodeItem(i)?.SetNodeActive(isActive: false);
		}
	}

	private void RefreshAllDots()
	{
		foreach (UUIItem allDot in LineList.GetAllDots())
		{
			allDot.SetUIActive(false);
		}
	}

	private UUIItem? GetSolidLineByIndex(int index)
	{
		return LineList.GetSolidLineByIndexInLineId(index) ?? NodeList.GetSolidLineByIndexInLineId(index);
	}

	private UUIItem? GetDashedLineByIndex(int index)
	{
		return LineList.GetDashedLineByIndexInLineId(index) ?? NodeList.GetDashedLineByIndexInLineId(index);
	}
}
