using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameBpRewardTemplateItem : UiPanelBase
{
	private class EComponents
	{
		public const int LevelText = 0;

		public const int PaidRewardRoot = 1;

		public const int LimitedRewardRow = 2;

		public const int LimitedRewardRoot = 3;

		public const int BackgroundSprite = 4;

		public const int ExtraLimitedRewardRoot = 5;

		public const int ExtraPaidRewardRoot = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimRewardAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardTemplateItem _003C_003E4__this;

		public ActivityBpTargetRewardType type;

		private int _003CactivityId_003E5__2;

		private int _003CrewardId_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardTemplateItem diceGameBpRewardTemplateItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0064;
				}
				if (diceGameBpRewardTemplateItem.HasData && !diceGameBpRewardTemplateItem.Pending)
				{
					_003CactivityId_003E5__2 = diceGameBpRewardTemplateItem.Data.ActivityId;
					_003CrewardId_003E5__3 = diceGameBpRewardTemplateItem.Data.Config.Id;
					diceGameBpRewardTemplateItem.Pending = true;
					diceGameBpRewardTemplateItem.Refresh(diceGameBpRewardTemplateItem.Data);
					goto IL_0064;
				}
				goto end_IL_000e;
				IL_0064:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = ActivityController.Instance.ClaimBpTargetRewardAsync(_003CactivityId_003E5__2, _003CrewardId_003E5__3, type).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClaimRewardAsync_003Ed__22>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						diceGameBpRewardTemplateItem.Pending = false;
						if (diceGameBpRewardTemplateItem.HasData && !diceGameBpRewardTemplateItem.IsDestroyOrDestroying && diceGameBpRewardTemplateItem.Data.ActivityId == _003CactivityId_003E5__2 && diceGameBpRewardTemplateItem.Data.Config.Id == _003CrewardId_003E5__3)
						{
							diceGameBpRewardTemplateItem.Refresh(diceGameBpRewardTemplateItem.Data);
						}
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

	private const int FirstRewardIndex = 0;

	private const int SecondRewardIndex = 1;

	private const string LargeDoubleRowBackgroundName = "SP_DiceRewardItemLA";

	private const string LargeSingleRowBackgroundName = "SP_DiceRewardItemLB";

	private const string SmallDoubleRowBackgroundName = "SP_DiceRewardItemSA";

	private const string SmallSingleRowBackgroundName = "SP_DiceRewardItemSB";

	private readonly bool IsLarge;

	private SmallItemGrid? LimitRewardItem;

	private SmallItemGrid? LimitRewardItemExtra;

	private SmallItemGrid? PaidRewardItem;

	private SmallItemGrid? PaidRewardItemExtra;

	private DiceGameBpRewardData Data;

	private bool HasData;

	private bool Pending;

	public DiceGameBpRewardTemplateItem(bool isLarge)
	{
		IsLarge = isLarge;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		if (IsLarge)
		{
			ComponentRegisterInfos.Add((5, typeof(UUIItem)));
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		}
	}

	protected override void OnStart()
	{
		PaidRewardItem = CreateRewardItem(GetItem(1), (ActivityBpTargetRewardType)0);
		LimitRewardItem = CreateRewardItem(GetItem(3), (ActivityBpTargetRewardType)1);
		if (IsLarge)
		{
			LimitRewardItemExtra = CreateRewardItem(GetItem(5), (ActivityBpTargetRewardType)1);
			PaidRewardItemExtra = CreateRewardItem(GetItem(6), (ActivityBpTargetRewardType)0);
		}
	}

	internal void Refresh(DiceGameBpRewardData data)
	{
		Data = data;
		HasData = true;
		bool reached = data.CurrentLevel >= data.Config.Level;
		bool received = ActivityModel.Instance.IsBpLevelTaken(data.ActivityId, data.Config.Level, (ActivityBpTargetRewardType)0);
		bool received2 = ActivityModel.Instance.IsBpLevelTaken(data.ActivityId, data.Config.Level, (ActivityBpTargetRewardType)1);
		bool pending = Pending || ActivityController.Instance.IsBpRewardPending();
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(data.Config.Level.ToString());
		}
		RefreshRewardItem(PaidRewardItem, GetItem(1), data.Config.PaidDropId, 0, reached, received, pending);
		RefreshRewardItem(LimitRewardItem, GetItem(3), data.Config.LimitDropId, 0, reached, received2, pending, data.ShowLimitedRewards);
		if (IsLarge)
		{
			RefreshRewardItem(PaidRewardItemExtra, GetItem(6), data.Config.PaidDropId, 1, reached, received, pending);
			RefreshRewardItem(LimitRewardItemExtra, GetItem(5), data.Config.LimitDropId, 1, reached, received2, pending, data.ShowLimitedRewards);
		}
		bool flag = data.ShowLimitedRewards && data.Config.LimitDropId > 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RefreshBackground(flag);
	}

	private void RefreshBackground(bool showLimitedRow)
	{
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			string resourceId;
			if (IsLarge)
			{
				resourceId = (showLimitedRow ? "SP_DiceRewardItemLA" : "SP_DiceRewardItemLB");
			}
			else
			{
				resourceId = (showLimitedRow ? "SP_DiceRewardItemSA" : "SP_DiceRewardItemSB");
			}
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), sprite, setSize: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		PaidRewardItem?.UnBindOnExtendToggleClicked();
		PaidRewardItemExtra?.UnBindOnExtendToggleClicked();
		LimitRewardItem?.UnBindOnExtendToggleClicked();
		LimitRewardItemExtra?.UnBindOnExtendToggleClicked();
		HasData = false;
		LimitRewardItem = null;
		LimitRewardItemExtra = null;
		PaidRewardItem = null;
		PaidRewardItemExtra = null;
	}

	private SmallItemGrid? CreateRewardItem(UUIItem? item, ActivityBpTargetRewardType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		if (val == null)
		{
			return null;
		}
		SmallItemGrid smallItemGrid = new SmallItemGrid();
		smallItemGrid.Initialize(val);
		smallItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		smallItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback callback) =>
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			if (callback.Data is TItem tItem)
			{
				bool flag = HasData && ActivityModel.Instance.IsBpLevelTaken(Data.ActivityId, Data.Config.Level, type);
				bool num = HasData && Data.CurrentLevel >= Data.Config.Level;
				bool flag2 = (int)type == 0 || Data.ShowLimitedRewards;
				if ((num & flag2) && !flag)
				{
					if (!Pending && !ActivityController.Instance.IsBpRewardPending())
					{
						UniTaskExtensions.Forget(ClaimRewardAsync(type));
					}
				}
				else
				{
					ItemController.Instance.OpenItemTipsByItemId(tItem.ItemData.ItemId);
				}
			}
		});
		return smallItemGrid;
	}

	[AsyncStateMachine(typeof(_003CClaimRewardAsync_003Ed__22))]
	private UniTask ClaimRewardAsync(ActivityBpTargetRewardType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimRewardAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimRewardAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void RefreshRewardItem(SmallItemGrid? grid, UUIItem? root, int dropId, int rewardIndex, bool reached, bool received, bool pending, bool visible = true)
	{
		if (grid == null || root == null || dropId <= 0 || !visible)
		{
			if (root != null)
			{
				root.SetUIActive(false);
			}
			return;
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		if (rewardIndex < 0 || rewardIndex >= dropPackagePreviewItemList.Count)
		{
			root.SetUIActive(false);
			return;
		}
		TItem tItem = dropPackagePreviewItemList[rewardIndex];
		string itemSmallGridQualityBg = DiceGameUtil.GetItemSmallGridQualityBg(tItem.ItemData.ItemId);
		root.SetUIActive(true);
		grid.Apply(new PropSmallItemGrid
		{
			Data = tItem,
			ItemConfigId = tItem.ItemData.ItemId,
			QualityIcon = (string.IsNullOrEmpty(itemSmallGridQualityBg) ? null : itemSmallGridQualityBg),
			BottomText = ((tItem.Count > 0) ? tItem.Count.ToString(CultureInfo.CurrentCulture) : string.Empty),
			IsLockVisible = !reached,
			IsReceivableVisible = (reached && !received && !pending),
			IsReceivedVisible = received,
			IsTimeFlagVisible = false
		});
	}
}
