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

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleBossChallengeView : UiViewBase
{
	private enum EComponents
	{
		TexMapDeco,
		TexBg,
		CaptionItem,
		BtnChangeZone,
		SvBossList,
		PnlBossBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleBossChallengeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleBossChallengeView CS_0024_003C_003E8__locals18 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals18.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals18.GetItem(2));
					CS_0024_003C_003E8__locals18.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals18.CloseMe();
					});
					CS_0024_003C_003E8__locals18.CaptionItem.SetHelpBtnActive(state: false);
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals18.GetScrollViewWithScrollbar(4);
					Func<ChronicleBossOutItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals18.InitBossItem;
					UUIItem? item = CS_0024_003C_003E8__locals18.GetItem(5);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					CS_0024_003C_003E8__locals18.BossScroll = new GenericScrollViewNew<ChronicleBossOutItem, ChronicleBossData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					CS_0024_003C_003E8__locals18.ChangeZoneItem = new ChronicleChangeZoneItem
					{
						BlurSourceView = CS_0024_003C_003E8__locals18
					};
					CS_0024_003C_003E8__locals18.ChangeZoneItem.OnChangeZoneClick = CS_0024_003C_003E8__locals18.OnChangeZoneClick;
					UniTask val = CS_0024_003C_003E8__locals18.ChangeZoneItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(3)).GetOwner());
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
				CS_0024_003C_003E8__locals18.OpenZoneId = ((CS_0024_003C_003E8__locals18.OpenParam is int num2) ? num2 : 0);
				CS_0024_003C_003E8__locals18.RefreshAllInfo();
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

	private PopupCaptionItem? CaptionItem;

	private ChronicleChangeZoneItem? ChangeZoneItem;

	private GenericScrollViewNew<ChronicleBossOutItem, ChronicleBossData>? BossScroll;

	private int OpenZoneId;

	public ChronicleBossChallengeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	private ChronicleBossOutItem InitBossItem()
	{
		return new ChronicleBossOutItem
		{
			OnBossItemClick = OnBossItemClick
		};
	}

	private void RefreshAllInfo()
	{
		IReadOnlyList<ChronicleZoneData> zoneDataList = ChronicleModel.Instance.GetZoneDataList();
		if (zoneDataList.Count != 0)
		{
			ChronicleZoneData chronicleZoneData = zoneDataList[0];
			if (OpenZoneId > 0)
			{
				chronicleZoneData = ChronicleModel.Instance.GetZoneData(OpenZoneId) ?? chronicleZoneData;
			}
			ChangeZoneItem?.UpdateZoneList(NoLinq.ToList<ChronicleZoneData>(NoLinq.Where<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)zoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.IsContentVisible(EChronicleContentType.Enemy)))));
			ChangeZoneItem?.Refresh(chronicleZoneData);
			RefreshByZone(chronicleZoneData);
		}
	}

	private void RefreshByZone(ChronicleZoneData zoneData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		SetTextureShowUntilLoaded(zoneConfig.BgImage, GetTexture(1));
		SetTextureShowUntilLoaded(zoneConfig.ZoneLogo, GetTexture(0));
		RefreshBossList(zoneData.ZoneId);
	}

	private void RefreshBossList(int zoneId)
	{
		GenericLayout<ChronicleBossOutItem, ChronicleBossData> genericLayout = BossScroll.GetGenericLayout();
		UUIInturnAnimController? uiAnimController = genericLayout.GetUiAnimController();
		if (uiAnimController != null)
		{
			uiAnimController.Stop();
		}
		foreach (ChronicleBossOutItem scrollItem in BossScroll.GetScrollItemList())
		{
			scrollItem.StopContentAnimation();
		}
		genericLayout.NotifyAnimationEnd();
		List<ChronicleBossData> sortedBossDataListByZone = ChronicleModel.Instance.GetSortedBossDataListByZone(zoneId);
		BossScroll.RefreshByData(sortedBossDataListByZone, null, playGridAnim: true);
	}

	private void OnChangeZoneClick(ChronicleZoneData zoneData)
	{
		OpenZoneId = zoneData.ZoneId;
		RefreshByZone(zoneData);
	}

	private void OnBossItemClick(ChronicleBossData bossData)
	{
		LogReportController.Instance.LogReport(new ChronicleBossClickLogEvent
		{
			i_from_play = bossData.BossId,
			i_status = (bossData.IsLocated ? 1 : 0)
		});
		UiManager.Instance.OpenView(EUiViewName.ChronicleBossPopupView, bossData);
	}
}
