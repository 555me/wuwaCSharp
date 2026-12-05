using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InfrastructurePanel;

public class InfrastructureRoadPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int InfrRoadPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItemBar_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureRoadPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureRoadPanel infrastructureRoadPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					MapSubViewRewardPanel rewardsView = infrastructureRoadPanel.RewardsView;
					UUIItem? item = infrastructureRoadPanel.GetItem(8);
					UniTask val = rewardsView.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItemBar_003Ed__6>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureRoadPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureRoadPanel infrastructureRoadPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((WorldMapSecondaryUiLayoutA)infrastructureRoadPanel).OnBeforeStartAsync(),
						infrastructureRoadPanel.CreateRewardItemBar()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				infrastructureRoadPanel.VerticalLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)infrastructureRoadPanel.GetVerticalLayout(5), () => new MapVerticalLayoutItem());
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

	private GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>? VerticalLayout;

	public MapSubViewRewardPanel RewardsView = new MapSubViewRewardPanel();

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(true);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItemBar_003Ed__6))]
	private UniTask CreateRewardItemBar()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItemBar_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItemBar_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is InfrRoadMarkItem infrRoadMarkItem)
		{
			LayoutContext.MarkItem = infrRoadMarkItem;
			UpdateConfirmButtonEnableClickByTeleportState();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(infrRoadMarkItem.GetLocaleDesc());
			}
			UpdateMultiMap();
			UpdateTopRightIconActive();
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
			RefreshGiftTip();
			VerticalLayout?.RefreshByData(GetVerticalLayoutData());
			RefreshRewardItemBar();
			RefreshProgress();
		}
	}

	private void UpdateConfirmButtonEnableClickByTeleportState()
	{
		InfrRoadMarkItem infrRoadMarkItem = LayoutContext.MarkItem as InfrRoadMarkItem;
		LayoutContext?.SetConfirmBtnEnableClick(infrRoadMarkItem == null || !infrRoadMarkItem.IsLocked);
	}

	private void RefreshGiftTip()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		if (!(LayoutContext.MarkItem is InfrRoadMarkItem infrRoadMarkItem))
		{
			return;
		}
		Nullable val = InfrastructureConfig.Instance?.GetRoadConfigByMarkId(infrRoadMarkItem.MarkId);
		if (!val.HasValue)
		{
			return;
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		object obj;
		InfrRoadBuild value;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			value = val.Value;
			obj = instance.GetRoadDataByRoadId(value.Id);
		}
		InfrStatusPb val2 = (InfrStatusPb)((obj != null) ? ((int)((InfrastructureDefine.IInfrRoadData)obj).Status) : 0);
		InventoryModel instance2 = InventoryModel.Instance;
		bool flag = true;
		value = val.Value;
		foreach (DicIntInt item2 in value.RequirementIter())
		{
			DicIntInt current = item2;
			if (!(instance2?.GetItemCountByConfigId(current.Key) >= current.Value))
			{
				flag = false;
				break;
			}
		}
		if (((int)val2 == 1) & flag)
		{
			UUIItem? item = GetItem(25);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text = GetText(30);
			if (text != null)
			{
				text.ShowTextNew("Map_BuildRoad_BuildAllowedTips");
			}
		}
	}

	private List<IMapSubViewListItemData> GetVerticalLayoutData()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (!(LayoutContext.MarkItem is InfrRoadMarkItem infrRoadMarkItem))
		{
			return new List<IMapSubViewListItemData>();
		}
		Nullable val = InfrastructureConfig.Instance?.GetRoadConfigByMarkId(infrRoadMarkItem.MarkId);
		if (!val.HasValue)
		{
			return new List<IMapSubViewListItemData>();
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		object obj;
		InfrRoadBuild value;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			value = val.Value;
			obj = instance.GetRoadDataByRoadId(value.Id);
		}
		InfrastructureDefine.IInfrRoadData infrRoadData = (InfrastructureDefine.IInfrRoadData)obj;
		InfrStatusPb val2 = (InfrStatusPb)((infrRoadData != null) ? ((int)infrRoadData.Status) : 0);
		MapSubViewListItemData mapSubViewListItemData = new MapSubViewListItemData
		{
			LeftTextId = "Map_BuildRoad_State",
			RightTextId = (((int)val2 == 2) ? "Map_BuildRoad_State_BuildingComplete" : "Map_BuildRoad_State_Building"),
			ShowBtnHelp = false,
			ShowIcon = false,
			ShowSprite = false,
			ShowScaleIcon = false
		};
		int num2;
		Span<IMapSubViewListItemData> span;
		int num;
		if ((int)val2 == 2)
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)(infrRoadData?.CompleteTime ?? 0) * (long)TimeUtil.Instance.InverseMillisecond).LocalDateTime;
			num = 2;
			List<IMapSubViewListItemData> list = new List<IMapSubViewListItemData>(num);
			CollectionsMarshal.SetCount(list, num);
			span = CollectionsMarshal.AsSpan(list);
			num2 = 0;
			span[num2] = mapSubViewListItemData;
			num2++;
			span[num2] = new MapSubViewListItemData
			{
				LeftTextId = "PrefabTextItem_1724067072_Text",
				RightText = TimeUtil.Instance.DateFormat3(localDateTime),
				ShowBtnHelp = false,
				ShowIcon = false,
				ShowSprite = false
			};
			return list;
		}
		Dictionary<int, string> difficultySpriteResourceId = InfrastructureDefine.difficultySpriteResourceId;
		value = val.Value;
		difficultySpriteResourceId.TryGetValue(value.Difficulty, out string value2);
		UiResourceConfig instance2 = UiResourceConfig.Instance;
		object obj2;
		if (instance2 == null)
		{
			obj2 = null;
		}
		else
		{
			Nullable resourceConfig = instance2.GetResourceConfig(value2 ?? "");
			if (!resourceConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				UiResource valueOrDefault = resourceConfig.GetValueOrDefault();
				obj2 = valueOrDefault.Path;
			}
		}
		string text = (string)obj2;
		MapSubViewListItemData mapSubViewListItemData2 = new MapSubViewListItemData
		{
			LeftTextId = "JijianTask_ConstructionDifficulty",
			ShowBtnHelp = false,
			ShowIcon = false,
			ShowSprite = false,
			ShowScaleIcon = true,
			ScaleIconPath = (text ?? "")
		};
		num2 = 2;
		List<IMapSubViewListItemData> list2 = new List<IMapSubViewListItemData>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = mapSubViewListItemData;
		num++;
		span[num] = mapSubViewListItemData2;
		return list2;
	}

	private void RefreshRewardItemBar()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (!(LayoutContext.MarkItem is InfrRoadMarkItem infrRoadMarkItem))
		{
			return;
		}
		Nullable val = InfrastructureConfig.Instance?.GetRoadConfigByMarkId(infrRoadMarkItem.MarkId);
		if (!val.HasValue)
		{
			return;
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		object obj;
		InfrRoadBuild value;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			value = val.Value;
			obj = instance.GetRoadDataByRoadId(value.Id);
		}
		if (obj != null && (int)((InfrastructureDefine.IInfrRoadData)obj).Status == 2)
		{
			return;
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		List<(int, TItem)> list = new List<(int, TItem)>();
		value = val.Value;
		foreach (DicIntInt item2 in value.RequirementIter())
		{
			DicIntInt current = item2;
			list.Add((current.Key, new TItem(new InventoryDefine.GetItemData(current.Key, 0), current.Value)));
		}
		list.Sort(((int Key, TItem Item) a, (int Key, TItem Item) b) => a.Key.CompareTo(b.Key));
		TItem[] array = new TItem[list.Count];
		for (int num = 0; num < array.Length; num++)
		{
			array[num] = list[num].Item2;
		}
		RewardsView.RebuildRewardsByData(array);
		RewardsView.SetTitleNewTxt("PrefabTextItem_3987853903_Text");
	}

	private void RefreshProgress()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (!(LayoutContext.MarkItem is InfrRoadMarkItem infrRoadMarkItem))
		{
			return;
		}
		Nullable val = InfrastructureConfig.Instance?.GetRoadConfigByMarkId(infrRoadMarkItem.MarkId);
		if (!val.HasValue)
		{
			return;
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		object obj;
		InfrRoadBuild value;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			value = val.Value;
			obj = instance.GetRoadDataByRoadId(value.Id);
		}
		if (obj != null && (int)((InfrastructureDefine.IInfrRoadData)obj).Status == 2)
		{
			UUIItem? item = GetItem(48);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(48);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIText? text = GetText(49);
		if (text != null)
		{
			text.ShowTextNew("PrefabTextItem_3953589534_Text");
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(50);
		value = val.Value;
		string textStringId = value.EffectDes(0) ?? "";
		value = val.Value;
		instance2.SetLocalTextNew(text2, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(value.FireExpReward.ToString()));
	}
}
