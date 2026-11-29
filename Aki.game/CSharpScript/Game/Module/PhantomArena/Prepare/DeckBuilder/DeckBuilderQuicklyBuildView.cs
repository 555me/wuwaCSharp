using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderQuicklyBuildView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int DeckLayout = 0;

		public const int DeckGridItem = 1;

		public const int CheckButton = 2;

		public const int ConfirmButton = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderQuicklyBuildView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderQuicklyBuildView deckBuilderQuicklyBuildView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderQuicklyBuildView.Data = deckBuilderQuicklyBuildView.OpenParam as IDeckBuilderQuicklyBuildViewData;
					UUILayoutBase? layoutBase = deckBuilderQuicklyBuildView.GetLayoutBase(0);
					Func<DeckBuilderQuicklyBuildItem> gridProxyCreateFunction = deckBuilderQuicklyBuildView.CreateDeckItem;
					AActor owner = ((UActorComponent)deckBuilderQuicklyBuildView.GetItem(1)).GetOwner();
					deckBuilderQuicklyBuildView.DeckLayout = new GenericLayout<DeckBuilderQuicklyBuildItem, DeckInfo>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					List<int> quicklyBuildDeckList = PhantomArenaConfig.Instance.GetQuicklyBuildDeckList(deckBuilderQuicklyBuildView.Data.ActivityId);
					deckBuilderQuicklyBuildView.DeckList.Clear();
					List<int>.Enumerator enumerator = quicklyBuildDeckList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							DeckInfo deckInfo = PhantomArenaModel.Instance.CreateDeckInfoFromDeckConfigId(current);
							if (deckInfo != null)
							{
								deckBuilderQuicklyBuildView.DeckList.Add(deckInfo);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = deckBuilderQuicklyBuildView.DeckLayout.RefreshByDataAsync(deckBuilderQuicklyBuildView.DeckList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				deckBuilderQuicklyBuildView.SelectDeckByIndex(0);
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

	private IDeckBuilderQuicklyBuildViewData? Data;

	protected List<DeckInfo> DeckList = new List<DeckInfo>();

	protected GenericLayout<DeckBuilderQuicklyBuildItem, DeckInfo>? DeckLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnConfirmButtonClick)),
			(2, new Action(OnCheckButtonClick))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SelectDeckByIndex(int index)
	{
		DeckLayout.SelectGridProxy(index);
	}

	private DeckBuilderQuicklyBuildItem CreateDeckItem()
	{
		return new DeckBuilderQuicklyBuildItem
		{
			OnToggleStateChange = OnItemToggleStateChange
		};
	}

	private void OnItemToggleStateChange(int gridIndex)
	{
		SelectDeckByIndex(gridIndex);
	}

	private void OnConfirmButtonClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomArenaQuicklyBuildConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			int selectedGridIndex = DeckLayout.GetSelectedGridIndex();
			if (selectedGridIndex >= 0)
			{
				DeckInfo obj = DeckList[selectedGridIndex];
				Data?.ConfirmCallback(obj);
				CloseMe();
			}
		};
		bool isNew = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(Data.ActivityId);
		PhantomArenaController.Instance.OpenPhantomArenaConfirmBoxView(confirmBoxDataNew, isNew);
	}

	private void OnCheckButtonClick()
	{
		int selectedGridIndex = DeckLayout.GetSelectedGridIndex();
		if (selectedGridIndex >= 0)
		{
			DeckInfo deckInfo = DeckList[selectedGridIndex];
			PhantomArenaDeckDetailViewData param = new PhantomArenaDeckDetailViewData
			{
				DeckInfo = deckInfo,
				ShowLocked = true,
				ActivityId = Data.ActivityId
			};
			EUiViewName name = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(Data.ActivityId) ? EUiViewName.PhantomArenaDeckDetailViewNew : EUiViewName.PhantomArenaDeckDetailView);
			UiManager.Instance.OpenView(name, param);
		}
	}

	private void OnPhantomArenaCardUnlock(int cardId)
	{
		foreach (DeckBuilderQuicklyBuildItem layoutItem in DeckLayout.GetLayoutItemList())
		{
			layoutItem.RefreshCountText();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Group")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = DeckLayout?.GetLayoutItemByIndex(index)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
