using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NewbieCourseV2Item : GridProxyAbstract<NewbieCourseV2>
{
	private class EComponentDefine
	{
		public const int StripButton = 0;

		public const int RedPointPanel = 1;

		public const int LevelSprite = 2;

		public const int NumberLeft = 3;

		public const int NumberRight = 4;

		public const int RewardListLayout = 5;

		public const int RewardItemTemplate = 6;

		public const int BackgroundTexture = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRewardBackgroundTransition_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewbieCourseV2Item _003C_003E4__this;

		private UUITextureTransitionComponent _003CbgTransition_003E5__2;

		private string _003CholdId_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewbieCourseV2Item newbieCourseV2Item = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CbgTransition_003E5__2 = newbieCourseV2Item.GetUiTextureTransitionComponent(7);
					if (_003CbgTransition_003E5__2 != null)
					{
						ENewbieCourseV2ItemState key = ENewbieCourseV2ItemState.Unaccomplished;
						string resourceId = (NewbieCourseV2Define.BackgroundTextureIds.TryGetValue(newbieCourseV2Item.CurrentState, out string value) ? value : NewbieCourseV2Define.BackgroundTextureIds[key]);
						_003CholdId_003E5__3 = (NewbieCourseV2Define.BackgroundHoldTextureIds.TryGetValue(newbieCourseV2Item.CurrentState, out string value2) ? value2 : NewbieCourseV2Define.BackgroundHoldTextureIds[key]);
						val2 = newbieCourseV2Item.SetTextureTransitionByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), _003CbgTransition_003E5__2, (EUISelectableSelectionState)0);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRewardBackgroundTransition_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00f6;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f6:
					val.GetResult();
					val2 = newbieCourseV2Item.SetTextureTransitionByPath(UiResourceConfig.Instance.GetResourcePath(_003CholdId_003E5__3), _003CbgTransition_003E5__2, (EUISelectableSelectionState)1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRewardBackgroundTransition_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_016f;
					IL_016f:
					val.GetResult();
					val2 = newbieCourseV2Item.SetTextureTransitionByPath(UiResourceConfig.Instance.GetResourcePath(_003CholdId_003E5__3), _003CbgTransition_003E5__2, (EUISelectableSelectionState)2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRewardBackgroundTransition_003Ed__21>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbgTransition_003E5__2 = null;
				_003CholdId_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbgTransition_003E5__2 = null;
			_003CholdId_003E5__3 = null;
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

	private Nullable Config;

	private ActivityNewbieCourseV2Data? ActivityData;

	private ENewbieCourseV2ItemState CurrentState;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private int LeftMaterialHandleId = -1;

	private int RightMaterialHandleId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITextureTransitionComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickReward));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		UUIItem item = GetItem(6);
		if (scrollViewWithScrollbar != null && item != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).AllowEventBubbleUp = true;
			UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
			UUILayoutBase layout = (UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
			Func<CommonItemSmallItemGrid> gridProxyCreateFunction = InitRewardItem;
			AActor owner = ((UActorComponent)item).GetOwner();
			RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>(layout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelDigitMaterialLoad();
		foreach (CommonItemSmallItemGrid item in RewardLayout?.GetLayoutItemList() ?? new List<CommonItemSmallItemGrid>())
		{
			AddChild(item);
		}
	}

	public void SetActivityData(ActivityNewbieCourseV2Data activityData)
	{
		ActivityData = activityData;
	}

	public override void Refresh(NewbieCourseV2 config, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RefreshLevelDisplay(config.TargetLevel);
		RefreshCurrentState();
	}

	public override object GetKey(NewbieCourseV2 data, int displayIndex)
	{
		return data.Id;
	}

	public void RefreshCurrentState()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue && ActivityData != null)
		{
			ActivityNewbieCourseV2Data? activityData = ActivityData;
			NewbieCourseV2 value = Config.Value;
			CurrentState = activityData.GetRewardState(value.TargetLevel);
			RefreshLevelPrefix();
			RefreshRewardBackground();
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(CurrentState == ENewbieCourseV2ItemState.CanReceive);
			}
			RefreshDigitMaterial();
			RefreshRewardList();
		}
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.SetAllowClickBack(isAllow: true);
		commonItemSmallItemGrid.ShowReceivedCallBack = (TItem _) =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (ActivityData == null || !Config.HasValue)
			{
				return false;
			}
			ActivityNewbieCourseV2Data? activityData = ActivityData;
			NewbieCourseV2 value = Config.Value;
			return activityData.GetRewardState(value.TargetLevel) == ENewbieCourseV2ItemState.HasReceived;
		};
		return commonItemSmallItemGrid;
	}

	private void RefreshRewardList()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue || RewardLayout == null)
		{
			return;
		}
		ActivityNewbieCourseV2Config instance = ActivityNewbieCourseV2Config.Instance;
		NewbieCourseV2 value = Config.Value;
		ItemData[] rewardList = instance.GetRewardList(value.Reward);
		TItem[] rewardItems = new TItem[rewardList.Length];
		for (int i = 0; i < rewardList.Length; i++)
		{
			ItemData itemData = rewardList[i];
			rewardItems[i] = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(itemData.ItemId, 0),
				Count = itemData.Count
			};
		}
		bool showReceivable = CurrentState == ENewbieCourseV2ItemState.CanReceive;
		bool isClaimedDim = CurrentState == ENewbieCourseV2ItemState.HasReceived;
		RewardLayout.RefreshByData(rewardItems, () =>
		{
			for (int j = 0; j < rewardItems.Length; j++)
			{
				CommonItemSmallItemGrid layoutItemByIndex = RewardLayout.GetLayoutItemByIndex(j);
				if (layoutItemByIndex != null)
				{
					ApplySmallGridRewardOverlay(layoutItemByIndex, rewardItems[j].ItemData.ItemId, showReceivable, isClaimedDim);
				}
			}
		});
	}

	private void ApplySmallGridRewardOverlay(CommonItemSmallItemGrid item, int itemConfigId, bool showReceivable, bool isClaimedDim)
	{
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemConfigId);
		item.SetReceivableVisible(showReceivable);
		item.SetLockVisible(bVisible: false);
		item.SetLockBlackVisible(bVisible: false);
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem)
		{
			item.SetIsBlack(isClaimedDim);
			item.SetIsDisable(false);
		}
		else
		{
			item.SetIsBlack(isBlack: false);
			item.SetIsDisable(isClaimedDim);
		}
	}

	private void RefreshLevelDisplay(int targetLevel)
	{
		UUITexture texture = GetTexture(3);
		UUITexture texture2 = GetTexture(4);
		string text = Math.Max(0, targetLevel).ToString("D2");
		char digit = text[0];
		char digit2 = text[1];
		if (texture != null)
		{
			string digitTexturePath = GetDigitTexturePath(digit, isLeftDigit: true);
			((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(digitTexturePath));
			if (!string.IsNullOrEmpty(digitTexturePath))
			{
				SetTextureByPath(digitTexturePath, texture);
			}
		}
		if (texture2 != null)
		{
			string digitTexturePath2 = GetDigitTexturePath(digit2, isLeftDigit: false);
			((UUIItem)texture2).SetUIActive(!string.IsNullOrEmpty(digitTexturePath2));
			if (!string.IsNullOrEmpty(digitTexturePath2))
			{
				SetTextureByPath(digitTexturePath2, texture2);
			}
		}
	}

	private string GetDigitTexturePath(char digit, bool isLeftDigit)
	{
		return UiResourceConfig.Instance.GetResourcePath($"{(isLeftDigit ? "T_NumL" : "T_NumR")}{digit}");
	}

	private void RefreshLevelPrefix()
	{
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			if (!NewbieCourseV2Define.LevelPrefixSpriteIds.TryGetValue(CurrentState, out string value))
			{
				value = NewbieCourseV2Define.LevelPrefixSpriteIds[ENewbieCourseV2ItemState.Unaccomplished];
			}
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
			((UUIItem)sprite).SetUIActive(!string.IsNullOrEmpty(resourcePath));
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, sprite, setSize: false);
			}
		}
	}

	private void RefreshRewardBackground()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshRewardBackgroundTransition();
	}

	[AsyncStateMachine(typeof(_003CRefreshRewardBackgroundTransition_003Ed__21))]
	private UniTask RefreshRewardBackgroundTransition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRewardBackgroundTransition_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRewardBackgroundTransition_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDigitMaterial()
	{
		UUITexture texture = GetTexture(3);
		UUITexture texture2 = GetTexture(4);
		if (texture != null && texture2 != null)
		{
			string materialId = (NewbieCourseV2Define.LeftDigitMaterialIds.TryGetValue(CurrentState, out string value) ? value : NewbieCourseV2Define.LeftDigitMaterialIds[ENewbieCourseV2ItemState.Unaccomplished]);
			string materialId2 = (NewbieCourseV2Define.RightDigitMaterialIds.TryGetValue(CurrentState, out string value2) ? value2 : NewbieCourseV2Define.RightDigitMaterialIds[ENewbieCourseV2ItemState.Unaccomplished]);
			LoadDigitMaterial(materialId, texture, isLeft: true);
			LoadDigitMaterial(materialId2, texture2, isLeft: false);
		}
	}

	private void LoadDigitMaterial(string materialId, UUITexture texture, bool isLeft)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(materialId);
		if (string.IsNullOrEmpty(resourcePath))
		{
			((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial((UMaterialInterface)null);
		}
		else if (isLeft)
		{
			if (LeftMaterialHandleId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LeftMaterialHandleId);
			}
			LeftMaterialHandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? materialInterface, string _) =>
			{
				((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial(materialInterface);
			}), (EResourceLoadPriority)102, MemoryTag);
		}
		else
		{
			if (RightMaterialHandleId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(RightMaterialHandleId);
			}
			RightMaterialHandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? materialInterface, string _) =>
			{
				((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial(materialInterface);
			}), (EResourceLoadPriority)102, MemoryTag);
		}
	}

	private void CancelDigitMaterialLoad()
	{
		if (LeftMaterialHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LeftMaterialHandleId);
			LeftMaterialHandleId = -1;
		}
		if (RightMaterialHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(RightMaterialHandleId);
			RightMaterialHandleId = -1;
		}
	}

	private void OnClickReward()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue && ActivityData != null && CurrentState == ENewbieCourseV2ItemState.CanReceive)
		{
			(ActivityManager.GetActivityController(ActivityData.Type) as ActivityNewbieCourseV2Controller)?.RequestAllClaimableRewards(ActivityData.Id);
		}
	}
}
