using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeatherCentralMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeWeatherToggleList_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeatherCentralMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeatherCentralMainView weatherCentralMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				IReadOnlyList<WeatherSwitch> weatherSwitchConfigAll = WeatherModuleConfig.Instance.GetWeatherSwitchConfigAll();
				if (weatherSwitchConfigAll != null)
				{
					List<IWeatherToggleData> list = new List<IWeatherToggleData>();
					List<IWeatherToggleData> list2 = new List<IWeatherToggleData>();
					int num2 = Math.Max(8, weatherSwitchConfigAll.Count);
					if (num2 % 2 == 1)
					{
						num2++;
					}
					for (int i = 0; i < num2; i++)
					{
						WeatherToggleData weatherToggleData = new WeatherToggleData();
						Nullable val2 = ((i < weatherSwitchConfigAll.Count) ? new Nullable(weatherSwitchConfigAll[i]) : ((Nullable)null));
						if (val2.HasValue)
						{
							WeatherSwitch value = val2.Value;
							weatherToggleData.ConfigId = value.Id;
						}
						if (i % 2 == 0)
						{
							list.Add(weatherToggleData);
						}
						else
						{
							list2.Add(weatherToggleData);
						}
					}
					UniTask val3 = UniTask.WhenAll(new UniTask[2]
					{
						weatherCentralMainView.ListLeft?.RefreshByDataAsync(list, playGridAnim: true) ?? UniTask.CompletedTask,
						weatherCentralMainView.ListRight?.RefreshByDataAsync(list2, playGridAnim: true) ?? UniTask.CompletedTask
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeWeatherToggleList_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				goto end_IL_000e;
				IL_017a:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeatherCentralMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeatherCentralMainView weatherCentralMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					weatherCentralMainView.Caption = new PopupCaptionItem();
					list.Add(weatherCentralMainView.Caption.CreateThenShowByActorAsync(((UActorComponent)weatherCentralMainView.GetItem(0)).GetOwner()));
					weatherCentralMainView.BottomItem = new WeatherCentralBottomItem();
					list.Add(weatherCentralMainView.BottomItem.CreateThenShowByActorAsync(((UActorComponent)weatherCentralMainView.GetItem(6)).GetOwner()));
					weatherCentralMainView.ListLeft = new GenericLayout<WeatherToggleItem, IWeatherToggleData>((UUILayoutBase)(object)weatherCentralMainView.GetVerticalLayout(1), weatherCentralMainView.CreateLeftWeatherToggleItem);
					weatherCentralMainView.ListRight = new GenericLayout<WeatherToggleItem, IWeatherToggleData>((UUILayoutBase)(object)weatherCentralMainView.GetVerticalLayout(3), weatherCentralMainView.CreateRightWeatherToggleItem);
					list.Add(weatherCentralMainView.InitializeWeatherToggleList());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private PopupCaptionItem? Caption;

	private GenericLayout<WeatherToggleItem, IWeatherToggleData>? ListLeft;

	private GenericLayout<WeatherToggleItem, IWeatherToggleData>? ListRight;

	private WeatherCentralBottomItem? BottomItem;

	private UUIItem? CircleItem;

	private List<UUIItem>? LeftItems;

	private List<UUIItem>? RightItems;

	private int SelectedConfigId = -1;

	private const int MAX_TOGGLE_COUNT = 8;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		}
		BottomItem?.SetClickConfirmCallback(OnClickConfirm);
		CircleItem = GetItem(5);
		LeftItems = new List<UUIItem>();
		foreach (WeatherToggleItem layoutItem in ListLeft.GetLayoutItemList())
		{
			LeftItems.Add(layoutItem.GetRootItem());
		}
		RightItems = new List<UUIItem>();
		foreach (WeatherToggleItem layoutItem2 in ListRight.GetLayoutItemList())
		{
			RightItems.Add(layoutItem2.GetRootItem());
		}
		int index = 0;
		IReadOnlyList<WeatherSwitch> weatherSwitchConfigAll = WeatherModuleConfig.Instance.GetWeatherSwitchConfigAll();
		int? num = OpenParam as int?;
		if (!num.HasValue)
		{
			int currentWeatherId = WeatherModel.Instance.CurrentWeatherId;
			num = WeatherModel.Instance.GetSwitchConfigIdByWeatherId(currentWeatherId);
		}
		int num2 = -1;
		for (int num3 = 0; num3 < weatherSwitchConfigAll.Count; num3++)
		{
			WeatherSwitch val = weatherSwitchConfigAll[num3];
			if (val.Id == num)
			{
				num2 = num3;
				break;
			}
		}
		if (num2 >= 0)
		{
			index = num2;
		}
		SelectToggle(index);
		OnRedDotUpdate();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnWeatherCentralRedDotUpdate, (Action)OnRedDotUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnWeatherCentralRedDotUpdate, (Action)OnRedDotUpdate);
	}

	private void SelectToggle(int index)
	{
		if (index % 2 == 0)
		{
			int index2 = index / 2;
			ListLeft.GetLayoutItemByIndex(index2)?.SetToggleStateForce(@checked: true, fireEvent: true, skipAnim: true);
		}
		else
		{
			int index3 = (index - 1) / 2;
			ListRight.GetLayoutItemByIndex(index3)?.SetToggleStateForce(@checked: true, fireEvent: true, skipAnim: true);
		}
	}

	private void OnRedDotUpdate()
	{
		IEnumerable<WeatherToggleItem> enumerable = ListLeft?.GetLayoutItemList();
		foreach (WeatherToggleItem item in enumerable ?? Array.Empty<WeatherToggleItem>())
		{
			item.RefreshRedDot();
		}
		enumerable = ListRight?.GetLayoutItemList();
		foreach (WeatherToggleItem item2 in enumerable ?? Array.Empty<WeatherToggleItem>())
		{
			item2.RefreshRedDot();
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeWeatherToggleList_003Ed__17))]
	private UniTask InitializeWeatherToggleList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeWeatherToggleList_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeWeatherToggleList_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WeatherToggleItem CreateLeftWeatherToggleItem()
	{
		WeatherToggleItem item = new WeatherToggleItem();
		item.SetToggleClickCallback(() =>
		{
			OnToggleClick(isLeftSide: true, item);
		});
		item.SetCanExecuteChange((int index) => CanExecuteChange(isLeftSide: true, index));
		return item;
	}

	private WeatherToggleItem CreateRightWeatherToggleItem()
	{
		WeatherToggleItem item = new WeatherToggleItem();
		item.SetToggleClickCallback(() =>
		{
			OnToggleClick(isLeftSide: false, item);
		});
		item.SetCanExecuteChange((int index) => CanExecuteChange(isLeftSide: false, index));
		return item;
	}

	private void OnClickConfirm()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedConfigId < 0)
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)91, "选择的天气非法或没有选择天气！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(currentAreaId);
		bool flag = WeatherModel.Instance.IsInValidArea(levelOneAreaId);
		bool flag2 = WeatherModel.Instance.IsWeatherBanArea(SelectedConfigId, levelOneAreaId);
		if (!flag | flag2)
		{
			Nullable weatherSwitchConfig = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(SelectedConfigId);
			WeatherSwitch value = weatherSwitchConfig.Value;
			int markId = value.MarkConfigId;
			if (!MapModel.Instance.IsConfigMarkIdUnlock(markId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WeatherControl_InvalidAreaTips");
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeatherCentralTeleportConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				WorldMapController.Instance.TryTeleport(markId, () =>
				{
					WeatherModel.Instance?.SetTargetWeatherSwitchConfigId(SelectedConfigId);
				});
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!WeatherModel.Instance.IsCurrentTimeInValidTime(SelectedConfigId) && WeatherModel.Instance.TimeSwitchConfirmNeedShow)
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeatherCentralTimeSwitchConfirm);
			confirmBoxDataNew2.HasToggle = true;
			confirmBoxDataNew2.ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
			confirmBoxDataNew2.SetToggleFunction((bool isSelectOn) =>
			{
				WeatherModel.Instance.TimeSwitchConfirmNeedShow = !isSelectOn;
			});
			confirmBoxDataNew2.FunctionMap.Add(2, () =>
			{
				ClickConfirm(levelOneAreaId);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
		else
		{
			ClickConfirm(levelOneAreaId);
		}
	}

	private void ClickConfirm(int levelOneAreaId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UiManager.Instance.ResetToBattleView();
		UniTaskExtensions.Forget(AutoPilotController.Instance.ExitAutoPilot("WeatherSwitch"));
		int accelerateWeatherTime = WeatherModel.Instance.GetAccelerateWeatherTime(SelectedConfigId);
		if (accelerateWeatherTime <= 0)
		{
			Log.Instance.Info((ELogModule)162, (ELogAuthor)91, "无需时间加速", default(ReadOnlySpan<(string, object)>));
			OnAccelerateTimeFinished();
			WeatherModel.Instance.ObservatoryModule.PlayWeatherControlSequence(OnAllSequencePlayCompleted);
		}
		else
		{
			WeatherModel.Instance.ObservatoryModule.AccelerateTime(levelOneAreaId, accelerateWeatherTime, OnAllSequencePlayCompleted, OnAccelerateTimeFinished);
		}
	}

	private void OnAccelerateTimeFinished()
	{
		WeatherModel.Instance?.RecordSwitchTime();
		double second = TimeOfDayModel.Instance.GameTime.Second;
		TimeOfDayController.Instance.AdjustTime(second, (SceneDateUpdateReason)2);
	}

	private void OnAllSequencePlayCompleted()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(WeatherController.Instance.RequestSwitchWeather(SelectedConfigId));
	}

	private void OnToggleClick(bool isLeftSide, WeatherToggleItem item)
	{
		if (isLeftSide)
		{
			ListRight?.DeselectCurrentGridProxy();
			ListLeft?.SelectGridProxy(item.GridIndex);
		}
		else
		{
			ListLeft?.DeselectCurrentGridProxy();
			ListRight?.SelectGridProxy(item.GridIndex);
		}
		BottomItem?.RefreshByConfigId(item.ConfigId);
		SelectedConfigId = item.ConfigId;
		if (WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(item.ConfigId))
		{
			WeatherModel.Instance.RecordWeatherClicked(item.ConfigId);
		}
	}

	private bool CanExecuteChange(bool isLeftSide, int index)
	{
		if (isLeftSide)
		{
			GenericLayout<WeatherToggleItem, IWeatherToggleData>? listLeft = ListLeft;
			if (listLeft == null)
			{
				return true;
			}
			return listLeft.GetSelectedGridIndex() != index;
		}
		GenericLayout<WeatherToggleItem, IWeatherToggleData>? listRight = ListRight;
		if (listRight == null)
		{
			return true;
		}
		return listRight.GetSelectedGridIndex() != index;
	}

	private void OnScrollValueChange(FVector2D inVector)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.1f;
		float num2 = 0.35f;
		float y = CircleItem.GetLGUISpaceAbsolutePosition().Y;
		float radius = CircleItem.Width / 2f;
		float[] array = CalculateCircularOffsets(LeftItems, y, radius);
		for (int i = 0; i < LeftItems.Count; i++)
		{
			float num3 = array[i];
			LeftItems[i].SetPivot(new FVector2D(MathUtils.Instance.Lerp(0.5f + num, 0f - num2, num3), 0.5f));
		}
		float[] array2 = CalculateCircularOffsets(RightItems, y, radius);
		for (int j = 0; j < RightItems.Count; j++)
		{
			float num4 = array2[j];
			RightItems[j].SetPivot(new FVector2D(MathUtils.Instance.Lerp(0.5f - num, 1f + num2, num4), 0.5f));
		}
	}

	private float[] CalculateCircularOffsets(List<UUIItem> items, float centerY, float radius)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		List<float> list = new List<float>();
		foreach (UUIItem item2 in items)
		{
			float num = Math.Min(Math.Abs(item2.GetLGUISpaceAbsolutePosition().Y - centerY) / radius, 1f);
			float item = (float)Math.Sqrt(1f - num * num);
			list.Add(item);
		}
		return list.ToArray();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "WeatherNotSelected")
		{
			foreach (WeatherToggleItem layoutItem in ListLeft.GetLayoutItemList())
			{
				if ((int)layoutItem.GetToggleState() == 0)
				{
					UUIItem toggleItem = layoutItem.GetToggleItem();
					if (toggleItem != null)
					{
						return new UUIItem[2] { toggleItem, toggleItem };
					}
				}
			}
		}
		return null;
	}
}
