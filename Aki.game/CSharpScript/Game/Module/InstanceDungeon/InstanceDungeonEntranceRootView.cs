using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceRootView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildCom
	{
		ScrollInstanceSeries,
		InstanceDetectItem,
		UiItemInstanceSeries,
		TextureInstanceBG,
		MatchParentItem,
		ContentParentItem,
		CaptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateInstanceLoopScrollAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceRootView _003C_003E4__this;

		private DynamicScrollView<InstanceDetectItem, InstanceDetectDynamicItem, InstanceDetectionDynamicData> _003Ctemp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceRootView instanceDungeonEntranceRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ctemp_003E5__2 = new DynamicScrollView<InstanceDetectItem, InstanceDetectDynamicItem, InstanceDetectionDynamicData>(instanceDungeonEntranceRootView.GetUIDynScrollViewComponent(0), instanceDungeonEntranceRootView.GetItem(1), new InstanceDetectDynamicItem(), instanceDungeonEntranceRootView.CreateInstanceGrid);
					UniTask val = _003Ctemp_003E5__2.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateInstanceLoopScrollAsync_003Ed__37>(ref val2, ref this);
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
				instanceDungeonEntranceRootView.InstanceLoopScroll = _003Ctemp_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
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
	private struct _003CCreateInstanceSubViewAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceRootView _003C_003E4__this;

		private IInstanceDungeonEntranceAbility _003Ctemp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceRootView instanceDungeonEntranceRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				_003Ctemp_003E5__2 = InstanceDungeonEntranceController.Instance.CreateInstanceSubViewByType((EInstanceEntranceSubViewType)instanceDungeonEntranceRootView.EntranceId);
				if (_003Ctemp_003E5__2 != null)
				{
					UniTask val2 = _003Ctemp_003E5__2.CreateThenShowByResourceIdAsync(_003Ctemp_003E5__2.ResourceId, instanceDungeonEntranceRootView.GetItem(5));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateInstanceSubViewAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				instanceDungeonEntranceRootView.SubView = _003Ctemp_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceRootView instanceDungeonEntranceRootView = _003C_003E4__this;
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
						goto IL_00dc;
					}
					instanceDungeonEntranceRootView.InitData();
					instanceDungeonEntranceRootView.RefreshInstanceIdByTitleMap();
					instanceDungeonEntranceRootView.CreateCaption();
					val2 = instanceDungeonEntranceRootView.CreateInstanceLoopScrollAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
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
				val2 = instanceDungeonEntranceRootView.CreateInstanceSubViewAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_00dc;
				IL_00dc:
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

	private int EntranceId;

	private int InstanceIdInternal;

	private bool InstanceBgDirtyInternal;

	private int SeriesId;

	private int ScrollIndex;

	private double NextCanClickButtonTime;

	private readonly List<int> InstanceIdList = new List<int>();

	private readonly Dictionary<int, List<int>> InstanceByTitleMap = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, int> TitleInstanceGridNumberMap = new Dictionary<int, int>();

	private UUIExtendToggle? CurrentSeriesToggle;

	private UUIExtendToggle? CurrentInstanceToggle;

	private InstanceDetectionDynamicData? CurrentInstanceDynamicData;

	private int CountDownMs = 2000;

	private DynamicScrollView<InstanceDetectItem, InstanceDetectDynamicItem, InstanceDetectionDynamicData>? InstanceLoopScroll;

	private IInstanceDungeonEntranceAbility? SubView;

	private TabComponentWithCaptionItem<CommonTabItem> CaptionItem;

	private const int CLICK_INSTANCE_BEGIN_BUTTON_CD = 500;

	private int InstanceId
	{
		get
		{
			return InstanceIdInternal;
		}
		set
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			if (InstanceIdInternal == 0)
			{
				InstanceBgDirtyInternal = true;
			}
			else
			{
				InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
				Nullable config = instance.GetConfig(InstanceIdInternal);
				Nullable config2 = instance.GetConfig(value);
				if (config.HasValue && config2.HasValue)
				{
					InstanceDungeon value2 = config.Value;
					string bannerPath = value2.BannerPath;
					value2 = config2.Value;
					InstanceBgDirtyInternal = bannerPath != value2.BannerPath;
				}
			}
			InstanceIdInternal = value;
		}
	}

	private bool InstanceBgDirty => InstanceBgDirtyInternal;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UpdateInstancesView();
		UpdateInstanceSubView();
	}

	protected override void OnBeforeShow()
	{
		UpdateEntranceDetail();
	}

	protected override void OnAfterShow()
	{
		if (InstanceIdList.Count <= 0)
		{
			GetItem(2).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		DisposeView();
		DisposeData();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnClickEnterInstanceSingle, (Action)HandleOnClickEnterInstanceSingle);
		EventSystem.Instance.Add(EEventName.OnNeedRefreshByProtocol, (Action)HandleOnNeedRefreshByProtocol);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickEnterInstanceSingle, (Action)HandleOnClickEnterInstanceSingle);
		EventSystem.Instance.Remove(EEventName.OnNeedRefreshByProtocol, (Action)HandleOnNeedRefreshByProtocol);
	}

	protected override void OnTick(float delta)
	{
		CountDownMs -= (int)delta;
		if (CountDownMs <= 0)
		{
			HandleOnUpdateInstancesView();
			CountDownMs = 2000;
		}
	}

	private void InitData()
	{
		EntranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
		foreach (var (item, key) in InstanceDungeonEntranceModel.Instance.GetSortedByTitleEntranceInstanceIdList(EntranceId))
		{
			if (!InstanceByTitleMap.TryGetValue(key, out List<int> value))
			{
				value = new List<int>();
				InstanceByTitleMap[key] = value;
			}
			value.Add(item);
		}
		foreach (KeyValuePair<int, List<int>> item2 in InstanceByTitleMap)
		{
			foreach (int item3 in item2.Value)
			{
				InstanceIdList.Add(item3);
			}
		}
	}

	private void DisposeData()
	{
		InstanceIdList.Clear();
		InstanceByTitleMap.Clear();
		TitleInstanceGridNumberMap.Clear();
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = 0;
	}

	private void DisposeView()
	{
		InstanceLoopScroll?.ClearChildren();
		InstanceLoopScroll = null;
	}

	private void CreateCaption()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(TabItemProxyCreate, ToggleCallBack, GetCommonData);
		UUIItem item = GetItem(6);
		CaptionItem = new TabComponentWithCaptionItem<CommonTabItem>(item, data, OnClickBackBtn);
		CaptionItem.SetTabRootActive(active: false);
		Nullable config = InstanceDungeonEntranceConfig.Instance.GetConfig(EntranceId);
		TabComponentWithCaptionItem<CommonTabItem> captionItem = CaptionItem;
		InstanceDungeonEntrance value = config.Value;
		captionItem.SetTitleByTextIdAndArgNew(value.Name);
		TabComponentWithCaptionItem<CommonTabItem> captionItem2 = CaptionItem;
		value = config.Value;
		captionItem2.SetTitleIcon(value.TitleSprite);
		CaptionItem.SetHelpButtonCallBack(() =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			HelpController instance = HelpController.Instance;
			InstanceDungeonEntrance value2 = config.Value;
			instance.OpenHelpById(value2.HelpButtonId);
		});
	}

	[AsyncStateMachine(typeof(_003CCreateInstanceLoopScrollAsync_003Ed__37))]
	private UniTask CreateInstanceLoopScrollAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateInstanceLoopScrollAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateInstanceLoopScrollAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateInstanceSubViewAsync_003Ed__38))]
	private UniTask CreateInstanceSubViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateInstanceSubViewAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateInstanceSubViewAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateEntranceDetail()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		if (config.HasValue && InstanceBgDirty)
		{
			InstanceDungeon value = config.Value;
			SetTextureByPath(value.BannerPath, GetTexture(3));
			UiViewSequence?.StopSequenceByKey("Switch");
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void UpdateInstancesView()
	{
		InstanceDetectionDynamicData[] instanceListBySelectSeriesId = GetInstanceListBySelectSeriesId();
		InstanceLoopScroll?.RefreshByData(instanceListBySelectSeriesId);
		InstanceLoopScroll?.BindLateUpdate((float _) =>
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int? num = InstanceLoopScroll?.GetScrollItemCount();
			if (num.HasValue)
			{
				if (ScrollIndex + 1 < num)
				{
					InstanceLoopScroll?.UnBindLateUpdate();
				}
				else
				{
					InstanceLoopScroll?.ScrollToItemIndex(ScrollIndex);
					InstanceLoopScroll?.UnBindLateUpdate();
				}
			}
		});
	}

	private void UpdateInstanceSubView()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SubView?.RefreshExternalAsync();
	}

	private InstanceDetectionDynamicData[] GetInstanceListBySelectSeriesId()
	{
		ScrollIndex = 0;
		List<InstanceDetectionDynamicData> list = new List<InstanceDetectionDynamicData>();
		int num = -1;
		RefreshInstanceIdByTitleMap();
		bool flag = TitleInstanceGridNumberMap.Count == 1;
		bool flag2 = false;
		foreach (var (num3, list3) in InstanceByTitleMap)
		{
			bool flag3 = num3 == SeriesId;
			bool flag4 = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)TitleInstanceGridNumberMap, num3) == 1;
			foreach (int item in list3)
			{
				if ((num != num3 && !flag) || ((num != num3) & flag & flag4))
				{
					InstanceDetectionDynamicData instanceDetectionDynamicData = new InstanceDetectionDynamicData();
					instanceDetectionDynamicData.InstanceSeriesTitle = num3;
					instanceDetectionDynamicData.InstanceGirdId = item;
					instanceDetectionDynamicData.IsSelect = flag3;
					instanceDetectionDynamicData.IsOnlyOneGrid = flag4;
					num = num3;
					list.Add(instanceDetectionDynamicData);
					if (!flag2)
					{
						ScrollIndex++;
					}
					if (flag & flag4)
					{
						break;
					}
				}
				if (flag3 && !flag4)
				{
					InstanceDetectionDynamicData instanceDetectionDynamicData2 = new InstanceDetectionDynamicData();
					instanceDetectionDynamicData2.InstanceGirdId = item;
					instanceDetectionDynamicData2.IsSelect = item == InstanceId;
					instanceDetectionDynamicData2.IsShow = flag3;
					list.Add(instanceDetectionDynamicData2);
					if (instanceDetectionDynamicData2.IsSelect)
					{
						flag2 = true;
					}
					if (!flag2)
					{
						ScrollIndex++;
					}
				}
			}
		}
		return list.ToArray();
	}

	private void RefreshInstanceIdByTitleMap()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		TitleInstanceGridNumberMap.Clear();
		bool flag = InstanceId != 0;
		foreach (var (num5, list2) in InstanceByTitleMap)
		{
			if (num2 == 0)
			{
				num2 = num5;
			}
			TitleInstanceGridNumberMap[num5] = list2.Count;
			if (flag)
			{
				continue;
			}
			foreach (int item in list2)
			{
				if (SeriesId != 0 && num5 != SeriesId)
				{
					continue;
				}
				if (num == 0)
				{
					num = item;
				}
				bool flag2 = InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(item);
				if (flag2 && item > InstanceId)
				{
					bool flag3 = ExchangeRewardModel.Instance.IsFinishInstance(item);
					int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(item, WorldLevelModel.Instance.CurWorldLevel);
					if (flag2 && !flag3 && recommendLevel > num3)
					{
						InstanceId = item;
						SeriesId = num5;
						num3 = recommendLevel;
					}
				}
			}
		}
		if (InstanceId == 0)
		{
			InstanceId = num;
		}
		if (SeriesId == 0)
		{
			SeriesId = num2;
		}
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = InstanceId;
	}

	private bool GetIsAllowedClickBegin()
	{
		if (NextCanClickButtonTime > TimeUtil.Instance.GetServerTimeStamp())
		{
			return false;
		}
		return true;
	}

	private InstanceDetectItem CreateInstanceGrid(InstanceDetectionDynamicData data, UUIItem uiItem, int index)
	{
		InstanceDetectItem instanceDetectItem = new InstanceDetectItem();
		instanceDetectItem.BindClickInstanceCallback(RefreshInstanceById);
		instanceDetectItem.BindClickSeriesCallback(RefreshSeriesById);
		instanceDetectItem.BindCanExecuteChange(CanExecuteChange);
		instanceDetectItem.BindSubtitleTextIdGetter(InstanceDungeonEntranceController.Instance.GetInstanceSubtitleTextIdByInstanceId);
		instanceDetectItem.BindSubtitleArgsGetter(InstanceDungeonEntranceController.Instance.GetInstanceSubtitleArgsByInstanceId);
		return instanceDetectItem;
	}

	private void RefreshInstanceById(int id, UUIExtendToggle toggle, InstanceDetectionDynamicData? data = null)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		InstanceId = id;
		if (data != null)
		{
			if (CurrentInstanceDynamicData != null)
			{
				CurrentInstanceDynamicData.IsSelect = false;
			}
			CurrentInstanceDynamicData = data;
			CurrentInstanceDynamicData.IsSelect = true;
		}
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = InstanceId;
		if (CurrentInstanceToggle != null && CurrentInstanceToggle != toggle)
		{
			CurrentInstanceToggle.SetToggleState((EToggleState)0, true, false, false);
		}
		CurrentInstanceToggle = toggle;
		UpdateEntranceDetail();
		UpdateInstanceSubView();
		UiViewSequence.PlaySequence("Xz");
	}

	private void RefreshSeriesById(int id, UUIExtendToggle toggle, bool isShow)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSeriesToggle != null && CurrentSeriesToggle != toggle)
		{
			CurrentSeriesToggle.SetToggleState((EToggleState)0, true, false, false);
		}
		CurrentSeriesToggle = toggle;
		SeriesId = (isShow ? id : (-1));
		InstanceId = (isShow ? InstanceByTitleMap[id][0] : InstanceId);
		InstanceDetectionDynamicData[] instanceListBySelectSeriesId = GetInstanceListBySelectSeriesId();
		InstanceLoopScroll?.RefreshByData(instanceListBySelectSeriesId);
		InstanceLoopScroll?.BindLateUpdate(ScrollToItem);
	}

	private bool CanExecuteChange(int id)
	{
		return InstanceId != id;
	}

	private void ScrollToItem(float delta)
	{
		int valueOrDefault = TitleInstanceGridNumberMap.GetValueOrDefault(SeriesId, 0);
		float scrollProgress = (float)(ScrollIndex - 1) / (float)(InstanceByTitleMap.Count + valueOrDefault);
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(0)).SetScrollProgress(scrollProgress);
		InstanceLoopScroll?.UnBindLateUpdate();
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
	}

	private CommonTabData? GetCommonData(int index)
	{
		return null;
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void HandleOnClickEnterInstanceSingle()
	{
		if (!GetIsAllowedClickBegin())
		{
			return;
		}
		NextCanClickButtonTime = TimeUtil.Instance.GetServerTimeStamp() + 500.0;
		int instanceId = InstanceId;
		if (instanceId == 0)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)16, "副本入口界面点击挑战错误，当前未选择副本", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(instanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
			return;
		}
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return;
		}
		BattleTeamModel.Instance.Context.SetMultiEntry(value: false);
		bool powerEnough = PowerModel.Instance.IsPowerEnough(InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(InstanceId));
		if (InstanceDungeonEntranceModel.Instance.CheckInstanceLevelTooLow(InstanceId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceLevelTooLowToGetPhantom);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				if (!powerEnough)
				{
					OpenPowerConfirm();
				}
				else
				{
					InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
					InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
				}
			};
			confirmBoxDataNew.FunctionMap[1] = PlayPopupLevelSequenceReverse;
			int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(instanceId);
			confirmBoxDataNew.SetTextArgs(unlockCondition[1].ToString());
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!powerEnough)
		{
			OpenPowerConfirm();
		}
		else
		{
			InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		}
	}

	private void HandleOnNeedRefreshByProtocol()
	{
		UpdateInstancesView();
		UpdateInstanceSubView();
	}

	private void HandleOnUpdateInstancesView()
	{
		if (InstanceLoopScroll != null)
		{
			for (int i = 0; i < InstanceLoopScroll.GetScrollItemCount(); i++)
			{
				(InstanceLoopScroll?.GetScrollItemFromIndex(i))?.UpdateSelf();
			}
		}
		SubView?.RefreshOnTick();
	}

	private void OpenPowerConfirm()
	{
		int instanceId = InstanceId;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PowerNotEnoughForDungeon);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			PlayPopupLevelSequenceReverse();
			InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		};
		confirmBoxDataNew.FunctionMap[1] = PlayPopupLevelSequenceReverse;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void PlayPopupLevelSequenceReverse()
	{
		UiViewSequence.StopSequenceByKey("Popup");
		UiViewSequence.PlaySequencePurely("Popup", blockClick: false, isReverse: true);
	}
}
