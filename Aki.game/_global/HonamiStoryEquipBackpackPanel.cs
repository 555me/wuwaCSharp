using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryEquipBackpackPanel : HonamiStoryBackpackPanelBase
{
	private enum EComponent
	{
		TeamDataItem,
		RoleEquipRoot,
		RoleEquipItem,
		SpriteGridMask,
		SpriteGridState,
		BtnMask,
		InsteadModeItem,
		BtnQuickAll,
		BtnUnload,
		PanelButton,
		PanelBg,
		TipLayout,
		QuickAllNiagara,
		Content,
		SvDefault,
		Viewport,
		PanelSaleCancel,
		SpriteEquipBgB,
		PanelSelf
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryEquipBackpackPanel _003C_003E4__this;

		public HonamiStoryPlayerBackpackData backpackData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryEquipBackpackPanel honamiStoryEquipBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryEquipBackpackPanel.BackpackData = backpackData;
					List<UniTask> list = new List<UniTask> { honamiStoryEquipBackpackPanel.InitRoleEquipItemList() };
					bool isInDungeon = HonamiStoryUtil.CheckInHonamiStoryDungeon();
					honamiStoryEquipBackpackPanel.TeamDataItem = new HonamiStoryBackpackLevelItem(isInDungeon);
					list.Add(honamiStoryEquipBackpackPanel.TeamDataItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryEquipBackpackPanel.GetItem(0)).GetOwner()));
					honamiStoryEquipBackpackPanel.InsteadValueItem = new HonamiStoryBackpackInsteadItem();
					list.Add(honamiStoryEquipBackpackPanel.InsteadValueItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryEquipBackpackPanel.GetItem(6)).GetOwner()));
					honamiStoryEquipBackpackPanel.ButtonQuickAll = new ButtonItem();
					honamiStoryEquipBackpackPanel.ButtonQuickAll.SetFunction(honamiStoryEquipBackpackPanel.OnClickQuickAll);
					list.Add(honamiStoryEquipBackpackPanel.ButtonQuickAll.CreateThenShowByActorAsync(((UActorComponent)honamiStoryEquipBackpackPanel.GetItem(7)).GetOwner()));
					honamiStoryEquipBackpackPanel.ButtonUnload = new ButtonItem();
					honamiStoryEquipBackpackPanel.ButtonUnload.SetFunction(honamiStoryEquipBackpackPanel.OnClickUnload);
					list.Add(honamiStoryEquipBackpackPanel.ButtonUnload.CreateThenShowByActorAsync(((UActorComponent)honamiStoryEquipBackpackPanel.GetItem(8)).GetOwner()));
					honamiStoryEquipBackpackPanel.RoleTipItem = new HonamiStoryRoleTipItem();
					honamiStoryEquipBackpackPanel.RoleTipItem.RegisterCloseCallback(honamiStoryEquipBackpackPanel.RecoverCallback);
					list.Add(honamiStoryEquipBackpackPanel.RoleTipItem.CreateByResourceIdAsync("PnlBackpackEquipTip", honamiStoryEquipBackpackPanel.GetItem(11)));
					honamiStoryEquipBackpackPanel.RoleTipItem.SetActive(visibility: false);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__24>(ref val2, ref this);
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
				honamiStoryEquipBackpackPanel.ContentHeight = honamiStoryEquipBackpackPanel.GetItem(13).GetHeight();
				honamiStoryEquipBackpackPanel.ButtonQuickAll.SetLocalTextNew("HonamiStory_QuickEquippedAll");
				honamiStoryEquipBackpackPanel.ButtonUnload.SetLocalTextNew("HonamiStory_QuickUnloadAll");
				honamiStoryEquipBackpackPanel.InsteadValueItem.SetVisible(isVisible: false);
				honamiStoryEquipBackpackPanel.RefreshSelfPanel();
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
	private struct _003CInitRoleEquipItem_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipData equipData;

		public HonamiStoryEquipBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryEquipBackpackPanel honamiStoryEquipBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = new HonamiStoryRoleEquipItem(equipData)
					{
						OnEnterGridCb = honamiStoryEquipBackpackPanel.OnEnterItem,
						OnExitGridCb = honamiStoryEquipBackpackPanel.OnExitItem,
						OnDownGridCb = honamiStoryEquipBackpackPanel.OnDownItem,
						OnClickedGridCb = honamiStoryEquipBackpackPanel.OnClickItem,
						OnMoreClickedCb = honamiStoryEquipBackpackPanel.OnItemMoreClicked
					};
					honamiStoryEquipBackpackPanel.RoleEquipItemList.Add(honamiStoryRoleEquipItem);
					honamiStoryRoleEquipItem.RegisterPanel(honamiStoryEquipBackpackPanel);
					UUIItem val = LguiUtil.Instance.CopyItem(honamiStoryEquipBackpackPanel.GetItem(2), (USceneComponent?)(object)honamiStoryEquipBackpackPanel.GetItem(1));
					UniTask val2 = honamiStoryRoleEquipItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleEquipItem_003Ed__26>(ref val3, ref this);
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
	private struct _003CInitRoleEquipItemList_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryEquipBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryEquipBackpackPanel honamiStoryEquipBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				honamiStoryEquipBackpackPanel.GetItem(2).SetUIActive(false);
				List<HonamiStoryRoleEquipData> roleEquipDataList = honamiStoryEquipBackpackPanel.BackpackData.GetRoleEquipDataList();
				if (roleEquipDataList.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<HonamiStoryRoleEquipData>.Enumerator enumerator = roleEquipDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryRoleEquipData current = enumerator.Current;
							list.Add(honamiStoryEquipBackpackPanel.InitRoleEquipItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleEquipItemList_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00d7;
				}
				goto end_IL_000e;
				IL_00d7:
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
	private struct _003CRefreshEquipItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryEquipBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryEquipBackpackPanel honamiStoryEquipBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = honamiStoryEquipBackpackPanel.RefreshRoleEquipItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEquipItem_003Ed__29>(ref val2, ref this);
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
	private struct _003CRefreshRoleEquipItemList_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryEquipBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryEquipBackpackPanel honamiStoryEquipBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<HonamiStoryRoleEquipData> roleEquipDataList = honamiStoryEquipBackpackPanel.BackpackData.GetRoleEquipDataList();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < roleEquipDataList.Count; i++)
					{
						list.Add(honamiStoryEquipBackpackPanel.RoleEquipItemList[i].RefreshUiAsync(roleEquipDataList[i]));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleEquipItemList_003Ed__31>(ref val2, ref this);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	protected HonamiStoryBackpackLevelItem? TeamDataItem;

	private HonamiStoryPlayerBackpackData BackpackData;

	private readonly List<HonamiStoryRoleEquipItem> RoleEquipItemList = new List<HonamiStoryRoleEquipItem>();

	private HonamiStoryRoleEquipItem? CurSelectRoleEquipItem;

	private HonamiStoryGridItemBase? HoverItem;

	protected HonamiStoryBackpackInsteadItem? InsteadValueItem;

	private HonamiStoryRoleTipItem? RoleTipItem;

	private ButtonItem? ButtonQuickAll;

	private ButtonItem? ButtonUnload;

	private double LastClickTime;

	public float ViewPanelHeight;

	protected float SelfHeight;

	protected float SelfOldHeight;

	protected float ContentHeight;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUINiagara)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIScrollViewWithScrollbarComponent)),
			(18, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(3)).SetUIActive(true);
		((UUIItem)GetSprite(4)).SetUIActive(true);
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		RefreshNeedQuickAll();
		AddEventListener();
	}

	protected override void OnAfterShow()
	{
		((UUIItem)GetSprite(3)).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		CurSelectRoleEquipItem = null;
		TeamDataItem = null;
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnHonamiStoryPowerLevelUpdate, OnPowerLevelChange);
		EventSystem.Instance.Add(EEventName.OnHonamiStoryRoleEquipChanged, (Action)OnHonamiStoryRoleEquipChanged);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnCurrencyRefresh);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnCurrencyRefresh);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Remove<int, int>(EEventName.OnHonamiStoryPowerLevelUpdate, OnPowerLevelChange);
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryRoleEquipChanged, (Action)OnHonamiStoryRoleEquipChanged);
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnCurrencyRefresh);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnCurrencyRefresh);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__24))]
	public UniTask Init(HonamiStoryPlayerBackpackData backpackData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.backpackData = backpackData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleEquipItemList_003Ed__25))]
	private UniTask InitRoleEquipItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleEquipItemList_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleEquipItemList_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleEquipItem_003Ed__26))]
	private UniTask InitRoleEquipItem(HonamiStoryRoleEquipData equipData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleEquipItem_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.equipData = equipData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleEquipItem_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMask(HonamiStoryGridItemBase? item)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			((UUIItem)GetSprite(3)).SetUIActive(false);
			return;
		}
		UUISprite? sprite = GetSprite(3);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetWidth(item.GetRootItem().GetWidth());
		((UUIItem)sprite).SetHeight(item.GetRootItem().GetHeight());
		FVector val = ((USceneComponent)item.GetRootItem()).K2_GetComponentLocation();
		((UUIItem)sprite).SetUIWorldLocation(ref val);
	}

	private void RefreshHoverInfo(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(4);
		if (item == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		HonamiStoryItemDataBase operateData = operateAgent.OperateData;
		if (operateData == item.GetData() || operateData == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		bool flag = CheckCanEquipItem(item, operateData);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetWidth(item.GetRootItem().GetWidth());
		((UUIItem)sprite).SetHeight(item.GetRootItem().GetHeight());
		FVector val = ((USceneComponent)item.GetRootItem()).K2_GetComponentLocation();
		((UUIItem)sprite).SetUIWorldLocation(ref val);
		bool flag2 = flag;
		Nullable val2 = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag2, ref val2);
	}

	[AsyncStateMachine(typeof(_003CRefreshEquipItem_003Ed__29))]
	public UniTask RefreshEquipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEquipItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEquipItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRoleTipItem()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (RoleTipItem != null && CurSelectRoleEquipItem != null)
		{
			RoleTipItem.Refresh(CurSelectRoleEquipItem.GetRoleEquipData());
			float stretchBottom = RootItem.GetStretchBottom();
			float height = RootItem.GetHeight();
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetHeight(height + stretchBottom);
			}
			float num = height + stretchBottom - ((ULGUIBehaviour)GetScrollViewWithScrollbar(14)).RootUIComp.Get().GetStretchTop();
			float height2 = GetItem(2).GetHeight();
			float anchorOffsetY = GetItem(11).GetAnchorOffsetY();
			float stretchBottom2 = ((ULGUIBehaviour)GetScrollViewWithScrollbar(14)).RootUIComp.Get().GetStretchBottom();
			RoleTipItem.GetRootItem().SetHeight(num - height2 - Math.Abs(anchorOffsetY) * 2f - stretchBottom2);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleEquipItemList_003Ed__31))]
	private UniTask RefreshRoleEquipItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleEquipItemList_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleEquipItemList_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override int GetBackpackType()
	{
		return (int)BackpackData.GetBackpackType();
	}

	public override bool OnDragBegin(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item);
		return base.OnDragBegin(eventData, item);
	}

	public override bool OnDrag(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item);
		return base.OnDrag(eventData, item);
	}

	public override void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(null);
		base.OnDragEnd(eventData, item);
	}

	public override void OnHover(ULGUIPointerEventData eventData, HonamiStoryInteractOperateAgent operateAgent)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (HoverItem != equipItemByEventData)
		{
			HoverItem = equipItemByEventData;
			RefreshHoverInfo(equipItemByEventData, operateAgent);
			OnCheckAttrItem(equipItemByEventData, operateAgent);
		}
	}

	public override void OnHoverEnd()
	{
		HoverItem = null;
		RefreshHoverInfo(null, null);
		OnCheckAttrItem(null, null);
	}

	private HonamiStoryEquipGridItem? GetEquipItemByEventData(ULGUIPointerEventData eventData)
	{
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			if (roleEquipItem.GetRootItem().IsUIActiveSelf() && HonamiStoryUtil.CheckEventDataInItemViewport(eventData, roleEquipItem.GetRootItem(), needOffset: true))
			{
				return roleEquipItem.GetEquipItemByEventData(eventData);
			}
		}
		return null;
	}

	public override bool CheckDragItemInViewport(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = GetRootItem().GetUIWorldPosition();
		float num = uIWorldPosition.X - GetRootItem().GetWidth() / 2f;
		float num2 = num + GetRootItem().GetWidth();
		float num3 = uIWorldPosition.Z - GetRootItem().GetHeight() / 2f;
		float num4 = num3 + GetRootItem().GetHeight();
		if (offsetVector.X < num || offsetVector.X > num2 || offsetVector.Z < num3 || offsetVector.Z > num4)
		{
			return false;
		}
		return true;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase itemData)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null || equipItemByEventData.GetData() == itemData)
		{
			return null;
		}
		if (!CheckCanEquipItem(equipItemByEventData, itemData))
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemData, equipItemByEventData.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
		HonamiStoryItemDataBase data = equipItemByEventData.GetData();
		if (data != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo2 = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(data, itemData.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo2);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateData == null)
		{
			return null;
		}
		if (exchangeItemSet.Count > 1)
		{
			return null;
		}
		HonamiStoryItemDataBase honamiStoryItemDataBase = null;
		using (HashSet<HonamiStoryItemDataBase>.Enumerator enumerator = exchangeItemSet.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				honamiStoryItemDataBase = enumerator.Current;
			}
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(operateData);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		if (honamiStoryItemDataBase != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(honamiStoryItemDataBase, operateData.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateData == null)
		{
			return null;
		}
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null)
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(operateData, equipItemByEventData.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		foreach (HonamiStoryItemDataBase item in exchangeItemSet)
		{
			if (item != null)
			{
				HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item);
				val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
			}
		}
		return val;
	}

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSet(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItemData)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null)
		{
			return null;
		}
		if (!CheckCanEquipItem(equipItemByEventData, operateItemData))
		{
			return null;
		}
		HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
		HonamiStoryItemDataBase data = equipItemByEventData.GetData();
		if (data == null)
		{
			return hashSet;
		}
		hashSet.Add(data);
		return hashSet;
	}

	public override void OnBackpackLogicStateChange(EHonamiStoryBackpackLogicState state)
	{
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			SetPanelAlpha(state);
			RefreshBottomPanel(state);
			RoleTipItem?.RefreshItemTipsOpen();
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
				{
					roleEquipItem.RefreshState(state);
				}
				break;
			}
		case EHonamiStoryBackpackLogicState.Sell:
			SetPanelAlpha(state);
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			RoleTipItem?.RefreshItemTipsOpen();
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem2 in RoleEquipItemList)
				{
					roleEquipItem2.RefreshState(state);
				}
				break;
			}
		case EHonamiStoryBackpackLogicState.Dragging:
		case EHonamiStoryBackpackLogicState.DraggingPlugins:
			SetPanelAlpha(state);
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem3 in RoleEquipItemList)
				{
					roleEquipItem3.RefreshState(state);
				}
				break;
			}
		case EHonamiStoryBackpackLogicState.Instead:
			SetPanelAlpha(state);
			RefreshBottomPanel(state);
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem4 in RoleEquipItemList)
				{
					roleEquipItem4.RefreshState(state);
				}
				break;
			}
		}
	}

	public void RefreshUnlockSlot()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshEquipItem();
	}

	private bool CheckCanEquipItem(HonamiStoryEquipGridItem equipItem, HonamiStoryItemDataBase itemData)
	{
		if (itemData.GetItemType() == EHonamiStoryItemType.Plugin)
		{
			return equipItem.GetIsUnlock();
		}
		return false;
	}

	public void RefreshNeedQuickAll()
	{
		bool flag = ((UUIItem)GetUiNiagara(12)).IsUIActiveSelf();
		bool flag2 = HonamiStoryModel.Instance.QuickAllCheck();
		if (flag2 != flag)
		{
			if (flag2)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Tips_Rect");
				return;
			}
			LevelSequencePlayer.StopSequenceByKey("Tips_Rect");
			((UUIItem)GetUiNiagara(12)).SetUIActive(false);
		}
		else if (!flag2)
		{
			LevelSequencePlayer.StopSequenceByKey("Tips_Rect");
			((UUIItem)GetUiNiagara(12)).SetUIActive(false);
		}
	}

	private void OnHonamiStoryBackpackUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (updateContext.BackPackConfigId != BackpackData.BackpackId)
		{
			return;
		}
		UniTaskExtensions.ContinueWith(RefreshEquipItem(), (Action)(() =>
		{
			foreach (HonamiStoryGridItemBase updateContextEffectGridItem in GetUpdateContextEffectGridItems(updateContext))
			{
				updateContextEffectGridItem.PlayPosChangeSweepAnimation();
			}
			if (Info.Instance.IsInGamepad())
			{
				HonamiStoryModel.Instance.GetGamepadLogic().Reset();
			}
		}));
		RefreshRoleTipItem();
	}

	private void OnHonamiStoryRoleEquipChanged()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshEquipItem();
		RefreshRoleTipItem();
	}

	public override List<HonamiStoryGridItemBase> GetUpdateContextEffectGridItems(HonamiStoryBagUpdateContext updateContext)
	{
		List<HonamiStoryGridItemBase> list = new List<HonamiStoryGridItemBase>();
		foreach (HonamiStoryBagUpdateInfo item in updateContext.HonamiStoryBagUpdateInfo)
		{
			HonamiStoryItemDataBase itemData = HonamiStoryModel.Instance.GetItemData(item.ItemIncrId);
			if (itemData != null && (item.Type == 0 || item.Type == 1))
			{
				int position = itemData.GetPosition();
				HonamiStoryEquipGridItem equipGridItemByPosition = GetEquipGridItemByPosition(position);
				if (equipGridItemByPosition != null)
				{
					list.Add(equipGridItemByPosition);
				}
			}
		}
		return list;
	}

	private HonamiStoryEquipGridItem? GetEquipGridItemByPosition(int position)
	{
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			foreach (HonamiStoryEquipGridItem pluginItem in roleEquipItem.GetPluginItemList())
			{
				if (pluginItem.GetPosition() == position)
				{
					return pluginItem;
				}
			}
		}
		return null;
	}

	private void OnPowerLevelChange(int oldValue, int newValue)
	{
		RefreshNeedQuickAll();
		TeamDataItem.RefreshPowerLevel(oldValue != newValue, oldValue < newValue, oldValue, newValue);
	}

	public override void RefreshSingleItem(HonamiStoryItemDataBase itemData)
	{
		int position = itemData.GetPosition();
		HonamiStoryRoleEquipData roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(position);
		int honamiStoryPluginIndex = roleItemDataByPosition.GetHonamiStoryPluginIndex(position);
		HonamiStoryEquipGridItem honamiStoryEquipGridItem = RoleEquipItemList[roleItemDataByPosition.GetPosition()].GetPluginItemList()[honamiStoryPluginIndex];
		honamiStoryEquipGridItem.Refresh(honamiStoryEquipGridItem.GetData(), -1);
	}

	protected void SetPanelAlpha(EHonamiStoryBackpackLogicState state)
	{
		bool flag = state == EHonamiStoryBackpackLogicState.Normal;
		bool flag2 = state == EHonamiStoryBackpackLogicState.Dragging || state == EHonamiStoryBackpackLogicState.DraggingPlugins;
		ButtonQuickAll?.SetEnableClick(flag);
		ButtonUnload?.SetEnableClick(flag);
		TeamDataItem?.SetIsEnable(flag | flag2);
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			roleEquipItem.SetEnableState(state);
		}
		float alpha = ((state == EHonamiStoryBackpackLogicState.Normal || state == EHonamiStoryBackpackLogicState.Instead) ? 1f : 0.4f);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetAlpha((flag | flag2) ? 1f : 0.4f);
		}
	}

	protected void RefreshBottomPanel(EHonamiStoryBackpackLogicState state)
	{
		bool flag = CurSelectRoleEquipItem != null;
		bool flag2 = state == EHonamiStoryBackpackLogicState.Normal;
		InsteadValueItem?.SetVisible(state == EHonamiStoryBackpackLogicState.Instead);
		ButtonQuickAll?.SetUiActive(flag2 && !flag);
		ButtonUnload?.SetUiActive(flag2 && !flag);
	}

	private void OnClickQuickAll(int _)
	{
		double now = Time.Instance.Now;
		if (!(now - LastClickTime < 300.0))
		{
			LastClickTime = now;
			HonamiStoryModel.Instance.ApplyQuickAll();
		}
	}

	private void OnClickUnload(int _)
	{
		double now = Time.Instance.Now;
		if (!(now - LastClickTime < 300.0))
		{
			LastClickTime = now;
			if (HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Normal)
			{
				HonamiStoryModel.Instance.QuickUnloadAllSlot();
			}
		}
	}

	protected void RefreshSelfPanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		float height = GetItem(2).GetHeight();
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
		float spacing = ((UUIVerticalLayout)((componentByClass is UUIVerticalLayout) ? componentByClass : null)).GetSpacing();
		int count = RoleEquipItemList.Count;
		float num = (float)count * height + Math.Max(0f, spacing * (float)(count - 1));
		float num2 = Math.Abs(GetItem(11).GetAnchorOffsetY());
		ContentHeight = num + num2 * 2f;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetHeight(ContentHeight);
		}
		float num3 = ((ULGUIBehaviour)GetScrollViewWithScrollbar(14)).RootUIComp.Get().GetHeight() - ContentHeight;
		SelfOldHeight = RootItem.GetHeight();
		SelfHeight = SelfOldHeight - num3;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetHeight(SelfHeight);
		}
	}

	private void CloseRoleTipItem()
	{
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			roleEquipItem.SetActive(visibility: true);
		}
		RoleTipItem?.ShowTips(isShow: false);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetHeight(SelfHeight);
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetHeight(ContentHeight);
		}
		CurSelectRoleEquipItem?.SetRoleTipOpenState(isOpen: false);
		CurSelectRoleEquipItem = null;
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		RefreshBottomPanel(backpackLogicState);
	}

	private void RecoverCallback()
	{
		CloseRoleTipItem();
	}

	private void OnItemMoreClicked(HonamiStoryRoleEquipItem item)
	{
		if (CurSelectRoleEquipItem == item)
		{
			CloseRoleTipItem();
			return;
		}
		CurSelectRoleEquipItem = item;
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			roleEquipItem.SetActive(roleEquipItem == item);
		}
		EHonamiStoryBackpackLogicState logicState = HonamiStoryModel.Instance.GetBackpackLogic().GetLogicState();
		RefreshBottomPanel(logicState);
		RefreshRoleTipItem();
	}

	public override List<HonamiStoryGridItemBase> GetCurrentGridListGamepad()
	{
		List<HonamiStoryGridItemBase> list = new List<HonamiStoryGridItemBase>();
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			foreach (HonamiStoryEquipGridItem pluginItem in roleEquipItem.GetPluginItemList())
			{
				list.Add(pluginItem);
			}
		}
		return list;
	}

	public override void OnHoverGamepad(HonamiStoryGridItemBase targetItem, int position, HonamiStoryInteractOperateAgent operateAgent)
	{
		HonamiStoryEquipGridItem honamiStoryEquipGridItem = targetItem as HonamiStoryEquipGridItem;
		if (HoverItem != honamiStoryEquipGridItem)
		{
			HoverItem = honamiStoryEquipGridItem;
			RefreshHoverInfo(honamiStoryEquipGridItem, operateAgent);
			OnCheckAttrItem(honamiStoryEquipGridItem, operateAgent);
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
			{
				honamiStoryBackpackView.ShowTipsHotKeyOnly(targetItem);
			}
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
			{
				honamiStoryPickUpBackpackView.ShowTipsHotKeyOnly(targetItem);
			}
		}
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase itemData)
	{
		if (!(gridItem is HonamiStoryEquipGridItem honamiStoryEquipGridItem) || honamiStoryEquipGridItem.GetData() == itemData)
		{
			return null;
		}
		if (!CheckCanEquipItem(honamiStoryEquipGridItem, itemData))
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemData, honamiStoryEquipGridItem.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
		HonamiStoryItemDataBase data = honamiStoryEquipGridItem.GetData();
		if (data != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo2 = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(data, itemData.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo2);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateItem == null)
		{
			return null;
		}
		if (exchangeItemSet.Count > 1)
		{
			return null;
		}
		HonamiStoryItemDataBase honamiStoryItemDataBase = null;
		using (HashSet<HonamiStoryItemDataBase>.Enumerator enumerator = exchangeItemSet.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				honamiStoryItemDataBase = enumerator.Current;
			}
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(operateItem);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		if (honamiStoryItemDataBase != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(honamiStoryItemDataBase, operateItem.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateItem == null)
		{
			return null;
		}
		if (!(gridItem is HonamiStoryEquipGridItem honamiStoryEquipGridItem))
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(operateItem, honamiStoryEquipGridItem.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		foreach (HonamiStoryItemDataBase item in exchangeItemSet)
		{
			if (item != null)
			{
				HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item);
				val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
			}
		}
		return val;
	}

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSetGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem)
	{
		if (!(gridItem is HonamiStoryEquipGridItem honamiStoryEquipGridItem))
		{
			return null;
		}
		if (!CheckCanEquipItem(honamiStoryEquipGridItem, operateItem))
		{
			return null;
		}
		HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
		HonamiStoryItemDataBase data = honamiStoryEquipGridItem.GetData();
		if (data == null)
		{
			return hashSet;
		}
		hashSet.Add(data);
		return hashSet;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		switch (text)
		{
		case "RolePanel":
		{
			UUIItem guideUiItem = GetGuideUiItem("3");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		case "Equips":
		{
			UUIItem val = RoleEquipItemList[0]?.GetGuideUiItem("0");
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "AddBtn":
			return RoleEquipItemList[0]?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "Plugin":
			foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
			{
				int id = int.Parse(configParams[1]);
				(UUIItem, UUIItem)? tuple = roleEquipItem.GuideFindPluginItemWithId(id);
				if (tuple.HasValue)
				{
					return new UUIItem[2]
					{
						tuple.Value.Item1,
						tuple.Value.Item2
					};
				}
			}
			break;
		}
		switch (text)
		{
		case "UpdateBtn":
		{
			UUIItem guideUiItem2 = GetGuideUiItem("5");
			if (guideUiItem2 == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem2, guideUiItem2 };
		}
		case "Capybara":
		{
			int index = int.Parse(configParams[1]);
			UUIItem val2 = RoleEquipItemList[index]?.GetGuideUiItem("1");
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "SuitDesc":
			return RoleTipItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}

	private void OnCurrencyRefresh(IReadOnlyList<int> _)
	{
		OnCurrencyRefresh(new List<IProto_NormalItem>());
	}

	private void OnCurrencyRefresh(IReadOnlyList<IProto_NormalItem> _)
	{
		TeamDataItem?.CheckCanUpgrade();
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			foreach (HonamiStoryEquipGridItem pluginItem in roleEquipItem.GetPluginItemList())
			{
				pluginItem.RefreshLockState();
			}
		}
	}
}
