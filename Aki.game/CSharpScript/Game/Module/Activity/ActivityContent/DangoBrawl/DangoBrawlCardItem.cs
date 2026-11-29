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

public class DangoBrawlCardItem : GridProxyAbstract<DangoBrawlCardItemData>
{
	private enum EComponent
	{
		TogCommon,
		TexIcon,
		TxtName,
		TxtDescript,
		RefreshBtnItem,
		TexCardBg,
		Recommend,
		TexRing
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCardItem _003C_003E4__this;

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
			DangoBrawlCardItem dangoBrawlCardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlCardItem.CardRefreshBtn = new DangoBrawlCardRefreshBtn();
					UniTask val = dangoBrawlCardItem.CardRefreshBtn.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCardItem.GetItem(4)).GetOwner());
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

	public DangoBrawlCardItemData? Data;

	private int Index;

	private Func<int, bool>? CanToggleExecuteChangeInternal;

	public Action<int>? ClickCardCallBack;

	public Action<int, UUIItem>? ClickCardHyperlinkCallBack;

	private DangoBrawlCardRefreshBtn? CardRefreshBtn;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickCard));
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

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanToggleExecuteChange()));
		CreateSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearHyperlinkBind();
		ClearSequencePlayer();
	}

	private void CreateSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public override void Refresh(DangoBrawlCardItemData data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Index = gridIndex;
		Nullable shopEvtConfigById = DangoBrawlConfig.Instance.GetShopEvtConfigById(data.CardId);
		if (shopEvtConfigById.HasValue)
		{
			DangoBrawlShopEvt value = shopEvtConfigById.Value;
			RefreshHyperlinkBind(value.HyperLinkType);
			value = shopEvtConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			value = shopEvtConfigById.Value;
			SetTextureByPath(value.QualityBg, GetTexture(5));
			value = shopEvtConfigById.Value;
			SetTextureByPath(value.QualityCircle, GetTexture(7));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = shopEvtConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = shopEvtConfigById.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			CardRefreshBtn?.RefreshRemain(data.RemainRefreshCount);
			CardRefreshBtn?.SetRefreshCallback(OnClickRefresh);
			bool interactive = data.RemainRefreshCount > 0;
			CardRefreshBtn?.SetInteractive(interactive);
			string text3 = "";
			value = shopEvtConfigById.Value;
			switch (value.Quality)
			{
			case 4:
				text3 = "StartA";
				break;
			case 5:
				text3 = "StartB";
				break;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				SequencePlayer?.PlaySequencePurely(text3);
			}
			int roleId = ActivityDangoBrawlController.Instance.MyActivityData?.GetRoleId() ?? 0;
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(DangoBrawlRecommendUtil.IsEvtRecommended(data.CardId, roleId));
			}
		}
	}

	private void RefreshHyperlinkBind(int hyperLinkType)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		if (text != null)
		{
			ClearHyperlinkBind();
			if (hyperLinkType == 1)
			{
				text.OnHyperLinkClickCallBack.Bind((Func<string, bool>)OnHyperLinkItemTipsClick);
				text.SetRichText(true);
				text.SetEnableHyperLinksHighlight(true);
				text.bFilterHyperLinks = false;
				text.HyperLinksHoverColor = FColor.FromHex("FED93E4C");
			}
			else
			{
				ActivityDangoBrawlController.Instance.RegisterTermHyperlink(text);
			}
		}
	}

	private void ClearHyperlinkBind()
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(text);
			((FScriptDelegate)text.OnHyperLinkClickCallBack).Unbind();
		}
	}

	private bool OnHyperLinkItemTipsClick(string hyperLinkId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!int.TryParse(hyperLinkId, out var result) || Data == null)
		{
			return false;
		}
		Nullable shopEvtConfigById = DangoBrawlConfig.Instance.GetShopEvtConfigById(Data.CardId);
		if (!shopEvtConfigById.HasValue)
		{
			return true;
		}
		DangoBrawlShopEvt value = shopEvtConfigById.Value;
		int valueOrDefault = value.GetTerm2ItemId(result).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return true;
		}
		UUIText text = GetText(3);
		ClickCardHyperlinkCallBack?.Invoke(valueOrDefault, (UUIItem)(object)text);
		return true;
	}

	public void PlayChooseSeq()
	{
		SequencePlayer?.PlaySequencePurely("ChooseB");
	}

	private void OnClickRefresh()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlCardItemData? data = Data;
		if (data == null || data.RemainRefreshCount > 0)
		{
			UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestEventRefresh(Index));
		}
	}

	private void OnClickCard(EToggleState toggleState)
	{
		ClickCardCallBack?.Invoke(Index);
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = true)
	{
		RefreshToggleState(bSelectOn, bFireEvent);
	}

	private void RefreshToggleState(bool selectOn, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selectOn ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFireEvent, false, false);
	}

	public void BindCanToggleExecuteChange(Func<int, bool> func)
	{
		CanToggleExecuteChangeInternal = func;
	}

	private bool CanToggleExecuteChange()
	{
		return CanToggleExecuteChangeInternal?.Invoke(Index) ?? true;
	}
}
