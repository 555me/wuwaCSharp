using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

public class KurotatoCardInfoItem : UiPanelBase
{
	private class EChildComp
	{
		public const int TextureQuality = 0;

		public const int TextureIcon = 1;

		public const int TextName = 2;

		public const int TextProp = 3;

		public const int MultiTemplateScrollViewInfo = 4;

		public const int PanelItemAttr = 5;

		public const int PanelRecommend = 6;

		public const int ToggleLock = 7;

		public const int PanelTag = 8;

		public const int ToggleTag = 9;

		public const int PanelType = 10;

		public const int PanelDone = 11;

		public const int TextType = 12;

		public const int VerticalTipsLeft = 13;

		public const int VerticalTipsRight = 14;

		public const int PanelTipsLeft = 15;

		public const int PanelTipsRight = 16;

		public const int PanelDes = 17;

		public const int PanelWeaponAttr = 18;

		public const int PanelInfoDes = 19;

		public const int SpriteItemBg = 20;

		public const int TextLimitNum = 21;

		public const int PanelLimitNum = 22;

		public const int SpriteDone = 23;

		public const int NiagaraFxGlow = 24;

		public const int SpriteUpgrade = 25;

		public const int PanelWeaponTag = 26;

		public const int SpriteWeaponTagBg = 27;

		public const int SpriteWeaponTagIcon = 28;

		public const int TogglePreview = 29;

		public const int DescriptionItem = 30;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuildTagItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoCardInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoCardInfoItem kurotatoCardInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoCardInfoItem.BuildTagItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoCardInfoItem.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuildTagItem_003Ed__16>(ref val2, ref this);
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
				kurotatoCardInfoItem.BuildTagItem.SetClickCb(kurotatoCardInfoItem.OnClickBuildTag);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoCardInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoCardInfoItem kurotatoCardInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoCardInfoItem.CreateBuildTagItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private const int INFINITE_STACK_COUNT = 999;

	private IKurotatoCardItemData? Data;

	private MultiTemplateScrollView? AttrMultiScrollView;

	private readonly List<IMultiTemplateGridData> AttrScrollDataList = new List<IMultiTemplateGridData>();

	private readonly KurotatoWeaponTagItem BuildTagItem = new KurotatoWeaponTagItem();

	private GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>? BuildLeftInfoLayout;

	private GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>? BuildRightInfoLayout;

	private Action<int, bool>? LockToggleCb;

	private Action<EToggleState>? BuildTagClickCb;

	private Action<bool, IReadOnlyList<IKurotatoAttrPreviewDelta>>? AttrPreviewCb;

