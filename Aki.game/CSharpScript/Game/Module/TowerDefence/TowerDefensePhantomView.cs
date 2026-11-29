using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomView : UiViewBase
{
	private class EComponent
	{
		public const int CloseButton = 0;

		public const int PhantomIconScroll = 1;

		public const int PhantomIconItem = 2;

		public const int NameText = 3;

		public const int TypeSprite = 4;

		public const int TypeText = 5;

		public const int PhantomSkillLayout = 6;

		public const int ConfirmButtonItem = 7;

		public const int PhantomTipsItem = 8;

		public const int PhantomLockItem = 9;

		public const int NormalSkillItem = 10;

		public const int NormalSkillTitleText = 11;

		public const int NormalSkillDescText = 12;

		public const int AdvancedSkillItem = 13;

		public const int AdvancedSkillTitleText = 14;

		public const int AdvancedSkillDescText = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLockItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefensePhantomView _003C_003E4__this;

		private TowerDefensePhantomLockItem _003ClockItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefensePhantomView towerDefensePhantomView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003ClockItem_003E5__2 = new TowerDefensePhantomLockItem();
					UniTask val = _003ClockItem_003E5__2.CreateByActorAsync(((UActorComponent)towerDefensePhantomView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLockItem_003Ed__8>(ref val2, ref this);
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
				_003ClockItem_003E5__2.SetText("PrefabTextItem_4211465716_Text");
				towerDefensePhantomView.PhantomLockItem = _003ClockItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClockItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClockItem_003E5__2 = null;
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
	private struct _003CInitPhantomIconScroll_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefensePhantomView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefensePhantomView towerDefensePhantomView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = towerDefensePhantomView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)towerDefensePhantomView.GetItem(2)).GetOwner();
					towerDefensePhantomView.PhantomIconScroll = new LoopScrollView<TowerDefencePhantomIconItem, PhantomSmallItemGrid>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), TowerDefenseController.Instance.BuildPhantomIconItem, isAsync: true);
					UniTask val = towerDefensePhantomView.RefreshIconScroll(isFirstTime: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPhantomIconScroll_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefensePhantomView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefensePhantomView towerDefensePhantomView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefensePhantomView.Args = towerDefensePhantomView.OpenParam as ITowerDefensePhantomViewArgs;
					TowerDefenseController.Instance.ResetCurrentTowerDefensePhantomIdInUiTemp();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						towerDefensePhantomView.InitLockItem(),
						towerDefensePhantomView.InitPhantomIconScroll()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				towerDefensePhantomView.GetItem(8).SetUIActive(true);
				UUIVerticalLayout? verticalLayout = towerDefensePhantomView.GetVerticalLayout(6);
				if (verticalLayout != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(true);
					}
				}
				towerDefensePhantomView.RefreshSkillItems();
				towerDefensePhantomView.ConfirmButtonItem = new ButtonItem(towerDefensePhantomView.GetItem(7));
				towerDefensePhantomView.RefreshOther();
				TowerDefenseController.Instance.SetPhantomViewOpened(value: true);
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
	private struct _003CRefreshIconScroll_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isFirstTime;

		public TowerDefensePhantomView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefensePhantomView towerDefensePhantomView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PhantomSmallItemGrid> data = TowerDefenseController.Instance.BuildPhantomIconScrollData();
					TowerDefenseController.Instance.MarkPhantomIconScrollDataChosen(data, isFirstTime, towerDefensePhantomView.Args.RoleCfgId);
					UniTask val = towerDefensePhantomView.PhantomIconScroll.RefreshByDataAsync(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshIconScroll_003Ed__12>(ref val2, ref this);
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

	private ITowerDefensePhantomViewArgs? Args;

	private ButtonItem ConfirmButtonItem;

	private LoopScrollView<TowerDefencePhantomIconItem, PhantomSmallItemGrid>? PhantomIconScroll;

	private TowerDefensePhantomLockItem? PhantomLockItem;

	public TowerDefensePhantomView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TowerDefenseOnClickOnePhantom, (Delegate)new Action<int>(HandleClickOnePhantom));
		EventSystem.Instance.Add(EEventName.DissolvePrewar, (Action)HandleDissolvePrewar);
		EventSystem.Instance.Add(EEventName.TowerDefensePhantomChanged, (Action)HandleTowerDefensePhantomChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TowerDefenseOnClickOnePhantom, (Delegate)new Action<int>(HandleClickOnePhantom));
		EventSystem.Instance.Remove(EEventName.DissolvePrewar, (Action)HandleDissolvePrewar);
		EventSystem.Instance.Remove(EEventName.TowerDefensePhantomChanged, (Action)HandleTowerDefensePhantomChanged);
	}

	[AsyncStateMachine(typeof(_003CInitLockItem_003Ed__8))]
	private UniTask InitLockItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLockItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLockItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPhantomIconScroll_003Ed__9))]
	private UniTask InitPhantomIconScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPhantomIconScroll_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPhantomIconScroll_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnBeforeDestroy()
	{
		Args = null;
	}

	[AsyncStateMachine(typeof(_003CRefreshIconScroll_003Ed__12))]
	private UniTask RefreshIconScroll(bool isFirstTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshIconScroll_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFirstTime = isFirstTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshIconScroll_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSkillItems()
	{
		List<ITowerDefensePhantomSkillItemData> list = TowerDefenseController.Instance.BuildPhantomSkillLayoutData();
		ITowerDefensePhantomSkillItemData data = ((list.Count > 0) ? list[0] : null);
		ITowerDefensePhantomSkillItemData data2 = ((list.Count > 1) ? list[list.Count - 1] : null);
		RefreshOneSkillItem(10, 11, 12, data);
		RefreshOneSkillItem(13, 14, 15, data2);
	}

	private void RefreshOneSkillItem(int itemComp, int titleComp, int descComp, ITowerDefensePhantomSkillItemData? data)
	{
		UUIItem item = GetItem(itemComp);
		if (data == null)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText text = GetText(titleComp);
		if (StringUtils.IsEmpty(data.SkillTextId))
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		else
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, data.SkillTextId);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(descComp), data.DescriptionTextId, data.DescriptionArgs);
	}

	private void RefreshConfirmButton(bool isLocked)
	{
		if (isLocked)
		{
			ConfirmButtonItem.SetUiActive(visibility: false);
			ConfirmButtonItem.SetLocalTextNew("TowerDefence_lock");
		}
		else if (!TowerDefenseController.Instance.CheckCurrentPhantomIsOccupiedInUi())
		{
			ConfirmButtonItem.SetUiActive(visibility: true);
			ConfirmButtonItem.SetEnableClick(state: true);
			ConfirmButtonItem.SetFunction(HandleClickConfirmPhantom);
			ConfirmButtonItem.SetLocalTextNew("TowerDefence_confirm");
		}
		else if (TowerDefenseController.Instance.CheckSelfPhantomCancelAble(Args.RoleCfgId))
		{
			ConfirmButtonItem.SetUiActive(visibility: true);
			ConfirmButtonItem.SetEnableClick(state: true);
			ConfirmButtonItem.SetLocalTextNew("Text_GoDownText_Text");
			ConfirmButtonItem.SetFunction(HandleClickCancelPhantom);
		}
		else
		{
			ConfirmButtonItem.SetUiActive(visibility: true);
			ConfirmButtonItem.SetEnableClick(state: false);
			ConfirmButtonItem.SetLocalTextNew("PrefabTextItem_266690258_Text");
		}
	}

	private void RefreshOther()
	{
		ITowerDefensePhantomOtherData towerDefensePhantomOtherData = TowerDefenseController.Instance.BuildPhantomOtherData();
		if (towerDefensePhantomOtherData != null)
		{
			bool isLocked = towerDefensePhantomOtherData.IsLocked;
			ConfirmButtonItem.SetUiActive(!isLocked);
			RefreshConfirmButton(isLocked);
			PhantomLockItem.SetUiActive(isLocked);
			SetSpriteByPath(towerDefensePhantomOtherData.TypeIconPath, GetSprite(4), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), towerDefensePhantomOtherData.TypeTextId);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), towerDefensePhantomOtherData.NameTextId);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (PhantomIconScroll == null)
		{
			return null;
		}
		UUIItem grid = PhantomIconScroll.GetGrid(0);
		if (grid == null)
		{
			return null;
		}
		return new UUIItem[2] { grid, grid };
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void HandleClickOnePhantom(int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseController.Instance.SetCurrentTowerDefensePhantomIdInUiTemp(id);
		RefreshIconScroll(isFirstTime: false);
		RefreshSkillItems();
		RefreshOther();
	}

	private void HandleClickConfirmPhantom(int _)
	{
		int roleCfgId = Args.RoleCfgId;
		EventSystem.Instance.Emit(EEventName.TowerDefenseSelfPhantomConfirm, roleCfgId);
		CloseMe();
	}

	private void HandleClickCancelPhantom(int _)
	{
		int roleCfgId = Args.RoleCfgId;
		TowerDefenseController.Instance.SetCurrentTowerDefensePhantomIdInUiTemp(0);
		EventSystem.Instance.Emit(EEventName.TowerDefenseSelfPhantomConfirm, roleCfgId);
		CloseMe();
	}

	private void HandleDissolvePrewar()
	{
		CloseMe();
	}

	private void HandleTowerDefensePhantomChanged()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshIconScroll(isFirstTime: false);
		RefreshOther();
	}
}
