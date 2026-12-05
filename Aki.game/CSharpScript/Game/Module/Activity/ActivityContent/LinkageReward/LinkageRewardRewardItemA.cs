using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public class LinkageRewardRewardItemA : GridProxyAbstract<TimePointRewardData>
{
	private static class EComponents
	{
		public const int SprBg = 0;

		public const int SprLine = 1;

		public const int SprLine2 = 2;

		public const int SprLine3 = 3;

		public const int SprLock = 4;

		public const int SprSelect = 5;

		public const int SprFinish = 6;

		public const int ItemBaseB2 = 7;

		public const int ItemRedDot = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkageRewardRewardItemA _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkageRewardRewardItemA CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				UUIItem item = CS_0024_003C_003E8__locals6.GetItem(7);
				if (item != null)
				{
					CS_0024_003C_003E8__locals6.RewardItemGrid = new SmallItemGrid();
					CS_0024_003C_003E8__locals6.RewardItemGrid.Initialize(((UActorComponent)item).GetOwner());
					CS_0024_003C_003E8__locals6.RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
					CS_0024_003C_003E8__locals6.RewardItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
					{
						CS_0024_003C_003E8__locals6.OnClickedGrid();
					});
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				goto end_IL_000e;
				IL_00d1:
				val.GetResult();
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

	private TimePointRewardData? Data;

	private SmallItemGrid? RewardItemGrid;

	private int TipItemConfigId;

	public Action<int, int, bool>? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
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

	public override void Refresh(TimePointRewardData data, bool isSelected, int gridIndex)
	{
		RefreshWithNextState(data, isSelected, gridIndex, hasConnector: false);
	}

	public void RefreshWithNextState(TimePointRewardData data, bool isSelected, int gridIndex, bool hasConnector)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GridIndex = gridIndex;
		UUISprite sprite = GetSprite(4);
		UUISprite sprite2 = GetSprite(5);
		UUISprite sprite3 = GetSprite(6);
		UUIItem item = GetItem(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (data == null)
		{
			return;
		}
		Nullable byId = LinkageRewardActivityConfig.Instance.GetById(data.Id);
		int num;
		LinkageReward val;
		if (!byId.HasValue)
		{
			num = 0;
		}
		else
		{
			val = byId.GetValueOrDefault();
			num = val.KeepDropId;
		}
		int num2;
		if (num <= 0)
		{
			if (!byId.HasValue)
			{
				num2 = 0;
			}
			else
			{
				val = byId.GetValueOrDefault();
				num2 = val.DropId;
			}
		}
		else
		{
			val = byId.Value;
			num2 = val.KeepDropId;
		}
		int num3 = num2;
		if (num3 > 0)
		{
			ETimePointRewardState rewardState = data.RewardState;
			ApplyConnectorLineState(hasConnector, rewardState != ETimePointRewardState.Lock);
			ApplyBackgroundState(rewardState);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(rewardState == ETimePointRewardState.Lock);
			}
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(rewardState == ETimePointRewardState.UnlockAndUnClaimed);
			}
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(rewardState == ETimePointRewardState.UnlockAndClaimed);
			}
			if (item != null)
			{
				item.SetUIActive(rewardState == ETimePointRewardState.UnlockAndUnClaimed);
			}
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(num3);
			if (dropPackagePreviewItemList.Count > 0 && RewardItemGrid != null)
			{
				TItem tItem = dropPackagePreviewItemList[0];
				TipItemConfigId = tItem.ItemData.ItemId;
				PropSmallItemGrid parameters = new PropSmallItemGrid
				{
					Data = Data,
					ItemConfigId = tItem.ItemData.ItemId,
					BottomText = tItem.Count.ToString(),
					IsLockVisible = (rewardState == ETimePointRewardState.Lock),
					IsReceivableVisible = false,
					IsReceivedVisible = (rewardState == ETimePointRewardState.UnlockAndClaimed)
				};
				RewardItemGrid.Apply(parameters);
			}
		}
	}

	private void ApplyConnectorLineState(bool hasConnector, bool isConnectorCompleted)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite[] array = new UUISprite[3]
		{
			GetSprite(1),
			GetSprite(2),
			GetSprite(3)
		};
		UUISprite val = array[1];
		UUISprite[] array2 = array;
		foreach (UUISprite obj in array2)
		{
			if (obj != null)
			{
				((UUIItem)obj).SetUIActive(hasConnector);
			}
		}
		if (!hasConnector || val == null)
		{
			return;
		}
		FColor changeColor = ((UUIItem)val).changeColor;
		array2 = array;
		foreach (UUISprite val2 in array2)
		{
			if (val2 != null)
			{
				((UUIItem)val2).changeColor = changeColor;
				((UUIItem)val2).useChangeColor = isConnectorCompleted;
				bool flag = isConnectorCompleted;
				Nullable val3 = changeColor;
				((UUIItem)val2).SetChangeColor(flag, ref val3);
			}
		}
	}

	private void ApplyBackgroundState(ETimePointRewardState state)
	{
		UUISprite bg = GetSprite(0);
		if (bg == null)
		{
			return;
		}
		string resourceId = "SP_CyberWelfareItemABgLock";
		switch (state)
		{
		case ETimePointRewardState.UnlockAndUnClaimed:
			resourceId = "SP_CyberWelfareItemABgSelect";
			break;
		case ETimePointRewardState.UnlockAndClaimed:
			resourceId = "SP_CyberWelfareItemABgFinish";
			break;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			((UUIItem)bg).SetUIActive(false);
			SetSpriteByPath(resourcePath, bg, setSize: false, null, (bool _) =>
			{
				((UUIItem)bg).SetUIActive(true);
			});
		}
	}

	private void OnClickedGrid()
	{
		TimePointRewardData? data = Data;
		if (data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			OnClickToGet?.Invoke(Data.Id, GridIndex, arg3: true);
		}
		else
		{
			if (TipItemConfigId <= 0)
			{
				return;
			}
			TryFocusCurrentItem();
			ItemController.Instance.OpenItemTipsByItemId(TipItemConfigId, canSkip: true, (bool _, int _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Expected Obj, but got Unknown
				TimerSystem.Instance.Next((TTimerAction)((float num) =>
				{
					TryFocusCurrentItem();
				}), (Stat)null, (string)null);
			});
		}
	}

	private void TryFocusCurrentItem()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SmallItemGrid? rewardItemGrid = RewardItemGrid;
		object obj;
		if (rewardItemGrid == null)
		{
			obj = null;
		}
		else
		{
			UUIExtendToggle itemGridExtendToggle = rewardItemGrid.GetItemGridExtendToggle();
			obj = ((itemGridExtendToggle != null) ? ((ULGUIBehaviour)itemGridExtendToggle).RootUIComp.Get() : null);
		}
		UUIItem val = (UUIItem)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance?.SetNavigationFocusForView(val, checkDirty: true);
			return;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			UiNavigationNewController.Instance?.SetNavigationFocusForView(rootItem, checkDirty: true);
		}
	}
}
