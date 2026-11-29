using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityTurntableGrid : UiPanelBase
{
	private class EGridComponents
	{
		public const int Icon = 0;

		public const int SpriteQuality = 1;

		public const int TxtCount = 2;

		public const int PanelReward = 3;

		public const int PanelCount = 4;

		public const int Button = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableGrid _003C_003E4__this;

		public ITurntableReward reward;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableGrid activityTurntableGrid = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num != 0)
				{
					activityTurntableGrid.RewardId = reward.Id;
					activityTurntableGrid.IsSpecial = reward.IsSpecial;
					int loadingCount = 0;
					CustomPromise<int> loadingPromise = new CustomPromise<int>();
					Action<bool> action = (bool finished) =>
					{
						loadingCount++;
						if (loadingCount == 2)
						{
							loadingPromise.SetResult(0);
						}
					};
					activityTurntableGrid.ItemId = reward.RewardItem.ItemData.ItemId;
					activityTurntableGrid.SetItemIcon(activityTurntableGrid.GetTexture(0), activityTurntableGrid.ItemId, null, action);
					int num2 = InventoryConfig.Instance.GetItemConfigData(reward.RewardItem.ItemData.ItemId)?.QualityId ?? 0;
					activityTurntableGrid.IsGoldenQuality = num2 == 5;
					string resourceId = $"SP_TurntableQuality{num2}";
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					activityTurntableGrid.SetSpriteByPath(resourcePath, activityTurntableGrid.GetSprite(1), setSize: false, null, action);
					activityTurntableGrid.GetText(2).SetText(reward.RewardItem.Count.ToString(), true);
					activityTurntableGrid.SetRewardClaimed(reward.IsClaimed);
					val = loadingPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CRefresh_003Ed__7>(ref val, ref this);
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

	public int RewardId;

	public bool IsGoldenQuality;

	public bool IsSpecial;

	private int ItemId;

	private const int REFRESH_LOADING_COUNT = 2;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(ButtonClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__7))]
	public UniTask Refresh(ITurntableReward reward)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reward = reward;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRewardClaimed(bool isClaimed)
	{
		((UUIItem)GetTexture(0)).SetUIActive(!isClaimed);
		GetItem(3).SetUIActive(isClaimed);
		GetItem(4).SetUIActive(!isClaimed);
	}

	public void Rotate(float changeAngle)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		float num = ((USceneComponent)GetItem(4)).RelativeRotation.Yaw + changeAngle;
		UUIItem? item = GetItem(4);
		FRotator val = new FRotator(0f, num, 0f);
		item.SetUIRelativeRotation(ref val);
	}

	private void ButtonClicked()
	{
		if (ItemId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}
}
