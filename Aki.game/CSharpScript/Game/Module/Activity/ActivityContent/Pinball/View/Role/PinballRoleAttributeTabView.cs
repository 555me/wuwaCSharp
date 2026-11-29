using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleAttributeTabView : UiTabViewBase, IPinballRoleTabViewRoleChange, IPinballRoleTabViewRefresh
{
	private enum EComponent
	{
		BdTexture,
		NameText,
		LevelText,
		AttrTabItem,
		SkillTabItem,
		AttrRootItem,
		AttrItemLayout,
		AttrTemplateItem,
		AttrDetailButton,
		RoleClassLayout,
		RoleClassTemplateItem,
		SkillDetailScrollView,
		SkillDetailTemplateItem,
		SingleLevelUpRootItem,
		MultipleLevelUpRootItem,
		SingleLevelUpItem,
		MultipleLevelUpItem,
		MaxLevelItem,
		LockItem,
		LockText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLevelUpItemsAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleAttributeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleAttributeTabView pinballRoleAttributeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballRoleAttributeTabView.LevelUpButtonItem = new PinballRoleLevelUpButtonItem();
					pinballRoleAttributeTabView.SingleLevelUpButtonItem = new PinballRoleLevelUpButtonItem();
					pinballRoleAttributeTabView.MultipleLevelUpButtonItem = new PinballRoleLevelUpButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						pinballRoleAttributeTabView.LevelUpButtonItem.CreateThenShowByActorAsync(((UActorComponent)pinballRoleAttributeTabView.GetItem(13)).GetOwner()),
						pinballRoleAttributeTabView.SingleLevelUpButtonItem.CreateThenShowByActorAsync(((UActorComponent)pinballRoleAttributeTabView.GetItem(15)).GetOwner()),
						pinballRoleAttributeTabView.MultipleLevelUpButtonItem.CreateThenShowByActorAsync(((UActorComponent)pinballRoleAttributeTabView.GetItem(16)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLevelUpItemsAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003CInitTabItemsAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleAttributeTabView _003C_003E4__this;

		private PinballRoleAttributeTabItem _003CattrTabItem_003E5__2;

		private PinballRoleAttributeTabItem _003CskillTabItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleAttributeTabView pinballRoleAttributeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CattrTabItem_003E5__2 = new PinballRoleAttributeTabItem();
					_003CskillTabItem_003E5__3 = new PinballRoleAttributeTabItem();
					pinballRoleAttributeTabView.TabItems.Add(_003CattrTabItem_003E5__2);
					pinballRoleAttributeTabView.TabItems.Add(_003CskillTabItem_003E5__3);
					pinballRoleAttributeTabView.TabRootItems.Add(pinballRoleAttributeTabView.GetItem(5));
					pinballRoleAttributeTabView.TabRootItems.Add(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)pinballRoleAttributeTabView.GetScrollViewWithScrollbar(11)).RootUIComp));
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						_003CattrTabItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)pinballRoleAttributeTabView.GetItem(3)).GetOwner()),
						_003CskillTabItem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)pinballRoleAttributeTabView.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabItemsAsync_003Ed__20>(ref val2, ref this);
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
				pinballRoleAttributeTabView.SelectedTabIndex = EPinballRoleAttributeTabIndex.Attr;
				PinballRoleAttributeTabItemData pinballRoleAttributeTabItemData = new PinballRoleAttributeTabItemData
				{
					TabIndex = EPinballRoleAttributeTabIndex.Attr,
					IsSelected = true,
					OnSelectedDelegate = pinballRoleAttributeTabView.SelectTabIndex
				};
				PinballRoleAttributeTabItemData pinballRoleAttributeTabItemData2 = new PinballRoleAttributeTabItemData
				{
					TabIndex = EPinballRoleAttributeTabIndex.Skill,
					IsSelected = false,
					OnSelectedDelegate = pinballRoleAttributeTabView.SelectTabIndex
				};
				pinballRoleAttributeTabView.TabItemDataList.Add(pinballRoleAttributeTabItemData);
				pinballRoleAttributeTabView.TabItemDataList.Add(pinballRoleAttributeTabItemData2);
				_003CattrTabItem_003E5__2.Refresh(pinballRoleAttributeTabItemData);
				_003CskillTabItem_003E5__3.Refresh(pinballRoleAttributeTabItemData2);
				for (EPinballRoleAttributeTabIndex ePinballRoleAttributeTabIndex = EPinballRoleAttributeTabIndex.Attr; ePinballRoleAttributeTabIndex < EPinballRoleAttributeTabIndex.Skill; ePinballRoleAttributeTabIndex++)
				{
					pinballRoleAttributeTabView.TabRootItems[(int)ePinballRoleAttributeTabIndex].SetUIActive(ePinballRoleAttributeTabIndex == pinballRoleAttributeTabView.SelectedTabIndex);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CattrTabItem_003E5__2 = null;
				_003CskillTabItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CattrTabItem_003E5__2 = null;
			_003CskillTabItem_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleAttributeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleAttributeTabView pinballRoleAttributeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballRoleAttributeTabView.InitAttrLayout();
					pinballRoleAttributeTabView.InitSkillScroll();
					pinballRoleAttributeTabView.InitRoleClassLayout();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						pinballRoleAttributeTabView.InitTabItemsAsync(),
						pinballRoleAttributeTabView.InitLevelUpItemsAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003COnLevelUpConfirmAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int roleId;

		public int times;

		public PinballRoleAttributeTabView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleAttributeTabView pinballRoleAttributeTabView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = PinballController.Instance.PinballRoleLevelUpRequestAsync(activityId, roleId, times).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnLevelUpConfirmAsync_003Ed__43>(ref val, ref this);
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
				pinballRoleAttributeTabView.RefreshView();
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

	protected IPinballRoleAttributeTabViewProxy? Proxy;

	private EPinballRoleAttributeTabIndex SelectedTabIndex = EPinballRoleAttributeTabIndex.None;

	private readonly List<IPinballRoleAttributeTabItemData> TabItemDataList = new List<IPinballRoleAttributeTabItemData>();

	private readonly List<IPinballAttributeItemData> RoleAttributeDataList = new List<IPinballAttributeItemData>();

	private readonly List<PinballSkillDisplayConfig> RoleSkillDataList = new List<PinballSkillDisplayConfig>();

	private readonly List<IPinballRoleClassItemData> RoleClassDataList = new List<IPinballRoleClassItemData>();

	private GenericLayout<PinballAttributeItem, IPinballAttributeItemData>? AttributeLayout;

	private GenericScrollViewNew<PinballRoleSkillDetailItem, PinballSkillDisplayConfig>? SkillDetailScrollView;

	private GenericLayout<PinballRoleClassItem, IPinballRoleClassItemData>? RoleClassLayout;

	private readonly List<PinballRoleAttributeTabItem> TabItems = new List<PinballRoleAttributeTabItem>();

	private readonly List<UUIItem> TabRootItems = new List<UUIItem>();

	private PinballRoleLevelUpButtonItem? LevelUpButtonItem;

	private PinballRoleLevelUpButtonItem? SingleLevelUpButtonItem;

	private PinballRoleLevelUpButtonItem? MultipleLevelUpButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILayoutBase));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUILayoutBase));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnAttrDetailButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		Proxy = (IPinballRoleAttributeTabViewProxy)ExtraParams;
		RefreshView();
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPinballRoleLevelUp, (Delegate)new Action<int, int, int>(OnPinballRoleLevelUp));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPinballRoleLevelUp, (Delegate)new Action<int, int, int>(OnPinballRoleLevelUp));
	}

	[AsyncStateMachine(typeof(_003CInitTabItemsAsync_003Ed__20))]
	private UniTask InitTabItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabItemsAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabItemsAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitLevelUpItemsAsync_003Ed__21))]
	private UniTask InitLevelUpItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLevelUpItemsAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLevelUpItemsAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAttrLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(6);
		Func<PinballAttributeItem> gridProxyCreateFunction = CreateAttrItem;
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		AttributeLayout = new GenericLayout<PinballAttributeItem, IPinballAttributeItemData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void InitSkillScroll()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(11);
		Func<PinballRoleSkillDetailItem> gridProxyCreateFunction = CreateSkillDetailItem;
		AActor owner = ((UActorComponent)GetItem(12)).GetOwner();
		SkillDetailScrollView = new GenericScrollViewNew<PinballRoleSkillDetailItem, PinballSkillDisplayConfig>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void InitRoleClassLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(9);
		Func<PinballRoleClassItem> gridProxyCreateFunction = CreateRoleClassItem;
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RoleClassLayout = new GenericLayout<PinballRoleClassItem, IPinballRoleClassItemData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void RefreshView()
	{
		RefreshRoleInfo();
		RefreshCurTabView();
	}

	public void RefreshRoleInfo()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		PinballRoleDataBase roleData = Proxy.GetRoleData();
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleData.GetId());
		if (pinballRoleConfigById.HasValue)
		{
			string roleNameByPinballRoleConfig = PinballModel.Instance.GetRoleNameByPinballRoleConfig(pinballRoleConfigById.Value);
			int level = roleData.GetLevel();
			int maxLevelByPinballRoleConfig = PinballModel.Instance.GetMaxLevelByPinballRoleConfig(pinballRoleConfigById.Value);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), roleNameByPinballRoleConfig);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Pinball_Character_level_01", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				level.ToString(),
				maxLevelByPinballRoleConfig.ToString()
			}));
			PinballRoleConfig value = pinballRoleConfigById.Value;
			int bd = value.Bd;
			Nullable pinballRoleBdConfigById = PinballConfig.Instance.GetPinballRoleBdConfigById(bd);
			if (pinballRoleBdConfigById.HasValue)
			{
				PinballBdConfig value2 = pinballRoleBdConfigById.Value;
				SetTextureByPath(value2.MiddleIcon, GetTexture(0));
				RefreshLevelUpItems();
				RefreshStateItem();
			}
		}
	}

	private void BuildClassDataList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		RoleClassDataList.Clear();
		if (Proxy == null)
		{
			return;
		}
		RoleClassDataList.Clear();
		PinballRoleConfig config = Proxy.GetRoleData().GetConfig();
		Nullable pinballRoleBdConfigById = PinballConfig.Instance.GetPinballRoleBdConfigById(config.Bd);
		if (!pinballRoleBdConfigById.HasValue)
		{
			return;
		}
		PinballRoleClassItemData pinballRoleClassItemData = new PinballRoleClassItemData();
		PinballBdConfig value = pinballRoleBdConfigById.Value;
		pinballRoleClassItemData.Name = value.BdName;
		value = pinballRoleBdConfigById.Value;
		pinballRoleClassItemData.IconPath = value.Icon;
		value = pinballRoleBdConfigById.Value;
		pinballRoleClassItemData.BgColor = value.BgColor;
		PinballRoleClassItemData item = pinballRoleClassItemData;
		RoleClassDataList.Add(item);
		int pinballClassLength = config.PinballClassLength;
		for (int i = 0; i < pinballClassLength; i++)
		{
			int id = config.PinballClass(i);
			Nullable pinballClassConfigById = PinballConfig.Instance.GetPinballClassConfigById(id);
			if (pinballClassConfigById.HasValue)
			{
				PinballRoleClassItemData pinballRoleClassItemData2 = new PinballRoleClassItemData();
				PinballClassConfig value2 = pinballClassConfigById.Value;
				pinballRoleClassItemData2.Name = value2.PinballClassName;
				value2 = pinballClassConfigById.Value;
				pinballRoleClassItemData2.IconPath = value2.Icon;
				value2 = pinballClassConfigById.Value;
				pinballRoleClassItemData2.BgColor = value2.BgColor;
				PinballRoleClassItemData item2 = pinballRoleClassItemData2;
				RoleClassDataList.Add(item2);
			}
		}
	}

	public void RefreshClassLayout()
	{
		BuildClassDataList();
		RoleClassLayout?.RefreshByData(RoleClassDataList);
	}

	private void BuildAttrItemDataList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		RoleAttributeDataList.Clear();
		int id = Proxy.GetActivityData().Id;
		Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(id);
		if (!pinballActivityConfigByActivityId.HasValue)
		{
			return;
		}
		PinballActivity value = pinballActivityConfigByActivityId.Value;
		int mainAttrShowListLength = value.MainAttrShowListLength;
		PinballRoleDataBase roleData = Proxy.GetRoleData();
		for (int i = 0; i < mainAttrShowListLength; i++)
		{
			value = pinballActivityConfigByActivityId.Value;
			int num = value.MainAttrShowList(i);
			Nullable pinballPropertyIndexConfigById = PinballConfig.Instance.GetPinballPropertyIndexConfigById(num);
			if (pinballPropertyIndexConfigById.HasValue)
			{
				int num2 = roleData.GetAttribute((EPinballAttr)num);
				if (num == 7)
				{
					num2 += 10000;
				}
				PinballAttributeItemData item = new PinballAttributeItemData
				{
					IsBgShow = (i % 2 == 1),
					AttributeConfig = pinballPropertyIndexConfigById.Value,
					AttributeValue = num2
				};
				RoleAttributeDataList.Add(item);
			}
		}
	}

	public void RefreshAttributeView()
	{
		BuildAttrItemDataList();
		AttributeLayout?.RefreshByData(RoleAttributeDataList);
		RefreshClassLayout();
	}

	private void BuildSkillDetailDataList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		RoleSkillDataList.Clear();
		PinballRoleConfig config = Proxy.GetRoleData().GetConfig();
		int skillDisplayListLength = config.SkillDisplayListLength;
		for (int i = 0; i < skillDisplayListLength; i++)
		{
			int id = config.SkillDisplayList(i);
			Nullable pinballSkillDisplayConfigById = PinballConfig.Instance.GetPinballSkillDisplayConfigById(id);
			if (pinballSkillDisplayConfigById.HasValue)
			{
				RoleSkillDataList.Add(pinballSkillDisplayConfigById.Value);
			}
		}
	}

	public void RefreshSkillTabView()
	{
		BuildSkillDetailDataList();
		SkillDetailScrollView?.RefreshByData(RoleSkillDataList);
	}

	public void RefreshCurTabView()
	{
		if (SelectedTabIndex == EPinballRoleAttributeTabIndex.Attr)
		{
			RefreshAttributeView();
		}
		else if (SelectedTabIndex == EPinballRoleAttributeTabIndex.Skill)
		{
			RefreshSkillTabView();
		}
	}

	private IPinballRoleLevelUpButtonItemData? BuildLevelUpItemDataByTimes(int times, bool bToMaxLevel)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		PinballActivityData pinballActivityData = Proxy?.GetActivityData();
		PinballRoleDataBase pinballRoleDataBase = Proxy?.GetRoleData();
		Nullable val = pinballRoleDataBase?.GetConfig();
		if (pinballActivityData == null || pinballRoleDataBase == null || !val.HasValue)
		{
			return null;
		}
		int id = pinballActivityData.Id;
		int roleLevelUpCostItemId = PinballModel.Instance.GetRoleLevelUpCostItemId(id);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(roleLevelUpCostItemId);
		int level = pinballRoleDataBase.GetLevel();
		int targetLevel = level + times;
		PinballModel instance = PinballModel.Instance;
		PinballRoleConfig value = val.Value;
		int roleLevelUpCostCount = instance.GetRoleLevelUpCostCount(value.GradeUpGroup, level, targetLevel);
		CostData costItemData = new CostData
		{
			ItemId = roleLevelUpCostItemId,
			Count = itemCountByConfigId,
			Cost = roleLevelUpCostCount
		};
		return new PinballRoleLevelUpButtonItemData
		{
			Times = times,
			IsToMaxLevel = bToMaxLevel,
			ConfirmDelegate = OnLevelUpConfirm,
			CostItemData = costItemData
		};
	}

	public void RefreshLevelUpItems()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleDataBase pinballRoleDataBase = Proxy?.GetRoleData();
		if (pinballRoleDataBase == null)
		{
			return;
		}
		int id = pinballRoleDataBase.GetId();
		bool flag = pinballRoleDataBase.IsLocked();
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (flag)
		{
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			Nullable pinballLevelConfigByRoleId = PinballConfig.Instance.GetPinballLevelConfigByRoleId(id);
			if (pinballLevelConfigByRoleId.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(19);
				PinballLevelConfig value = pinballLevelConfigByRoleId.Value;
				instance.SetLocalTextNew(text, "Pinball_Character_lockedinfo", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null)));
			}
			return;
		}
		int level = pinballRoleDataBase.GetLevel();
		int maxLevelByPinballByRoleId = PinballModel.Instance.GetMaxLevelByPinballByRoleId(id);
		if (level == maxLevelByPinballByRoleId)
		{
			UUIItem? item3 = GetItem(14);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			return;
		}
		UUIItem? item4 = GetItem(14);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		IPinballRoleLevelUpButtonItemData pinballRoleLevelUpButtonItemData = BuildLevelUpItemDataByTimes(1, bToMaxLevel: false);
		int num = maxLevelByPinballByRoleId - level;
		IPinballRoleLevelUpButtonItemData pinballRoleLevelUpButtonItemData2 = ((num >= 10) ? BuildLevelUpItemDataByTimes(10, bToMaxLevel: false) : BuildLevelUpItemDataByTimes(num, bToMaxLevel: true));
		if (pinballRoleLevelUpButtonItemData != null)
		{
			SingleLevelUpButtonItem?.Refresh(pinballRoleLevelUpButtonItemData);
		}
		if (pinballRoleLevelUpButtonItemData2 != null)
		{
			MultipleLevelUpButtonItem?.Refresh(pinballRoleLevelUpButtonItemData2);
		}
	}

	public void RefreshStateItem()
	{
		if (Proxy == null)
		{
			return;
		}
		PinballRoleDataBase roleData = Proxy.GetRoleData();
		if (roleData != null)
		{
			bool flag = Proxy?.GetRoleData()?.IsLocked() ?? true;
			bool uIActive = false;
			UUIItem? item = GetItem(18);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (!flag)
			{
				uIActive = PinballModel.Instance.IsRoleMaxLevel(roleData.GetId());
			}
			UUIItem? item2 = GetItem(17);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
		}
	}

	public void RefreshByRoleChange()
	{
		RefreshView();
	}

	private void SelectTabIndex(EPinballRoleAttributeTabIndex tabIndex)
	{
		if (SelectedTabIndex != tabIndex)
		{
			EPinballRoleAttributeTabIndex selectedTabIndex = SelectedTabIndex;
			SelectedTabIndex = tabIndex;
			TabItemDataList[(int)selectedTabIndex].IsSelected = false;
			TabItems[(int)selectedTabIndex].RefreshSelectState(bJumpToLastFrame: false);
			TabItemDataList[(int)tabIndex].IsSelected = true;
			TabItems[(int)tabIndex].RefreshSelectState(bJumpToLastFrame: false);
			TabRootItems[(int)selectedTabIndex].SetUIActive(false);
			TabRootItems[(int)tabIndex].SetUIActive(true);
			RefreshCurTabView();
		}
	}

	private PinballAttributeItem CreateAttrItem()
	{
		return new PinballAttributeItem();
	}

	private PinballRoleSkillDetailItem CreateSkillDetailItem()
	{
		return new PinballRoleSkillDetailItem();
	}

	private PinballRoleClassItem CreateRoleClassItem()
	{
		return new PinballRoleClassItem();
	}

	private void OnLevelUpConfirm(int times)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		PinballActivityData activityData = Proxy.GetActivityData();
		if (activityData != null)
		{
			PinballRoleDataBase roleData = Proxy.GetRoleData();
			if (roleData != null)
			{
				UniTaskExtensions.Forget(OnLevelUpConfirmAsync(activityData.Id, roleData.GetId(), times));
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnLevelUpConfirmAsync_003Ed__43))]
	private UniTask OnLevelUpConfirmAsync(int activityId, int roleId, int times)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnLevelUpConfirmAsync_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.roleId = roleId;
		obj.times = times;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLevelUpConfirmAsync_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPinballRoleLevelUp(int activityId, int roleId, int addLevel)
	{
		if (activityId == Proxy?.GetActivityData()?.Id && roleId == Proxy?.GetRoleData()?.GetId())
		{
			RefreshView();
		}
	}

	private void OnAttrDetailButtonClick()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		PinballActivityData activityData = Proxy.GetActivityData();
		if (activityData == null)
		{
			return;
		}
		List<IPinballAttributeDetailItemData> list = new List<IPinballAttributeDetailItemData>();
		int id = activityData.Id;
		Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(id);
		if (!pinballActivityConfigByActivityId.HasValue)
		{
			return;
		}
		PinballActivity value = pinballActivityConfigByActivityId.Value;
		int attrShowListLength = value.AttrShowListLength;
		PinballRoleDataBase roleData = Proxy.GetRoleData();
		for (int i = 0; i < attrShowListLength; i++)
		{
			value = pinballActivityConfigByActivityId.Value;
			int id2 = value.AttrShowList(i);
			Nullable pinballPropertyIndexConfigById = PinballConfig.Instance.GetPinballPropertyIndexConfigById(id2);
			if (pinballPropertyIndexConfigById.HasValue)
			{
				PinballAttributeDetailItemData item = new PinballAttributeDetailItemData
				{
					IsBgShow = (i % 2 == 1),
					AttributeConfig = pinballPropertyIndexConfigById.Value,
					AttributeValue = roleData.GetAttribute((EPinballAttr)id2),
					IsExpanded = false
				};
				list.Add(item);
			}
		}
		UiManager.Instance.OpenView(EUiViewName.PinballAttributeDetailView, list);
	}
}
