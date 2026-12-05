using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PhantomInteract;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyTips : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteAssemblyTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteAssemblyTips rouletteAssemblyTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = rouletteAssemblyTips.GetItem(10);
					rouletteAssemblyTips.ItemPanel1 = new RouletteTipsItemPanel();
					UniTask item2 = rouletteAssemblyTips.ItemPanel1.CreateByActorAsync(((UActorComponent)item).GetOwner());
					list.Add(item2);
					UUIItem item3 = rouletteAssemblyTips.GetItem(11);
					rouletteAssemblyTips.ItemPanel2 = new RouletteTipsItemPanel();
					UniTask item4 = rouletteAssemblyTips.ItemPanel2.CreateByActorAsync(((UActorComponent)item3).GetOwner());
					list.Add(item4);
					UUIItem item5 = rouletteAssemblyTips.GetItem(14);
					rouletteAssemblyTips.PhantomInteractRouletteTipsPanel = new PhantomInteractRouletteTipsPanel();
					UniTask item6 = rouletteAssemblyTips.PhantomInteractRouletteTipsPanel.CreateByResourceIdAsync("UiItem_VisionEditExploring", item5);
					list.Add(item6);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private AssemblyTipsData? Data;

	private TipsGetWayPanel? TipsGetWayPanel;

	private RouletteTipsItemPanel? ItemPanel1;

	private RouletteTipsItemPanel? ItemPanel2;

	private PhantomInteractRouletteTipsPanel? PhantomInteractRouletteTipsPanel;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OpenHelpView));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(9);
		TipsGetWayPanel = new TipsGetWayPanel(item);
	}

	protected override void OnBeforeDestroy()
	{
		if (TipsGetWayPanel != null)
		{
			TipsGetWayPanel.Destroy();
			TipsGetWayPanel = null;
		}
		if (ItemPanel1 != null)
		{
			ItemPanel1.Destroy();
			ItemPanel1 = null;
		}
		if (ItemPanel2 != null)
		{
			ItemPanel2.Destroy();
			ItemPanel2 = null;
		}
	}

	public void Refresh(AssemblyTipsData data)
	{
		Data = data;
		RefreshTitle();
		RefreshHelpBtn();
		RefreshBg();
		RefreshDescription();
		RefreshIcon();
		RefreshGetWay();
		RefreshSetItem();
		RefreshNeedItemPanel();
		RefreshAuthorizationItemPanel();
		RefreshPhantomInteractEquipmentPanel();
	}

	private void RefreshTitle()
	{
		GetText(3).ShowTextNew(Data.Title);
	}

	private void OpenHelpView()
	{
		int helpId = Data.HelpId;
		if (helpId != 0)
		{
			HelpController.Instance.OpenHelpById(helpId);
		}
	}

	private void RefreshHelpBtn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int helpId = Data.HelpId;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(helpId != 0);
	}

	private void RefreshBg()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		Nullable itemQualityConfig = InventoryConfig.Instance.GetItemQualityConfig((int)Data.BgQuality);
		QualityInfo value = itemQualityConfig.Value;
		SetTextureByPath(value.RouletteTipsQualityTexPath, texture);
	}

	private void RefreshDescription()
	{
		bool flag = Data.TextMain != "" && Data.TextMain != null;
		((UUIItem)GetText(5)).SetUIActive(flag);
		if (flag)
		{
			GetText(5).ShowTextNew(Data.TextMain);
		}
		bool flag2 = Data.TextSub != "" && Data.TextSub != null;
		GetItem(6).SetUIActive(flag2);
		if (flag2)
		{
			GetText(7).ShowTextNew(Data.TextSub);
		}
	}

	private void RefreshIcon()
	{
		UUITexture textureIcon = GetTexture(2);
		((UUIItem)textureIcon).SetUIActive(false);
		UUISprite spriteIcon = GetSprite(1);
		((UUIItem)spriteIcon).SetUIActive(false);
		if (Data.GridType == ERouletteGridType.EquipItem)
		{
			SetItemIcon(textureIcon, Data.GridId, null, (bool _) =>
			{
				((UUIItem)textureIcon).SetUIActive(true);
			});
		}
		else
		{
			if (Data.IconPath == "")
			{
				return;
			}
			if (Data.IsIconTexture)
			{
				SetTextureByPath(Data.IconPath, textureIcon, null, (bool _) =>
				{
					((UUIItem)textureIcon).SetUIActive(true);
				});
			}
			else
			{
				SetSpriteByPath(Data.IconPath, spriteIcon, setSize: false, null, (bool _) =>
				{
					((UUIItem)spriteIcon).SetUIActive(true);
				});
			}
		}
	}

	private void RefreshGetWay()
	{
		List<IGetWayItemData> getWayData = Data.GetWayData;
		TipsGetWayPanel.SetActive(getWayData.Count > 0);
		if (getWayData != null)
		{
			TipsGetWayPanel.Refresh(getWayData.ToArray());
		}
	}

	private void RefreshSetItem()
	{
		int item = Data.CanSetItemNum.Item1;
		int item2 = Data.CanSetItemNum.Item2;
		GetItem(12).SetUIActive(item2 != 0);
		if (item2 != 0)
		{
			string item3 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_CollectProgress_Text", (string)null), new string[2]
			{
				item.ToString(),
				item2.ToString()
			});
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "Explore_Count", new _003C_003Ez__ReadOnlySingleElementList<object>(item3));
		}
	}

	private void RefreshNeedItemPanel()
	{
		Dictionary<int, int> needItemMap = Data.NeedItemMap;
		ItemPanel1.SetActive(needItemMap.Count != 0);
		if (needItemMap.Count == 0)
		{
			return;
		}
		List<ItemRefreshData> list = new List<ItemRefreshData>();
		foreach (KeyValuePair<int, int> item2 in needItemMap)
		{
			int key = item2.Key;
			int value = item2.Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key);
			string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_CollectProgress_Text", (string)null), new string[2]
			{
				itemCountByConfigId.ToString(),
				value.ToString()
			});
			ItemRefreshData item = new ItemRefreshData
			{
				ItemId = key,
				NeedLock = false,
				Text = text
			};
			list.Add(item);
		}
		ItemPanel1.RefreshItemPanel(list);
	}

	private void RefreshAuthorizationItemPanel()
	{
		List<int> authorization = Data.Authorization;
		ItemPanel2.SetActive(authorization.Count > 0);
		if (authorization.Count == 0)
		{
			return;
		}
		List<ItemRefreshData> list = new List<ItemRefreshData>();
		foreach (int item2 in authorization)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(item2);
			ItemRefreshData item = new ItemRefreshData
			{
				ItemId = item2,
				NeedLock = (itemCountByConfigId <= 0)
			};
			list.Add(item);
		}
		ItemPanel2.RefreshItemPanel(list);
	}

	public void RefreshPhantomInteractEquipmentPanel()
	{
		AssemblyTipsData? data = Data;
		if (data == null || !data.ShowPhantomInteractEquipment)
		{
			PhantomInteractRouletteTipsPanel.SetUiActive(visibility: false);
			return;
		}
		PhantomInteractRouletteTipsPanel.SetUiActive(visibility: true);
		PhantomInteractRouletteTipsPanel.Refresh();
	}
}
