using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressRoleSubView : ActivityRegressMainSubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressRoleSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressRoleSubView activityRegressRoleSubView = _003C_003E4__this;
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
						goto IL_0141;
					}
					activityRegressRoleSubView.EntryType = (EActivityRegressEntranceType)activityRegressRoleSubView.OpenParam;
					UUIItem item = activityRegressRoleSubView.GetItem(4);
					activityRegressRoleSubView.PoolItemAnchorOffsetX = item.GetAnchorOffsetX();
					AActor owner = ((UActorComponent)activityRegressRoleSubView.GetItem(1)).GetOwner();
					activityRegressRoleSubView.RoleDescPanel = new ActivityRoleDescribeComponent();
					val2 = activityRegressRoleSubView.RoleDescPanel.CreateThenShowByActorAsync(owner, null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				AActor owner2 = ((UActorComponent)activityRegressRoleSubView.GetItem(6)).GetOwner();
				activityRegressRoleSubView.ActivityRecallRoleActivityInfoPanel = new ActivityRegressRoleActivityInfoPanel();
				val2 = activityRegressRoleSubView.ActivityRecallRoleActivityInfoPanel.CreateThenShowByActorAsync(owner2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0141;
				IL_0141:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateGachaPoolItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProtoGachaInfo gachaInfo;

		public ProtoGachaPoolInfo poolInfo;

		public ActivityRegressRoleSubView _003C_003E4__this;

		private GachaPoolData _003CgachaPoolData_003E5__2;

		private GachaViewInfo _003CgachaViewInfo_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressRoleSubView activityRegressRoleSubView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UUIItem item;
				UniTask val3;
				string spinePrefabResource;
				UUIItem item2;
				switch (num)
				{
				default:
				{
					_003CgachaPoolData_003E5__2 = new GachaPoolData(gachaInfo, poolInfo);
					int id = poolInfo.Id;
					Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(id);
					if (gachaViewInfo.HasValue)
					{
						_003CgachaViewInfo_003E5__3 = gachaViewInfo.Value;
						if (StringUtils.IsBlank(_003CgachaViewInfo_003E5__3.SpinePrefabResource))
						{
							if (activityRegressRoleSubView.RolePoolItemType == ERecallRolePoolItemType.Normal)
							{
								break;
							}
							if (activityRegressRoleSubView.GachaPoolItem != null)
							{
								val2 = activityRegressRoleSubView.GachaPoolItem.DestroyAsync().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateGachaPoolItem_003Ed__17>(ref val2, ref this);
									return;
								}
								goto IL_010e;
							}
							goto IL_0116;
						}
						if (activityRegressRoleSubView.GachaPoolItem != null)
						{
							val2 = activityRegressRoleSubView.GachaPoolItem.DestroyAsync().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateGachaPoolItem_003Ed__17>(ref val2, ref this);
								return;
							}
							goto IL_021a;
						}
						goto IL_0222;
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021a;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a9;
					}
					IL_0116:
					activityRegressRoleSubView.GachaPoolItem = null;
					activityRegressRoleSubView.GachaPoolItem = new UpRoleGachaPoolItem(GachaDefine.EGachaViewType.RoleUp);
					item = activityRegressRoleSubView.GetItem(4);
					val3 = activityRegressRoleSubView.GachaPoolItem.CreateThenShowByResourceIdAsync("UiItem_LuckdrawPixF", item);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateGachaPoolItem_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_019a;
					IL_02a9:
					val.GetResult();
					activityRegressRoleSubView.GachaPoolItem.GetRootItem().SetAnchorOffsetX(activityRegressRoleSubView.PoolItemAnchorOffsetX);
					activityRegressRoleSubView.RolePoolItemType = ERecallRolePoolItemType.Spine;
					break;
					IL_019a:
					val.GetResult();
					activityRegressRoleSubView.RolePoolItemType = ERecallRolePoolItemType.Normal;
					break;
					IL_021a:
					val2.GetResult();
					goto IL_0222;
					IL_0222:
					activityRegressRoleSubView.GachaPoolItem = new SpineRoleGachaPoolItem(GachaDefine.EGachaViewType.RoleUp);
					spinePrefabResource = _003CgachaViewInfo_003E5__3.SpinePrefabResource;
					item2 = activityRegressRoleSubView.GetItem(8);
					val3 = activityRegressRoleSubView.GachaPoolItem.CreateThenShowByResourceIdAsync(spinePrefabResource, item2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateGachaPoolItem_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_02a9;
					IL_010e:
					val2.GetResult();
					goto IL_0116;
				}
				if (activityRegressRoleSubView.GachaPoolItem is SpineRoleGachaPoolItem spineRoleGachaPoolItem)
				{
					spineRoleGachaPoolItem.SetDescUiActive(bActive: false);
				}
				else if (activityRegressRoleSubView.GachaPoolItem is UpRoleGachaPoolItem upRoleGachaPoolItem)
				{
					upRoleGachaPoolItem.SetDescUiActive(bActive: false);
				}
				activityRegressRoleSubView.GachaPoolItem.Update(_003CgachaPoolData_003E5__2);
				if (activityRegressRoleSubView.GachaPoolItem is SpineRoleGachaPoolItem spineRoleGachaPoolItem2)
				{
					spineRoleGachaPoolItem2.PlayStartSeq();
				}
				else if (activityRegressRoleSubView.GachaPoolItem is UpRoleGachaPoolItem upRoleGachaPoolItem2)
				{
					upRoleGachaPoolItem2.PlayStartSeq();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgachaPoolData_003E5__2 = null;
				_003CgachaViewInfo_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgachaPoolData_003E5__2 = null;
			_003CgachaViewInfo_003E5__3 = default;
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

	private ActivityRoleDescribeComponent? RoleDescPanel;

	private ActivityRegressTabGroupPanel? ActivityRecallTabGroupPanel;

	private ActivityRegressRoleActivityInfoPanel? ActivityRecallRoleActivityInfoPanel;

	private List<ActivityRegressTabSwitchItemCommonData>? TabCommonDataList;

	private EActivityRegressEntranceType? EntryType;

	private Nullable Config;

	private GachaPoolItem? GachaPoolItem;

	private ERecallRolePoolItemType? RolePoolItemType;

	private float PoolItemAnchorOffsetX;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = ActivityRegressMainViewComponentsInfo.Value;
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnPnlBtnClick)) };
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

	protected override void OnStart()
	{
		base.OnStart();
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(0);
		UUIItem item = GetItem(5);
		ActivityRecallTabGroupPanel = new ActivityRegressTabGroupPanel(horizontalLayout, item, TabCallBack);
		ActivityRecallTabGroupPanel.Init();
		GetItem(3).SetUIActive(true);
	}

	protected override void OnBeforeDestroy()
	{
		ActivityRecallTabGroupPanel.Destroy();
		ActivityRecallTabGroupPanel = null;
	}

	protected override void OnUpdate(int subTabIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		List<Nullable> sortedOpenRegressBaseConfigList = ActivityRegressConfig.Instance.GetSortedOpenRegressBaseConfigList();
		TabCommonDataList = new List<ActivityRegressTabSwitchItemCommonData>();
		foreach (Nullable item2 in sortedOpenRegressBaseConfigList)
		{
			ActivityRegressModel instance = ActivityRegressModel.Instance;
			RegressBase value = item2.Value;
			Nullable roleConfigByGachaId = instance.GetRoleConfigByGachaId(value.GachaId);
			ActivityRegressTabSwitchItemCommonData activityRegressTabSwitchItemCommonData = new ActivityRegressTabSwitchItemCommonData
			{
				RecallEntryType = EntryType,
				Config = item2
			};
			object obj;
			if (!roleConfigByGachaId.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfigByGachaId.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			activityRegressTabSwitchItemCommonData.Title = (string)obj;
			ActivityRegressTabSwitchItemCommonData item = activityRegressTabSwitchItemCommonData;
			TabCommonDataList.Add(item);
		}
		GetItem(7).SetUIActive(TabCommonDataList.Count > 1);
		ActivityRecallTabGroupPanel.RefreshByData(TabCommonDataList, subTabIndex);
	}

	private void TabCallBack(int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressTabSwitchItemCommonData activityRegressTabSwitchItemCommonData = TabCommonDataList[index];
		RegressBase value = activityRegressTabSwitchItemCommonData.Config.Value;
		ActivityRecallRoleActivityInfoPanel.RefreshData(value);
		ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(value.GachaId);
		if (gachaInfo != null)
		{
			int usePoolId = gachaInfo.UsePoolId;
			ProtoGachaPoolInfo protoGachaPoolInfo = ((usePoolId > 0) ? gachaInfo.GetPoolInfo(usePoolId) : gachaInfo.GetFirstValidPool());
			if (protoGachaPoolInfo != null)
			{
				UpdateGachaPoolItem(gachaInfo, protoGachaPoolInfo);
				Config = activityRegressTabSwitchItemCommonData.Config;
				int gachaRoleId = ActivityRegressModel.Instance.GetGachaRoleId(value.GachaId);
				RoleDescPanel.Update(gachaRoleId);
				SequencePlayer.PlaySequence("Start");
			}
		}
	}

	public override void OnParentShow()
	{
		base.OnParentShow();
		if (GachaPoolItem is SpineRoleGachaPoolItem spineRoleGachaPoolItem)
		{
			spineRoleGachaPoolItem.PlayStartSeq();
		}
		else if (GachaPoolItem is UpRoleGachaPoolItem upRoleGachaPoolItem)
		{
			upRoleGachaPoolItem.PlayStartSeq();
		}
	}

	private void OnPnlBtnClick()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressModel instance = ActivityRegressModel.Instance;
		RegressBase value = Config.Value;
		int gachaTrialRoleId = instance.GetGachaTrialRoleId(value.GachaId);
		RoleController instance2 = RoleController.Instance;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = gachaTrialRoleId;
		instance2.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
	}

	[AsyncStateMachine(typeof(_003CUpdateGachaPoolItem_003Ed__17))]
	private UniTask UpdateGachaPoolItem(ProtoGachaInfo gachaInfo, ProtoGachaPoolInfo poolInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateGachaPoolItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaInfo = gachaInfo;
		obj.poolInfo = poolInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateGachaPoolItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