	protected override void OnRegisterComponent()
	{
		int num = 31;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (14, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUINiagara));
		num2++;
		span[num2] = (25, typeof(UUISprite));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUISprite));
		num2++;
		span[num2] = (28, typeof(UUISprite));
		num2++;
		span[num2] = (29, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnToggleClickLock));
		num++;
		span2[num] = (29, new Action<EToggleState>(OnTogglePreviewState));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CreateAttrMultiScrollView();
		CreateBuildInfoPanel();
		RegisterTextPropTermExplanation();
		CloseBuildInfo();
		UUIExtendToggle? extendToggle = GetExtendToggle(29);
		if (extendToggle != null)
		{
			extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPreviewHoverEnter);
		}
		if (extendToggle != null)
		{
			extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)OnPreviewHoverExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterTextPropTermExplanation()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(3),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Kurotato
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	[AsyncStateMachine(typeof(_003CCreateBuildTagItem_003Ed__16))]
	private UniTask CreateBuildTagItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildTagItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildTagItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateAttrMultiScrollView()
	{
		AttrMultiScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(4));
	}

	private void CreateBuildInfoPanel()
	{
		BuildLeftInfoLayout = new GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>((UUILayoutBase)(object)GetVerticalLayout(13), () => new KurotatoPopupWeaponBuildItem());
		BuildRightInfoLayout = new GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>((UUILayoutBase)(object)GetVerticalLayout(14), () => new KurotatoPopupWeaponBuildItem());
	}

	public void Refresh(IKurotatoCardItemData data)
	{
		Data = data;
		if (data.CardType == EKurotatoCardType.Weapon)
		{
			RefreshWeaponData();
		}
		else
		{
			RefreshItemInfo();
		}
	}

	public void SetLockToggleCb(Action<int, bool> cb)
	{
		LockToggleCb = cb;
	}

	public void SetBuildTagClickCb(Action<EToggleState> cb)
	{
		BuildTagClickCb = cb;
	}

	public void SetAttrPreviewCb(Action<bool, IReadOnlyList<IKurotatoAttrPreviewDelta>> cb)
	{
		AttrPreviewCb = cb;
	}

	public void ClearAttrPreviewSelection()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(29);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void OnTogglePreviewState(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (Info.Instance.IsInTouch())
		{
			if ((int)state == 1)
			{
				AttrPreviewCb?.Invoke(arg1: true, BuildPreviewDeltas());
			}
			else
			{
				AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
			}
		}
	}

	private void OnPreviewHoverEnter(EToggleState state)
	{
		if (!Info.Instance.IsInTouch())
		{
			AttrPreviewCb?.Invoke(arg1: true, BuildPreviewDeltas());
		}
	}

	private void OnPreviewHoverExit(EToggleState state)
	{
		if (!Info.Instance.IsInTouch())
		{
			AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
		}
	}

	private IReadOnlyList<IKurotatoAttrPreviewDelta> BuildPreviewDeltas()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoAttrPreviewDelta> list = new List<IKurotatoAttrPreviewDelta>();
		if (Data == null || Data.CardType == EKurotatoCardType.Weapon)
		{
			return list;
		}
		Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(Data.Id);
		if (!itemConfigByItemId.HasValue)
		{
			return list;
		}
		KurotatoItem value = itemConfigByItemId.Value;
		foreach (IKurotatoAttrDisplay itemAttrPreview in KurotatoUtil.GetItemAttrPreviewList(new List<int>(value.EffectIter())))
		{
			list.Add(new KurotatoAttrPreviewDelta
			{
				PropertyId = itemAttrPreview.PropertyId,
				ValueStr = itemAttrPreview.Text
			});
		}
		value = itemConfigByItemId.Value;
		foreach (var itemAttrLockPreview in KurotatoUtil.GetItemAttrLockPreviewList(new List<int>(value.EffectIter())))
		{
			list.Add(new KurotatoAttrPreviewDelta
			{
				PropertyId = itemAttrLockPreview.PropertyId,
				ValueStr = "",
				LockValue = itemAttrLockPreview.LockValue
			});
		}
		return list;
	}

	private void RefreshItemInfo()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoItem value = instance.GetItemConfigByItemId(Data.Id).Value;
		List<IKurotatoAttrDisplay> itemAttrDisplayList = KurotatoUtil.GetItemAttrDisplayList(new List<int>(value.EffectIter()), colorCompare: true);
		string cardDesc = KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter()));
		AttrScrollDataList.Clear();
		foreach (IKurotatoAttrDisplay item in itemAttrDisplayList)
		{
			AttrScrollDataList.Add(new AttrInfoItemData(item));
		}
		AttrScrollDataList.Add(new DesItemData(cardDesc));
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(AttrScrollDataList);
		AttrMultiScrollView.RefreshByData(context);
		BuildTagItem.SetUiActive(visibility: false);
		bool flag = !StringUtils.IsEmpty(value.Tag);
		GetItem(10).SetUIActive(flag);
		GetItem(11).SetUIActive(Data.HasBuy);
		((UUIItem)GetSprite(23)).SetUIActive(Data.HasBuy);
		((UUIItem)GetText(3)).SetUIActive(true);
		GetItem(17).SetUIActive(itemAttrDisplayList.Count == 0);
		UUIItem val = ((ULGUIBehaviour)GetMultiTemplateScrollViewComponent(4)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(itemAttrDisplayList.Count > 0);
		}
		KurotatoQuality value2 = instance.GetQualityByQuality(value.Quality).Value;
		SetTextureByPath(value2.CardQualityTexture, GetTexture(0));
		SetTextureByPath(value.Icon, GetTexture(1));
		((UUIItem)GetSprite(20)).SetColor(FColor.FromHex(value2.QualityBoxColor));
		UUINiagara? uiNiagara = GetUiNiagara(24);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetColor(FColor.FromHex(value2.ItemGridNiagaraColor));
		}
		GetText(2).ShowTextNew(value.Name);
		((UUIItem)GetText(2)).SetColor(FColor.FromHex(value2.QualityColor));
		GetText(3).SetText(KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter())), true);
		if (flag)
		{
			GetText(12).ShowTextNew(value.Tag);
		}
		GetItem(6).SetUIActive(Data.IsRecommend);
		((ULGUIBehaviour)GetExtendToggle(7)).GetRootComponent().SetUIActive(Data.ShowLock && !Data.HasBuy);
		GetExtendToggle(7).SetToggleState((EToggleState)(!Data.HasLock), false, false, false);
		RefreshHoldNum();
		((UUIItem)GetSprite(25)).SetUIActive(false);
		GetItem(26).SetUIActive(false);
	}

	public void RefreshHoldNum()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && Data.CardType != EKurotatoCardType.Weapon)
		{
			Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(Data.Id);
			if (itemConfigByItemId.HasValue)
			{
				KurotatoModel instance = KurotatoModel.Instance;
				KurotatoItem value = itemConfigByItemId.Value;
				int holdItemCount = instance.GetHoldItemCount(value.Id);
				UUIItem? item = GetItem(22);
				value = itemConfigByItemId.Value;
				item.SetUIActive(value.MaxStackCount < 999);
				UUIText? text = GetText(21);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(holdItemCount);
				defaultInterpolatedStringHandler.AppendLiteral("/");
				value = itemConfigByItemId.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.MaxStackCount);
				text.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
			}
		}
	}

	private void RefreshWeaponData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoWeapon value = instance.GetWeaponConfigByWeaponId(Data.Id).Value;
		KurotatoWeaponGroup value2 = instance.GetWeaponGroupConfigByWeaponId(Data.Id).Value;
		bool flag = false;
		using (IEnumerator<int> enumerator = value2.WeaponBuildIdsIter().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				flag = true;
			}
		}
		BuildTagItem.SetUiActive(flag);
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(Data.HasBuy);
		((UUIItem)GetSprite(23)).SetUIActive(Data.HasBuy);
		((UUIItem)GetText(3)).SetUIActive(true);
		GetItem(17).SetUIActive(false);
		UUIItem val = ((ULGUIBehaviour)GetMultiTemplateScrollViewComponent(4)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(true);
		}
		KurotatoQuality value3 = instance.GetQualityByQuality(value.Quality).Value;
		SetTextureByPath(value3.CardQualityTexture, GetTexture(0));
		SetTextureByPath(value2.Icon, GetTexture(1));
		((UUIItem)GetSprite(20)).SetColor(FColor.FromHex(value3.QualityBoxColor));
		UUINiagara? uiNiagara = GetUiNiagara(24);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetColor(FColor.FromHex(value3.ItemGridNiagaraColor));
		}
		GetText(2).ShowTextNew(value.Name);
		((UUIItem)GetText(2)).SetColor(FColor.FromHex(value3.QualityColor));
		GetText(3).SetText(KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter())), true);
		GetItem(6).SetUIActive(Data.IsRecommend);
		((ULGUIBehaviour)GetExtendToggle(7)).GetRootComponent().SetUIActive(Data.ShowLock && !Data.HasBuy);
		GetExtendToggle(7).SetToggleState((EToggleState)(!Data.HasLock), false, false, false);
		GetItem(22).SetUIActive(false);
		int id = Data.Id;
		List<IKurotatoAttrDisplay> weaponPropertyDisplayList = KurotatoUtil.GetWeaponPropertyDisplayList(new List<int>(value.ShowPropertyIter()), id);
		if (!string.IsNullOrEmpty(value.AttackDes))
		{
			string cardDesc = KurotatoUtil.GetCardDesc(value.AttackDes, new List<string>(value.AttackDesParamIter()), id, 0, colorCompare: true);
			Nullable propertyById = instance.GetPropertyById(7);
			KurotatoAttrDisplay kurotatoAttrDisplay = new KurotatoAttrDisplay();
			object obj;
			KurotatoProperty valueOrDefault;
			if (!propertyById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = propertyById.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			kurotatoAttrDisplay.Icon = (string)obj;
			kurotatoAttrDisplay.Text = cardDesc;
			int propertyId;
			if (!propertyById.HasValue)
			{
				propertyId = 0;
			}
			else
			{
				valueOrDefault = propertyById.GetValueOrDefault();
				propertyId = valueOrDefault.Id;
			}
			kurotatoAttrDisplay.PropertyId = propertyId;
			weaponPropertyDisplayList.Insert(0, kurotatoAttrDisplay);
		}
		AttrScrollDataList.Clear();
		foreach (IKurotatoAttrDisplay item in weaponPropertyDisplayList)
		{
			AttrScrollDataList.Add(new WeaponAttrInfoItemData(item));
		}
		string cardDesc2 = KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter()), id);
		AttrScrollDataList.Add(new DesItemData(cardDesc2));
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(AttrScrollDataList);
		AttrMultiScrollView.RefreshByData(context);
		CloseBuildInfo();
		List<IKurotatoWeaponBuildData> list = new List<IKurotatoWeaponBuildData>();
		foreach (int item2 in value2.WeaponBuildIdsIter())
		{
			list.Add(new KurotatoWeaponBuildData
			{
				BuildId = item2,
				WeaponId = Data.Id
			});
		}
		BuildTagItem.SetChecked(isChecked: false);
		if (flag)
		{
			BuildTagItem.Refresh(list);
		}
		SetComposeUpgradeVisible(visible: false);
		GetItem(26).SetUIActive(true);
		UUISprite sprite = GetSprite(27);
		UUISprite sprite2 = GetSprite(28);
		bool hasBuy = Data.HasBuy;
		Nullable val2 = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(hasBuy, ref val2);
		bool hasBuy2 = Data.HasBuy;
		val2 = ((UUIItem)sprite2).changeColor;
		((UUIItem)sprite2).SetChangeColor(hasBuy2, ref val2);
	}

	public void SetComposeUpgradeVisible(bool visible)
	{
		((UUIItem)GetSprite(25)).SetUIActive(visible);
	}

	public void RefreshBuildTagLevel()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null || Data.CardType != EKurotatoCardType.Weapon)
		{
			return;
		}
		Nullable weaponGroupConfigByWeaponId = KurotatoConfig.Instance.GetWeaponGroupConfigByWeaponId(Data.Id);
		bool flag = false;
		KurotatoWeaponGroup value;
		if (weaponGroupConfigByWeaponId.HasValue)
		{
			value = weaponGroupConfigByWeaponId.Value;
			using IEnumerator<int> enumerator = value.WeaponBuildIdsIter().GetEnumerator();
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		List<IKurotatoWeaponBuildData> list = new List<IKurotatoWeaponBuildData>();
		value = weaponGroupConfigByWeaponId.Value;
		foreach (int item in value.WeaponBuildIdsIter())
		{
			list.Add(new KurotatoWeaponBuildData
			{
				BuildId = item,
				WeaponId = Data.Id
			});
		}
		BuildTagItem.Refresh(list);
		RefreshBuildInfoByCheckedTags();
	}

	public void RefreshBuildInfoByCheckedTags()
	{
		if (Data.CardType != EKurotatoCardType.Weapon)
		{
			return;
		}
		if (!BuildTagItem.IsChecked())
		{
			CloseBuildInfo();
			return;
		}
		List<IKurotatoWeaponBuildData> dataList = BuildTagItem.GetDataList();
		if (dataList == null || dataList.Count == 0)
		{
			CloseBuildInfo();
			return;
		}
		KurotatoModel instance = KurotatoModel.Instance;
		List<IKurotatoWeaponBuildInfoPanel> list = new List<IKurotatoWeaponBuildInfoPanel>();
		foreach (IKurotatoWeaponBuildData item in dataList)
		{
			list.Add(new KurotatoWeaponBuildInfoPanel
			{
				BuildId = item.BuildId,
				BuildLevel = instance.GetWeaponBuildLevelByBuildId(item.BuildId)
			});
		}
		ShowBuildInfoLeft(list);
	}

	public void ClearBuildTagSelection()
	{
		BuildTagItem.SetChecked(isChecked: false);
		CloseBuildInfo();
	}

	private void OnClickBuildTag(List<IKurotatoWeaponBuildData> dataList, EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RefreshBuildInfoByCheckedTags();
		BuildTagClickCb?.Invoke(state);
	}

	public void ShowBuildInfoLeft(List<IKurotatoWeaponBuildInfoPanel> data)
	{
		BuildLeftInfoLayout.SetActive(bActive: true);
		BuildRightInfoLayout.SetActive(bActive: false);
		BuildLeftInfoLayout.RefreshByData(data);
	}

	public void ShowBuildInfoRight(List<IKurotatoWeaponBuildInfoPanel> data)
	{
		BuildRightInfoLayout.SetActive(bActive: true);
		BuildLeftInfoLayout.SetActive(bActive: false);
		BuildRightInfoLayout.RefreshByData(data);
	}

	public void CloseBuildInfo()
	{
		BuildLeftInfoLayout.SetActive(bActive: false);
		BuildRightInfoLayout.SetActive(bActive: false);
	}

	private void OnToggleClickLock(EToggleState state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		LockToggleCb?.Invoke(Data.SelectionId, (int)state == 1);
	}

	public bool HasBuildTag()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null || Data.CardType != EKurotatoCardType.Weapon)
		{
			return false;
		}
		Nullable weaponGroupConfigByWeaponId = KurotatoConfig.Instance.GetWeaponGroupConfigByWeaponId(Data.Id);
		if (!weaponGroupConfigByWeaponId.HasValue)
		{
			return false;
		}
		KurotatoWeaponGroup value = weaponGroupConfigByWeaponId.Value;
		using (IEnumerator<int> enumerator = value.WeaponBuildIdsIter().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return true;
			}
		}
		return false;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "ShopRecommend":
		{
			UUIItem item2 = GetItem(6);
			if (item2 == null)
			{
				return null;
			}
			return new UUIItem[2] { item2, item2 };
		}
		case "ShopCardLock":
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(7);
			UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "ShopBuildTag":
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(9);
			UUIItem val2 = ((extendToggle2 != null) ? ((ULGUIBehaviour)extendToggle2).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "ShopCardDes":
		{
			UUIItem item = GetItem(30);
			if (item == null)
			{
				return null;
			}
			return new UUIItem[2] { item, item };
		}
		default:
			return null;
		}
	}
}
