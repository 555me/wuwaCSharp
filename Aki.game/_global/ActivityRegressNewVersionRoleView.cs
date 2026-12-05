using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressNewVersionRoleView : ActivityRegressMainSubViewBase
{
	private class EComponents
	{
		public const int LeftTimeText = 0;

		public const int RoleInfoItem = 1;

		public const int PoolListScrollView = 2;

		public const int LeftBtn = 3;

		public const int RightBtn = 4;

		public const int UrlBtn = 5;

		public const int JumpToBtn = 6;

		public const int BgTexture = 7;

		public const int RoleSpineItem = 8;

		public const int TitleText = 9;

		public const int SubTitleText = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleCommonItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionRoleView _003C_003E4__this;

		private NewPlayerSupportRoleCommonItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionRoleView activityRegressNewVersionRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (activityRegressNewVersionRoleView.RoleCommonItem != null)
					{
						goto IL_00aa;
					}
					_003Citem_003E5__2 = new NewPlayerSupportRoleCommonItem();
					UUIItem item = activityRegressNewVersionRoleView.GetItem(8);
					UniTask val = _003Citem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_BaseGachaPool", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleCommonItem_003Ed__18>(ref val2, ref this);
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
				activityRegressNewVersionRoleView.RoleCommonItem = _003Citem_003E5__2;
				_003Citem_003E5__2 = null;
				goto IL_00aa;
				IL_00aa:
				activityRegressNewVersionRoleView.CurRoleItem = activityRegressNewVersionRoleView.RoleCommonItem;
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
	private struct _003CInitRoleSpineItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionRoleView _003C_003E4__this;

		public int roleId;

		public string resourceId;

		private NewPlayerSupportRoleSpineItem _003CroleSpineItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionRoleView activityRegressNewVersionRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (activityRegressNewVersionRoleView.RoleSpineItemMap.TryGetValue(roleId, out _003CroleSpineItem_003E5__2))
					{
						goto IL_00c3;
					}
					_003CroleSpineItem_003E5__2 = new NewPlayerSupportRoleSpineItem();
					UUIItem item = activityRegressNewVersionRoleView.GetItem(8);
					UniTask val = _003CroleSpineItem_003E5__2.CreateThenShowByResourceIdAsync(resourceId, item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleSpineItem_003Ed__17>(ref val2, ref this);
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
				activityRegressNewVersionRoleView.RoleSpineItemMap[roleId] = _003CroleSpineItem_003E5__2;
				goto IL_00c3;
				IL_00c3:
				activityRegressNewVersionRoleView.CurRoleItem = _003CroleSpineItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleSpineItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleSpineItem_003E5__2 = null;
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

		public ActivityRegressNewVersionRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionRoleView activityRegressNewVersionRoleView = _003C_003E4__this;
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
						goto IL_00f0;
					}
					activityRegressNewVersionRoleView.RoleDescribeComponent = new RoleDescribeComponent();
					UUIItem item = activityRegressNewVersionRoleView.GetItem(1);
					val2 = activityRegressNewVersionRoleView.RoleDescribeComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				val2 = GachaController.Instance.GachaInfoRequestAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_00f0;
				IL_00f0:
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
	private struct _003CRefreshRoleItemAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string resourceId;

		public ActivityRegressNewVersionRoleView _003C_003E4__this;

		public int roleId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionRoleView activityRegressNewVersionRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (StringUtils.IsBlank(resourceId))
						{
							val = activityRegressNewVersionRoleView.InitRoleCommonItem();
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleItemAsync_003Ed__16>(ref val2, ref this);
								return;
							}
							goto IL_007c;
						}
						val = activityRegressNewVersionRoleView.InitRoleSpineItem(resourceId, roleId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleItemAsync_003Ed__16>(ref val2, ref this);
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
					goto IL_00ef;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_007c;
				IL_007c:
				val2.GetResult();
				goto IL_00ef;
				IL_00ef:
				Dictionary<int, NewPlayerSupportRoleSpineItem>.Enumerator enumerator = activityRegressNewVersionRoleView.RoleSpineItemMap.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, NewPlayerSupportRoleSpineItem> current = enumerator.Current;
						current.Value.SetUiActive(current.Key == roleId);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				activityRegressNewVersionRoleView.CurRoleItem?.UpdateByRoleId(roleId);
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

	private const int POOL_ITEM_PADDING = 15;

	private GenericScrollViewNew<PoolScrollItem, ProtoGachaPoolInfo>? PoolScrollView;

	private RoleDescribeComponent? RoleDescribeComponent;

	private ProtoGachaPoolInfo? CurrentSelectPoolInfo;

	private List<ProtoGachaPoolInfo> PoolInfoList = new List<ProtoGachaPoolInfo>();

	private UUIExtendToggle? CurrentSelectToggle;

	private readonly Dictionary<int, NewPlayerSupportRoleSpineItem> RoleSpineItemMap = new Dictionary<int, NewPlayerSupportRoleSpineItem>();

	private NewPlayerSupportRoleBaseItem? CurRoleItem;

	private NewPlayerSupportRoleCommonItem? RoleCommonItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickUrlBtn)),
			(6, new Action(OnClickJumpBtn)),
			(3, new Action(OnClickLeftBtn)),
			(4, new Action(OnClickRightBtn))
		};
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
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		PoolScrollView = new GenericScrollViewNew<PoolScrollItem, ProtoGachaPoolInfo>(GetScrollViewWithScrollbar(2), OnInitItem);
		PoolInfoList = ActivityRegressModel.Instance.GetGachaPoolUpPool();
		PoolScrollView.RefreshByData(PoolInfoList, () =>
		{
			PoolScrollView?.GetScrollItemByIndex(0)?.SelectedToggle();
		});
		UUIItem val = PoolScrollView.ContentItem.Value.Get();
		float width = val.Width;
		USceneComponent childComponent = ((USceneComponent)val).GetChildComponent(0);
		if (childComponent != null)
		{
			UActorComponent componentByClass = ((UActorComponent)childComponent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			float num = ((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).GetWidth() + 15f;
			if (width <= num * (float)PoolInfoList.Count)
			{
				val.SetAnchorAlign((UIAnchorHorizontalAlign)1, (UIAnchorVerticalAlign)2);
				val.SetWidth(num * (float)PoolInfoList.Count);
			}
		}
	}

	private PoolScrollItem OnInitItem()
	{
		return new PoolScrollItem
		{
			OnClickToggleCallBack = OnClickPoolItemToggle
		};
	}

	private void OnClickPoolItemToggle(ProtoGachaPoolInfo? poolInfo, UUIExtendToggle toggle)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (poolInfo != null && CurrentSelectPoolInfo != poolInfo)
		{
			CurrentSelectPoolInfo = poolInfo;
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle != null)
			{
				currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectToggle = toggle;
			RefreshView();
		}
	}

	private void RefreshView()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectPoolInfo == null)
		{
			return;
		}
		RoleDescribeComponent?.Update(CurrentSelectPoolInfo.PreviewIdList[0]);
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(CurrentSelectPoolInfo.Id);
		if (!gachaViewInfo.HasValue)
		{
			return;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		SetTextureByPath(value.UnderBgTexturePath, GetTexture(7));
		int uiType = CurrentSelectPoolInfo.UiType;
		if (uiType == 0)
		{
			return;
		}
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig(uiType);
		if (!gachaViewTypeConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(10);
		GachaViewTypeInfo value2 = gachaViewTypeConfig.Value;
		instance.SetLocalTextNew(text, value2.TypeText);
		GetText(9).SetText(CurrentSelectPoolInfo.Title, true);
		Nullable gachaPoolConfig = GachaConfig.Instance.GetGachaPoolConfig(CurrentSelectPoolInfo.Id);
		if (!gachaPoolConfig.HasValue)
		{
			return;
		}
		GachaModel instance2 = GachaModel.Instance;
		GachaPool value3 = gachaPoolConfig.Value;
		ProtoGachaInfo gachaInfo = instance2.GetGachaInfo(value3.GachaId);
		if (gachaInfo == null)
		{
			CloseView();
			return;
		}
		double poolEndTimeByPoolInfo = gachaInfo.GetPoolEndTimeByPoolInfo(CurrentSelectPoolInfo);
		if (poolEndTimeByPoolInfo != 0.0)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			double remainTime = poolEndTimeByPoolInfo - serverTime;
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(remainTime);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_GachaRemainingTime_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
			RefreshButtonUiActivity();
			RefreshRoleItemAsync(value.SpinePrefabResource, (value.TrialRoleId > 0) ? value.TrialRoleId : value.Id);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleItemAsync_003Ed__16))]
	private UniTask RefreshRoleItemAsync(string resourceId, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleItemAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleItemAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleSpineItem_003Ed__17))]
	private UniTask InitRoleSpineItem(string resourceId, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleSpineItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleSpineItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleCommonItem_003Ed__18))]
	private UniTask InitRoleCommonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleCommonItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleCommonItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshButtonUiActivity()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectPoolInfo != null)
		{
			int num = PoolInfoList.IndexOf(CurrentSelectPoolInfo);
			if (num <= 0)
			{
				((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			}
			else
			{
				((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
			}
			if (num >= PoolInfoList.Count - 1)
			{
				((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			}
			else
			{
				((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void OnClickUrlBtn()
	{
		if (CurrentSelectPoolInfo != null)
		{
			ActivityRegressController.OpenGameIntroductionByRoleId(CurrentSelectPoolInfo.PreviewIdList[0]);
		}
	}

	private void OnClickJumpBtn()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectPoolInfo == null)
		{
			return;
		}
		Nullable gachaPoolConfig = GachaConfig.Instance.GetGachaPoolConfig(CurrentSelectPoolInfo.Id);
		if (gachaPoolConfig.HasValue)
		{
			GachaModel instance = GachaModel.Instance;
			GachaPool value = gachaPoolConfig.Value;
			ProtoGachaInfo gachaInfo = instance.GetGachaInfo(value.GachaId);
			if (gachaInfo == null)
			{
				CloseView();
				return;
			}
			bool flag = UiManager.Instance.IsViewOpen(EUiViewName.ActivityRegressNewVersionMainView);
			UiManager.Instance.OpenView(EUiViewName.GachaMainView, gachaInfo.Id);
			UiManager.Instance.CloseView(flag ? EUiViewName.ActivityRegressNewVersionMainView : EUiViewName.ActivityRegressMainView);
			UiManager.Instance.CloseView(EUiViewName.CommonActivityView);
		}
	}

	private void CloseView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRegressMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.ActivityRegressMainView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRegressNewVersionMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.ActivityRegressNewVersionMainView);
		}
	}

	private void OnClickLeftBtn()
	{
		if (CurrentSelectPoolInfo != null)
		{
			int num = PoolInfoList.IndexOf(CurrentSelectPoolInfo);
			if (num > 0)
			{
				num--;
				(PoolScrollView?.GetScrollItemByIndex(num))?.SelectedToggle();
			}
		}
	}

	private void OnClickRightBtn()
	{
		if (CurrentSelectPoolInfo != null)
		{
			int num = PoolInfoList.IndexOf(CurrentSelectPoolInfo);
			if (num < PoolInfoList.Count - 1)
			{
				num++;
				(PoolScrollView?.GetScrollItemByIndex(num))?.SelectedToggle();
			}
		}
	}
}
