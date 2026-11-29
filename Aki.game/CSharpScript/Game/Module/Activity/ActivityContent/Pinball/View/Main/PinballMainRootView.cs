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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainRootView : PinballMainRootViewBase<PinballMainViewModel>
{
	private enum EComponent
	{
		CaptionItem,
		Content,
		TexPlanet,
		TexPlanetMask,
		TexPlanetChange
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMainRootView pinballMainRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0100;
					}
					val2 = ((PinballMainRootViewBase)pinballMainRootView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				pinballMainRootView.CaptionItem = new PopupCaptionItem();
				pinballMainRootView.CaptionItem.SetCloseCallBack(pinballMainRootView.OnBackBtnClick);
				val2 = pinballMainRootView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)pinballMainRootView.GetItem(0)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0100;
				IL_0100:
				val.GetResult();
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

	public PinballMainRootView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterDefaultChildView()
	{
		IPinballMainRootViewOpenParam pinballMainRootViewOpenParam = OpenParam as IPinballMainRootViewOpenParam;
		DefaultChildViewName = pinballMainRootViewOpenParam.ChildView;
		CheckChildViewParam(pinballMainRootViewOpenParam);
	}

	protected override void OnRegisterContentItem()
	{
		ContentItem = GetItem(1);
	}

	protected override void OnRegisterViewData()
	{
		ViewModel = new PinballMainViewModel();
		ViewModel.ChangePlanetTexture = ChangePlanetTexture;
		ViewModel.ChangePlanetMaskTexture = ChangePlanetMaskTexture;
		ViewModel.ChangePlanetSwitchTexture = ChangePlanetSwitchTexture;
		ViewModel.SetViewTitle = SetViewTitle;
		ViewModel.SetViewIcon = SetViewIcon;
		ViewModel.SetViewHelpId = SetViewHelpId;
		ViewModel.SetViewHelpBtnActive = SetViewHelpBtnActive;
	}

	private void CheckChildViewParam(IPinballMainRootViewOpenParam openParam)
	{
		if (openParam.LevelId.HasValue)
		{
			int value = openParam.LevelId.Value;
			PinballActivityData activityData = PinballModel.Instance.ActivityData;
			int chapterIdByLevel = activityData.GetChapterIdByLevel(value);
			PinballChapterData chapterData = activityData.GetChapterData(chapterIdByLevel);
			PinballLevelRecordData levelData = activityData.GetLevelData(value);
			List<PinballLevelRecordData> levelDataListInChapter = activityData.GetLevelDataListInChapter(value);
			if (levelData != null)
			{
				ViewModel.SetSelectLevelData(levelData);
			}
			if (chapterData != null)
			{
				ViewModel.SetChapterData(chapterData);
			}
			if (levelDataListInChapter.Count > 0)
			{
				ViewModel.SetLevelDataList(levelDataListInChapter);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddHomeBtnExtraCallback();
	}

	protected override void OnBeforeHide()
	{
		PinballActivityData pinballActivityData = PinballModel.Instance?.ActivityData;
		if (pinballActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, pinballActivityData.Id);
		}
	}

	public void ChangePlanetTexture(string path)
	{
		SetTextureByPath(path, GetTexture(2));
	}

	public void ChangePlanetMaskTexture(string path)
	{
		SetTextureByPath(path, GetTexture(3));
	}

	public void ChangePlanetSwitchTexture(string path)
	{
		SetTextureByPath(path, GetTexture(4));
	}

	public void SetViewTitle(string title)
	{
		CaptionItem.SetTitleLocalText(title);
	}

	public void SetViewIcon(string icon)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CaptionItem.SetTitleIconByResourceId(icon));
	}

	public void SetViewHelpId(int helpId)
	{
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(helpId);
		});
	}

	public void SetViewHelpBtnActive(bool bActive)
	{
		CaptionItem.SetHelpBtnActive(bActive);
	}

	private void OnBackBtnClick()
	{
		ViewModel.GetOverrideCloseFunc()?.Invoke();
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__19_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__19_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__19_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}
}
