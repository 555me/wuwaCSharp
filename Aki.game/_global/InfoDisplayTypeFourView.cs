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

public class InfoDisplayTypeFourView : UiTickViewBase
{
	private class EInfoDisplayTypeFourComponents
	{
		public const int InformationBtn = 0;

		public const int InformationTexture = 1;

		public const int Name = 2;

		public const int BackBtn = 3;

		public const int Desc = 4;

		public const int DescItem = 5;

		public const int TimeText = 6;

		public const int BgStampImg = 7;

		public const int PlayItem = 8;

		public const int TimeLineItem = 9;

		public const int Puzzle = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayTypeFourView _003C_003E4__this;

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
			InfoDisplayTypeFourView infoDisplayTypeFourView = _003C_003E4__this;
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
				IOpenSystem obj = infoDisplayTypeFourView.OpenParam as IOpenSystem;
				if (obj != null && obj.FadeBeforeHide)
				{
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__17>(ref val, ref this);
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

	private const float LERP_PERCENTAGE = 0.3f;

	private InfoDisplayAudioPlayer? AudioPlayer;

	private List<UUIItem>? ShowAudioItems;

	private float OriginalHeight;

	public InfoDisplayTypeFourView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickInformationDetailBtn));
		num++;
		span2[num] = (3, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		AudioPlayer = new InfoDisplayAudioPlayer();
		UUIItem item = GetItem(8);
		if (((item != null) ? ((UActorComponent)item).GetOwner() : null) == null)
		{
			return;
		}
		AudioPlayer.Initialize(((UActorComponent)item).GetOwner());
		UUIText text = GetText(6);
		if (text != null)
		{
			AudioPlayer.SetShowTextComponent(text);
		}
		AudioPlayer.SetSpectrumCallBack(OnSpectrumCall);
		ShowAudioItems = new List<UUIItem>();
		UUIItem item2 = GetItem(10);
		if (item2 != null)
		{
			for (int i = 0; i < item2.UIChildren.Num(); i++)
			{
				UUIItem val = item2.UIChildren.Get(i);
				if (val != null)
				{
					ShowAudioItems.Add(val);
					if (i == 0)
					{
						OriginalHeight = val.Height;
					}
				}
			}
		}
		int id = InfoDisplayModel.Instance.CurrentInformationId();
		RefreshElement(id);
		AudioPlayer.Refresh(InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(id));
	}

	private void RefreshElement(int id)
	{
		RefreshShowImg(id);
		RefreshShowText(id);
		RefreshAudioShow(id);
	}

	private void OnSpectrumCall(TArray<float> array, float deltaTime)
	{
		if (ShowAudioItems == null)
		{
			return;
		}
		for (int i = 0; i < array.Num(); i++)
		{
			if (ShowAudioItems.Count > i)
			{
				float height = ShowAudioItems[i].Height;
				string s = array.Get(i).ToString("F1");
				float num = OriginalHeight * float.Parse(s);
				float height2 = MathUtils.Instance.Lerp(height, num, 0.3f);
				ShowAudioItems[i].SetHeight(height2);
			}
		}
	}

	private void RefreshShowImg(int id)
	{
		string[] infoDisplayPictures = InfoDisplayModuleConfig.Instance.GetInfoDisplayPictures(id);
		if (infoDisplayPictures == null || infoDisplayPictures.Length == 0)
		{
			return;
		}
		string text = infoDisplayPictures[0];
		if (text != "")
		{
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				SetTextureByPath(text, texture);
			}
		}
	}

	private void RefreshShowText(int id)
	{
		string infoDisplayTitle = InfoDisplayModuleConfig.Instance.GetInfoDisplayTitle(id);
		UUIText text = GetText(2);
		if (text != null)
		{
			text.SetText(infoDisplayTitle, true);
		}
		string infoDisplayDesc = InfoDisplayModuleConfig.Instance.GetInfoDisplayDesc(id);
		UUIText text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(infoDisplayDesc, true);
		}
	}

	protected override void OnTick(float delta)
	{
		AudioPlayer?.OnTick(delta);
	}

	private void RefreshAudioShow(int id)
	{
		string infoDisplayAudio = InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(id);
		UUIItem item = GetItem(8);
		UUIItem item2 = GetItem(9);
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

	protected override void OnBeforeDestroy()
	{
		AudioPlayer?.Destroy();
		int displayId = InfoDisplayModel.Instance.CurrentInformationId();
		InfoDisplayController.Instance.RequestReadDisplayInfo(displayId);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickInformationDetailBtn()
	{
		int id = InfoDisplayModel.Instance.CurrentInformationId();
		string[] infoDisplayPictures = InfoDisplayModuleConfig.Instance.GetInfoDisplayPictures(id);
		if (infoDisplayPictures != null && infoDisplayPictures.Length != 0)
		{
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(infoDisplayPictures[0]);
			InfoDisplayController.Instance.OpenInfoDisplayImgView();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__17))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
