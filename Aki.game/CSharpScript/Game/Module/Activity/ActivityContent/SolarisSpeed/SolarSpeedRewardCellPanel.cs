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

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

internal class SolarSpeedRewardCellPanel : GridProxyAbstract<ISolarSpeedRewardCellPanelData>
{
	private class ERewardCellComponent
	{
		public const int NameText = 0;

		public const int NumberText = 1;

		public const int ContentLayout = 2;

		public const int ContentCellItem = 3;

		public const int ConfirmButtonItem = 4;

		public const int RightText = 5;

		public const int DoneSprite = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedRewardCellPanel _003C_003E4__this;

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
			SolarSpeedRewardCellPanel solarSpeedRewardCellPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)solarSpeedRewardCellPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				solarSpeedRewardCellPanel.RewardItems = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)solarSpeedRewardCellPanel.GetHorizontalLayout(2), solarSpeedRewardCellPanel.BuildRewardSmallItemGrid);
				solarSpeedRewardCellPanel.ButtonItem = new ButtonItem(solarSpeedRewardCellPanel.GetItem(4));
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

	private GenericLayout<CommonItemSmallItemGrid, TItem> RewardItems;

	private ButtonItem ButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ISolarSpeedRewardCellPanelData data, bool isSelected, int gridIndex)
	{
		OpenParam = data;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), data.TitleTextId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.ProgressTextId, data.ProgressTextArgs);
		ButtonItem?.SetUiActive(data.ButtonActive);
		if (data.ButtonActive)
		{
			ButtonItem?.SetFunction(HandleOnClickReward);
			ButtonItem?.SetLocalTextNew(data.ButtonTextId);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.RightActive);
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.DoneSpriteActive);
		}
		RewardItems?.RefreshByData(data.ItemsData);
	}

	private CommonItemSmallItemGrid BuildRewardSmallItemGrid()
	{
		return new CommonItemSmallItemGrid();
	}

	private void HandleOnClickReward(int _)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ISolarSpeedRewardCellPanelData solarSpeedRewardCellPanelData = OpenParam as ISolarSpeedRewardCellPanelData;
		ActivitySolarSpeedController.Instance.RequestTeamParkourRewardRequest(solarSpeedRewardCellPanelData.RewardId);
	}
}
