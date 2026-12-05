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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItemTips : UiPanelBase
{
	private enum EComponent
	{
		TexQuality,
		LockItem,
		TxtName,
		TagLayout,
		TagItem,
		BottomScrollView,
		BottomLayout,
		AttrLayout,
		AttrItem,
		DescItem,
		DescLayout,
		SprLine,
		StarContent,
		StarText,
		BtnCombineInfo,
		SelfItem,
		SlotItem,
		CostItem,
		UniqueWeaponItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTips dangoBrawlHandBookItemTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlHandBookItemTips.SlotItem = new DangoBrawlHandBookItemTipsSlot();
					dangoBrawlHandBookItemTips.CostItem = new DangoBrawlOutBackpackCostItem();
					UUIVerticalLayout? verticalLayout = dangoBrawlHandBookItemTips.GetVerticalLayout(7);
					Func<DangoBrawlItemTipsAttrItem> gridProxyCreateFunction = dangoBrawlHandBookItemTips.CreateAttrItem;
					AActor owner = ((UActorComponent)dangoBrawlHandBookItemTips.GetItem(8)).GetOwner();
					dangoBrawlHandBookItemTips.AttrLayout = new GenericLayout<DangoBrawlItemTipsAttrItem, DangoBrawlItemTipsAttrData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UUIVerticalLayout? verticalLayout2 = dangoBrawlHandBookItemTips.GetVerticalLayout(10);
					Func<DangoBrawlItemTipsDescItem> gridProxyCreateFunction2 = dangoBrawlHandBookItemTips.CreateDescItem;
					AActor owner2 = ((UActorComponent)dangoBrawlHandBookItemTips.GetItem(9)).GetOwner();
					dangoBrawlHandBookItemTips.DescLayout = new GenericLayout<DangoBrawlItemTipsDescItem, DangoBrawlItemTipsDescData>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					UUIMultiTemplateLayout? multiTemplateLayout = dangoBrawlHandBookItemTips.GetMultiTemplateLayout(3);
					Func<DangoBrawlOccupationTagItem> gridProxyCreateFunction3 = dangoBrawlHandBookItemTips.CreateTagItem;
					AActor owner3 = ((UActorComponent)dangoBrawlHandBookItemTips.GetItem(4)).GetOwner();
					dangoBrawlHandBookItemTips.TagLayout = new GenericLayout<DangoBrawlOccupationTagItem, int>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction3, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null));
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlHandBookItemTips.SlotItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookItemTips.GetItem(16)).GetOwner()),
						dangoBrawlHandBookItemTips.CostItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookItemTips.GetItem(17)).GetOwner())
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
	private struct _003CRefreshAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTips _003C_003E4__this;

		public DangoBrawlHandBookItemData data;

		private Nullable _003CitemConfig_003E5__2;

		private int _003Ccost_003E5__3;

		private bool _003CisUniqueWeapon_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTips dangoBrawlHandBookItemTips = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0264;
				}
				dangoBrawlHandBookItemTips.ItemData = data;
				_003CitemConfig_003E5__2 = DangoBrawlConfig.Instance.GetItemConfigById(data.ItemId);
				DangoBrawlItem value;
				if (_003CitemConfig_003E5__2.HasValue)
				{
					Nullable itemQualityConfigById = DangoBrawlConfig.Instance.GetItemQualityConfigById(data.ItemQuality);
					LguiUtil.Instance.SetLocalTextNew(dangoBrawlHandBookItemTips.GetText(2), data.ItemName);
					UUIItem? item = dangoBrawlHandBookItemTips.GetItem(1);
					if (item != null)
					{
						item.SetUIActive(!data.IsUnlocked);
					}
					value = _003CitemConfig_003E5__2.Value;
					int occupationId = value.OccupationId;
					Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
					object obj;
					if (!occupationConfigById.HasValue)
					{
						obj = null;
					}
					else
					{
						DangoBrawlOccupation valueOrDefault = occupationConfigById.GetValueOrDefault();
						obj = valueOrDefault.GetTagIdListArray();
					}
					if (obj == null)
					{
						obj = Array.Empty<int>();
					}
					int[] array = (int[])obj;
					value = _003CitemConfig_003E5__2.Value;
					int damage = value.Damage;
					value = _003CitemConfig_003E5__2.Value;
					float cd = (float)value.Cd / 1000f;
					value = _003CitemConfig_003E5__2.Value;
					_003Ccost_003E5__3 = value.Cost;
					value = _003CitemConfig_003E5__2.Value;
					_003CisUniqueWeapon_003E5__4 = value.IsSpeItem;
					List<DangoBrawlItemTipsAttrData> attrList = dangoBrawlHandBookItemTips.GetAttrList(damage, cd, _003Ccost_003E5__3);
					List<DangoBrawlItemTipsDescData> descList = dangoBrawlHandBookItemTips.GetDescList(_003CitemConfig_003E5__2.Value);
					dangoBrawlHandBookItemTips.TagLayout?.RefreshByData(array);
					dangoBrawlHandBookItemTips.AttrLayout?.RefreshByData(attrList);
					dangoBrawlHandBookItemTips.DescLayout?.RefreshByData(descList);
					List<UniTask> list = new List<UniTask>();
					DangoBrawlItemQuality value2 = itemQualityConfigById.Value;
					list.Add(dangoBrawlHandBookItemTips.SetTextureAsync(value2.HandBookBgIcon, dangoBrawlHandBookItemTips.GetTexture(0)));
					if (dangoBrawlHandBookItemTips.SlotItem != null)
					{
						list.Add(dangoBrawlHandBookItemTips.SlotItem.RefreshAsync(data.ItemId));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0264;
				}
				goto end_IL_000e;
				IL_0264:
				val.GetResult();
				dangoBrawlHandBookItemTips.RefreshCostDisplay(_003Ccost_003E5__3);
				value = _003CitemConfig_003E5__2.Value;
				bool flag = !StringUtils.IsBlank(value.StarDesc);
				UUISprite? sprite = dangoBrawlHandBookItemTips.GetSprite(11);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(flag);
				}
				UUIItem? item2 = dangoBrawlHandBookItemTips.GetItem(12);
				if (item2 != null)
				{
					item2.SetUIActive(flag);
				}
				if (flag)
				{
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = dangoBrawlHandBookItemTips.GetText(13);
					value = _003CitemConfig_003E5__2.Value;
					instance.SetLocalTextNew(text, value.StarDesc, dangoBrawlHandBookItemTips.GetStarDescParams(_003CitemConfig_003E5__2.Value));
				}
				UUIButtonComponent? button = dangoBrawlHandBookItemTips.GetButton(14);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(dangoBrawlHandBookItemTips.HasAnyCombineInfo());
					}
				}
				UUIItem? item3 = dangoBrawlHandBookItemTips.GetItem(18);
				if (item3 != null)
				{
					item3.SetUIActive(_003CisUniqueWeapon_003E5__4);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemConfig_003E5__2 = null;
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

	private const string DAMAGE_ICON_PATH = "T_DangoBrawl_TipsIconDamage";

	private const string CD_ICON_PATH = "T_DangoBrawl_TipsIconCd";

	private const string COST_ICON_PATH = "T_DangoBrawl_TipsIconCost";

	private GenericLayout<DangoBrawlItemTipsAttrItem, DangoBrawlItemTipsAttrData>? AttrLayout;

	private GenericLayout<DangoBrawlItemTipsDescItem, DangoBrawlItemTipsDescData>? DescLayout;

	private GenericLayout<DangoBrawlOccupationTagItem, int>? TagLayout;

	private DangoBrawlHandBookItemTipsSlot? SlotItem;

	private DangoBrawlOutBackpackCostItem? CostItem;

	private DangoBrawlHandBookItemData? ItemData;

	private List<DangoBrawlItemTipsAttrData> GetAttrList(int damage, float cd, int cost)
	{
		List<DangoBrawlItemTipsAttrData> list = new List<DangoBrawlItemTipsAttrData>();
		if (damage > 0)
		{
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconDamage"),
				AttrName = "DangoBrawlGeneral_1004",
				AttrValue = damage.ToString()
			});
		}
		if (cd > 0f)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew("DangoBrawlBattleUIText_040", (string)null) ?? "";
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconCd"),
				AttrName = "DangoBrawlGeneral_1005",
				AttrValue = StringUtils.Format(text, new string[1] { cd.ToString("0.#") })
			});
		}
		if (cost > 0)
		{
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconCost"),
				AttrName = "DangoBrawlGeneral_1006",
				AttrValue = cost.ToString()
			});
		}
		return list;
	}

	private string[] GetStringArray(Nullable stringArray)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!stringArray.HasValue)
		{
			return Array.Empty<string>();
		}
		StringArray value = stringArray.Value;
		string[] array = new string[value.ArrayStringLength];
		for (int i = 0; i < value.ArrayStringLength; i++)
		{
			array[i] = value.ArrayString(i) ?? string.Empty;
		}
		return array;
	}

	private List<DangoBrawlItemTipsDescData> GetDescList(DangoBrawlItem itemConfig)
	{
		List<DangoBrawlItemTipsDescData> list = new List<DangoBrawlItemTipsDescData>();
		for (int i = 0; i < itemConfig.SpeEffectDescLength; i++)
		{
			Nullable stringArray = ((i < itemConfig.SpeEffectDescParamLength) ? itemConfig.SpeEffectDescParam(i) : ((Nullable)null));
			list.Add(new DangoBrawlItemTipsDescData
			{
				Desc = (itemConfig.SpeEffectDesc(i) ?? string.Empty),
				DescParams = GetStringArray(stringArray)
			});
		}
		return list;
	}

	private string[] GetStarDescParams(DangoBrawlItem itemConfig)
	{
		string[] array = new string[itemConfig.StarDescParamLength];
		for (int i = 0; i < itemConfig.StarDescParamLength; i++)
		{
			array[i] = itemConfig.StarDescParam(i) ?? string.Empty;
		}
		return array;
	}

	private bool HasAnyCombineInfo()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData == null)
		{
			return false;
		}
		IReadOnlyList<DangoBrawlItemCompose> dangoBrawlAllCompose = DangoBrawlConfig.Instance.GetDangoBrawlAllCompose();
		if (dangoBrawlAllCompose == null)
		{
			return false;
		}
		foreach (DangoBrawlItemCompose item in dangoBrawlAllCompose)
		{
			DangoBrawlItemCompose current = item;
			if (NoLinq.Contains<int>(current.GetNeedItemsBytes(), ItemData.ItemId) || current.ResultItemId == ItemData.ItemId)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnCombineInfoBtnClick));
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

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(13));
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(13));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__19))]
	public UniTask RefreshAsync(DangoBrawlHandBookItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCostDisplay(int cost)
	{
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(cost > 0);
		}
		if (cost > 0 && CostItem != null)
		{
			CostItem.SetCostNum(cost);
		}
	}

	private DangoBrawlItemTipsAttrItem CreateAttrItem()
	{
		return new DangoBrawlItemTipsAttrItem();
	}

	private DangoBrawlItemTipsDescItem CreateDescItem()
	{
		return new DangoBrawlItemTipsDescItem();
	}

	private DangoBrawlOccupationTagItem CreateTagItem()
	{
		return new DangoBrawlOccupationTagItem();
	}

	private void OnCombineInfoBtnClick()
	{
		if (ItemData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
			{
				FocusConfigId = ItemData.ItemId,
				AllowCombine = false,
				UseActData = false,
				ShowIntoSelf = true,
				ShowSelfIntoOther = true
			});
		}
	}
}
