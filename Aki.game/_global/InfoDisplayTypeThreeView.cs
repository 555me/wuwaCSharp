using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayTypeThreeView : UiTickViewBase
{
	private class EInfoDisplayTypeThreeComponents
	{
		public const int Name = 0;

		public const int BgStampImg = 1;

		public const int Desc = 2;

		public const int TimeText = 3;

		public const int BackBtn = 4;

		public const int PlayItem = 5;

		public const int DescItem = 6;

		public const int TimeLineItem = 7;

		public const int TexBg = 8;

		public const int BgMaskItem = 9;

		public const int BgMaskBlack = 10;

		public const int BtnSwitchLeft = 11;

		public const int BtnSwitchRight = 12;

		public const int TextPageCount = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayTypeThreeView _003C_003E4__this;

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
			InfoDisplayTypeThreeView infoDisplayTypeThreeView = _003C_003E4__this;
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
				IOpenSystem obj = infoDisplayTypeThreeView.OpenParam as IOpenSystem;
				if (obj != null && obj.FadeBeforeHide)
				{
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__18>(ref val, ref this);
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

	private InfoDisplayAudioPlayer? AudioPlayer;

	public InfoDisplayTypeThreeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickCloseBtn));
		num++;
		span2[num] = (11, new Action(OnClickSwitchLeftBtn));
		num++;
		span2[num] = (12, new Action(OnClickSwitchRightBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		AudioPlayer = new InfoDisplayAudioPlayer();
		UUIItem item = GetItem(5);
		if (((item != null) ? ((UActorComponent)item).GetOwner() : null) != null)
		{
			AudioPlayer.Initialize(((UActorComponent)item).GetOwner());
			UUIText text = GetText(3);
			if (text != null)
			{
				AudioPlayer.SetShowTextComponent(text);
			}
			int id = InfoDisplayModel.Instance.CurrentInformationId();
			RefreshElement(id);
			AudioPlayer.Refresh(InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(id));
			RefreshPageSwitch();
		}
	}

	protected override void OnBeforeShow()
	{
		int id = InfoDisplayModel.Instance.CurrentInformationId();
		string infoDisplayEntryAudio = InfoDisplayModuleConfig.Instance.GetInfoDisplayEntryAudio(id);
		if (infoDisplayEntryAudio != "")
		{
			AudioSystem.Instance.PostEvent(infoDisplayEntryAudio);
		}
	}

	protected override void OnBeforeHide()
	{
		int id = InfoDisplayModel.Instance.CurrentInformationId();
		string infoDisplayExitAudio = InfoDisplayModuleConfig.Instance.GetInfoDisplayExitAudio(id);
		if (infoDisplayExitAudio != "")
		{
			AudioSystem.Instance.PostEvent(infoDisplayExitAudio);
		}
	}

	private void RefreshElement(int id)
	{
		RefreshShowText(id);
		RefreshBgStamp(id);
		RefreshAudioShow(id);
	}

	private void RefreshAudioShow(int id)
	{
		string infoDisplayAudio = InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(id);
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(7);
		if (infoDisplayAudio != "")
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void RefreshShowText(int id)
	{
		string infoDisplayTitle = InfoDisplayModuleConfig.Instance.GetInfoDisplayTitle(id);
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetText(infoDisplayTitle, true);
		}
		string infoDisplayDesc = InfoDisplayModuleConfig.Instance.GetInfoDisplayDesc(id);
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(infoDisplayDesc, true);
		}
	}

	private void RefreshBgStamp(int id)
	{
		string infoDisplayBgStamp = InfoDisplayModuleConfig.Instance.GetInfoDisplayBgStamp(id);
		UUIItem item = GetItem(9);
		if (infoDisplayBgStamp != "")
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUITexture textureBg = GetTexture(8);
			if (textureBg == null)
			{
				return;
			}
			SetTextureByPath(infoDisplayBgStamp, textureBg, null, (bool success) =>
			{
				if (success)
				{
					((UUITextureBase)textureBg).SetSizeFromTexture();
					((UUIItem)textureBg).SetUIActive(true);
				}
			});
		}
		else if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickSwitchLeftBtn()
	{
		SwitchGroupPage(-1);
	}

	private void OnClickSwitchRightBtn()
	{
		SwitchGroupPage(1);
	}

	private void SwitchGroupPage(int offset)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		InfoDisplayModel instance = InfoDisplayModel.Instance;
		int groupPageIndex = instance.GetGroupPageIndex() + offset;
		int displayId = instance.CurrentInformationId();
		if (instance.SetGroupPageIndex(groupPageIndex))
		{
			InfoDisplayController.Instance.RequestReadDisplayInfo(displayId);
			int id = instance.CurrentInformationId();
			RefreshElement(id);
			AudioPlayer?.Refresh(InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(id));
			RefreshPageSwitch();
		}
	}

	private void RefreshPageSwitch()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		InfoDisplayModel instance = InfoDisplayModel.Instance;
		bool flag = instance.IsInGroupMode();
		int groupPageIndex = instance.GetGroupPageIndex();
		int groupPageCount = instance.GetGroupPageCount();
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag && groupPageIndex > 0);
		}
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(flag && groupPageIndex < groupPageCount - 1);
		}
		UUIText text = GetText(13);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag && text != null)
		{
			text.SetText($"{groupPageIndex + 1}/{groupPageCount}", true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AudioPlayer?.Destroy();
		int displayId = InfoDisplayModel.Instance.CurrentInformationId();
		InfoDisplayController.Instance.RequestReadDisplayInfo(displayId);
	}

	protected override void OnTick(float delta)
	{
		AudioPlayer?.OnTick(delta);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__18))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
