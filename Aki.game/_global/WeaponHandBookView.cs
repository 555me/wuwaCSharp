using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponHandBookView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TabScrollView = 1;

		public const int TabItem = 2;

		public const int DragItem = 3;

		public const int CollectText = 4;

		public const int CollectNumText = 5;

		public const int WeaponScrollView = 6;

		public const int WeaponScrollItem = 7;

		public const int SortFilterItem = 8;

		public const int WeaponDetailsItem = 9;

		public const int SkinDetailsItem = 10;

		public const int SkinTitleText = 11;

		public const int SkinDesText = 12;

		public const int CheckToggle = 13;

		public const int FullLevelToggle = 14;

		public const int LeftItem = 15;

		public const int RightItem = 16;

		public const int FullLevelToggleRootItem = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaptionItemAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponHandBookView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals7.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionItemAsync_003Ed__18>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals7.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals7.CloseMe();
				});
				CS_0024_003C_003E8__locals7.CaptionItem.SetTitleByTextIdAndArgNew("HandBookEntrance_3_Name");
				CS_0024_003C_003E8__locals7.CaptionItem.SetHelpBtnActive(state: false);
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
	private struct _003CInitWeaponDetailTipsViewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponHandBookView _003C_003E4__this;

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
			WeaponHandBookView weaponHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weaponHandBookView.WeaponDetailTipsView = new WeaponDetailTipsComponent();
					UniTask val = weaponHandBookView.WeaponDetailTipsView.CreateThenShowByActorAsync(((UActorComponent)weaponHandBookView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWeaponDetailTipsViewAsync_003Ed__19>(ref val2, ref this);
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
				weaponHandBookView.WeaponDetailTipsView.SetCanShowEquip();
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
	private struct _003CInitWeaponGenericLayoutAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponHandBookView _003C_003E4__this;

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
			WeaponHandBookView weaponHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weaponHandBookView.WeaponBaseItem = new WeaponHandBookDynamicItem();
					weaponHandBookView.WeaponGenericLayout = new DynamicScrollView<WeaponHandBookItem, WeaponHandBookDynamicItem, WeaponHandBookDynamicData>(weaponHandBookView.GetUIDynScrollViewComponent(6), weaponHandBookView.GetItem(7), weaponHandBookView.WeaponBaseItem, weaponHandBookView.CreateNodeGrid);
					UniTask val = weaponHandBookView.WeaponGenericLayout.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWeaponGenericLayoutAsync_003Ed__20>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponHandBookView weaponHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						weaponHandBookView.InitCaptionItemAsync(),
						weaponHandBookView.InitWeaponDetailTipsViewAsync(),
						weaponHandBookView.InitWeaponGenericLayoutAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				weaponHandBookView.FilterBtn = new FilterSortEntrance<int>(weaponHandBookView.GetItem(8), weaponHandBookView.OnFilterUpdate);
				weaponHandBookView.TabScrollview = new GenericScrollViewNew<HandBookTab, int>(weaponHandBookView.GetScrollViewWithScrollbar(1), weaponHandBookView.InitTabItem);
				weaponHandBookView.WeaponObserver = UiSceneManager.Instance.InitWeaponObserver(weaponHandBookView.NeedMeshStreaming);
				weaponHandBookView.WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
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

	private PopupCaptionItem? CaptionItem;

	private DynamicScrollView<WeaponHandBookItem, WeaponHandBookDynamicItem, WeaponHandBookDynamicData>? WeaponGenericLayout;

	private WeaponHandBookDynamicItem? WeaponBaseItem;

	private GenericScrollViewNew<HandBookTab, int>? TabScrollview;

	private FilterSortEntrance<int>? FilterBtn;

	private List<int> WeaponIdList;

	private List<int> WeaponSkinIdList;

	private UUIExtendToggle? CurrentTabToggle;

	private UUIExtendToggle? CurrentWeaponToggle;

	private int CurrentShowType;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private WeaponDetailTipsComponent? WeaponDetailTipsView;

	private int CurrentId;

	private readonly bool NeedMeshStreaming;

	private readonly WeaponTrialData TrialWeaponData = new WeaponTrialData();

	private bool IsInternal;

	public WeaponHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		WeaponIdList = new List<int>();
		WeaponSkinIdList = new List<int>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIDynScrollViewComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIExtendToggle)),
			(14, typeof(UUIExtendToggle)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action<EToggleState>(EnterInternalView)),
			(14, new Action<EToggleState>(OnFullToggleClick))
		};
	}

	[AsyncStateMachine(typeof(_003CInitCaptionItemAsync_003Ed__18))]
	private UniTask InitCaptionItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionItemAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionItemAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWeaponDetailTipsViewAsync_003Ed__19))]
	private UniTask InitWeaponDetailTipsViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWeaponDetailTipsViewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWeaponDetailTipsViewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWeaponGenericLayoutAsync_003Ed__20))]
	private UniTask InitWeaponGenericLayoutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWeaponGenericLayoutAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWeaponGenericLayoutAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
		WeaponIdList = new List<int>(HandBookModel.Instance.GetAllHandBookWeaponIdList());
		WeaponSkinIdList = new List<int>(HandBookModel.Instance.GetAllHandBookWeaponSkinIdList());
		TabScrollview?.RefreshByData(new List<int> { 0, 1 }, () =>
		{
			TabScrollview?.GetScrollItemByIndex(0)?.SelectToggle();
		});
	}

	private WeaponHandBookItem CreateNodeGrid(WeaponHandBookDynamicData data, UUIItem uiItem, int index)
	{
		return new WeaponHandBookItem
		{
			OnClickCallBack = OnClickWeaponItemCallBack
		};
	}

	private HandBookTab InitTabItem()
	{
		return new HandBookTab
		{
			OnClickCallBack = OnClickTabCallBack
		};
	}

	private void OnFilterUpdate(List<int> list, bool isOutSideChange, EFilterSortType OperationType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (list == null || list.Count <= 0)
		{
			((ULGUIBehaviour)GetUIDynScrollViewComponent(6)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetUIDynScrollViewComponent(6)).RootUIComp.Get().SetUIActive(true);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		if (CurrentShowType == 0)
		{
			foreach (int item in list)
			{
				Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(item);
				if (weaponConfigByItemId.HasValue)
				{
					WeaponConf value = weaponConfigByItemId.Value;
					if (!dictionary.ContainsKey(value.WeaponType))
					{
						value = weaponConfigByItemId.Value;
						dictionary[value.WeaponType] = new List<int>();
					}
					value = weaponConfigByItemId.Value;
					List<int> list2 = dictionary[value.WeaponType];
					value = weaponConfigByItemId.Value;
					list2.Add(value.ItemId);
				}
			}
		}
		if (CurrentShowType == 1)
		{
			foreach (int item2 in list)
			{
				WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(item2);
				if (!dictionary.ContainsKey(weaponSkinConfig.WeaponSkinType))
				{
					dictionary[weaponSkinConfig.WeaponSkinType] = new List<int>();
				}
				dictionary[weaponSkinConfig.WeaponSkinType].Add(weaponSkinConfig.Id);
			}
		}
		List<WeaponHandBookDynamicData> list3 = new List<WeaponHandBookDynamicData>();
		bool isSkin = CurrentShowType == 1;
		List<int> list4 = new List<int>(dictionary.Keys);
		list4.Sort((int a, int b) => a - b);
		foreach (int item3 in list4)
		{
			List<int> list5 = dictionary[item3];
			WeaponHandBookDynamicData weaponHandBookDynamicData = new WeaponHandBookDynamicData();
			list3.Add(weaponHandBookDynamicData);
			weaponHandBookDynamicData.TitleId = WeaponConfig.Instance.GetWeaponTypeName(item3) ?? "";
			WeaponHandBookDynamicData weaponHandBookDynamicData2 = new WeaponHandBookDynamicData();
			List<WeaponHandBookDynamicLayoutItemData> list6 = new List<WeaponHandBookDynamicLayoutItemData>();
			foreach (int item4 in list5)
			{
				WeaponHandBookDynamicLayoutItemData weaponHandBookDynamicLayoutItemData = new WeaponHandBookDynamicLayoutItemData();
				weaponHandBookDynamicLayoutItemData.IsSkin = isSkin;
				weaponHandBookDynamicLayoutItemData.ItemId = item4;
				list6.Add(weaponHandBookDynamicLayoutItemData);
			}
			weaponHandBookDynamicData2.ItemData = list6;
			list3.Add(weaponHandBookDynamicData2);
		}
		if (list3.Count <= 0)
		{
			RefeshView();
			return;
		}
		List<WeaponHandBookDynamicLayoutItemData> list7 = ((list3.Count > 1) ? list3[1] : null)?.ItemData;
		HandBookModel.Instance.CurrentSelectWeaponHandBookId = ((list7 != null && list7.Count > 0) ? (list7[0]?.ItemId).GetValueOrDefault() : 0);
		WeaponGenericLayout?.RefreshByData(list3.ToArray());
	}

	private void RefeshView()
	{
		if (CurrentShowType == 0)
		{
			GetItem(9).SetUIActive(true);
			GetItem(10).SetUIActive(false);
			RefeshWeaponView();
		}
		if (CurrentShowType == 1)
		{
			GetItem(9).SetUIActive(false);
			GetItem(10).SetUIActive(true);
			RefeshWeaponSkinView();
		}
	}

	private void RefeshWeaponView()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (CurrentId != 0 && WeaponConfig.Instance.GetWeaponConfigByItemId(CurrentId).HasValue)
		{
			GetItem(17).SetUIActive(true);
			WeaponTrialData curData = ((CurrentShowType == 0 && (int)GetExtendToggle(14).GetToggleState() == 1) ? TrialWeaponData.GetFullLevelWeaponData() : TrialWeaponData);
			UpdateWeaponDetail(curData);
			int num = HandBookModel.Instance.GetAllHandBookWeaponIdList().Length;
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(num.ToString(), true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeaponHandBook_Weapon_Name");
		}
	}

	private void UpdateWeaponDetail(WeaponTrialData curData)
	{
		WeaponDetailTipsView.UpdateComponent(curData);
	}

	private void RefeshWeaponSkinView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentId != 0)
		{
			WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(CurrentId);
			GetItem(17).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), weaponSkinConfig.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), weaponSkinConfig.BgDescription);
			int num = HandBookModel.Instance.GetAllHandBookWeaponSkinIdList().Length;
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(num.ToString(), true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeaponHandBook_WeaponSkin_Name");
		}
	}

	private void OnClickWeaponItemCallBack(UUIExtendToggle toggle, int id)
	{
		if (CurrentWeaponToggle != toggle)
		{
			UUIExtendToggle? currentWeaponToggle = CurrentWeaponToggle;
			if (currentWeaponToggle != null)
			{
				currentWeaponToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		CurrentWeaponToggle = toggle;
		if (CurrentId != id)
		{
			ChangeWeapon(id);
			HandBookModel.Instance.CurrentSelectWeaponHandBookId = id;
			CurrentId = id;
			RefeshView();
			ReadWeaponHandBook(id);
		}
	}

	private void ChangeWeapon(int? id = null)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		int skinId = -1;
		if (CurrentShowType == 0 && id.HasValue && id.GetValueOrDefault() != 0)
		{
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(id.Value);
			WeaponTrialData trialWeaponData = TrialWeaponData;
			WeaponConf value = weaponConfigByItemId.Value;
			trialWeaponData.SetTrialId(value.HandBookTrialId);
		}
		if (CurrentShowType == 1 && id.HasValue && id.GetValueOrDefault() != 0)
		{
			WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(id.Value);
			TrialWeaponData.SetTrialId(weaponSkinConfig.HandBookTrialId);
			skinId = id.Value;
		}
		WeaponTrialData weaponInstance = ((CurrentShowType == 0 && (int)GetExtendToggle(14).GetToggleState() == 1) ? TrialWeaponData.GetFullLevelWeaponData() : TrialWeaponData);
		WeaponController.Instance.OnSelectedWeaponChange(weaponInstance, WeaponObserver, WeaponScabbardObserver, skinId, NeedMeshStreaming);
	}

	private void OnClickTabCallBack(UUIExtendToggle toggle, int type)
	{
		UUIExtendToggle? currentTabToggle = CurrentTabToggle;
		if (currentTabToggle != null)
		{
			currentTabToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentTabToggle = toggle;
		CurrentShowType = type;
		if (type == 0)
		{
			FilterBtn?.ClearData(EFilterSortGroupId.WeaponSkinHandBook);
			FilterBtn?.UpdateData(EFilterSortGroupId.WeaponHandBook, WeaponIdList);
		}
		if (type == 1)
		{
			FilterBtn?.ClearData(EFilterSortGroupId.WeaponHandBook);
			FilterBtn?.UpdateData(EFilterSortGroupId.WeaponSkinHandBook, WeaponSkinIdList);
		}
	}

	private void EnterInternalView(EToggleState toggleState)
	{
		if (IsInternal)
		{
			UiViewSequence?.PlaySequence("Off");
			GetItem(15).SetUIActive(true);
			GetItem(2).SetUIActive(true);
			CaptionItem?.SetUiActive(visibility: true);
			RefeshView();
			IsInternal = false;
		}
		else
		{
			UiViewSequence?.PlaySequence("On");
			GetItem(15).SetUIActive(false);
			GetItem(2).SetUIActive(false);
			GetItem(9).SetUIActive(false);
			GetItem(10).SetUIActive(false);
			CaptionItem?.SetUiActive(visibility: false);
			IsInternal = true;
		}
	}

	private void OnFullToggleClick(EToggleState toggleState)
	{
		ChangeWeapon();
		RefeshView();
	}

	protected override void OnBeforeDestroy()
	{
		UiSceneManager.Instance.DestroyWeaponObserver(WeaponObserver);
		WeaponObserver = null;
		UiSceneManager.Instance.DestroyWeaponScabbardObserver(WeaponScabbardObserver);
		WeaponScabbardObserver = null;
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.None);
		FilterBtn?.ClearData(EFilterSortGroupId.WeaponHandBook);
		FilterBtn?.ClearData(EFilterSortGroupId.WeaponSkinHandBook);
	}

	private void ReadWeaponHandBook(int handBookId)
	{
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Weapon, handBookId);
		if (handBookInfo != null && !handBookInfo.IsRead)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Weapon, handBookId);
		}
	}
}
