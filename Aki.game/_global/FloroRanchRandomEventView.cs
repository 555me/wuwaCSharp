using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchRandomEventView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int InfoPanel = 0;

		public const int EventTitle = 1;

		public const int ChatPanel = 2;

		public const int ChatText = 3;

		public const int Spine = 4;

		public const int BarItem = 5;

		public const int EventLayout = 6;

		public const int EventItem = 7;

		public const int ConfirmButton = 8;

		public const int HideButton = 9;

		public const int ToyLayout = 10;

		public const int ToyItemTemplate = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateToyItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRandomEventView _003C_003E4__this;

		public int point;

		private FloroRanchToyGridItem _003CtoyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRandomEventView floroRanchRandomEventView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CtoyItem_003E5__2 = new FloroRanchToyGridItem();
					_003CtoyItem_003E5__2.BindClickCallback(floroRanchRandomEventView.OnClickToyItem);
					UUIItem item = floroRanchRandomEventView.GetItem(11);
					UUIItem item2 = floroRanchRandomEventView.GetItem(10);
					UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					UniTask val2 = _003CtoyItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToyItem_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				floroRanchRandomEventView.ToyItemMap[point] = _003CtoyItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoyItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRandomEventView _003C_003E4__this;

		private FloroRanchActivityData _003CactivityData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRandomEventView floroRanchRandomEventView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00db;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				}
				_003CactivityData_003E5__2 = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
				UniTask val2;
				if (_003CactivityData_003E5__2 != null)
				{
					floroRanchRandomEventView.ToyItemMap.Clear();
					List<UniTask> list = new List<UniTask>();
					int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
					for (int i = 0; i < enableToyCount; i++)
					{
						list.Add(floroRanchRandomEventView.CreateToyItem(i));
					}
					floroRanchRandomEventView.GetItem(11).SetUIActive(false);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00db;
				}
				goto end_IL_000e;
				IL_019d:
				val.GetResult();
				bool flag = _003CactivityData_003E5__2.ActivityDataType == EFloroRanchActivityDataType.Weekly;
				float num2 = 0.96f * (flag ? 0.255f : 1f);
				UActorComponent componentByClass = ((UActorComponent)floroRanchRandomEventView.GetSpine(4)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num2, num2, num2));
				floroRanchRandomEventView.InitUiBlur();
				FloroRanchRandomEventViewParam floroRanchRandomEventViewParam = (FloroRanchRandomEventViewParam)floroRanchRandomEventView.OpenParam;
				floroRanchRandomEventView.CloseCallback = floroRanchRandomEventViewParam.CloseCallback;
				floroRanchRandomEventView.EventData = floroRanchRandomEventViewParam.EventData;
				floroRanchRandomEventView.SelectedChoiceId = 0;
				((UUISelectableComponent)floroRanchRandomEventView.GetButton(8)).SetSelfInteractive(false);
				floroRanchRandomEventView.EventLayout = new GenericLayout<FloroRanchRandomEventItem, int>((UUILayoutBase)(object)floroRanchRandomEventView.GetVerticalLayout(6), floroRanchRandomEventView.InitEventItem);
				List<int> data = new List<int>((IEnumerable<int>)floroRanchRandomEventView.EventData.Choice);
				floroRanchRandomEventView.EventLayout?.RefreshByData(data);
				goto end_IL_000e;
				IL_00db:
				val.GetResult();
				int playerGender = (int)PlayerInfoModel.Instance.GetPlayerGender();
				FloroRanchActivity floroRanchParamConfig = _003CactivityData_003E5__2.GetFloroRanchParamConfig();
				string[] array = floroRanchParamConfig.Spine();
				string[] array2 = floroRanchParamConfig.SpineSkeletonData();
				int num3 = ((playerGender >= 0 && playerGender < array.Length && playerGender < array2.Length) ? playerGender : 0);
				string atlasPath = array[num3];
				string skeletonPath = array2[num3];
				val2 = floroRanchRandomEventView.SetSpineAssetByPath(atlasPath, skeletonPath, floroRanchRandomEventView.GetSpine(4));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_019d;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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

	private FloroRanchPlayEvent? EventData;

	private Action? CloseCallback;

	private GenericLayout<FloroRanchRandomEventItem, int>? EventLayout;

	private int SelectedChoiceId;

	private readonly Dictionary<int, FloroRanchToyGridItem> ToyItemMap = new Dictionary<int, FloroRanchToyGridItem>();

	private TsUiBlur? UiBlur;

	private int EventHandle;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickConfirmButton));
		num++;
		span2[num] = (9, new Action(OnClickHideButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		((UUISelectableComponent)GetButton(8)).SetSelfInteractive(SelectedChoiceId != 0);
		GetSpine(4).SetAnimation(0, "idle", true);
		ShowAllToy();
		SetUiBlurEnabled(enabled: true);
		UActorComponent componentByClass = ((UActorComponent)GetVerticalLayout(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
		if (currentActivityData == null)
		{
			return;
		}
		FloroRanchAudioData? floroRanchRandomAudioDataByType = FloroRanchModel.Instance.GetFloroRanchRandomAudioDataByType(EFloroRanchAudioType.Event, currentActivityData.GetVoiceCharacterType());
		string text = floroRanchRandomAudioDataByType?.GetAudioText();
		string text2 = floroRanchRandomAudioDataByType?.GetAudioEvent();
		if (string.IsNullOrEmpty(text))
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), text);
		if (!string.IsNullOrEmpty(text2))
		{
			EventHandle = AudioSystem.Instance.PostEvent(text2);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	protected override void OnBeforeHide()
	{
		SetUiBlurEnabled(enabled: false);
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
			EventHandle = 0;
		}
	}

	protected override void OnBeforeDestroy()
	{
		UiBlur = null;
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateToyItem_003Ed__16))]
	private UniTask CreateToyItem(int point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToyItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.point = point;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToyItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowAllToy()
	{
		int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
		for (int i = 0; i < enableToyCount; i++)
		{
			if (FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(i) != null)
			{
				ShowToy(i);
			}
			else
			{
				HideToy(i);
			}
		}
	}

	private void ShowToy(int point)
	{
		if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
		{
			FloroRanchEntityBase toyEntityByPoint = FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(point);
			value.PlayShowAnim(toyEntityByPoint);
		}
	}

	private void HideToy(int point)
	{
		if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
		{
			value.SetInfoPanelActive(isActive: false);
		}
	}

	private void SetToyListActive(bool isActive)
	{
		GetItem(10).SetAlpha((float)(isActive ? 1 : 0));
	}

	private void ToySellCallback(int point)
	{
		HideToy(point);
		ShowAllToy();
	}

	private void OnClickToyItem(int point)
	{
		if (point >= 0)
		{
			UiManager.Instance.OpenView(EUiViewName.FloroRanchShopTipView, new FloroRanchShopTipViewParam
			{
				ToyPoint = point,
				SellCallback = ToySellCallback,
				ShowToyListCallback = SetToyListActive
			});
			if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
			{
				value?.SetSelectState(isSelect: false);
			}
		}
	}

	private FloroRanchRandomEventItem InitEventItem()
	{
		FloroRanchRandomEventItem floroRanchRandomEventItem = new FloroRanchRandomEventItem();
		floroRanchRandomEventItem.BindClickCallback(OnClickEventItem);
		return floroRanchRandomEventItem;
	}

	private void OnClickConfirmButton()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchActivityData activityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (activityData == null)
		{
			return;
		}
		Nullable floroRanchWeeklyChoiceById = FloroRanchConfig.Instance.GetFloroRanchWeeklyChoiceById(SelectedChoiceId);
		if (floroRanchWeeklyChoiceById.HasValue)
		{
			FloroRanchWeeklyChoice value = floroRanchWeeklyChoiceById.Value;
			int needRemoveToyCount = value.NeedRemoveToyCount;
			value = floroRanchWeeklyChoiceById.Value;
			int needEmptyGridCount = value.NeedEmptyGridCount;
			if (needRemoveToyCount > 0)
			{
				value = floroRanchWeeklyChoiceById.Value;
				int toyRelateQuality = value.ToyRelateQuality;
				List<FloroRanchEntityBase> showToyEntityList = FloroRanchGamePlayModel.Instance.GetShowToyEntityList();
				int num = 0;
				foreach (FloroRanchEntityBase item in showToyEntityList)
				{
					FloroRanchToyDataComponent floroRanchToyDataComponent = item.CheckGetComponent<FloroRanchToyDataComponent>();
					if (floroRanchToyDataComponent?.ToyData != null && floroRanchToyDataComponent.ToyData.CheckCanSell() && (toyRelateQuality <= 0 || floroRanchToyDataComponent.ToyData.GetToyQualityData().Id == toyRelateQuality))
					{
						num++;
					}
				}
				if (num < needRemoveToyCount)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Farm_EventBlockTip");
					return;
				}
			}
			int num2 = needEmptyGridCount - needRemoveToyCount;
			if (num2 > 0 && FloroRanchGamePlayModel.Instance.EnableToyCount - FloroRanchGamePlayModel.Instance.GetCurToyCount() < num2)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchEventToyGridNotEnough);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					SendEventChoiceRequest(activityData);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
			value = floroRanchWeeklyChoiceById.Value;
			int getToyRelateQuality = value.GetToyRelateQuality;
			if (getToyRelateQuality > 0)
			{
				List<int> races = FloroRanchGamePlayModel.Instance.Races;
				Dictionary<int, FloroRanchToyData> floroRanchToyDataMap = FloroRanchModel.Instance.GetFloroRanchToyDataMap();
				int num3 = 0;
				foreach (var (id, floroRanchToyData2) in floroRanchToyDataMap)
				{
					if (floroRanchToyData2.GetRarity() != getToyRelateQuality || !activityData.IsToyUnlocked(id))
					{
						continue;
					}
					switch (floroRanchToyData2.GetToyType())
					{
					case 1:
						num3++;
						break;
					case 2:
						if (races.Contains(floroRanchToyData2.GetRace()))
						{
							num3++;
						}
						break;
					}
				}
				List<FloroRanchEntityBase> showToyEntityList2 = FloroRanchGamePlayModel.Instance.GetShowToyEntityList();
				int num5 = 0;
				foreach (FloroRanchEntityBase item2 in showToyEntityList2)
				{
					FloroRanchToyDataComponent? floroRanchToyDataComponent2 = item2.CheckGetComponent<FloroRanchToyDataComponent>();
					if (floroRanchToyDataComponent2 != null && floroRanchToyDataComponent2.ToyData?.GetToyQualityData().Id == getToyRelateQuality)
					{
						num5++;
					}
				}
				if (num3 - num5 < needEmptyGridCount)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("WeeklyFarm_SameToyTip");
					return;
				}
			}
		}
		SendEventChoiceRequest(activityData);
	}

	private void OnClickEventItem(int gridIndex, int choiceId)
	{
		if (SelectedChoiceId != choiceId)
		{
			SelectedChoiceId = choiceId;
			EventLayout.SelectGridProxy(gridIndex);
			((UUISelectableComponent)GetButton(8)).SetSelfInteractive(true);
		}
	}

	private void SendEventChoiceRequest(FloroRanchActivityData activityData)
	{
		int id = activityData.Id;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		FloroRanchController.Instance.SendFloroRanchEventChoiceRequest(id, subInstanceId, EventData.IncId, SelectedChoiceId, (FloroRanchEventChoiceResponse? response) =>
		{
			CloseMe();
			CloseCallback?.Invoke();
		});
	}

	private void OnClickHideButton()
	{
		FloroRanchGamePlayModel.Instance.HideRecordView();
	}
}
