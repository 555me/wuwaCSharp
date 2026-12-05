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

public class ShipTowerDescLeftPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TextureIndexBg = 0;

		public const int TxtIndex = 1;

		public const int TextureEndlessNode = 2;

		public const int TxtStageName = 3;

		public const int TxtScore = 4;

		public const int TxtDesc = 5;

		public const int VLayoutScoreTarget = 6;

		public const int MLayoutReward = 7;

		public const int ItemReward = 8;

		public const int BtnRewardDetail = 9;

		public const int RewardTipRoot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerDescLeftPanel _003C_003E4__this;

		public ShipTowerStageData data;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerDescLeftPanel shipTowerDescLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerDescLeftPanel.StageData = data;
					UniTask val = shipTowerDescLeftPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerDescLeftPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerDescLeftPanel shipTowerDescLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerDescLeftPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				shipTowerDescLeftPanel.ScoreInfoLayout = new GenericLayout<ShipTowerScoreInfoItem, ShipTowerScoreInfoData>((UUILayoutBase)(object)shipTowerDescLeftPanel.GetVerticalLayout(6), () => new ShipTowerScoreInfoItem());
				UUIMultiTemplateLayout multiTemplateLayout = shipTowerDescLeftPanel.GetMultiTemplateLayout(7);
				shipTowerDescLeftPanel.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)multiTemplateLayout, shipTowerDescLeftPanel.CreateRewardItemGrid);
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

	private ShipTowerStageData? StageData;

	private GenericLayout<ShipTowerScoreInfoItem, ShipTowerScoreInfoData>? ScoreInfoLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem item, ShipTowerStageData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIMultiTemplateLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBtnRewardDetailClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonItemSmallItemGrid CreateRewardItemGrid()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => StageData.IsPassed()
		};
	}

	protected override void OnBeforeShow()
	{
		UpdateData(StageData);
	}

	public void UpdateViewAndShow(ShipTowerStageData data)
	{
		StageData = data;
		if (GetActive())
		{
			UpdateData(StageData);
		}
		else
		{
			SetActive(visibility: true);
		}
	}

	private void UpdateData(ShipTowerStageData data)
	{
		StageData = data;
		UpdateIndex();
		GetText(3).ShowTextNew(StageData.TitleKey);
		string textStringId = "GhostShipPoint_Text";
		UUIText text = GetText(4);
		LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(StageData.CurrentScore.ToString()));
		GetText(5).ShowTextNew(StageData.DescKey);
		UpdateName();
		ScoreInfoLayout?.RefreshByData(StageData.GetTargetScoreInfoList());
		List<TItem> passUnlockBuffList = StageData.GetPassUnlockBuffList();
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(passUnlockBuffList.Count > 0);
		}
		if (passUnlockBuffList.Count > 0)
		{
			RewardLayout?.RefreshByData(passUnlockBuffList);
		}
	}

	private void UpdateIndex()
	{
		bool isEndLess = StageData.IsEndLess;
		((UUIItem)GetTexture(2)).SetUIActive(isEndLess);
		((UUIItem)GetTexture(0)).SetUIActive(!isEndLess);
		if (!isEndLess)
		{
			GetText(1).SetText(StageData.OrderIndex.ToString(), true);
		}
	}

	private void UpdateName()
	{
	}

	private void OnBtnRewardDetailClick()
	{
		StageData?.OpenViewPassBuffShow();
	}
}
