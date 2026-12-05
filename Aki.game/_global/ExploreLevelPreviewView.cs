using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExploreLevelPreviewView : UiViewBase
{
	private enum EChildType
	{
		HelpButton,
		LeftButton,
		RightButton,
		UnlockNameText,
		UnlockDescriptionText,
		UnlockSprite,
		LoopScrollView,
		SourceRewardItem,
		LockSprite,
		PreviewItemGridItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreLevelPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreLevelPreviewView exploreLevelPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					exploreLevelPreviewView.PreviewItemGrid = new SmallItemGrid();
					exploreLevelPreviewView.PreviewItemGrid.BindOnExtendToggleClicked(exploreLevelPreviewView.OnPreviewItemGridClicked);
					exploreLevelPreviewView.PreviewItemGrid.BindOnCanExecuteChange((object? obj, bool b, EToggleState state) => false);
					UniTask val = exploreLevelPreviewView.PreviewItemGrid.CreateThenShowByActorAsync(((UActorComponent)exploreLevelPreviewView.GetItem(9)).GetOwner());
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

	private CountryExploreLevelData? CountryExploreLevelData;

	private CountryExploreLevelRewardData? PreviewExploreLevelRewardData;

	private LoopScrollView<ExploreLevelPreviewItem, CountryExploreLevelRewardData>? LoopScrollView;

	private IReadOnlyList<CountryExploreLevelRewardData>? UnlockFunctionExploreLevelRewardDataList;

	private int PreviewIndex;

	private SmallItemGrid? PreviewItemGrid;

	public ExploreLevelPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedHelpButton));
		num++;
		span2[num] = (1, new Action(OnClickedLeftButton));
		num++;
		span2[num] = (2, new Action(OnClickedRightButton));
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

	private void OnPreviewItemGridClicked(MediumItemGridExtendCallback callbackParameter)
	{
		int itemId = (int)callbackParameter.Data;
		ItemController.Instance.OpenItemTipsByItemId(itemId);
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(PreviewExploreLevelRewardData.GetHelpId());
	}

	private void OnClickedLeftButton()
	{
		PreviewIndex = Math.Max(0, PreviewIndex - 1);
		RefreshPreviewDisplay();
	}

	private void OnClickedRightButton()
	{
		PreviewIndex = Math.Min(PreviewIndex + 1, UnlockFunctionExploreLevelRewardDataList.Count - 1);
		RefreshPreviewDisplay();
	}

	protected override void OnStart()
	{
		CountryExploreLevelData = OpenParam as CountryExploreLevelData;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(6);
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		LoopScrollView = new LoopScrollView<ExploreLevelPreviewItem, CountryExploreLevelRewardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateExploreLevelPreviewItem);
		UnlockFunctionExploreLevelRewardDataList = CountryExploreLevelData.GetUnlockFunctionExploreLevelRewardDataList();
		PreviewIndex = GetPreviewExploreLevelRewardDataIndex(CountryExploreLevelData.GetExploreLevel()).GetValueOrDefault();
		RefreshPreviewDisplay();
		RefreshExploreLevelPreviewItemScrollView();
	}

	protected override void OnBeforeDestroy()
	{
		CountryExploreLevelData = null;
		LoopScrollView?.ClearGridProxies();
		LoopScrollView = null;
	}

	private ExploreLevelPreviewItem OnCreateExploreLevelPreviewItem()
	{
		return new ExploreLevelPreviewItem();
	}

	private int? GetPreviewExploreLevelRewardDataIndex(int fromExploreLevel)
	{
		int count = UnlockFunctionExploreLevelRewardDataList.Count;
		for (int i = 0; i < count; i++)
		{
			if (UnlockFunctionExploreLevelRewardDataList[i].GetExploreLevel() > fromExploreLevel)
			{
				return i;
			}
		}
		for (int num = count - 1; num > 0; num--)
		{
			if (UnlockFunctionExploreLevelRewardDataList[num].GetExploreLevel() < fromExploreLevel)
			{
				return num;
			}
		}
		return null;
	}

	private void RefreshPreviewDisplay()
	{
		if (UnlockFunctionExploreLevelRewardDataList.Count > PreviewIndex)
		{
			CountryExploreLevelRewardData exploreLevelRewardData = UnlockFunctionExploreLevelRewardDataList[PreviewIndex];
			RefreshUnlockDisplay(exploreLevelRewardData);
			RefreshPreviewItemGrid(exploreLevelRewardData);
		}
		RefreshButtonVisible();
	}

	private void RefreshUnlockDisplay(CountryExploreLevelRewardData exploreLevelRewardData)
	{
		PreviewExploreLevelRewardData = exploreLevelRewardData;
		if (exploreLevelRewardData.IsShowUnlockSprite())
		{
			SetSpriteByPath(exploreLevelRewardData.GetUnlockSpritePath(), GetSprite(5), setSize: false);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(exploreLevelRewardData.GetScoreNameId(), (string)null);
			UUIText text = GetText(4);
			bool flag = exploreLevelRewardData.GetExploreLevel() <= CountryExploreLevelData.GetExploreLevel();
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "ExploreUnlockRewardText", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "ExploreLockRewardText", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			}
			((UUIItem)GetSprite(8)).SetUIActive(!flag);
			GetText(3).ShowTextNew(exploreLevelRewardData.GetRewardNameId());
		}
	}

	private void RefreshPreviewItemGrid(CountryExploreLevelRewardData exploreLevelRewardData)
	{
		int previewItemConfigId = exploreLevelRewardData.GetPreviewItemConfigId();
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = previewItemConfigId,
			ItemConfigId = previewItemConfigId
		};
		PreviewItemGrid?.Apply(parameters);
	}

	private void RefreshButtonVisible()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int count = UnlockFunctionExploreLevelRewardDataList.Count;
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(PreviewIndex < count - 1);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(PreviewIndex > 0);
	}

	private void RefreshExploreLevelPreviewItemScrollView()
	{
		List<CountryExploreLevelRewardData> allExploreLevelRewardData = CountryExploreLevelData.GetAllExploreLevelRewardData();
		List<CountryExploreLevelRewardData> list = new List<CountryExploreLevelRewardData>();
		for (int i = 1; i < allExploreLevelRewardData.Count; i++)
		{
			list.Add(allExploreLevelRewardData[i]);
		}
		LoopScrollView?.ReloadData(list);
	}
}
