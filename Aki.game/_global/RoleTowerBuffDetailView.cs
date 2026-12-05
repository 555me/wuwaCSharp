using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerBuffDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int BtnClose = 0;

		public const int UiItemItemTips = 1;

		public const int BtnLeft = 2;

		public const int BuffItemScroll = 3;

		public const int UiItemItemBaseB = 4;

		public const int BtnRight = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerBuffDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerBuffDetailView roleTowerBuffDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerBuffDetailView.TipsContent = new ItemTipsComponentContentComponent();
					UniTask val = roleTowerBuffDetailView.TipsContent.CreateByActorAsync(((UActorComponent)roleTowerBuffDetailView.GetItem(1)).GetOwner());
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

	private GenericScrollViewNew<RoleTowerBuffDetailItem, RoleTowerBuffDetailItemData>? BuffList;

	private ItemTipsComponentContentComponent? TipsContent;

	private int CurTokenId;

	private readonly List<int> TokenIds = new List<int>();

	private new RoleTowerBuffDetailViewParams? OpenParam => base.OpenParam as RoleTowerBuffDetailViewParams;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickClose)),
			(2, new Action(OnClickLeft)),
			(5, new Action(OnClickRight))
		};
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

	protected override void OnStart()
	{
		BuffList = new GenericScrollViewNew<RoleTowerBuffDetailItem, RoleTowerBuffDetailItemData>(GetScrollViewWithScrollbar(3), CreateItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		CollectTokenIds();
		CurTokenId = OpenParam?.SelectTokenId ?? 0;
		if (!TokenIds.Contains(CurTokenId))
		{
			CurTokenId = ((TokenIds.Count > 0) ? TokenIds[0] : 0);
		}
		bool uIActive = TokenIds.Count > 1;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
		RefreshList();
		RefreshDetail();
	}

	private void CollectTokenIds()
	{
		TokenIds.Clear();
		foreach (RoleTowerTokenCount lastSettleGainToken in RoleTowerModel.Instance.GetLastSettleGainTokens())
		{
			if (RoleTowerModel.Instance.GetTokenCfg(lastSettleGainToken.TokenId).HasValue && !TokenIds.Contains(lastSettleGainToken.TokenId))
			{
				TokenIds.Add(lastSettleGainToken.TokenId);
			}
		}
		int num = OpenParam?.SelectTokenId ?? 0;
		if (TokenIds.Count == 0 && num > 0)
		{
			TokenIds.Add(num);
		}
	}

	private RoleTowerBuffDetailItem CreateItem()
	{
		RoleTowerBuffDetailItem roleTowerBuffDetailItem = new RoleTowerBuffDetailItem();
		roleTowerBuffDetailItem.SetClickCallback(OnClickToken);
		return roleTowerBuffDetailItem;
	}

	private void RefreshList()
	{
		List<RoleTowerBuffDetailItemData> list = new List<RoleTowerBuffDetailItemData>();
		foreach (int tokenId in TokenIds)
		{
			list.Add(new RoleTowerBuffDetailItemData
			{
				TokenId = tokenId,
				IsSelected = (tokenId == CurTokenId)
			});
		}
		BuffList?.RefreshByData(list, RefreshContentAlign);
	}

	private void RefreshContentAlign()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (BuffList == null)
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UActorComponent val = (UActorComponent)obj;
		ELGUILayoutAlignmentType align = (ELGUILayoutAlignmentType)(BuffList.IsExpand ? 3 : 4);
		UUIHorizontalLayout val2 = (UUIHorizontalLayout)(object)((val is UUIHorizontalLayout) ? val : null);
		if (val2 == null)
		{
			UUIGridLayout val3 = (UUIGridLayout)(object)((val is UUIGridLayout) ? val : null);
			if (val3 != null)
			{
				val3.SetAlign(align);
			}
		}
		else
		{
			val2.SetAlign(align);
		}
	}

	private void RefreshDetail()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(CurTokenId);
		if (!tokenCfg.HasValue || TipsContent == null)
		{
			TipsContent?.SetActive(visibility: false);
			return;
		}
		RoleTowerToken value = tokenCfg.Value;
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(value.ItemId);
		if (tipsDataById == null)
		{
			TipsContent.SetActive(visibility: false);
			return;
		}
		if (tipsDataById is TipsMaterialData tipsMaterialData)
		{
			tipsMaterialData.Num = RoleTowerModel.Instance.GetTokenCount(CurTokenId);
		}
		TipsContent.Refresh(tipsDataById);
		TipsContent.SetTipsNumShow(isShow: true);
	}

	private void OnClickToken(int tokenId)
	{
		CurTokenId = tokenId;
		RefreshList();
		RefreshDetail();
	}

	private void OnClickLeft()
	{
		ShiftSelect(-1);
	}

	private void OnClickRight()
	{
		ShiftSelect(1);
	}

	private void ShiftSelect(int delta)
	{
		if (TokenIds.Count != 0)
		{
			int num = Math.Max(0, TokenIds.IndexOf(CurTokenId));
			num = (num + delta + TokenIds.Count) % TokenIds.Count;
			CurTokenId = TokenIds[num];
			RefreshList();
			RefreshDetail();
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
