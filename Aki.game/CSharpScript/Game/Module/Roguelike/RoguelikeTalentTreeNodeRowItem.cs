using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTalentTreeNodeRowItem : GridProxyAbstract<RoguelikeTalentTreeNodeRowData>
{
	private class EComponentDefine
	{
		public const int ItemNodeList = 0;

		public const int ItemLineList = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeTalentTreeNodeRowItem _003C_003E4__this;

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
			RoguelikeTalentTreeNodeRowItem roguelikeTalentTreeNodeRowItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeTalentTreeNodeRowItem.NodeList = new RoguelikeTalentTreeNodeGroupItem();
					roguelikeTalentTreeNodeRowItem.LineList = new RoguelikeTalentTreeLineGroupItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roguelikeTalentTreeNodeRowItem.NodeList.CreateThenShowByActorAsync(((UActorComponent)roguelikeTalentTreeNodeRowItem.GetItem(0)).GetOwner()),
						roguelikeTalentTreeNodeRowItem.LineList.CreateThenShowByActorAsync(((UActorComponent)roguelikeTalentTreeNodeRowItem.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private RoguelikeTalentTreeNodeRowData Data;

	private RoguelikeTalentTreeNodeGroupItem NodeList;

	private RoguelikeTalentTreeLineGroupItem LineList;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RoguelikeTalentLevelUp, OnSkillLevelUp);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeTalentLevelUp, (Delegate)new Action<int>(OnSkillLevelUp));
	}

	private void OnSkillLevelUp(int skillId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (index, flag2) in RoguelikeModel.Instance.GetTalentTreeViewModel().LineActiveMap[Data.Row])
		{
			UUIItem lineByIndex = GetLineByIndex(index);
			bool flag3 = !flag2;
			Nullable val = lineByIndex.changeColor;
			lineByIndex.SetChangeColor(flag3, ref val);
			foreach (UUIItem item in LineList.GetDotsByIndexInLineId(index))
			{
				bool flag4 = !flag2;
				val = item.changeColor;
				item.SetChangeColor(flag4, ref val);
			}
		}
	}

	public override void Refresh(RoguelikeTalentTreeNodeRowData data, bool isSelected, int gridIndex)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ResetAllLines();
		ResetAllNodes();
		RefreshAllDots();
		foreach (RoguelikeTalentTreeNodeData node in data.NodeList)
		{
			NodeList.GetNodeItem(node.Index)?.SetNodeActive(isActive: true);
			NodeList.GetNodeItem(node.Index)?.Refresh(node);
		}
		RoguelikeTalentTreeViewModel talentTreeViewModel = RoguelikeModel.Instance.GetTalentTreeViewModel();
		foreach (var (num2, flag2) in talentTreeViewModel.LineActiveMap[data.Row])
		{
			UUIItem lineByIndex = GetLineByIndex(num2);
			bool flag3 = !flag2;
			Nullable val = lineByIndex.changeColor;
			lineByIndex.SetChangeColor(flag3, ref val);
			lineByIndex.SetUIActive(true);
			foreach (UUIItem item in LineList.GetDotsByIndexInLineId(num2))
			{
				int index = RogueTalentTreeDefine.rogueLineIndex2NodeIndex(num2);
				if (!talentTreeViewModel.IsDotVisible(data.Row, index))
				{
					item.SetUIActive(false);
					continue;
				}
				bool flag4 = !flag2;
				val = item.changeColor;
				item.SetChangeColor(flag4, ref val);
				item.SetUIActive(true);
			}
		}
	}

	public override object GetKey(RoguelikeTalentTreeNodeRowData data, int displayIndex)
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

	private UUIItem? GetLineByIndex(int index)
	{
		return LineList.GetLinesByIndexInLineId(index) ?? NodeList.GetLineByIndexInLineId(index);
	}
}
