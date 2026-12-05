using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDeleteView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int CancelButton = 0;

		public const int ConfirmButton = 1;

		public const int PhysicalToggle = 2;

		public const int FilterLayout = 3;

		public const int FilterItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardDeleteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardDeleteView deckBuilderCardDeleteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderCardDeleteView.Data = deckBuilderCardDeleteView.OpenParam as IDeckBuilderCardDeleteViewData;
					for (int i = 0; i <= 6; i++)
					{
						ECardElement eCardElement = (ECardElement)i;
						bool flag = deckBuilderCardDeleteView.Data.EnabledElementSet.Contains(eCardElement);
						DeckBuilderCardDeleteFilterItemData item = new DeckBuilderCardDeleteFilterItemData
						{
							Element = eCardElement,
							Enabled = deckBuilderCardDeleteView.Data.EnabledElementSet.Contains(eCardElement),
							Selected = flag
						};
						if (flag)
						{
							deckBuilderCardDeleteView.SelectedElementSet.Add(eCardElement);
						}
						deckBuilderCardDeleteView.FilterDataList.Add(item);
					}
					deckBuilderCardDeleteView.FilterDataList.Sort((IDeckBuilderCardDeleteFilterItemData a, IDeckBuilderCardDeleteFilterItemData b) =>
					{
						if (a.Enabled == b.Enabled)
						{
							if (a.Element == ECardElement.Physical)
							{
								return 1;
							}
							if (b.Element == ECardElement.Physical)
							{
								return -1;
							}
							return a.Element - b.Element;
						}
						return (!a.Enabled) ? 1 : (-1);
					});
					UUILayoutBase? layoutBase = deckBuilderCardDeleteView.GetLayoutBase(3);
					Func<DeckBuilderCardDeleteFilterItem> gridProxyCreateFunction = deckBuilderCardDeleteView.CreateFilterItem;
					AActor owner = ((UActorComponent)deckBuilderCardDeleteView.GetItem(4)).GetOwner();
					deckBuilderCardDeleteView.FilterLayout = new GenericLayout<DeckBuilderCardDeleteFilterItem, IDeckBuilderCardDeleteFilterItemData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = deckBuilderCardDeleteView.FilterLayout.RefreshByDataAsync(deckBuilderCardDeleteView.FilterDataList);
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

	private readonly HashSet<ECardElement> SelectedElementSet = new HashSet<ECardElement>();

	private IDeckBuilderCardDeleteViewData? Data;

	private readonly List<IDeckBuilderCardDeleteFilterItemData> FilterDataList = new List<IDeckBuilderCardDeleteFilterItemData>();

	private GenericLayout<DeckBuilderCardDeleteFilterItem, IDeckBuilderCardDeleteFilterItemData>? FilterLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCancelButtonClick)),
			(1, new Action(OnConfirmButtonClick)),
			(2, new Action<EToggleState>(OnPhysicalToggleClick))
		};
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

	private void OnCancelButtonClick()
	{
		CloseMe();
	}

	private void OnConfirmButtonClick()
	{
		if (SelectedElementSet.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1125");
			return;
		}
		CloseMe();
		Data.DeleteFunc(SelectedElementSet);
	}

	private void OnPhysicalToggleClick(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(2).GetToggleState() == 1)
		{
			SelectedElementSet.Add(ECardElement.Physical);
		}
		else
		{
			SelectedElementSet.Remove(ECardElement.Physical);
		}
	}

	private DeckBuilderCardDeleteFilterItem CreateFilterItem()
	{
		return new DeckBuilderCardDeleteFilterItem
		{
			OnItemToggleStateChange = OnItemToggleStateChange
		};
	}

	private void OnItemToggleStateChange(int gridIndex, EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		IDeckBuilderCardDeleteFilterItemData deckBuilderCardDeleteFilterItemData = FilterDataList[gridIndex];
		if ((int)state == 1)
		{
			SelectedElementSet.Add(deckBuilderCardDeleteFilterItemData.Element);
		}
		else
		{
			SelectedElementSet.Remove(deckBuilderCardDeleteFilterItemData.Element);
		}
	}
}
