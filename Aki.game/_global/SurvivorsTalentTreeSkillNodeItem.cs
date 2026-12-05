using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsTalentTreeSkillNodeItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshNodeAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentTreeSkillNodeItem _003C_003E4__this;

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
			SurvivorsTalentTreeSkillNodeItem survivorsTalentTreeSkillNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsTalentTreeSkillNodeItem.RefreshNodeAsyncByData(survivorsTalentTreeSkillNodeItem.NodeData);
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
	private struct _003CRefreshNodeAsyncByData_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentNode talentNode;

		public SurvivorsTalentTreeSkillNodeItem _003C_003E4__this;

		private bool _003CisUpgraded_003E5__2;

		private bool _003CcanUpgrade_003E5__3;

		private bool _003CisEnough_003E5__4;

		private bool _003ClastNodeUpgraded_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentTreeSkillNodeItem survivorsTalentTreeSkillNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				}
				if (talentNode != null)
				{
					survivorsTalentTreeSkillNodeItem.NodeData = talentNode;
					Nullable talentTreeNode = SurvivorsRogueConfig.Instance.GetTalentTreeNode(talentNode.NodeId);
					ESurvivorsTalentNodeStatus status = talentNode.Status;
					_003CisUpgraded_003E5__2 = status == ESurvivorsTalentNodeStatus.Upgraded;
					_003CcanUpgrade_003E5__3 = status == ESurvivorsTalentNodeStatus.CanUpgrade;
					SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
					_003CisEnough_003E5__4 = activityData.IsEnoughUpgradeNode(talentNode);
					_003ClastNodeUpgraded_003E5__5 = activityData.IsPreNodeUpgraded(talentNode);
					UniTask[] array = new UniTask[2];
					SurvivorsTalentTree value = talentTreeNode.Value;
					array[0] = survivorsTalentTreeSkillNodeItem.SetSpriteAsync(value.Icon, survivorsTalentTreeSkillNodeItem.GetSprite(1), setSize: false);
					value = talentTreeNode.Value;
					array[1] = survivorsTalentTreeSkillNodeItem.SetSpriteAsync(value.Icon, survivorsTalentTreeSkillNodeItem.GetSprite(3), setSize: false);
					UniTask val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNodeAsyncByData_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
				goto end_IL_000e;
				IL_013f:
				val.GetResult();
				survivorsTalentTreeSkillNodeItem.GetItem(0).SetUIActive(_003CisUpgraded_003E5__2);
				survivorsTalentTreeSkillNodeItem.GetItem(2).SetUIActive(!_003CisUpgraded_003E5__2);
				survivorsTalentTreeSkillNodeItem.GetItem(5).SetUIActive(_003CcanUpgrade_003E5__3 & _003CisEnough_003E5__4 & _003ClastNodeUpgraded_003E5__5);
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

	private SurvivorsTalentNode? NodeData;

	public Action<SurvivorsTalentNode, UUIExtendToggle>? OnClickToggleBack;

	public SurvivorsTalentNode? Node => NodeData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnClickToggle)) };
	}

	[AsyncStateMachine(typeof(_003CRefreshNodeAsyncByData_003Ed__5))]
	public UniTask RefreshNodeAsyncByData(SurvivorsTalentNode? talentNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNodeAsyncByData_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.talentNode = talentNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNodeAsyncByData_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	public void SelectNode()
	{
		OnClickToggle((EToggleState)1);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickToggleBack?.Invoke(NodeData, GetExtendToggle(6));
	}
}
