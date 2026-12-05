using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchWeeklyMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int TextTitle = 0;

		public const int BtnClose = 1;

		public const int BtnStart = 2;

		public const int ItemRightPanel = 3;

		public const int ItemHistoryPanel = 4;

		public const int TextHistoryDay = 5;

		public const int TextHistoryCoin = 6;

		public const int SpineRole = 7;

		public const int ItemSKill = 8;

		public const int ItemLockPanel = 9;

		public const int ItemQuest = 10;

		public const int BtnSave = 11;

		public const int BtnArchive = 12;

		public const int TextInsName = 13;

		public const int TextTarget = 14;

		public const int ItemDescRoot = 15;

		public const int TextDesc = 16;

		public const int GridLayoutRecommend = 17;

		public const int ItemRecommend = 18;

		public const int HorizontalLayoutRace = 19;

		public const int ItemRace = 20;

		public const int TextCurWeeklyScore = 21;

		public const int TextMaxWeeklyScore = 22;

		public const int TextWeekFinish = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchWeeklyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchWeeklyMainView floroRanchWeeklyMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int player;
				FloroRanchActivity floroRanchParamConfig;
				string[] array;
				string[] array2;
				int playerGender;
				int num2;
				string atlasPath;
				string skeletonPath;
				switch (num)
				{
				default:
					floroRanchWeeklyMainView.ActivityData = FloroRanchModel.Instance.GetActivityData(EFloroRanchActivityDataType.Weekly);
					if (floroRanchWeeklyMainView.ActivityData != null)
					{
						floroRanchWeeklyMainView.SubDungeonId = floroRanchWeeklyMainView.ActivityData.WeeklySubInstanceId;
						List<UniTask> list = new List<UniTask>();
						floroRanchWeeklyMainView.SkillItem = new FloroRanchSkillItem();
						floroRanchWeeklyMainView.SkillItem.ActivityDataType = EFloroRanchActivityDataType.Weekly;
						list.Add(floroRanchWeeklyMainView.SkillItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchWeeklyMainView.GetItem(8)).GetOwner()));
						floroRanchWeeklyMainView.RecommendLayout = new GenericLayout<FloroRanchHandBookSmallSlotItem, FloroRanchUnlockDataBase>((UUILayoutBase)(object)floroRanchWeeklyMainView.GetGridLayout(17), floroRanchWeeklyMainView.CreateRecommendItem, null, isRefreshAsync: true, isGridShowWhenCreate: false);
						floroRanchWeeklyMainView.RaceLayout = new GenericLayout<FloroRanchRaceItem, FloroRanchSelectRaceData>((UUILayoutBase)(object)floroRanchWeeklyMainView.GetHorizontalLayout(19), floroRanchWeeklyMainView.CreateRaceItem);
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_0129;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0129:
					val.GetResult();
					val2 = floroRanchWeeklyMainView.RefreshRightInfoPanel();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_018b;
					IL_018b:
					val.GetResult();
					player = LocalStorage.GetPlayer(FloroRanchModel.Instance.GetSkillStorageKeyByActivityType(EFloroRanchActivityDataType.Weekly), 0);
					floroRanchWeeklyMainView.RefreshSkillItem(player);
					floroRanchParamConfig = floroRanchWeeklyMainView.ActivityData.GetFloroRanchParamConfig();
					array = floroRanchParamConfig.Spine();
					array2 = floroRanchParamConfig.SpineSkeletonData();
					playerGender = (int)PlayerInfoModel.Instance.GetPlayerGender();
					num2 = ((playerGender >= 0 && playerGender < array.Length && playerGender < array2.Length) ? playerGender : 0);
					atlasPath = array[num2];
					skeletonPath = array2[num2];
					val2 = floroRanchWeeklyMainView.SetSpineAssetByPath(atlasPath, skeletonPath, floroRanchWeeklyMainView.GetSpine(7));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				float num3 = 0.24479999f;
				UActorComponent componentByClass = ((UActorComponent)floroRanchWeeklyMainView.GetSpine(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num3, num3, num3));
				USpineSkeletonAnimationComponent? spine = floroRanchWeeklyMainView.GetSpine(7);
				if (spine != null)
				{
					spine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				}
				TermExplanationRegistryParam param = new TermExplanationRegistryParam
				{
					UiText = floroRanchWeeklyMainView.GetText(16),
					ViewType = ETermExplanationViewType.Center,
					Style = ETermExplanationViewStyle.FloroRanch,
					ReportType = ETermExplanationReportType.FloroRanch
				};
				TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
				floroRanchWeeklyMainView.IsRequesting = false;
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
	private struct _003CRefreshRightInfoPanel_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchWeeklyMainView _003C_003E4__this;

		private FloroRanchSubDungeonData _003CsubDungeonData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchWeeklyMainView floroRanchWeeklyMainView = _003C_003E4__this;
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
						goto IL_0308;
					}
					_003CsubDungeonData_003E5__2 = floroRanchWeeklyMainView.ActivityData.GetFloroRanchSubDungeonData(floroRanchWeeklyMainView.SubDungeonId);
					FloroRanchDungeonData floroRanchDungeonData = floroRanchWeeklyMainView.ActivityData.GetFloroRanchDungeonData(_003CsubDungeonData_003E5__2.InstanceId);
					floroRanchWeeklyMainView.GetText(13).ShowTextNew(floroRanchDungeonData.GetDungeonName());
					LguiUtil.Instance.SetLocalTextNew(floroRanchWeeklyMainView.GetText(14), "Farm_DungeonTarget", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
					{
						_003CsubDungeonData_003E5__2.GetMaxStage(),
						_003CsubDungeonData_003E5__2.GetStageDay()
					}));
					floroRanchWeeklyMainView.RefreshHistoryPanel();
					Nullable floroRanchTagConfig = FloroRanchConfig.Instance.GetFloroRanchTagConfig(_003CsubDungeonData_003E5__2.TagId);
					if (floroRanchTagConfig.HasValue)
					{
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = floroRanchWeeklyMainView.GetText(16);
						FloroRanchTag value = floroRanchTagConfig.Value;
						instance.SetLocalTextNew(text, value.Name);
					}
					int[] recommendCardsList = _003CsubDungeonData_003E5__2.RecommendCardsList;
					int[] recommendToysList = _003CsubDungeonData_003E5__2.RecommendToysList;
					floroRanchWeeklyMainView.RecommendUnlockDataList.Clear();
					int[] array = recommendToysList;
					foreach (int id in array)
					{
						floroRanchWeeklyMainView.RecommendUnlockDataList.Add(floroRanchWeeklyMainView.ActivityData.GetToyUnlockData(id));
					}
					array = recommendCardsList;
					foreach (int id2 in array)
					{
						floroRanchWeeklyMainView.RecommendUnlockDataList.Add(floroRanchWeeklyMainView.ActivityData.GetCardUnlockData(id2));
					}
					val2 = floroRanchWeeklyMainView.RecommendLayout.RefreshByDataAsync(floroRanchWeeklyMainView.RecommendUnlockDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRightInfoPanel_003Ed__21>(ref val, ref this);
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
				List<FloroRanchHandBookSmallSlotItem>.Enumerator enumerator = floroRanchWeeklyMainView.RecommendLayout.GetLayoutItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.GetRootItem().SetAlpha(1f);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<int> list = (floroRanchWeeklyMainView.RaceIds = _003CsubDungeonData_003E5__2.SelectedRaceIds);
				List<FloroRanchSelectRaceData> list2 = new List<FloroRanchSelectRaceData>();
				List<int>.Enumerator enumerator2 = list.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						int current = enumerator2.Current;
						list2.Add(new FloroRanchSelectRaceData(current, _003CsubDungeonData_003E5__2, EFloroRanchActivityDataType.Weekly));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = floroRanchWeeklyMainView.RaceLayout.RefreshByDataAsync(list2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRightInfoPanel_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_0308;
				IL_0308:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubDungeonData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubDungeonData_003E5__2 = null;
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

	private FloroRanchActivityData? ActivityData;

	private int SubDungeonId;

	private int SkillId;

	private List<int> RaceIds = new List<int>();

	private FloroRanchSkillItem? SkillItem;

	private GenericLayout<FloroRanchHandBookSmallSlotItem, FloroRanchUnlockDataBase> RecommendLayout;

	private readonly List<FloroRanchUnlockDataBase> RecommendUnlockDataList = new List<FloroRanchUnlockDataBase>();

	private GenericLayout<FloroRanchRaceItem, FloroRanchSelectRaceData> RaceLayout;

	private bool IsRequesting;

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIGridLayout));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnStartBtnClick));
		num++;
		span2[num] = (1, new Action(OnCloseBtnClick));
		num++;
		span2[num] = (12, new Action(OnArchiveBtnClick));
		num++;
		span2[num] = (11, new Action(OnSaveBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(16));
		IsRequesting = false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EFloroRanchActivityDataType, int>(EEventName.FloroRanchSkillChange, OnSkillChange);
		EventSystem.Instance.Add<EFloroRanchActivityDataType>(EEventName.FloroRanchSkillRedDotRefresh, OnSkillRedDotRefresh);
		EventSystem.Instance.Add(EEventName.FloroRanchSettlement, (Action)OnFloroRanchSettlement);
		EventSystem.Instance.Add(EEventName.FloroRanchSubInsHistoryUpdate, (Action)OnSubInsHistoryUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FloroRanchSkillChange, (Delegate)new Action<EFloroRanchActivityDataType, int>(OnSkillChange));
		EventSystem.Instance.Remove(EEventName.FloroRanchSkillRedDotRefresh, (Delegate)new Action<EFloroRanchActivityDataType>(OnSkillRedDotRefresh));
		EventSystem.Instance.Remove(EEventName.FloroRanchSettlement, (Action)OnFloroRanchSettlement);
		EventSystem.Instance.Remove(EEventName.FloroRanchSubInsHistoryUpdate, (Action)OnSubInsHistoryUpdate);
	}

	protected override void OnBeforeShow()
	{
		RefreshStartButton();
		RefreshWeeklyScore();
		RefreshHistoryPanel();
	}

	protected override void OnBeforeHide()
	{
		IsRequesting = false;
	}

	private FloroRanchHandBookSmallSlotItem CreateRecommendItem()
	{
		FloroRanchHandBookSmallSlotItem floroRanchHandBookSmallSlotItem = new FloroRanchHandBookSmallSlotItem();
		floroRanchHandBookSmallSlotItem.SetActivityDataType(EFloroRanchActivityDataType.Weekly);
		floroRanchHandBookSmallSlotItem.BindClickCallback(OnRecommendItemClick);
		return floroRanchHandBookSmallSlotItem;
	}

	private void OnRecommendItemClick(FloroRanchHandBookSmallSlotItem item)
	{
		int num = RecommendLayout.GetLayoutItemList().IndexOf(item);
		if (num < 0 || RecommendUnlockDataList.Count <= 0)
		{
			return;
		}
		FloroRanchRecommendTipViewParam floroRanchRecommendTipViewParam = new FloroRanchRecommendTipViewParam
		{
			RefreshDataList = new List<FloroRanchUnlockDataBase>(RecommendUnlockDataList),
			DefaultIndex = num,
			ActivityDataType = EFloroRanchActivityDataType.Weekly
		};
		UiManager.Instance.OpenView(EUiViewName.FloroRanchRecommendTipView, floroRanchRecommendTipViewParam);
		foreach (FloroRanchHandBookSmallSlotItem layoutItem in RecommendLayout.GetLayoutItemList())
		{
			layoutItem.OnDeselected(fireEvent: true);
		}
	}

	private FloroRanchRaceItem CreateRaceItem()
	{
		return new FloroRanchRaceItem();
	}

	[AsyncStateMachine(typeof(_003CRefreshRightInfoPanel_003Ed__21))]
	private UniTask RefreshRightInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRightInfoPanel_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRightInfoPanel_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHistoryPanel()
	{
		FloroRanchSubDungeonData floroRanchSubDungeonData = ActivityData.GetFloroRanchSubDungeonData(SubDungeonId);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "FloroRanchDayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(floroRanchSubDungeonData.MaxDays));
		string coinText = FloroRanchModel.Instance.GetCoinText(floroRanchSubDungeonData.MaxCoin);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(coinText, true);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(floroRanchSubDungeonData.HasHistory);
		}
	}

	private void RefreshSkillItem(int skillId)
	{
		SkillId = skillId;
		SkillItem?.Refresh(skillId);
	}

	private void OnSkillChange(EFloroRanchActivityDataType activityDataType, int skillId)
	{
		if (activityDataType == EFloroRanchActivityDataType.Weekly)
		{
			RefreshSkillItem(skillId);
		}
	}

	private void OnSkillRedDotRefresh(EFloroRanchActivityDataType activityDataType)
	{
		if (activityDataType == EFloroRanchActivityDataType.Weekly)
		{
			SkillItem?.RefreshRedDot();
		}
	}

	private void OnFloroRanchSettlement()
	{
		RefreshStartButton();
		RefreshWeeklyScore();
		RefreshHistoryPanel();
	}

	private void OnSubInsHistoryUpdate()
	{
		RefreshHistoryPanel();
	}

	private void RefreshStartButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityData.HasUnFinishedSubIns();
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(flag);
	}

	private void RefreshWeeklyScore()
	{
		int weeklyCurrentScore = WeeklyChallengeModel.Instance.WeeklyCurrentScore;
		int weeklyMaxScore = WeeklyChallengeModel.Instance.WeeklyMaxScore;
		bool flag = weeklyCurrentScore >= weeklyMaxScore;
		((UUIItem)GetText(23)).SetUIActive(flag);
		if (!flag)
		{
			GetText(21).SetText(WeeklyChallengeModel.Instance.WeeklyCurrentScore.ToString(), true);
			GetText(22).SetText("/" + WeeklyChallengeModel.Instance.WeeklyMaxScore, true);
		}
		else
		{
			GetText(23).ShowTextNew("WeeklyFarm_ScoreMax");
		}
		((UUIItem)GetText(21)).SetUIActive(!flag);
		((UUIItem)GetText(22)).SetUIActive(!flag);
	}

	private void OnGameNewStart()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (IsRequesting)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			return;
		}
		if (RaceIds.Contains(0))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ChooseRace");
			return;
		}
		if (SkillId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ChooseSkill");
			return;
		}
		IsRequesting = true;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		FloroRanchController.Instance.SendFloroRanchStartPlayRequest(ActivityData.Id, SubDungeonId, RaceIds.ToArray(), SkillId, (FloroRanchStartPlayResponse? response) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (response == null)
			{
				IsRequesting = false;
				UUIButtonComponent? button2 = GetButton(2);
				if (button2 != null)
				{
					UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
					if (val2 != null)
					{
						val2.SetUIActive(true);
					}
				}
			}
		});
	}

	private void OnSaveBtnClick()
	{
		if (IsRequesting)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
		}
		else
		{
			if (!ActivityData.HasUnFinishedSubIns())
			{
				return;
			}
			IsRequesting = true;
			FloroRanchSubDungeonData subDungeonData = ActivityData.GetUnFinishedSubDungeonData();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchWeeklyArchiveConfirm);
			int savedStage = ActivityData.GetSavedStage();
			confirmBoxDataNew.SetTextArgs(savedStage.ToString());
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			bool isConfirmed = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				isConfirmed = true;
				FloroRanchController.Instance.SendFloroRanchAbandonArchiveRequest(ActivityData.Id, subDungeonData.Id, (FloroRanchSettleResponse? response) =>
				{
					IsRequesting = false;
					if (response != null)
					{
						OnGameNewStart();
					}
				});
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				isConfirmed = true;
				FloroRanchController.Instance.SendFloroRanchStartPlayRequest(ActivityData.Id, subDungeonData.Id, null, null, (FloroRanchStartPlayResponse? response) =>
				{
					if (response == null)
					{
						IsRequesting = false;
					}
				});
			};
			confirmBoxDataNew.DestroyFunction = () =>
			{
				if (!isConfirmed)
				{
					IsRequesting = false;
				}
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnCloseBtnClick()
	{
		if (!IsRequesting)
		{
			CloseMe();
		}
	}

	private void OnStartBtnClick()
	{
		OnGameNewStart();
	}

	private void OnArchiveBtnClick()
	{
		FloroRanchHandBookViewParam floroRanchHandBookViewParam = new FloroRanchHandBookViewParam
		{
			ActivityDataType = EFloroRanchActivityDataType.Weekly
		};
		UiManager.Instance.OpenView(EUiViewName.FloroRanchHandBookView, floroRanchHandBookViewParam);
	}
}
