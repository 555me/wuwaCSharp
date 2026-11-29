using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBdQualityView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemBgYellowLight = 0;

		public const int ItemBgRedLight = 1;

		public const int ItemCaption = 2;

		public const int TextureIcon = 3;

		public const int TextTitle = 4;

		public const int ItemNewAddRoot = 5;

		public const int TextNewAdd = 6;

		public const int LayoutBdBuff = 7;

		public const int ItemBdBuff = 8;

		public const int TextDesc = 9;

		public const int BtnSure = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdQualityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdQualityView trapDefenseBdQualityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)trapDefenseBdQualityView).OnBeforeStartAsync();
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
				trapDefenseBdQualityView.PopupCaption = new PopupCaptionItem(trapDefenseBdQualityView.GetItem(2));
				trapDefenseBdQualityView.PopupCaption.SetCloseCallBack(trapDefenseBdQualityView.OnBtnClose);
				trapDefenseBdQualityView.PopupCaption.SetHelpBtnActive(state: true);
				trapDefenseBdQualityView.PopupCaption.SetHelpCallBack(trapDefenseBdQualityView.OnBtnHelp);
				UUILayoutBase layoutBase = trapDefenseBdQualityView.GetLayoutBase(7);
				UUIItem? item = trapDefenseBdQualityView.GetItem(8);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				trapDefenseBdQualityView.LayoutBdBuff = new GenericLayout<TrapDefenseBdBuffItem, TrapDefenseBdBuffData>(layoutBase, trapDefenseBdQualityView.CreateItemBdBuff, gridActor);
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

	public PopupCaptionItem PopupCaption;

	public TrapDefenseBdData BdData;

	public GenericLayout<TrapDefenseBdBuffItem, TrapDefenseBdBuffData> LayoutBdBuff;

	public TrapDefenseBdQualityViewModel ViewModel = TrapDefenseModel.Instance.ViewModelBdQuality;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnClickBtnSure));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(9),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.TrapDefenseBuff
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
		if (ViewModel.CurSelectBdData != null)
		{
			UpdateData(ViewModel.CurSelectBdData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.OnViewClose();
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(9));
	}

	private void OnClickBtnSure()
	{
		CloseMe();
	}

	public void UpdateData(TrapDefenseBdData data)
	{
		BdData = data;
		UUITexture texture = GetTexture(3);
		SetTextureByPath(data.Config.Icon, texture);
		GetText(4).ShowTextNew(data.Config.Name);
		SetNewQualityMode(ViewModel.IsNewQualityMode);
		UpdateBdBuffQuality();
	}

	public void SetNewQualityMode(bool isNew)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isNew);
		}
	}

	public void UpdateBdBuffQuality()
	{
		ETrapDefenseBdBuffQuality showQuality = ViewModel.ShowQuality;
		List<TrapDefenseBdBuffData> qualityBuffDataList = BdData.GetQualityBuffDataList(showQuality);
		bool flag = qualityBuffDataList.Count > 0;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			int lastIndex = GetSelectGridIndex(qualityBuffDataList);
			LayoutBdBuff.RefreshByData(qualityBuffDataList, () =>
			{
				LayoutBdBuff.SelectGridProxy(Math.Max(lastIndex, 0));
			});
		}
	}

	public int GetSelectGridIndex(List<TrapDefenseBdBuffData> list)
	{
		if (ViewModel.CurSelectBdBuffData != null)
		{
			return list.FindIndex((TrapDefenseBdBuffData item) => item.Id == ViewModel.CurSelectBdBuffData.Id);
		}
		return LayoutBdBuff.GetSelectedGridIndex();
	}

	private TrapDefenseBdBuffItem CreateItemBdBuff()
	{
		return new TrapDefenseBdBuffItem
		{
			OnSelectBuffItemCallback = OnSelectBdBuffItem
		};
	}

	private void OnSelectBdBuffItem(TrapDefenseBdBuffData data, TrapDefenseBdBuffItem _)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.SetCurSelectBdBuffData(data);
		TrapDefenseBdBuff strengthenBeforeConfig = data.GetStrengthenBeforeConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(9), strengthenBeforeConfig.Desc, strengthenBeforeConfig.DescArgs());
	}

	private void OnBtnHelp()
	{
		int helpIdBdSum = TrapDefenseConfig.Instance.GetHelpIdBdSum();
		HelpController.Instance.OpenHelpById(helpIdBdSum);
	}

	private void OnBtnClose()
	{
		CloseMe();
	}
}
