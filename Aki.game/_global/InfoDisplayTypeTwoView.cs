using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayTypeTwoView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EInfoDisplayTypeTwoComponents
	{
		public const int InformationBtnItem = 0;

		public const int Viewport = 1;

		public const int IndexText = 2;

		public const int RightBtn = 3;

		public const int LeftBtn = 4;

		public const int Desc = 5;

		public const int Name = 6;

		public const int BackBtn = 7;

		public const int RightBtnItem = 8;

		public const int LeftBtnItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayTypeTwoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayTypeTwoView infoDisplayTypeTwoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				IOpenSystem obj = infoDisplayTypeTwoView.OpenParam as IOpenSystem;
				if (obj != null && obj.FadeBeforeHide)
				{
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
				end_IL_000e:;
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

	private const int PICTURE_DISTANCE = -850;

	private int CurrentDataLength;

	private CircleAttachView<string, InfoDisplayCircleAttachItem>? CircleExhibitionView;

	private NoCircleAttachView<string, InfoDisplayNoCircleAttachItem>? NoCircleExhibitionView;

	private readonly int ShowItemNum = 3;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickCloseBtn));
		num++;
		span2[num] = (3, new Action(OnClickRightBtn));
		num++;
		span2[num] = (4, new Action(OnClickLeftBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<AutoAttachItem<string>>(EEventName.ClickDisplayItem, OnClickItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ClickDisplayItem, (Delegate)new Action<AutoAttachItem<string>>(OnClickItem));
	}

	private void OnClickItem(AutoAttachItem<string> item)
	{
		ScrollToItem(item);
	}

	protected override void OnStart()
	{
		int id = InfoDisplayModel.Instance.CurrentInformationId();
		InitView(id);
		RefreshLeftRightBtnShowState(id);
		RefreshElement(id);
	}

	private void InitView(int id)
	{
		CircleExhibitionView?.Clear();
		NoCircleExhibitionView?.Clear();
		CircleExhibitionView = null;
		NoCircleExhibitionView = null;
		string[] infoDisplayPictures = InfoDisplayModuleConfig.Instance.GetInfoDisplayPictures(id);
		if (infoDisplayPictures == null)
		{
			return;
		}
		UUIItem item = GetItem(1);
		if (((item != null) ? ((UActorComponent)item).GetOwner() : null) == null)
		{
			return;
		}
		if (infoDisplayPictures.Length < ShowItemNum)
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
			if (val != null)
			{
				NoCircleExhibitionView = new NoCircleAttachView<string, InfoDisplayNoCircleAttachItem>((AActor)(object)val);
				UUIItem item2 = GetItem(0);
				if (((item2 != null) ? ((UActorComponent)item2).GetOwner() : null) != null)
				{
					AActor owner2 = ((UActorComponent)item2).GetOwner();
					AUIBaseActor val2 = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
					if (val2 != null)
					{
						NoCircleExhibitionView.CreateItems((AActor)(object)val2, -850f, CreateNoCircleItem);
					}
				}
				NoCircleExhibitionView.DisableDragEvent();
				NoCircleExhibitionView.ReloadView(infoDisplayPictures.Length, infoDisplayPictures);
			}
		}
		else
		{
			AActor owner3 = ((UActorComponent)item).GetOwner();
			AUIBaseActor val3 = (AUIBaseActor)(object)((owner3 is AUIBaseActor) ? owner3 : null);
			if (val3 != null)
			{
				CircleExhibitionView = new CircleAttachView<string, InfoDisplayCircleAttachItem>((AActor)(object)val3);
				UUIItem item3 = GetItem(0);
				if (((item3 != null) ? ((UActorComponent)item3).GetOwner() : null) != null)
				{
					AActor owner4 = ((UActorComponent)item3).GetOwner();
					AUIBaseActor val4 = (AUIBaseActor)(object)((owner4 is AUIBaseActor) ? owner4 : null);
					if (val4 != null)
					{
						CircleExhibitionView.CreateItems((AActor)(object)val4, -850f, CreateCircleItem);
					}
				}
				CircleExhibitionView.DisableDragEvent();
				CircleExhibitionView.ReloadView(infoDisplayPictures.Length, infoDisplayPictures);
			}
		}
		CurrentDataLength = infoDisplayPictures.Length;
		UUIItem? item4 = GetItem(0);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		RefreshIndexText();
	}

	private void RefreshLeftRightBtnShowState(int id)
	{
		string[] infoDisplayPictures = InfoDisplayModuleConfig.Instance.GetInfoDisplayPictures(id);
		if (infoDisplayPictures != null)
		{
			bool uIActive = infoDisplayPictures.Length > 1;
			UUIItem? item = GetItem(8);
			UUIItem item2 = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
		}
	}

	private InfoDisplayCircleAttachItem CreateCircleItem(AActor actor, int index, int showNum)
	{
		return new InfoDisplayCircleAttachItem(actor);
	}

	private InfoDisplayNoCircleAttachItem CreateNoCircleItem(AActor actor, int index, int showNum)
	{
		return new InfoDisplayNoCircleAttachItem(actor);
	}

	private void RefreshElement(int id)
	{
		RefreshShowText(id);
		RefreshIndexText();
	}

	private void RefreshShowText(int id)
	{
		string infoDisplayTitle = InfoDisplayModuleConfig.Instance.GetInfoDisplayTitle(id);
		UUIText text = GetText(6);
		if (text != null)
		{
			text.SetText(infoDisplayTitle, true);
		}
		string infoDisplayDesc = InfoDisplayModuleConfig.Instance.GetInfoDisplayDesc(id);
		UUIText text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(infoDisplayDesc, true);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickRightBtn()
	{
		AttachToItem(1);
	}

	private void OnClickLeftBtn()
	{
		AttachToItem(-1);
	}

	private void AttachToItem(int direction)
	{
		if (NoCircleExhibitionView != null)
		{
			NoCircleExhibitionView.AttachToNextItem(direction);
		}
		else if (CircleExhibitionView != null)
		{
			CircleExhibitionView.AttachToNextItem(direction);
		}
	}

	private void ScrollToItem(AutoAttachItem<string> item)
	{
		if (NoCircleExhibitionView != null)
		{
			NoCircleExhibitionView.ScrollToItem((InfoDisplayNoCircleAttachItem)item);
		}
		else if (CircleExhibitionView != null)
		{
			CircleExhibitionView.ScrollToItem((InfoDisplayCircleAttachItem)item);
		}
		RefreshIndexText();
	}

	private void RefreshIndexText()
	{
		int num = 0;
		if (NoCircleExhibitionView != null)
		{
			num = NoCircleExhibitionView.GetCurrentSelectIndex();
		}
		else if (CircleExhibitionView != null)
		{
			num = CircleExhibitionView.GetCurrentSelectIndex();
		}
		string text = $"{num + 1}/{CurrentDataLength}";
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		int displayId = InfoDisplayModel.Instance.CurrentInformationId();
		InfoDisplayController.Instance.RequestReadDisplayInfo(displayId);
		CircleExhibitionView?.Clear();
		NoCircleExhibitionView?.Clear();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__25))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
