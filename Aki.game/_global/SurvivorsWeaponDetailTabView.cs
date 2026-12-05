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

public class SurvivorsWeaponDetailTabView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeWeaponTotalItemList_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsWeaponDetailTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsWeaponDetailTabView survivorsWeaponDetailTabView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					survivorsWeaponDetailTabView.TotalKillItem = new SurvivorsAttributeItem();
					UUIItem val = LguiUtil.Instance.CopyItem(survivorsWeaponDetailTabView.GetItem(5), ((ULGUIBehaviour)survivorsWeaponDetailTabView.GetVerticalLayout(3)).GetRootSceneComponent());
					UniTask val2 = survivorsWeaponDetailTabView.TotalKillItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeWeaponTotalItemList_003Ed__10>(ref val3, ref this);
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
				survivorsWeaponDetailTabView.TotalKillItem.Refresh(new SurvivorsAttributeUiData
				{
					AttrId = 267,
					Value = 0.0,
					IsRecommend = false
				}, isSelected: false, 0);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsWeaponDetailTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsWeaponDetailTabView survivorsWeaponDetailTabView = _003C_003E4__this;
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
						goto IL_00eb;
					}
					survivorsWeaponDetailTabView.CardItem = new SurvivorsRogueCardBase();
					val2 = survivorsWeaponDetailTabView.CardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsWeaponDetailTabView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				val2 = survivorsWeaponDetailTabView.InitializeWeaponTotalItemList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_00eb;
				IL_00eb:
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = survivorsWeaponDetailTabView.GetLoopScrollViewComponent(4);
				AActor owner = ((UActorComponent)survivorsWeaponDetailTabView.GetItem(5)).GetOwner();
				survivorsWeaponDetailTabView.AttributeScrollView = new LoopScrollView<SurvivorsAttributeItem, ISurvivorsAttributeUiData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), survivorsWeaponDetailTabView.CreateAttributeItemProxy);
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

	private const int ATTRIBUTE_TOTAL_KILL_COUNT_ID = 267;

	private const int SPECIAL_ATTRIBUTE_COUNT = 5;

	private SurvivorsWeaponGainData? WeaponData;

	private SurvivorsRogueCardBase? CardItem;

	private GenericScrollViewNew<SurvivorsWeaponDetailItem, int>? WeaponEvolveScroll;

	private SurvivorsAttributeItem? TotalKillItem;

	private LoopScrollView<SurvivorsAttributeItem, ISurvivorsAttributeUiData>? AttributeScrollView;

	private GenericLayout<SurvivorsWeaponAttributeIconItem, int>? WeaponAttributeIconLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickIconMore)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitializeWeaponTotalItemList_003Ed__10))]
	private UniTask InitializeWeaponTotalItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeWeaponTotalItemList_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeWeaponTotalItemList_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SurvivorsAttributeItem CreateAttributeItemProxy()
	{
		return new SurvivorsAttributeItem();
	}

	protected override void OnStart()
	{
		WeaponEvolveScroll = new GenericScrollViewNew<SurvivorsWeaponDetailItem, int>(GetScrollViewWithScrollbar(1), CreateWeaponGrid);
		WeaponAttributeIconLayout = new GenericLayout<SurvivorsWeaponAttributeIconItem, int>((UUILayoutBase)(object)GetHorizontalLayout(7), CreateWeaponAttributeIcon);
		EventSystem.Instance.Emit(EEventName.SurvivorsRogueWeaponDetailTabViewShow, p1: true);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.SurvivorsRogueWeaponDetailTabViewShow, p1: false);
	}

	private SurvivorsWeaponDetailItem CreateWeaponGrid()
	{
		return new SurvivorsWeaponDetailItem();
	}

	private SurvivorsWeaponAttributeIconItem CreateWeaponAttributeIcon()
	{
		return new SurvivorsWeaponAttributeIconItem();
	}

	public void RefreshByData(SurvivorsWeaponGainData weaponData)
	{
		WeaponData = weaponData;
		int configId = weaponData.ConfigId;
		int currentEvolveId = weaponData.GetCurrentEvolveId();
		RefreshWeaponCard(configId);
		RefreshEvolveInfo(configId, currentEvolveId);
		RefreshAttributeList(configId, (IEnumerable<int>)weaponData.Data.Affixs);
		RefreshWeaponTotalList(weaponData.Data.KillMonsterCount);
		RefreshAttributeIcon();
	}

	public void RefreshWeaponCard(int weaponId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueWeaponCard survivorsRogueWeaponCard = SurvivorsRogueCardDataFactory.CreateGeneralWeapon(weaponId);
		survivorsRogueWeaponCard.TagVisible = false;
		CardItem?.Apply(survivorsRogueWeaponCard);
	}

	public void RefreshEvolveInfo(int weaponId, int weaponEvolveId)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
		List<int> weaponEvolveIdList = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			SurvivorsWeapon value = survivorsWeapon.Value;
			if (num2 >= value.EvolveIdsLength)
			{
				break;
			}
			value = survivorsWeapon.Value;
			Nullable val = value.EvolveIds(num);
			if (val.HasValue)
			{
				List<int> list = weaponEvolveIdList;
				DicIntInt value2 = val.Value;
				list.Add(value2.Key);
			}
			num++;
		}
		GenericScrollViewNew<SurvivorsWeaponDetailItem, int>? weaponEvolveScroll = WeaponEvolveScroll;
		if (weaponEvolveScroll != null)
		{
			UniTaskExtensions.ContinueWith(weaponEvolveScroll.RefreshByDataAsync(weaponEvolveIdList, playGridAnim: true), (Action)(() =>
			{
				RefreshCurrentEvolve(weaponEvolveIdList, weaponEvolveIdList, weaponEvolveId);
			}));
		}
	}

	public void RefreshCurrentEvolve(List<int> weaponEvolveIdList, List<int> unlockEvolveIdList, int currentEvolveId)
	{
		UUIItem val = null;
		List<SurvivorsWeaponDetailItem> scrollItemList = WeaponEvolveScroll.GetScrollItemList();
		for (int i = 0; i < weaponEvolveIdList.Count; i++)
		{
			int num = weaponEvolveIdList[i];
			SurvivorsWeaponDetailItem survivorsWeaponDetailItem = scrollItemList[i];
			bool flag = unlockEvolveIdList.Contains(num);
			survivorsWeaponDetailItem.SetIsLocked(!flag);
			if (num == currentEvolveId)
			{
				val = WeaponEvolveScroll.GetItemByIndex(i);
				survivorsWeaponDetailItem.SetIsCurrentState(state: true);
			}
			else
			{
				survivorsWeaponDetailItem.SetIsCurrentState(state: false);
			}
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			scrollViewWithScrollbar.ScrollTo(val, true);
		}
	}

	public void RefreshWeaponTotalList(int totalKillCount)
	{
		TotalKillItem?.SetValue(totalKillCount);
	}

	private void RefreshAttributeList(int weaponId, IEnumerable<int> weaponAffixs)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (int weaponAffix in weaponAffixs)
		{
			Nullable survivorsWeaponLv = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponLv(weaponAffix);
			SurvivorsWeaponLv value = survivorsWeaponLv.Value;
			double num;
			if (!dictionary.ContainsKey(value.PropertyId))
			{
				num = 0.0;
			}
			else
			{
				value = survivorsWeaponLv.Value;
				num = dictionary[value.PropertyId];
			}
			double num2 = num;
			value = survivorsWeaponLv.Value;
			int num3 = value.PropertyValue / 10000;
			value = survivorsWeaponLv.Value;
			dictionary[value.PropertyId] = num2 + (double)num3;
		}
		SurvivorsRoleGainData roleGainData = SurvivorsRogueModel.Instance.GainData.GetRoleGainData();
		if (roleGainData != null)
		{
			foreach (int affix in roleGainData.Data.Affixs)
			{
				Nullable survivorsRoleLv = SurvivorsRogueConfig.Instance.GetSurvivorsRoleLv(affix);
				SurvivorsRoleLv value2 = survivorsRoleLv.Value;
				if (value2.BuffCategoryType == 2)
				{
					value2 = survivorsRoleLv.Value;
					double num4;
					if (!dictionary.ContainsKey(value2.PropertyId))
					{
						num4 = 0.0;
					}
					else
					{
						value2 = survivorsRoleLv.Value;
						num4 = dictionary[value2.PropertyId];
					}
					double num5 = num4;
					value2 = survivorsRoleLv.Value;
					int num6 = value2.PropertyValue / 10000;
					value2 = survivorsRoleLv.Value;
					dictionary[value2.PropertyId] = num5 + (double)num6;
				}
			}
		}
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
		SurvivorsWeapon value3 = survivorsWeapon.Value;
		HashSet<int> hashSet = new HashSet<int>(value3.GetRecommendPropertyArray());
		List<ISurvivorsAttributeUiData> list = new List<ISurvivorsAttributeUiData>();
		value3 = survivorsWeapon.Value;
		int[] propertyListArray = value3.GetPropertyListArray();
		foreach (int num7 in propertyListArray)
		{
			if (dictionary.ContainsKey(num7))
			{
				double value4 = dictionary[num7];
				list.Add(new SurvivorsAttributeUiData
				{
					AttrId = num7,
					IsRecommend = hashSet.Contains(num7),
					Value = value4,
					IsAddition = true
				});
			}
		}
		list.Sort((ISurvivorsAttributeUiData a, ISurvivorsAttributeUiData b) => (a.IsRecommend != b.IsRecommend) ? ((!a.IsRecommend) ? 1 : (-1)) : (a.AttrId - b.AttrId));
		AttributeScrollView.RefreshByData(list);
	}

	private void RefreshAttributeIcon()
	{
		List<int> list = new List<int>();
		foreach (ISurvivorsWeaponAttributeData weaponSpecialAttribute in WeaponData.GetWeaponSpecialAttributeList())
		{
			list.Add(weaponSpecialAttribute.AttrId);
		}
		if (list.Count > 0)
		{
			int num = ((list.Count > 5) ? 5 : list.Count);
			List<int> list2 = new List<int>();
			for (int i = 0; i < num; i++)
			{
				list2.Add(list[i]);
			}
			WeaponAttributeIconLayout.RefreshByData(list2);
		}
		GetItem(6).SetUIActive(list.Count > 0);
	}

	private void OnClickIconMore()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsWeaponAttributeView, WeaponData);
	}
}
