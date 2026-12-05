using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeRowItem : GridProxyAbstract<TrapDefenseTalentTreeRowData>
{
	private class EComponentDefine
	{
		public const int ItemNodeList = 0;

		public const int ItemLineList = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseTalentTreeRowItem _003C_003E4__this;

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
			TrapDefenseTalentTreeRowItem trapDefenseTalentTreeRowItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseTalentTreeRowItem.NodeList = new TrapDefenseTalentTreeRowNodeListItem();
					trapDefenseTalentTreeRowItem.LineList = new TrapDefenseTalentTreeRowLineListItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						trapDefenseTalentTreeRowItem.NodeList.CreateThenShowByActorAsync(((UActorComponent)trapDefenseTalentTreeRowItem.GetItem(0)).GetOwner()),
						trapDefenseTalentTreeRowItem.LineList.CreateThenShowByActorAsync(((UActorComponent)trapDefenseTalentTreeRowItem.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private TrapDefenseTalentTreeRowNodeListItem NodeList;

	private TrapDefenseTalentTreeRowLineListItem LineList;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(TrapDefenseTalentTreeRowData data, bool isSelected, int gridIndex)
	{
		ResetAllLines();
		ResetAllNodes();
		RefreshAllDots();
		foreach (TrapDefenseTalentTreeNodeData node in data.NodeList)
		{
			NodeList.GetNodeItem(node.Index)?.SetNodeActive(isActive: true);
			NodeList.GetNodeItem(node.Index)?.Refresh(node);
		}
		foreach (KeyValuePair<int, ETrapDefenseTalentTreePathType> item5 in TrapDefenseModel.Instance.TalentTreeData.LineTypeMap[data.Row])
		{
			int key = item5.Key;
			ETrapDefenseTalentTreePathType value = item5.Value;
			(UUIItem, UUIItem)? linesByIndex = GetLinesByIndex(key);
			if (!linesByIndex.HasValue)
			{
				continue;
			}
			UUIItem item = linesByIndex.Value.Item1;
			UUIItem item2 = linesByIndex.Value.Item2;
			item.SetUIActive(value == ETrapDefenseTalentTreePathType.Solid);
			item2.SetUIActive(value == ETrapDefenseTalentTreePathType.Dashed);
			foreach (var item6 in LineList.GetDotsByIndexInLineId(key))
			{
				UUIItem item3 = item6.Item1;
				UUIItem item4 = item6.Item2;
				int index = TrapDefenseDefine.LineIndex2NodeIndex(key);
				if (!TrapDefenseModel.Instance.TalentTreeData.IsDotVisible(data.Row, index))
				{
					item3.SetUIActive(false);
					item4.SetUIActive(false);
				}
				else if (item3.IsUIActiveInHierarchy())
				{
					item4.SetUIActive(false);
				}
				else
				{
					item3.SetUIActive(value == ETrapDefenseTalentTreePathType.Solid);
					item4.SetUIActive(value == ETrapDefenseTalentTreePathType.Dashed);
				}
			}
		}
	}

	public override object GetKey(TrapDefenseTalentTreeRowData data, int displayIndex)
	{
		return data.Row;
	}

	private void ResetAllLines()
	{
		List<UUIItem> allLines = LineList.GetAllLines();
		for (int i = 0; i < allLines.Count; i++)
		{
			UUIItem val = allLines[i];
			val.SetUIActive(false);
			if (i < 8)
			{
				val.SetStretchRight(-8.5f);
			}
		}
		foreach (UUIItem allLine in NodeList.GetAllLines())
		{
			allLine.SetUIActive(false);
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

	private (UUIItem, UUIItem)? GetLinesByIndex(int index)
	{
		return LineList.GetLinesByIndexInLineId(index) ?? NodeList.GetLinesByIndexInLineId(index);
	}
}
