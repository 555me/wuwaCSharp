using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketCellItem : GridProxyAbstract<SolarSchoolScratchTicketCellData>
{
	private class EComponent
	{
		public const int RewardButton = 0;

		public const int BgIcon = 1;

		public const int RewardRoot = 2;

		public const int ReceivedItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScratchTicketCellItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScratchTicketCellItem solarSchoolScratchTicketCellItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolScratchTicketCellItem.ItemGrid = new SmallItemGrid();
					UniTask val = solarSchoolScratchTicketCellItem.ItemGrid.CreateThenShowByResourceIdAsync("UiItem_ItemBaseB", solarSchoolScratchTicketCellItem.GetItem(2));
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
				solarSchoolScratchTicketCellItem.ItemGrid.BindOnExtendToggleClicked(solarSchoolScratchTicketCellItem.OnRewardItemClick);
				solarSchoolScratchTicketCellItem.ItemGrid.BindOnCanExecuteChange(solarSchoolScratchTicketCellItem.CanRewardItemChangeToggle);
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

	private SolarSchoolScratchTicketCellData? CellData;

	private Action<SolarSchoolScratchTicketCellData>? ClickCallBack;

	public UiBehaviorLevelSequence? UiLevelSequence;

	private SmallItemGrid? ItemGrid;

	private readonly Action<MediumItemGridExtendCallback> OnRewardItemClick = (MediumItemGridExtendCallback callbackParameter) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRewardButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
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

	protected override void OnBeforeShow()
	{
		UiLevelSequence.AddSequenceFinishEvent("RevaelA", OnRevealAnimationFinish);
	}

	public override void Refresh(SolarSchoolScratchTicketCellData data, bool isSelected, int gridIndex)
	{
		RefreshUi(data);
	}

	public void RefreshByResultData(SolarSchoolScratchTicketCellData cellData, ScratchTicketRewardResult resultData)
	{
		CellData = cellData;
		if (resultData.SequenceType != ECellSequenceType.Warning && resultData.SequenceType != ECellSequenceType.Reveal)
		{
			RefreshUi(CellData);
		}
		PlaySequence(resultData.SequenceType);
	}

	private void RefreshUi(SolarSchoolScratchTicketCellData data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CellData = data;
		Nullable val = (data.IsRevealed ? data.PlacedReward : ((Nullable)null));
		if (!val.HasValue)
		{
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(false);
			((UUIItem)GetSprite(1)).SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		SolarSchoolReward value = val.Value;
		string rewardIconPath = SolarSchoolConfig.Instance.GetRewardIconPath(value);
		if (!string.IsNullOrEmpty(rewardIconPath))
		{
			ItemGrid.SetIconByPath(rewardIconPath);
		}
		ItemGrid.SetBottomText(value.Value.ToString());
		ItemGrid.SetBottomTextVisible(bVisible: true);
	}

	private void PlaySequence(ECellSequenceType sequenceType)
	{
		switch (sequenceType)
		{
		case ECellSequenceType.Center:
		case ECellSequenceType.Last:
			UiLevelSequence.PlaySequence("Strike");
			break;
		case ECellSequenceType.Left:
			UiLevelSequence.PlaySequence("StrikeL");
			break;
		case ECellSequenceType.Right:
			UiLevelSequence.PlaySequence("StrikeR");
			break;
		case ECellSequenceType.Top:
			UiLevelSequence.PlaySequence("StrikeA");
			break;
		case ECellSequenceType.Bottom:
			UiLevelSequence.PlaySequence("StrikeB");
			break;
		case ECellSequenceType.Warning:
			UiLevelSequence.PlaySequence("Warning");
			break;
		case ECellSequenceType.Reveal:
			UiLevelSequence.PlaySequence("RevaelA");
			break;
		}
	}

	protected override void OnBeforeHide()
	{
		UiLevelSequence.RemoveSequenceFinishEvent("RevaelA", OnRevealAnimationFinish);
	}

	private void OnRevealAnimationFinish(string _)
	{
		RefreshUi(CellData);
		UiLevelSequence.PlaySequence("RevaelB");
	}

	private void OnClickRewardButton()
	{
		ClickCallBack?.Invoke(CellData);
	}

	public void SetClickCallback(Action<SolarSchoolScratchTicketCellData> callback)
	{
		ClickCallBack = callback;
	}

	private bool CanRewardItemChangeToggle(object? data, bool isForcedSelect, EToggleState toggleState)
	{
		return false;
	}
}
