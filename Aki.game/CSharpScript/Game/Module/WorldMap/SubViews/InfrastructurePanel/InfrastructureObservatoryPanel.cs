using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InfrastructurePanel;

public class InfrastructureObservatoryPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int InfrObservatoryPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureObservatoryPanel _003C_003E4__this;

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
			InfrastructureObservatoryPanel infrastructureObservatoryPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((WorldMapSecondaryUiLayoutA)infrastructureObservatoryPanel).OnBeforeStartAsync();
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
				infrastructureObservatoryPanel.VerticalLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)infrastructureObservatoryPanel.GetVerticalLayout(5), () => new MapVerticalLayoutItem());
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

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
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

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is InfrObservatoryMarkItem infrObservatoryMarkItem)
		{
			LayoutContext.MarkItem = infrObservatoryMarkItem;
			UpdateConfirmButtonEnableClickByTeleportState();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(infrObservatoryMarkItem.GetLocaleDesc());
			}
			UpdateMultiMap();
			UpdateTopRightIconByTeleportState();
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
			RefreshGiftTip();
			VerticalLayout?.RefreshByData(GetVerticalLayoutData());
		}
	}

	private void UpdateConfirmButtonEnableClickByTeleportState()
	{
		InfrObservatoryMarkItem infrObservatoryMarkItem = LayoutContext.MarkItem as InfrObservatoryMarkItem;
		LayoutContext?.SetConfirmBtnEnableClick(infrObservatoryMarkItem == null || !infrObservatoryMarkItem.IsLocked);
	}

	private void RefreshGiftTip()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		int fireLevel = InfrastructureModel.Instance.FireLevel;
		Nullable val = InfrastructureConfig.Instance?.GetLevelConfigById(fireLevel);
		if (!val.HasValue)
		{
			return;
		}
		int num = InfrastructureConfig.Instance?.GetMaxLevel() ?? 0;
		InventoryModel instance = InventoryModel.Instance;
		InfrLevel value = val.Value;
		bool flag = true;
		foreach (DicIntInt item2 in value.RequirementIter())
		{
			DicIntInt current = item2;
			if (!(instance?.GetItemCountByConfigId(current.Key) >= current.Value))
			{
				flag = false;
				break;
			}
		}
		if ((fireLevel < num && (int)InfrastructureModel.Instance.FireStatus == 1) & flag)
		{
			UUIItem? item = GetItem(25);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text = GetText(30);
			if (text != null)
			{
				text.ShowTextNew("Map_BuildObser_BuildAllowedTips");
			}
		}
	}

	private List<IMapSubViewListItemData> GetVerticalLayoutData()
	{
		int fireLevel = InfrastructureModel.Instance.FireLevel;
		int num = InfrastructureConfig.Instance?.GetMaxLevel() ?? 0;
		if (fireLevel < num)
		{
			return new List<IMapSubViewListItemData>();
		}
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(InfrastructureModel.Instance.FireLevelReachTime * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
		int num2 = 1;
		List<IMapSubViewListItemData> list = new List<IMapSubViewListItemData>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<IMapSubViewListItemData> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = new MapSubViewListItemData
		{
			LeftTextId = "Build_CompleteTime",
			RightText = TimeUtil.Instance.DateFormat3(localDateTime),
			ShowBtnHelp = false,
			ShowIcon = false,
			ShowSprite = false,
			ShowScaleIcon = false
		};
		return list;
	}
}
