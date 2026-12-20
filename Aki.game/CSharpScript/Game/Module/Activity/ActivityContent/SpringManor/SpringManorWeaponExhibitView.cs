using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorWeaponExhibitView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateToggleAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SpringManorWeaponSlotToggle> _003C_003Et__builder;

		public SpringManorWeaponExhibitView _003C_003E4__this;

		public int componentId;

		private SpringManorWeaponSlotToggle _003CweaponTog_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorWeaponExhibitView springManorWeaponExhibitView = _003C_003E4__this;
			SpringManorWeaponSlotToggle result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				UUIItem item = springManorWeaponExhibitView.GetItem(componentId);
				if (item != null)
				{
					_003CweaponTog_003E5__2 = new SpringManorWeaponSlotToggle();
					UniTask val2 = _003CweaponTog_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToggleAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				result = null;
				goto end_IL_000e;
				IL_0098:
				val.GetResult();
				result = _003CweaponTog_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CweaponTog_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CweaponTog_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateWeaponTogsAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorWeaponExhibitView _003C_003E4__this;

		private Awaiter<SpringManorWeaponSlotToggle[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorWeaponExhibitView springManorWeaponExhibitView = _003C_003E4__this;
			try
			{
				Awaiter<SpringManorWeaponSlotToggle[]> val;
				if (num != 0)
				{
					List<int> list = new List<int> { 1, 2, 3, 4, 5 };
					List<UniTask<SpringManorWeaponSlotToggle>> list2 = new List<UniTask<SpringManorWeaponSlotToggle>>();
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list2.Add(springManorWeaponExhibitView.CreateToggleAsync(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<SpringManorWeaponSlotToggle>((IEnumerable<UniTask<SpringManorWeaponSlotToggle>>)list2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SpringManorWeaponSlotToggle[]>, _003CCreateWeaponTogsAsync_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpringManorWeaponSlotToggle[] result = val.GetResult();
				springManorWeaponExhibitView.WeaponTogList = new List<SpringManorWeaponSlotToggle>();
				SpringManorWeaponSlotToggle[] array = result;
				foreach (SpringManorWeaponSlotToggle springManorWeaponSlotToggle in array)
				{
					if (springManorWeaponSlotToggle != null)
					{
						springManorWeaponExhibitView.WeaponTogList.Add(springManorWeaponSlotToggle);
					}
				}
				springManorWeaponExhibitView.WeaponSlotAssignments = new List<int>(springManorWeaponExhibitView.OriginWeaponIdList);
				for (int j = 0; j < springManorWeaponExhibitView.WeaponTogList.Count; j++)
				{
					SpringManorWeaponSlotToggle springManorWeaponSlotToggle2 = springManorWeaponExhibitView.WeaponTogList[j];
					springManorWeaponSlotToggle2.Setup(j, springManorWeaponExhibitView.OnWeaponToggleSelected);
					springManorWeaponSlotToggle2.SetWeaponItemId(springManorWeaponExhibitView.OriginWeaponIdList[j]);
				}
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
	private struct _003CInitCaptionAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorWeaponExhibitView _003C_003E4__this;

		private PopupCaptionItem _003Ccaption_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorWeaponExhibitView springManorWeaponExhibitView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				UUIItem item = springManorWeaponExhibitView.GetItem(0);
				if (item != null)
				{
					_003Ccaption_003E5__2 = new PopupCaptionItem();
					UniTask val2 = _003Ccaption_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
				_003Ccaption_003E5__2.SetCloseCallBack(springManorWeaponExhibitView.OnClickCloseBtn);
				_003Ccaption_003E5__2.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(496);
				});
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccaption_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccaption_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorWeaponExhibitView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorWeaponExhibitView springManorWeaponExhibitView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiCameraModel.Instance.DisablePlayerActor();
					SpringManorWeaponExhibitViewParams springManorWeaponExhibitViewParams = springManorWeaponExhibitView.OpenParam as SpringManorWeaponExhibitViewParams;
					springManorWeaponExhibitView.ExhibitPbDataIdList = springManorWeaponExhibitViewParams.TargetWeaponExhibitEntities;
					springManorWeaponExhibitView.OriginWeaponIdList = new List<int>();
					if (springManorWeaponExhibitView.ExhibitPbDataIdList != null)
					{
						List<int>.Enumerator enumerator = springManorWeaponExhibitView.ExhibitPbDataIdList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								int item = springManorWeaponExhibitView.GetExhibitComponent(current)?.GetItemId() ?? 0;
								springManorWeaponExhibitView.OriginWeaponIdList.Add(item);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						springManorWeaponExhibitView.InitCaptionAsync(),
						springManorWeaponExhibitView.CreateWeaponTogsAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				UUIButtonComponent? button = springManorWeaponExhibitView.GetButton(12);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
				UUIButtonComponent? button2 = springManorWeaponExhibitView.GetButton(13);
				if (button2 != null)
				{
					UUIItem val4 = ((ULGUIBehaviour)button2).RootUIComp.Get();
					if (val4 != null)
					{
						val4.SetUIActive(true);
					}
				}
				springManorWeaponExhibitView.InitWeaponScrollView();
				springManorWeaponExhibitView.InitFilterSortEntrance();
				springManorWeaponExhibitView.RefreshWeaponList();
				springManorWeaponExhibitView.SelectFirstWeaponSlot();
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

	private const int MIN_DISPLAY_WEAPON_QUALITY = 4;

	private List<SpringManorWeaponSlotToggle> WeaponTogList = new List<SpringManorWeaponSlotToggle>();

	private LoopScrollView<SpringManorWeaponExhibitGrid, SpringManorWeaponExhibitItem>? WeaponScrollView;

	private List<SpringManorWeaponExhibitItem> WeaponViewDataList = new List<SpringManorWeaponExhibitItem>();

	private readonly Dictionary<int, SpringManorWeaponExhibitItem> WeaponItemLookup = new Dictionary<int, SpringManorWeaponExhibitItem>();

	private FilterSortEntrance<int>? FilterSortComponent;

	private List<int> WeaponSlotAssignments = new List<int>();

	private int SelectedToggleIndex = -1;

	private int? SelectedConfigId;

	private List<int>? ExhibitPbDataIdList;

	private List<int> OriginWeaponIdList = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUILoopScrollViewComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (13, new Action(OnClickBtnRemove)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshWeaponList();
	}

	protected override void OnBeforeDestroy()
	{
		UiCameraModel.Instance.EnablePlayerActor();
		FilterSortComponent?.ClearData(EFilterSortGroupId.SpringManorWeaponExhibit);
		ResetAllExhibitActiveState();
	}

	private void SelectFirstWeaponSlot()
	{
		if (WeaponTogList.Count > 0)
		{
			int num = WeaponSlotAssignments.FindIndex((int itemId) => itemId == 0);
			if (num < 0 || num >= WeaponTogList.Count)
			{
				num = 0;
			}
			OnWeaponToggleSelected(num);
		}
		else
		{
			SelectedToggleIndex = -1;
		}
		RefreshOperationButtonState();
	}

	[AsyncStateMachine(typeof(_003CCreateWeaponTogsAsync_003Ed__17))]
	private UniTask CreateWeaponTogsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeaponTogsAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeaponTogsAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateToggleAsync_003Ed__18))]
	private UniTask<SpringManorWeaponSlotToggle?> CreateToggleAsync(int componentId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToggleAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SpringManorWeaponSlotToggle>.Create();
		obj._003C_003E4__this = this;
		obj.componentId = componentId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToggleAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitWeaponScrollView()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(6);
		UUIItem? item = GetItem(7);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			WeaponScrollView = new LoopScrollView<SpringManorWeaponExhibitGrid, SpringManorWeaponExhibitItem>(loopScrollViewComponent, val, CreateWeaponGrid);
		}
	}

	private void InitFilterSortEntrance()
	{
		UUIItem item = GetItem(9);
		if (item != null)
		{
			FilterSortComponent = new FilterSortEntrance<int>(item, OnFilterSortRefresh);
		}
	}

	private SpringManorWeaponExhibitGrid CreateWeaponGrid()
	{
		SpringManorWeaponExhibitGrid springManorWeaponExhibitGrid = new SpringManorWeaponExhibitGrid();
		springManorWeaponExhibitGrid.BindOnWeaponSelected(OnWeaponGridSelected);
		return springManorWeaponExhibitGrid;
	}

	[AsyncStateMachine(typeof(_003CInitCaptionAsync_003Ed__22))]
	private UniTask InitCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<int> CreateWeaponItemViewDataList(List<WeaponItemData> sourceList)
	{
		List<int> list = new List<int>();
		WeaponItemLookup.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (WeaponItemData source in sourceList)
		{
			int configId = source.GetConfigId();
			if (!hashSet.Contains(configId) && source.GetQuality() >= 4)
			{
				hashSet.Add(configId);
				SpringManorWeaponExhibitItem value = new SpringManorWeaponExhibitItem
				{
					ConfigId = configId,
					IsSelected = false
				};
				WeaponItemLookup.Add(configId, value);
				list.Add(configId);
			}
		}
		return list;
	}

	private void RefreshWeaponList()
	{
		List<WeaponItemData> weaponItemDataList = InventoryModel.Instance.GetWeaponItemDataList();
		List<int> dataList = CreateWeaponItemViewDataList(weaponItemDataList);
		FilterSortComponent.UpdateData(EFilterSortGroupId.SpringManorWeaponExhibit, dataList);
	}

	private List<SpringManorWeaponExhibitItem> SortPlacedWeaponFirst(List<SpringManorWeaponExhibitItem> dataList)
	{
		Dictionary<int, int> assignedOrder = new Dictionary<int, int>();
		for (int i = 0; i < WeaponSlotAssignments.Count; i++)
		{
			int num = WeaponSlotAssignments[i];
			if (num != 0)
			{
				assignedOrder.Add(num, i);
			}
		}
		if (assignedOrder.Count == 0)
		{
			return dataList;
		}
		List<SpringManorWeaponExhibitItem> list = new List<SpringManorWeaponExhibitItem>();
		List<SpringManorWeaponExhibitItem> list2 = new List<SpringManorWeaponExhibitItem>();
		foreach (SpringManorWeaponExhibitItem data in dataList)
		{
			if (assignedOrder.ContainsKey(data.ConfigId))
			{
				list.Add(data);
			}
			else
			{
				list2.Add(data);
			}
		}
		list.Sort((SpringManorWeaponExhibitItem a, SpringManorWeaponExhibitItem b) =>
		{
			int num2 = assignedOrder[a.ConfigId];
			int num3 = assignedOrder[b.ConfigId];
			return num2 - num3;
		});
		List<SpringManorWeaponExhibitItem> list3 = new List<SpringManorWeaponExhibitItem>(list);
		list3.AddRange(list2);
		return list3;
	}

	private void ApplyWeaponList(List<SpringManorWeaponExhibitItem> dataList)
	{
		WeaponViewDataList = SortPlacedWeaponFirst(dataList);
		bool flag = WeaponViewDataList.Count > 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		RefreshWeaponGridDataSource();
	}

	private void OnFilterSortRefresh(List<int> list, bool isOutSideChange, EFilterSortType operationType)
	{
		List<int> obj = list ?? new List<int>();
		List<SpringManorWeaponExhibitItem> list2 = new List<SpringManorWeaponExhibitItem>();
		foreach (int item in obj)
		{
			list2.Add(WeaponItemLookup[item]);
		}
		ApplyWeaponList(list2);
	}

	private void RefreshToggleSelectState(int selectIndex)
	{
		if (WeaponTogList.Count == 0)
		{
			SelectedToggleIndex = -1;
			return;
		}
		int num = selectIndex;
		if (num < 0 || num >= WeaponTogList.Count)
		{
			num = 0;
		}
		SelectedToggleIndex = num;
		for (int i = 0; i < WeaponTogList.Count; i++)
		{
			WeaponTogList[i].SetSelected(i == num);
		}
	}

	private void OnWeaponGridSelected(int configId, int gridIndex)
	{
		SelectedConfigId = configId;
		WeaponScrollView.DeselectCurrentGridProxy();
		WeaponScrollView.SelectGridProxy(gridIndex);
		OnClickBtnPut();
	}

	private void RefreshOperationButtonState()
	{
		bool flag = SelectedToggleIndex >= 0 && SelectedToggleIndex < WeaponTogList.Count;
		if (flag)
		{
			UUIButtonComponent? button = GetButton(13);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(flag && SelectedConfigId == WeaponSlotAssignments[SelectedToggleIndex]);
			}
		}
	}

	private void ScrollWeaponListToItemId(int itemId)
	{
		int num = WeaponViewDataList.FindIndex((SpringManorWeaponExhibitItem weaponData) => weaponData.ConfigId == itemId);
		if (num >= 0)
		{
			SelectedConfigId = WeaponViewDataList[num].ConfigId;
			WeaponScrollView.ScrollToGridIndex(num, playGridAnim: false);
			WeaponScrollView.SelectGridProxy(num);
			OnWeaponGridSelected(SelectedConfigId.Value, num);
		}
	}

	private void RefreshWeaponGridDataSource()
	{
		UpdateWeaponSelectState();
		WeaponScrollView.RefreshByData(WeaponViewDataList, keepContentPosition: false, null, playGridAnim: true);
		bool flag = WeaponViewDataList.Count > 0;
		if (!SelectedConfigId.HasValue)
		{
			WeaponScrollView.DeselectCurrentGridProxy();
		}
		else if (flag)
		{
			int num = WeaponSlotAssignments[SelectedToggleIndex];
			if (num != 0)
			{
				ScrollWeaponListToItemId(num);
			}
			else
			{
				ScrollWeaponListToItemId(SelectedConfigId.Value);
			}
		}
	}

	private void UpdateWeaponSelectState()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int weaponSlotAssignment in WeaponSlotAssignments)
		{
			if (weaponSlotAssignment != 0)
			{
				hashSet.Add(weaponSlotAssignment);
			}
		}
		foreach (SpringManorWeaponExhibitItem weaponViewData in WeaponViewDataList)
		{
			bool isSelected = hashSet.Contains(weaponViewData.ConfigId);
			weaponViewData.IsSelected = isSelected;
		}
	}

	private SceneItemExhibitComponent? GetExhibitComponent(int pbDataId)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		if (entityByPbDataId == null)
		{
			return null;
		}
		SceneItemExhibitComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemExhibitComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, $"刷新场景物品展示模型失败，PbDataId: {pbDataId}，Entity没有ActorComponent", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return component;
	}

	private bool RefreshSceneItemExhibit(int pbDataId, int weaponGuid)
	{
		SceneItemExhibitComponent exhibitComponent = GetExhibitComponent(pbDataId);
		if (exhibitComponent == null)
		{
			return false;
		}
		if (weaponGuid == 0)
		{
			exhibitComponent.HideSkeletalMeshComponent();
		}
		else
		{
			exhibitComponent.RefreshSkeletalMeshComponent(weaponGuid);
		}
		return true;
	}

	private void ResetExhibitToOrigin()
	{
		if (ExhibitPbDataIdList != null)
		{
			for (int i = 0; i < ExhibitPbDataIdList.Count; i++)
			{
				int pbDataId = ExhibitPbDataIdList[i];
				int weaponGuid = OriginWeaponIdList[i];
				RefreshSceneItemExhibit(pbDataId, weaponGuid);
			}
		}
	}

	private void UpdateExhibitActiveState(int? previousIndex, int currentIndex)
	{
		if (ExhibitPbDataIdList != null)
		{
			if (previousIndex.HasValue && previousIndex >= 0 && previousIndex < ExhibitPbDataIdList.Count)
			{
				int pbDataId = ExhibitPbDataIdList[previousIndex.Value];
				GetExhibitComponent(pbDataId)?.SetExhibitShowEffect(isActive: false);
			}
			if (currentIndex >= 0 && currentIndex < ExhibitPbDataIdList.Count)
			{
				int pbDataId2 = ExhibitPbDataIdList[currentIndex];
				GetExhibitComponent(pbDataId2)?.SetExhibitShowEffect(isActive: true);
			}
		}
	}

	private void ResetAllExhibitActiveState()
	{
		if (ExhibitPbDataIdList == null)
		{
			return;
		}
		foreach (int exhibitPbDataId in ExhibitPbDataIdList)
		{
			GetExhibitComponent(exhibitPbDataId)?.SetExhibitShowEffect(isActive: false);
		}
	}

	private bool IsWeaponAssignmentsModified()
	{
		if (ExhibitPbDataIdList == null)
		{
			return false;
		}
		for (int i = 0; i < ExhibitPbDataIdList.Count; i++)
		{
			int num = OriginWeaponIdList[i];
			if (WeaponSlotAssignments[i] != num)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickBtnPut()
	{
		if (SelectedToggleIndex < 0 || !SelectedConfigId.HasValue || SelectedToggleIndex >= WeaponTogList.Count)
		{
			return;
		}
		int weaponItemId = SelectedConfigId.Value;
		int num = WeaponSlotAssignments.FindIndex((int itemId) => itemId == weaponItemId);
		if (num >= 0 && num != SelectedToggleIndex)
		{
			int? num2 = ExhibitPbDataIdList?[num];
			WeaponSlotAssignments[num] = 0;
			WeaponTogList[num]?.SetWeaponItemId(0);
			if (num2.HasValue)
			{
				RefreshSceneItemExhibit(num2.Value, 0);
			}
		}
		WeaponSlotAssignments[SelectedToggleIndex] = weaponItemId;
		WeaponTogList[SelectedToggleIndex]?.SetWeaponItemId(weaponItemId);
		UpdateWeaponSelectState();
		WeaponScrollView.RefreshAllGridProxies();
		int? num3 = ExhibitPbDataIdList?[SelectedToggleIndex];
		if (num3.HasValue)
		{
			RefreshSceneItemExhibit(num3.Value, SelectedConfigId.Value);
		}
		RefreshOperationButtonState();
	}

	private void OnClickBtnRemove()
	{
		if (SelectedToggleIndex >= 0 && SelectedToggleIndex < WeaponTogList.Count && WeaponSlotAssignments[SelectedToggleIndex] != 0)
		{
			WeaponSlotAssignments[SelectedToggleIndex] = 0;
			WeaponTogList[SelectedToggleIndex]?.SetWeaponItemId(0);
			int? num = ExhibitPbDataIdList?[SelectedToggleIndex];
			if (num.HasValue)
			{
				RefreshSceneItemExhibit(num.Value, 0);
			}
			UpdateWeaponSelectState();
			WeaponScrollView.RefreshAllGridProxies();
			RefreshOperationButtonState();
		}
	}

	private List<EntityItemBundleInfo> BuildWeaponBundleInfos()
	{
		List<EntityItemBundleInfo> list = new List<EntityItemBundleInfo>();
		if (ExhibitPbDataIdList == null)
		{
			return list;
		}
		for (int i = 0; i < ExhibitPbDataIdList.Count; i++)
		{
			int pbDataId = ExhibitPbDataIdList[i];
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
			if (entityByPbDataId != null)
			{
				int num = WeaponSlotAssignments[i];
				if (num != OriginWeaponIdList[i])
				{
					EntityItemBundleInfo val = EntityItemBundleInfo.Create();
					val.EntityId = MathUtils.Instance.NumberToLong(entityByPbDataId.CreatureDataId);
					val.ItemId = num;
					list.Add(val);
				}
			}
		}
		return list;
	}

	private void OnClickCloseBtn()
	{
		if (!IsWeaponAssignmentsModified())
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SpringManorWeaponExhibitConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			ResetExhibitToOrigin();
			CloseMe();
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			List<EntityItemBundleInfo> bundleInfos = BuildWeaponBundleInfos();
			SpringManorController.Instance.RequestExhibitionSave(bundleInfos);
			CloseMe();
		});
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void SwitchWeaponSlot(int targetIndex)
	{
		RefreshToggleSelectState(targetIndex);
		int num = WeaponSlotAssignments[targetIndex];
		if (num != 0)
		{
			ScrollWeaponListToItemId(num);
		}
		else
		{
			WeaponScrollView?.DeselectCurrentGridProxy();
			SelectedConfigId = null;
		}
		RefreshOperationButtonState();
	}

	private void OnWeaponToggleSelected(int index)
	{
		int selectedToggleIndex = SelectedToggleIndex;
		if (selectedToggleIndex == index)
		{
			RefreshToggleSelectState(index);
			return;
		}
		SwitchWeaponSlot(index);
		UpdateExhibitActiveState(selectedToggleIndex, index);
	}
}
