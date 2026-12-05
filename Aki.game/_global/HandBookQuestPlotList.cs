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

public class HandBookQuestPlotList : UiPanelBase, IDynamicScrollItem<HandBookPlotDynamicData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookQuestPlotList _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookQuestPlotList handBookQuestPlotList = _003C_003E4__this;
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
						goto IL_00d7;
					}
					val2 = handBookQuestPlotList.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val, ref this);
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
				val2 = handBookQuestPlotList.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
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
	private struct _003CInitChildItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookQuestPlotList _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookQuestPlotList handBookQuestPlotList = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					handBookQuestPlotList.HandBookQuestPlotTalkItem = new HandBookQuestPlotTalkItem();
					handBookQuestPlotList.HandBookQuestPlotOption = new HandBookQuestPlotOption();
					handBookQuestPlotList.HandBookQuestPlotNode = new HandBookQuestPlotNode();
					handBookQuestPlotList.HandBookQuestPlotOptionTalker = new HandBookQuestPlotOptionTalker();
					handBookQuestPlotList.AddChild(handBookQuestPlotList.HandBookQuestPlotTalkItem);
					handBookQuestPlotList.AddChild(handBookQuestPlotList.HandBookQuestPlotOption);
					UUIItem item = handBookQuestPlotList.GetItem(0);
					item.SetUIActive(false);
					UUIItem item2 = handBookQuestPlotList.GetItem(1);
					item2.SetUIActive(false);
					UUIItem item3 = handBookQuestPlotList.GetItem(2);
					item3.SetUIActive(false);
					UUIItem item4 = handBookQuestPlotList.GetItem(3);
					item4.SetUIActive(false);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						handBookQuestPlotList.HandBookQuestPlotTalkItem.CreateByActorAsync(((UActorComponent)item).GetOwner()),
						handBookQuestPlotList.HandBookQuestPlotOption.CreateByActorAsync(((UActorComponent)item2).GetOwner()),
						handBookQuestPlotList.HandBookQuestPlotNode.CreateByActorAsync(((UActorComponent)item3).GetOwner()),
						handBookQuestPlotList.HandBookQuestPlotOptionTalker.CreateByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__9>(ref val2, ref this);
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
				handBookQuestPlotList.HandBookQuestPlotOption.BindClickToggleBack(handBookQuestPlotList.OnClickOptionToggleBack);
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

	private HandBookQuestPlotTalkItem? HandBookQuestPlotTalkItem;

	private HandBookQuestPlotOption? HandBookQuestPlotOption;

	private HandBookQuestPlotNode? HandBookQuestPlotNode;

	private HandBookQuestPlotOptionTalker? HandBookQuestPlotOptionTalker;

	private TSelectedOpenCallback? OnClickOptionToggleBack;

	private TRefreshNode? OnRefreshNode;

	public HandBookPlotDynamicData? OptionData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__9))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor? GetUsingItem(HandBookPlotDynamicData data)
	{
		if (data.TalkOption != null)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		if (data.OptionTalker == true)
		{
			AActor owner2 = ((UActorComponent)GetItem(3)).GetOwner();
			return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		}
		if (!string.IsNullOrEmpty(data.NodeText))
		{
			AActor owner3 = ((UActorComponent)GetItem(2)).GetOwner();
			return (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null);
		}
		AActor owner4 = ((UActorComponent)GetItem(0)).GetOwner();
		return (AUIBaseActor?)(object)((owner4 is AUIBaseActor) ? owner4 : null);
	}

	public void Update(HandBookPlotDynamicData data, int index)
	{
		OptionData = data;
		HandBookQuestPlotTalkItem?.SetUiActive(visibility: false);
		HandBookQuestPlotOption?.SetUiActive(visibility: false);
		HandBookQuestPlotNode?.SetUiActive(visibility: false);
		HandBookQuestPlotOptionTalker?.SetUiActive(visibility: false);
		if (!string.IsNullOrEmpty(data.NodeText))
		{
			HandBookQuestPlotNode?.SetUiActive(visibility: true);
			HandBookQuestPlotNode?.RefreshByNodeText(data.NodeText);
		}
		else if (data.TalkOption != null)
		{
			HandBookQuestPlotOption?.SetUiActive(visibility: true);
			HandBookQuestPlotOption.RefreshByOption(data.TalkOption, data.PlotId, data.TalkItemId, data.OptionIndex.GetValueOrDefault(), data.IsChoseOption == true);
		}
		else if (data.OptionTalker == true)
		{
			HandBookQuestPlotOptionTalker?.SetUiActive(visibility: true);
			string playerName = FunctionModel.Instance.GetPlayerName();
			string text = ConfigMultiTextLang.GetLocalTextNew("ColonTag", (string)null) ?? "";
			string title = ((playerName != "") ? (playerName + text + " ") : "");
			HandBookQuestPlotOptionTalker?.RefreshByText(title);
		}
		else
		{
			HandBookQuestPlotTalkItem?.SetUiActive(visibility: true);
			HandBookQuestPlotTalkItem.Refresh(data.TalkOwnerName, data.TalkText, data.PlotAudio);
		}
		if (OnRefreshNode != null)
		{
			OnRefreshNode(data.BelongToNode);
		}
	}

	public void ClearItem()
	{
		Destroy();
	}

	public void BindClickOptionToggleBack(TSelectedOpenCallback onClickToggle)
	{
		OnClickOptionToggleBack = onClickToggle;
	}

	public void BindOnRefreshNode(TRefreshNode func)
	{
		OnRefreshNode = func;
	}

	public UUIExtendToggle? GetOptionToggle()
	{
		return HandBookQuestPlotOption?.Toggle;
	}
}
