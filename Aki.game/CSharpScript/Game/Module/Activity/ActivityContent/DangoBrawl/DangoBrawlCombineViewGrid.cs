using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineViewGrid : GridProxyAbstract<DangoBrawlCombineViewGridData>
{
	private enum EHandBookItemComponent
	{
		TexQuality,
		TexIcon,
		GridContent,
		SprGrid,
		TogItem,
		CostItem,
		FinishItem,
		ShopItem,
		Num,
		UniqueWeaponItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineViewGrid _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineViewGrid dangoBrawlCombineViewGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUISprite? sprite = dangoBrawlCombineViewGrid.GetSprite(3);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(false);
					}
					dangoBrawlCombineViewGrid.CostItem = new DangoBrawlViewCost();
					UniTask val = dangoBrawlCombineViewGrid.CostItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCombineViewGrid.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				UUIExtendToggle? extendToggle = dangoBrawlCombineViewGrid.GetExtendToggle(4);
				if (extendToggle != null)
				{
					((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
				}
				if (extendToggle != null)
				{
					extendToggle.CanExecuteChange.Bind((Func<bool>)dangoBrawlCombineViewGrid.OnCanExecuteChange);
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

	public Action<int, UUIItem?>? OnGridClick;

	public Func<int, bool>? IsSelected;

	private DangoBrawlViewCost? CostItem;

	private DangoBrawlCombineViewGridData? Data;

	private readonly List<UUIItem> BlurGridPool = new List<UUIItem>();

	public int ItemId => Data?.ItemId ?? 0;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		BlurGridPool.Clear();
	}

	private bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			return (int)extendToggle.GetToggleState() != 1;
		}
		return true;
	}

	public override void Refresh(DangoBrawlCombineViewGridData data, bool isSelected, int gridIndex)
	{
		RefreshByGridData(data);
	}

	public void RefreshByGridData(DangoBrawlCombineViewGridData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		DangoBrawlItem value = DangoBrawlConfig.Instance.GetItemConfigById(data.ItemId).Value;
		int quality = value.Quality;
		string iconHandBook = value.IconHandBook;
		bool isSpeItem = value.IsSpeItem;
		DangoBrawlItemQuality value2 = DangoBrawlConfig.Instance.GetItemQualityConfigById(quality).Value;
		string handBookSmallItemIcon = value2.HandBookSmallItemIcon;
		SetTextureByPath(handBookSmallItemIcon, GetTexture(0));
		SetTextureByPath(iconHandBook, GetTexture(1));
		CostItem?.BindData(data.ItemId);
		GetItem(6).SetUIActive(data.IsExist);
		GetItem(7).SetUIActive(data.IsShop == true);
		GetItem(9).SetUIActive(isSpeItem);
		SetSelected(IsSelected?.Invoke(data.ItemId) ?? false);
		PanelPos[] posList = DangoBrawlUtil.RotatePanelPosList(data.ItemId, EDangoBrawlRotate.Direction0);
		RefreshBlurGrids(posList);
	}

	private void RefreshBlurGrids(PanelPos[] posList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(3);
		UUIItem item = GetItem(2);
		if (sprite == null || item == null)
		{
			return;
		}
		float height = ((UUIItem)sprite).GetHeight();
		FVector relativeLocation = ((USceneComponent)sprite).RelativeLocation;
		(int MinRow, int MinCol, int MaxRow, int MaxCol) panelPosBound = DangoBrawlUtil.GetPanelPosBound(posList);
		int item2 = panelPosBound.MinCol;
		int item3 = panelPosBound.MaxRow;
		FVector val = new FVector((float)(-item2) * height, (float)item3 * height, 0f);
		((UUIItem)sprite).SetUIActive(false);
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			FVector val2 = new FVector((float)panelPos.ColIndex * height, (float)(-panelPos.RowIndex) * height, 0f);
			FVector val3 = (ref relativeLocation) + (ref val2);
			FVector uIRelativeLocation = (ref val3) + (ref val);
			UUIItem val4 = ((i < BlurGridPool.Count) ? BlurGridPool[i] : null);
			if (val4 == null)
			{
				val4 = LguiUtil.Instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)item);
				BlurGridPool.Add(val4);
			}
			val4.SetUIActive(true);
			val4.SetUIRelativeLocation(uIRelativeLocation);
		}
		for (int j = posList.Length; j < BlurGridPool.Count; j++)
		{
			BlurGridPool[j].SetUIActive(false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(selected: false);
	}

	public void SetSelected(bool selected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public UUIItem? GetNavigationItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null && Data.ItemId > 0)
		{
			OnGridClick?.Invoke(Data.ItemId, GetNavigationItem());
		}
	}
}
