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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightTalentGridPanel : UiPanelBase, IGridProxy<List<MotorFightTalentData>>
{
	private class EComponents
	{
		public const int Pos1 = 0;

		public const int Pos2 = 1;

		public const int Pos3 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<MotorFightTalentData> dataList;

		public MotorFightTalentGridPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightTalentGridPanel motorFightTalentGridPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<MotorFightTalentData>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MotorFightTalentData current = enumerator.Current;
							UUIItem item = motorFightTalentGridPanel.GetItem(current.Row);
							MotorFightTalentNodeItem motorFightTalentNodeItem = ((motorFightTalentGridPanel.TalentNodeItemList.Count > current.Row) ? motorFightTalentGridPanel.TalentNodeItemList[current.Row] : null);
							if (motorFightTalentNodeItem != null)
							{
								motorFightTalentNodeItem.Refresh();
								continue;
							}
							MotorFightTalentGridPanel motorFightTalentGridPanel2 = motorFightTalentGridPanel;
							MotorFightTalentNodeItem talentNode = new MotorFightTalentNodeItem(item, current, motorFightTalentGridPanel.RootItem);
							list.Add(UniTaskExtensions.ContinueWith(talentNode.CreateThenShowByResourceIdAsync("UiItem_MotorFightSkillTog", item), (Action)(() =>
							{
								talentNode.OnClickCallback = motorFightTalentGridPanel2.OnSelectTalentNode;
								talentNode.Refresh();
							})));
							if (motorFightTalentGridPanel.TalentNodeItemList.Count <= current.Row)
							{
								int num2 = current.Row - motorFightTalentGridPanel.TalentNodeItemList.Count + 1;
								for (int num3 = 0; num3 < num2; num3++)
								{
									motorFightTalentGridPanel.TalentNodeItemList.Add(null);
								}
							}
							motorFightTalentGridPanel.TalentNodeItemList[current.Row] = talentNode;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__16>(ref val2, ref this);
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

	private readonly List<MotorFightTalentNodeItem> TalentNodeItemList = new List<MotorFightTalentNodeItem>();

	public Action<MotorFightTalentNodeItem> OnSelectTalentNode = (MotorFightTalentNodeItem technologyNode) =>
	{
	};

	public IScrollViewDelegate<IGridProxy<List<MotorFightTalentData>>, List<MotorFightTalentData>>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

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

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__16))]
	public UniTask RefreshAsync(List<MotorFightTalentData> dataList, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(List<MotorFightTalentData> data, int gridIndex)
	{
		return GridIndex;
	}
}
