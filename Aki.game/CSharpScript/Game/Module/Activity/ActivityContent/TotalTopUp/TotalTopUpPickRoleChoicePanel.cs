using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleChoicePanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPickRoleChoicePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPickRoleChoicePanel totalTopUpPickRoleChoicePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int num2 = 0;
					while (true)
					{
						if (num2 >= totalTopUpPickRoleChoicePanel.RewardDataList.Count)
						{
							UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val2 = val.GetAwaiter();
							if (val2.IsCompleted)
							{
								break;
							}
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
							return;
						}
						ITotalTopUpPickRoleRewardItemData data = totalTopUpPickRoleChoicePanel.RewardDataList[num2];
						if (num2 < totalTopUpPickRoleChoicePanel.PosNodeList.Length)
						{
							int name = totalTopUpPickRoleChoicePanel.PosNodeList[num2];
							TotalTopUpPickRoleRewardItem totalTopUpPickRoleRewardItem = new TotalTopUpPickRoleRewardItem(data);
							totalTopUpPickRoleRewardItem.SetSelectCallback(totalTopUpPickRoleChoicePanel.OnClickItemCallback);
							totalTopUpPickRoleChoicePanel.RewardItems.Add(totalTopUpPickRoleRewardItem);
							UniTask item = totalTopUpPickRoleRewardItem.CreateByResourceIdAsync("UiItem_TotalTopUpTogRoleTrial", totalTopUpPickRoleChoicePanel.GetItem(name));
							list.Add(item);
							num2++;
							continue;
						}
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Index", num2);
						buffer[1] = ("DataLength", totalTopUpPickRoleChoicePanel.RewardDataList.Count);
						TotalTopUpUtil.Error("角色试用奖励位置节点不存在", buffer);
						goto end_IL_000e;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				List<TotalTopUpPickRoleRewardItem>.Enumerator enumerator = totalTopUpPickRoleChoicePanel.RewardItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetUiActive(visibility: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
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

	private readonly int[] PosNodeList = new int[4] { 0, 1, 2, 3 };

	private readonly List<TotalTopUpPickRoleRewardItem> RewardItems = new List<TotalTopUpPickRoleRewardItem>();

	private Action<ITotalTopUpPickRoleRewardItemData>? SelectCallBack;

	private readonly List<ITotalTopUpPickRoleRewardItemData> RewardDataList;

	public TotalTopUpPickRoleChoicePanel(List<ITotalTopUpPickRoleRewardItemData> rewardDataList)
	{
		RewardDataList = rewardDataList;
	}

	public void SetSelectCallback(Action<ITotalTopUpPickRoleRewardItemData> callback)
	{
		SelectCallBack = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		int[] posNodeList = PosNodeList;
		foreach (int item in posNodeList)
		{
			ComponentRegisterInfos.Add((item, typeof(UUIItem)));
		}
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

	private void OnClickItemCallback(ITotalTopUpPickRoleRewardItemData data)
	{
		SelectItem(data.Index);
	}

	public void SelectItem(int index)
	{
		for (int i = 0; i < RewardItems.Count; i++)
		{
			TotalTopUpPickRoleRewardItem totalTopUpPickRoleRewardItem = RewardItems[i];
			bool selected = i == index;
			totalTopUpPickRoleRewardItem.SetSelected(selected);
		}
		if (SelectCallBack != null)
		{
			ITotalTopUpPickRoleRewardItemData obj = RewardDataList[index];
			SelectCallBack(obj);
		}
	}
}
