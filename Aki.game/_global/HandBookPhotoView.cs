using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HandBookPhotoView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookPhotoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookPhotoView handBookPhotoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					handBookPhotoView.ShareBtnItem = new ShareBtnItem();
					UniTask val = handBookPhotoView.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)handBookPhotoView.GetItem(12)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private HandBookPhotoData? HandBookPhotoData;

	private ShareBtnItem? ShareBtnItem;

	private int CurIndex;

	public HandBookPhotoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnClickLeftButton)),
			(10, new Action(OnClickRightButton)),
			(2, new Action(OnClickCloseButton)),
			(11, new Action(OnClickCloseButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HandBookPhotoData = OpenParam as HandBookPhotoData;
		if (HandBookPhotoData != null)
		{
			CurIndex = HandBookPhotoData.Index;
			RefreshAllInfoByIndex(CurIndex);
			UpdateShareBtnItem();
		}
	}

	private void UpdateShareBtnItem()
	{
		if (ShareBtnItem == null)
		{
			return;
		}
		ShareBtnItem.SetShareActionId(EShareActionId.HandBookPhoto);
		ShareBtnItem.SetClickCallBack(() =>
		{
			EHandBookTabType handBookType = HandBookPhotoData.HandBookType;
			EShareReportExtraType value = EShareReportExtraType.None;
			switch (handBookType)
			{
			case EHandBookTabType.Geography:
				value = EShareReportExtraType.HandBookGeography;
				break;
			case EHandBookTabType.Quest:
				value = EShareReportExtraType.HandBookQuest;
				break;
			}
			HandBookPhotoData.Index = CurIndex;
			PhotoSaveViewParam param = new PhotoSaveViewParam
			{
				ScreenShot = false,
				IsHiddenBattleView = false,
				ShareId = 15,
				HandBookPhotoData = HandBookPhotoData,
				ReportExtraType = value
			};
			UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
		});
	}

	private void RefreshAllInfoByIndex(int index)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		int count = HandBookPhotoData.TextureList.Count;
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(index != 0);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(index != count - 1);
		UUIText text = GetText(6);
		if (HandBookPhotoData.DateText != null)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "DateOfAcquisition", new _003C_003Ez__ReadOnlySingleElementList<object>(HandBookPhotoData.DateText[index]));
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIText text2 = GetText(5);
		if (HandBookPhotoData.NameText != null)
		{
			((UUIItem)text2).SetUIActive(true);
			text2.SetText(HandBookPhotoData.NameText[index], true);
		}
		else
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIText text3 = GetText(4);
		if (HandBookPhotoData.TypeText != null)
		{
			((UUIItem)text3).SetUIActive(true);
			text3.SetText(HandBookPhotoData.TypeText[index], true);
		}
		else
		{
			((UUIItem)text3).SetUIActive(false);
		}
		UUIText text4 = GetText(8);
		if (HandBookPhotoData.DescrtptionText != null)
		{
			((UUIItem)text4).SetUIActive(true);
			text4.SetText(HandBookPhotoData.DescrtptionText[index], true);
		}
		else
		{
			((UUIItem)text4).SetUIActive(false);
		}
		UUITexture texture = GetTexture(3);
		if (HandBookPhotoData.TextureList != null)
		{
			((UUIItem)texture).SetUIActive(true);
			SetTexture(HandBookPhotoData.TextureList[index]);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void SetTexture(string texturePath)
	{
		SetTextureByPath(texturePath, GetTexture(3));
	}

	private void OnClickLeftButton()
	{
		if (HandBookPhotoData != null && CurIndex != 0)
		{
			CurIndex--;
			Refresh();
		}
	}

	private void OnClickRightButton()
	{
		if (HandBookPhotoData != null && CurIndex != HandBookPhotoData.TextureList.Count - 1)
		{
			CurIndex++;
			Refresh();
		}
	}

	private void Refresh()
	{
		if (HandBookPhotoData.HandBookType == EHandBookTabType.Geography)
		{
			RefreshGeographyPhoto(CurIndex);
		}
		else if (HandBookPhotoData.HandBookType == EHandBookTabType.Chip)
		{
			RefreshChipPhoto(CurIndex);
		}
		else if (HandBookPhotoData.HandBookType == EHandBookTabType.Quest)
		{
			RefreshPlotPhoto(CurIndex);
		}
	}

	private void RefreshChipPhoto(int index)
	{
		string texture = HandBookPhotoData.TextureList[index];
		SetTexture(texture);
	}

	private void RefreshGeographyPhoto(int index)
	{
		ReadGeographyHandBook(index);
		RefreshAllInfoByIndex(index);
	}

	private void ReadGeographyHandBook(int index)
	{
		int id = HandBookPhotoData.ConfigId[index];
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Geography, id);
		if (handBookInfo != null && !handBookInfo.IsRead)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Geography, id);
		}
	}

	private void RefreshPlotPhoto(int index)
	{
		ReadPlotHandBook(index);
		RefreshAllInfoByIndex(index);
	}

	private void ReadPlotHandBook(int index)
	{
		int id = HandBookPhotoData.ConfigId[index];
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Quest, id);
		if (handBookInfo != null && !handBookInfo.IsRead)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Quest, id);
		}
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnPhotoSelect, HandBookPhotoData.ConfigId[CurIndex]);
		HandBookPhotoData = null;
		CurIndex = 0;
	}
}
