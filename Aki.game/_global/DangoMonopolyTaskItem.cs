using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyTaskItem : GridProxyAbstract<DangoMonopolyTaskData>
{
	private enum EChildType
	{
		ItemReward,
		TxtDesc,
		TxtProgressDesc,
		BtnJump,
		BtnReceive,
		TxtProgress,
		SpriteCompleted,
		TxtJump,
		TxtReceive,
		ItemReceiveRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyTaskItem dangoMonopolyTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)dangoMonopolyTaskItem).OnBeforeStartAsync();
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
				dangoMonopolyTaskItem.RewardItem = new SmallItemGrid();
				dangoMonopolyTaskItem.RewardItem.Initialize(((UActorComponent)dangoMonopolyTaskItem.GetItem(0)).GetOwner());
				dangoMonopolyTaskItem.RewardItem.BindOnExtendToggleClicked(dangoMonopolyTaskItem.OnClickReward);
				dangoMonopolyTaskItem.RewardItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
				dangoMonopolyTaskItem.GetText(7).ShowTextNew("DangoMonopoly_title_9");
				dangoMonopolyTaskItem.GetText(8).ShowTextNew("DangoMonopoly_title_8");
				dangoMonopolyTaskItem.GetText(5).ShowTextNew("DangoMonopoly_title_10");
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

	private DangoMonopolyTaskData ItemData;

	public Action<DangoMonopolyTaskData>? ClickCallBack;

	private SmallItemGrid RewardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(0, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickReceive)),
			(3, new Action(OnClickJump))
		};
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

	protected override void OnStart()
	{
		GetText(5).ShowTextNew("DangoMonopoly_title_10");
	}

	private void OnClickReward(MediumItemGridExtendCallback _)
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemData.RewardItemId);
	}

	public override void Refresh(DangoMonopolyTaskData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		GetText(1).ShowTextNew(ItemData.TaskDesc);
		UpdateProgressDesc();
		UpdateReward();
		UpdateState();
	}

	private void UpdateProgressDesc()
	{
		UUIText text = GetText(2);
		bool flag = ItemData.TotalProgress > 0;
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			string text2 = $"({ItemData.Progress}/{ItemData.TotalProgress})";
			text.SetText(text2, true);
		}
	}

	private void UpdateReward()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		int rewardItemCount = ItemData.RewardItemCount;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = ItemData,
			ItemConfigId = ItemData.RewardItemId,
			BottomText = ((rewardItemCount > 0) ? $"{rewardItemCount}" : ""),
			IsReceivedVisible = ((int)ItemData.TaskState == 2)
		};
		RewardItem.Apply(parameters);
	}

	private void UpdateState()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected I4, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(5);
		UUISprite sprite = GetSprite(6);
		UUIButtonComponent button = GetButton(4);
		UUIButtonComponent button2 = GetButton(3);
		UUIItem item = GetItem(9);
		bool flag = ItemData.Source != 0;
		((UUIItem)sprite).SetUIActive(false);
		((UUIItem)text).SetUIActive(false);
		((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		item.SetUIActive(false);
		DangoMonopolyTaskState taskState = ItemData.TaskState;
		switch ((int)taskState)
		{
		case 0:
			((UUIItem)text).SetUIActive(!flag);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(flag);
			break;
		case 1:
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			item.SetUIActive(true);
			break;
		case 2:
			((UUIItem)sprite).SetUIActive(true);
			break;
		}
	}

	private void OnClickReceive()
	{
		ClickCallBack?.Invoke(ItemData);
	}

	private void OnClickJump()
	{
		UiManager.Instance.CloseView(EUiViewName.DangoMonopolyTaskView);
		ItemData.JumpSource();
	}
}
