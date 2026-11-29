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

public class AdvanceNoticeNewEnemyTabView : AdvanceNoticeTabViewBase
{
	private class EComponentDefine
	{
		public const int VisionTexture = 0;

		public const int SubTitleText = 1;

		public const int TitleText = 2;

		public const int DescText = 3;

		public const int ElementRootItem = 4;

		public const int SuitCoreSprite = 5;

		public const int SuitCoreBgSprite = 6;

		public const int SuitOuterBgTexture = 7;

		public const int SuitOuterEffectTextureA = 8;

		public const int SuitOuterEffectTextureB = 9;

		public const int SuitNiagara = 10;

		public const int ScrollText = 11;

		public const int TopTitleItem = 12;

		public const int VisionTitleItem = 13;

		public const int VisionTitleText = 14;

		public const int VisionFetterLayout = 15;

		public const int EnemyTitleItem = 16;

		public const int EnemyTitleText = 17;

		public const int FetterSuitLayout = 18;

		public const int ReminderText = 19;

		public const int DescScrollView = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeNewEnemyTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeNewEnemyTabView advanceNoticeNewEnemyTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIText? text = advanceNoticeNewEnemyTabView.GetText(19);
					if (text != null)
					{
						text.ShowTextNew("Advertising_EnemyTips");
					}
					advanceNoticeNewEnemyTabView.VisionFetterLayout = new GenericLayout<AdvanceNoticeSuitItem, string>(advanceNoticeNewEnemyTabView.GetLayoutBase(15), advanceNoticeNewEnemyTabView.CreateFetterItem);
					advanceNoticeNewEnemyTabView.FetterSuitDetailLayout = new GenericLayout<AdvanceNoticeFetterSuitDetailItem, IAdvanceNoticeFetterSuitDetailItemData>(advanceNoticeNewEnemyTabView.GetLayoutBase(18), advanceNoticeNewEnemyTabView.CreateFetterSuitDetailItem);
					UniTask val = ((UiPanelBase)advanceNoticeNewEnemyTabView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private GenericLayout<AdvanceNoticeSuitItem, string>? VisionFetterLayout;

	private GenericLayout<AdvanceNoticeFetterSuitDetailItem, IAdvanceNoticeFetterSuitDetailItemData>? FetterSuitDetailLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUINiagara)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUILayoutBase)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIText)),
			(18, typeof(UUILayoutBase)),
			(19, typeof(UUIText)),
			(20, typeof(UUIScrollViewWithScrollbarComponent))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshView()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabEnemy advertisingTabEnemyById = AdvanceNoticeConfig.Instance.GetAdvertisingTabEnemyById(currentSubTabId);
		switch (advertisingTabEnemyById.Type)
		{
		case 1:
			RefreshEnemyView();
			break;
		case 2:
			RefreshVisionView();
			break;
		case 3:
			RefreshFetterView();
			break;
		}
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(20)).SetScrollProgress(0f);
	}

	protected void RefreshEnemyView()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(false);
		((UUIItem)GetTexture(0)).SetUIActive(true);
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabEnemy advertisingTabEnemyById = AdvanceNoticeConfig.Instance.GetAdvertisingTabEnemyById(currentSubTabId);
		SetTextureByPath(advertisingTabEnemyById.MainPic, GetTexture(0));
		SetLeftText(advertisingTabEnemyById);
		GetItem(12).SetUIActive(true);
		((UUIItem)GetText(11)).SetUIActive(true);
		GetItem(13).SetUIActive(false);
		GetItem(16).SetUIActive(true);
		((ULGUIBehaviour)GetLayoutBase(18)).RootUIComp.Get().SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(11), advertisingTabEnemyById.EnemyDescription);
		LguiUtil.Instance.SetLocalTextNew(GetText(17), "AdvertisingEnemy_Description");
		UUIText? text = GetText(19);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}

	protected void RefreshVisionView()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(false);
		((UUIItem)GetTexture(0)).SetUIActive(true);
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabEnemy advertisingTabEnemyById = AdvanceNoticeConfig.Instance.GetAdvertisingTabEnemyById(currentSubTabId);
		SetTextureByPath(advertisingTabEnemyById.MainPic, GetTexture(0));
		SetLeftText(advertisingTabEnemyById);
		List<string> list = new List<string>();
		foreach (string item in advertisingTabEnemyById.VisionFetterIconListIter())
		{
			list.Add(item);
		}
		VisionFetterLayout.RefreshByData(list);
		GetItem(12).SetUIActive(true);
		((UUIItem)GetText(11)).SetUIActive(true);
		GetItem(13).SetUIActive(true);
		GetItem(16).SetUIActive(true);
		((ULGUIBehaviour)GetLayoutBase(18)).RootUIComp.Get().SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(11), advertisingTabEnemyById.VisionDescription);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "AdvertisingEnemy_Fetter");
		LguiUtil.Instance.SetLocalTextNew(GetText(17), "AdvertisingEnemy_Skill");
		UUIText? text = GetText(19);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}

	protected void RefreshFetterView()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(true);
		((UUIItem)GetTexture(0)).SetUIActive(false);
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabEnemy advertisingTabEnemyById = AdvanceNoticeConfig.Instance.GetAdvertisingTabEnemyById(currentSubTabId);
		SetLeftText(advertisingTabEnemyById);
		SetSpriteByPath(advertisingTabEnemyById.SuitCoreSprite, GetSprite(5), setSize: false);
		SetSpriteByPath(advertisingTabEnemyById.SuitCoreBgSprite, GetSprite(6), setSize: false);
		SetTextureByPath(advertisingTabEnemyById.SuitOuterBgTexture, GetTexture(7));
		FColor val = FColor.FromHex(advertisingTabEnemyById.SuitNiagaraColor);
		FLinearColor val2 = new FLinearColor(ref val);
		GetUiNiagara(10).SetNiagaraVarLinearColor("Color", val2);
		Dictionary<int, string> dictionary = advertisingTabEnemyById.VisionEffectMap();
		List<IAdvanceNoticeFetterSuitDetailItemData> list = new List<IAdvanceNoticeFetterSuitDetailItemData>();
		foreach (KeyValuePair<int, string> item2 in dictionary)
		{
			AdvanceNoticeFetterSuitDetailItemData item = new AdvanceNoticeFetterSuitDetailItemData
			{
				TitleTextData = new TableTextArgNew("AdvertisingEnemy_FetterTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(item2.Key)),
				DescTextData = new TableTextArgNew(item2.Value)
			};
			list.Add(item);
		}
		FetterSuitDetailLayout.RefreshByData(list);
		GetItem(12).SetUIActive(false);
		((UUIItem)GetText(11)).SetUIActive(false);
		((ULGUIBehaviour)GetLayoutBase(18)).RootUIComp.Get().SetUIActive(true);
		UUIText? text = GetText(19);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void SetLeftText(AdvertisingTabEnemy config)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), config.SubTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), config.Title);
		if (StringUtils.IsEmpty(config.Description))
		{
			((UUIItem)GetText(3)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(3)).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), config.Description);
	}

	private AdvanceNoticeSuitItem CreateFetterItem()
	{
		return new AdvanceNoticeSuitItem();
	}

	private AdvanceNoticeFetterSuitDetailItem CreateFetterSuitDetailItem()
	{
		return new AdvanceNoticeFetterSuitDetailItem();
	}
}
