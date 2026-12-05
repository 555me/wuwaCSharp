using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryEndingDetailView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int Texture = 1;

		public const int NameText = 2;

		public const int StarLayout = 3;

		public const int StarItem = 4;

		public const int CompleteNumText = 5;

		public const int PreBtn = 6;

		public const int NextBtn = 7;

		public const int ConditionPanelItem = 8;

		public const int ConditionLayout = 9;

		public const int ConditionItem = 10;

		public const int RewardTitleItem = 11;

		public const int RewardHasGetItem = 12;

		public const int RewardItem = 13;

		public const int NullItem = 14;

		public const int NoConditionItem = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryEndingDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryEndingDetailView solarSchoolGalleryEndingDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012d;
					}
					solarSchoolGalleryEndingDetailView.CaptionItem = new SolarSchoolShortCaptionItem();
					val2 = solarSchoolGalleryEndingDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryEndingDetailView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				solarSchoolGalleryEndingDetailView.CaptionItem.SetNavCallbacks(solarSchoolGalleryEndingDetailView.CloseSelf, solarSchoolGalleryEndingDetailView.CloseSelf);
				solarSchoolGalleryEndingDetailView.Grid = new CommonItemSmallItemGrid();
				val2 = solarSchoolGalleryEndingDetailView.Grid.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryEndingDetailView.GetItem(13)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_012d;
				IL_012d:
				val.GetResult();
				solarSchoolGalleryEndingDetailView.Grid.BindOnCanExecuteChange((object? obj, bool state, EToggleState eToggleState) => false);
				solarSchoolGalleryEndingDetailView.Grid.BindOnExtendToggleClicked(solarSchoolGalleryEndingDetailView.OnClickGrid);
				solarSchoolGalleryEndingDetailView.Grid.SetAllowClickBack(isAllow: false);
				solarSchoolGalleryEndingDetailView.StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)solarSchoolGalleryEndingDetailView.GetHorizontalLayout(3));
				UUIMultiTemplateLayout? multiTemplateLayout = solarSchoolGalleryEndingDetailView.GetMultiTemplateLayout(9);
				Func<SolarSchoolGalleryEndingConditionItem> gridProxyCreateFunction = () => new SolarSchoolGalleryEndingConditionItem();
				AActor owner = ((UActorComponent)solarSchoolGalleryEndingDetailView.GetItem(10)).GetOwner();
				solarSchoolGalleryEndingDetailView.ConditionLayout = new GenericLayout<SolarSchoolGalleryEndingConditionItem, int>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				((UUIItem)solarSchoolGalleryEndingDetailView.GetText(5)).SetUIActive(false);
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

	private TItem? ItemGridData;

	private SolarSchoolGalleryData? CurrentData;

	private int CurrentDataIndex = -1;

	private SolarSchoolActivityData? ActivityData;

	private List<SolarSchoolGalleryData> DataList = new List<SolarSchoolGalleryData>();

	private SimpleGenericLayout? StarLayout;

	private CommonItemSmallItemGrid Grid;

	private GenericLayout<SolarSchoolGalleryEndingConditionItem, int>? ConditionLayout;

	private SolarSchoolShortCaptionItem? CaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(PreBtnClick));
		num++;
		span2[num] = (7, new Action(NextBtnClick));
		BtnBindInfo = list2;
	}

	private void PreBtnClick()
	{
		int num = CurrentDataIndex - 1;
		if (num >= 0)
		{
			CurrentData = DataList[num];
			CurrentDataIndex = num;
			RefreshView();
			PlayOrReplaySequence("Switch_L");
		}
	}

	private void NextBtnClick()
	{
		int num = CurrentDataIndex + 1;
		if (num < DataList.Count)
		{
			CurrentData = DataList[num];
			CurrentDataIndex = num;
			RefreshView();
			PlayOrReplaySequence("Switch_R");
		}
	}

	public SolarSchoolGalleryEndingDetailView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		DataList = ActivityData.GetGalleryDataList(SolarSchoolGalleryType.Ending);
		int id = (int)OpenParam;
		CurrentDataIndex = DataList.FindIndex((SolarSchoolGalleryData data) => data.Config.Id == id);
		CurrentData = DataList[CurrentDataIndex];
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void OnClickGrid(MediumItemGridExtendCallback cb)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGalleryData currentData = CurrentData;
		if (currentData != null && !currentData.IsGetReward && currentData.IsUnlock)
		{
			SolarSchoolGallery config = currentData.Config;
			if (config.DropId > 0)
			{
				List<int> list = new List<int>();
				foreach (SolarSchoolGalleryData data in DataList)
				{
					if (data != null && !data.IsGetReward && data.IsUnlock)
					{
						config = data.Config;
						if (config.DropId > 0)
						{
							list.Add(data.Config.Id);
						}
					}
				}
				SolarSchoolController.Instance.GetGalleryReward(list);
				return;
			}
		}
		TItem? itemGridData = ItemGridData;
		if (itemGridData.HasValue)
		{
			TItem valueOrDefault = itemGridData.GetValueOrDefault();
			ItemController.Instance.OpenItemTipsByItemId(valueOrDefault.ItemData.ItemId, canSkip: false);
		}
	}

	private void RefreshView()
	{
		RefreshEndingInfo();
		RefreshConditionLayout();
		RefreshReward();
		RefreshBtnState();
	}

	private void RefreshEndingInfo()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		bool isUnlock = CurrentData.IsUnlock;
		SolarSchoolGallery config = CurrentData.Config;
		if (isUnlock)
		{
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			SetTextureByPath((playerGender == EPlayerGender.Male) ? config.DetailResourceMale : config.DetailResourceFemale, GetTexture(1));
		}
		GetItem(14).SetUIActive(!isUnlock);
		Nullable config2 = ConfigSolarSchoolEndingById.GetConfig(config.Param, true);
		if (config2.HasValue)
		{
			SolarSchoolEnding value;
			string text;
			if (isUnlock || !CurrentData.Config.IsLockHide)
			{
				value = config2.Value;
				text = value.Desc;
			}
			else
			{
				text = "PrefabTextItem_2022607613_Text";
			}
			string textStringId = text;
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), textStringId);
			SimpleGenericLayout? starLayout = StarLayout;
			value = config2.Value;
			starLayout.RebuildLayout(value.Star);
		}
	}

	private void RefreshConditionLayout()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGallery config = CurrentData.Config;
		List<int> list = new List<int>();
		if (config.ClientCondition > 0)
		{
			ActivityConditionGroup value = ActivityConditionConfig.Instance.GetConditionGroupConfig(config.ClientCondition).Value;
			int[] groupIdArray = value.GetGroupIdArray();
			foreach (int num in groupIdArray)
			{
				if (IsConditionDisplayable(num))
				{
					list.Add(num);
				}
			}
		}
		ConditionLayout.RefreshByData(list);
		GetItem(15).SetUIActive(list.Count <= 0);
	}

	private bool IsConditionDisplayable(int conditionId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigActivityConditionById.GetConfig(conditionId, true);
		if (!config.HasValue)
		{
			return false;
		}
		ActivityCondition value = config.Value;
		if (value.Type != 1)
		{
			value = config.Value;
			return !string.IsNullOrEmpty(value.Description);
		}
		return true;
	}

	private void RefreshReward()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		bool isGetReward = CurrentData.IsGetReward;
		GetItem(11).SetUIActive(!isGetReward);
		GetItem(12).SetUIActive(isGetReward);
		SolarSchoolGallery config = CurrentData.Config;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(config.DropId);
		bool flag = dropPackagePreviewItemList.Count > 0;
		GetItem(13).SetUIActive(flag);
		if (!flag)
		{
			ItemGridData = null;
			Grid.SetRedDotVisible(false);
			return;
		}
		ItemGridData = dropPackagePreviewItemList[0];
		SolarSchoolGalleryData currentData = CurrentData;
		int num;
		if (currentData != null && currentData.IsUnlock && !currentData.IsGetReward)
		{
			SolarSchoolGallery config2 = currentData.Config;
			num = ((config2.DropId > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		Grid.Refresh(ItemGridData.Value);
		Grid.SetReceivedVisible(isGetReward);
		Grid.SetReceivableVisible(flag2);
		Grid.SetRedDotVisible(flag2);
	}

	private void RefreshBtnState()
	{
		SetButtonUiActive(6, CurrentDataIndex > 0);
		SetButtonUiActive(7, CurrentDataIndex < DataList.Count - 1);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
	}
}
