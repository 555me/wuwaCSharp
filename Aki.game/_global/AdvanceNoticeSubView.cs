using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AdvanceNoticeSubView : ActivitySubViewBase
{
	private class EComponentDefine
	{
		public const int UrlItem = 0;

		public const int UrlButton = 1;

		public const int TopRightSprite = 2;

		public const int ContentRootItem = 3;

		public const int TitleDescText = 4;

		public const int VersionText = 5;

		public const int DateText = 6;

		public const int UrlDescText = 7;

		public const int LeftTexture = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeSubView advanceNoticeSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int id = (advanceNoticeSubView.ActivityBaseData as AdvanceNoticeData).Id;
					AdvertisingPageInfo advertisingPageInfoByActivityId = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoByActivityId(id);
					int key = advertisingPageInfoByActivityId.GetTabIdArrayArray().Length;
					string resourceId = AdvanceNoticeDefine.advanceNoticeGridToPrefab[key];
					advanceNoticeSubView.MultiGridItem = new AdvanceNoticeMultiGridItem(advertisingPageInfoByActivityId.Id);
					UniTask val = advanceNoticeSubView.MultiGridItem.CreateThenShowByResourceIdAsync(resourceId, advanceNoticeSubView.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	protected AdvanceNoticeMultiGridItem? MultiGridItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnUrlButtonClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		MultiGridItem?.PlayAnim();
	}

	protected override void OnRefreshView()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData != null)
		{
			AdvertisingPageInfo advertisingPageInfoByActivityId = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoByActivityId(ActivityBaseData.Id);
			SetTextureByPath(advertisingPageInfoByActivityId.InscriptionPic, GetTexture(8));
			LguiUtil.Instance.SetLocalTextNew(GetText(4), advertisingPageInfoByActivityId.TitleText);
			GetText(5).SetText(advertisingPageInfoByActivityId.TitleVersion, true);
			DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((ActivityBaseData as AdvanceNoticeData).GetUnlockTimeStamp() * TimeUtil.Instance.InverseMillisecond).DateTime;
			string[] array = (advertisingPageInfoByActivityId.IsHalfVersion ? AdvanceNoticeDefine.advanceNoticeHalfVersionDateTextList : AdvanceNoticeDefine.advanceNoticeDateTextList);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), array[dateTime.Month - 1], new _003C_003Ez__ReadOnlySingleElementList<object>(dateTime.Day));
			UUIText text = GetText(7);
			bool flag = advertisingPageInfoByActivityId.PVLinkId > 0;
			((UUIItem)text).SetUIActive(flag);
			((UUIItem)GetSprite(2)).SetUIActive(!flag);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(flag);
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(text, advertisingPageInfoByActivityId.PVText);
			}
		}
	}

	private void OnUrlButtonClick()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData == null || !KuroSdkController.Instance.CanUseSdk())
		{
			return;
		}
		AdvertisingPageInfo advertisingPageInfoByActivityId = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoByActivityId(ActivityBaseData.Id);
		int pVLinkId = advertisingPageInfoByActivityId.PVLinkId;
		if (pVLinkId > 0)
		{
			AdvertisingUrlConfig advertisingUrlConfigById = AdvanceNoticeConfig.Instance.GetAdvertisingUrlConfigById(pVLinkId);
			string text = (KuroSdkController.Instance.GetIfGlobalSdk() ? advertisingUrlConfigById.GlobalLinkUrl : advertisingUrlConfigById.LinkUrl);
			if (!string.IsNullOrEmpty(text))
			{
				KuroSdkController.Instance.OpenWebView("", text, isLandscape: true, WebViewOpenSource.AdvanceNotice);
			}
		}
	}
}
