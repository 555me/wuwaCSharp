using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomSelectView(UiViewInfo info) : RogueSelectBaseView(info)
{
	private class EPhantomSelectViewCom
	{
		public const int TopPanelItem = 0;

		public const int PhantomLayout = 1;

		public const int ConfirmBtn = 2;

		public const int ElementPanelItem = 3;

		public const int BtnLeft = 4;

		public const int BtnRight = 5;

		public const int PanelLock = 6;

		public const int PhantomItem = 7;

		public const int PhantomItemLock = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomSelectView phantomSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<IPhantomSelectItemData> list;
				switch (num)
				{
				default:
					RoguelikeModel.Instance.CurrentRogueGainEntry = null;
					phantomSelectView.RoguelikeChooseData = phantomSelectView.OpenParam as RoguelikeChooseData;
					phantomSelectView.ElementPanel = new ElementPanel();
					val2 = phantomSelectView.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)phantomSelectView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cb;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0247;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0247:
					val.GetResult();
					phantomSelectView.PhantomSelectItem.CanToggleStateChange = phantomSelectView.CanToggleStateChange;
					phantomSelectView.PhantomSelectItemLayout = new GenericLayout<RoguelikePhantomSelectDragItem, IPhantomSelectItemData>((UUILayoutBase)(object)phantomSelectView.GetHorizontalLayout(1), phantomSelectView.CreatePhantomSelectDragItem);
					list = new List<IPhantomSelectItemData>();
					for (int i = 0; i < phantomSelectView.RoguelikeChooseData.RogueGainEntryList.Count; i++)
					{
						RogueGainEntry rogueGainEntry = phantomSelectView.RoguelikeChooseData.RogueGainEntryList[i];
						PhantomSelectItemData item = new PhantomSelectItemData
						{
							PhantomId = rogueGainEntry.ConfigId,
							Index = i,
							IsLock = !rogueGainEntry.IsValid
						};
						list.Add(item);
					}
					val2 = phantomSelectView.PhantomSelectItemLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_00ba:
					val.GetResult();
					phantomSelectView.TopPanel = new TopPanel();
					val2 = phantomSelectView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)phantomSelectView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0137;
					IL_01cb:
					val.GetResult();
					phantomSelectView.PhantomSelectItem = new PhantomSelectItem(isRaycastTarget: false);
					val2 = phantomSelectView.PhantomSelectItem.CreateThenShowByActorAsync(((UActorComponent)phantomSelectView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0247;
					IL_0137:
					val.GetResult();
					phantomSelectView.TopPanel.CloseCallback = phantomSelectView.CloseMySelf;
					phantomSelectView.LockItem = new RoguelikePhantomLockItem();
					val2 = phantomSelectView.LockItem.CreateByActorAsync(((UActorComponent)phantomSelectView.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_01cb;
				}
				val.GetResult();
				phantomSelectView.ButtonItem = new ButtonItem(((ULGUIBehaviour)phantomSelectView.GetButton(2)).GetRootComponent());
				phantomSelectView.ButtonItem.SetFunction(phantomSelectView.ConfirmBtn);
				phantomSelectView.ButtonItem.SetShowText("RoguelikeView_13_Text");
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

	protected RoguelikeChooseData? RoguelikeChooseData;

	protected TopPanel? TopPanel;

	protected ElementPanel? ElementPanel;

	protected ButtonItem? ButtonItem;

	private PhantomSelectItem? PhantomSelectItem;

	private GenericLayout<RoguelikePhantomSelectDragItem, IPhantomSelectItemData>? PhantomSelectItemLayout;

	private RoguelikePhantomLockItem? LockItem;

	protected bool IsShowChooseTips;

	private int SelectIndexInternal = -1;

	private int SelectIndex
	{
		get
		{
			return SelectIndexInternal;
		}
		set
		{
			SelectIndexInternal = value;
			int configId = RoguelikeChooseData.RogueGainEntryList[value].ConfigId;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoguelikeSelectPhantomId, configId);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (5, new Action(OnClickBtnRight));
		BtnBindInfo = list2;
	}

	private void OnClickBtnLeft()
	{
		PhantomSelectItemLayout.DeselectCurrentGridProxy();
		if (SelectIndex - 1 < 0)
		{
			SelectIndex = RoguelikeChooseData.RogueGainEntryList.Count - 1;
		}
		else
		{
			SelectIndex--;
		}
		PhantomSelectItemLayout.SelectGridProxy(SelectIndex);
		RefreshPhantom(animSwitch: true);
		RefreshBtnEnableClick();
	}

	private void OnClickBtnRight()
	{
		PhantomSelectItemLayout.DeselectCurrentGridProxy();
		if (SelectIndex + 1 >= RoguelikeChooseData.RogueGainEntryList.Count)
		{
			SelectIndex = 0;
		}
		else
		{
			SelectIndex++;
		}
		PhantomSelectItemLayout.SelectGridProxy(SelectIndex);
		RefreshPhantom(animSwitch: true);
		RefreshBtnEnableClick();
	}

	protected virtual void ConfirmBtn(int _)
	{
		if (SelectIndex < 0)
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)8, "当前没有选中的声骸", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RogueGainEntry currentRogueGainEntry = RoguelikeChooseData.RogueGainEntryList[SelectIndex];
		RoguelikeModel.Instance.CurrentRogueGainEntry = currentRogueGainEntry;
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Phantom);
	}

	protected virtual void RefreshBtnEnableClick()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		RogueGainEntry rogueGainEntry = RoguelikeChooseData.RogueGainEntryList[SelectIndex];
		if (!rogueGainEntry.IsValid)
		{
			Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(rogueGainEntry.ConfigId);
			ButtonItem.SetUiActive(visibility: false);
			RoguelikePhantomLockItem? lockItem = LockItem;
			RoguePokemon value = roguePhantomConfig.Value;
			lockItem.SetTextByTextId(value.UnlockTips);
			LockItem.SetUiActive(visibility: true);
		}
		else
		{
			ButtonItem.SetUiActive(visibility: true);
			LockItem.SetUiActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SelectIndexInternal = GetCacheSelectIndex().GetValueOrDefault();
		PhantomSelectItemLayout.SelectGridProxy(SelectIndex, fireEvent: true);
	}

	private int? GetCacheSelectIndex()
	{
		int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RoguelikeSelectPhantomId, 0);
		if (player != 0)
		{
			int num = -1;
			for (int i = 0; i < RoguelikeChooseData.RogueGainEntryList.Count; i++)
			{
				if (RoguelikeChooseData.RogueGainEntryList[i].ConfigId == player)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				return num;
			}
		}
		return null;
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		TopPanel.Destroy();
		ElementPanel.Destroy();
		RecycleUiPoolActor();
	}

	private bool CanToggleStateChange(bool bState)
	{
		return false;
	}

	private RoguelikePhantomSelectDragItem CreatePhantomSelectDragItem()
	{
		return new RoguelikePhantomSelectDragItem
		{
			OnSelectCallback = OnSelectItem
		};
	}

	private void OnSelectItem(IPhantomSelectItemData entry, bool isSelected)
	{
		if (isSelected)
		{
			PhantomSelectItemLayout.DeselectCurrentGridProxy();
			SelectIndex = entry.Index;
			PhantomSelectItemLayout.SelectGridProxy(SelectIndex);
			RefreshPhantom(animSwitch: true);
			RefreshBtnEnableClick();
		}
	}

	protected override void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		if (isSuccess && bindId == RoguelikeChooseData?.Index)
		{
			if (IsShowChooseTips)
			{
				RogueGainEntry selectRogueGainEntry = RoguelikeChooseData.RogueGainEntryList[SelectIndex];
				UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.RoguePhantomSelectResultView, new RogueSelectResult(newRogueGainEntry, oldRogueGainEntry, selectRogueGainEntry));
			}
			else
			{
				UiManager.Instance.CloseView(ViewInfo.Name);
			}
		}
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	private void Refresh()
	{
		RefreshTopPanel();
		RefreshPhantom();
		RefreshElementPanel();
		RefreshBtnEnableClick();
	}

	protected virtual void RefreshTopPanel()
	{
		TopPanel.RefreshTitle("RoguelikeView_5_Text");
		TopPanel.RefreshSelectTipsText("RoguelikeView_6_Text", false);
		TopPanel.RefreshTabBtn();
	}

	private void RefreshPhantom(bool animSwitch = false)
	{
		RogueGainEntry rogueGainEntry = RoguelikeChooseData.RogueGainEntryList[SelectIndex];
		PhantomSelectItemContextData data = new PhantomSelectItemContextData
		{
			RogueGainEntry = rogueGainEntry,
			RoguelikeInfo = RoguelikeModel.Instance.RogueInfo
		};
		PhantomSelectItem.Update(data);
		if (animSwitch)
		{
			PhantomSelectItem.PlaySequenceByName("Start");
		}
		GetItem(8).SetUIActive(!rogueGainEntry.IsValid);
	}

	protected void RefreshElementPanel()
	{
		ElementPanel.Refresh();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 2 && int.TryParse(configParams[0], out var _))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		PhantomSelectItem phantomSelectItem = PhantomSelectItem;
		if (phantomSelectItem != null)
		{
			if (configParams[1] == "All")
			{
				return new UUIItem[2]
				{
					phantomSelectItem.GetRootItem(),
					phantomSelectItem.GetRootItem()
				};
			}
			if (configParams[1] == "Sub")
			{
				UUIItem val = PhantomSelectItem?.GetSubItem();
				if (val != null)
				{
					return new UUIItem[2] { val, val };
				}
			}
		}
		return null;
	}
}
