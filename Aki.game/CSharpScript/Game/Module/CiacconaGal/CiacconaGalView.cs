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

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int ItemContent = 1;

		public const int BtnMask = 2;

		public const int TextureImage = 3;

		public const int ItemOnGoing = 4;

		public const int ItemContinue = 5;

		public const int BtnHide = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalView ciacconaGalView = _003C_003E4__this;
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
						goto IL_017e;
					}
					ciacconaGalView.GalPanelNormal = new CiacconaGalStepPlayerNormalPanel();
					ciacconaGalView.GalPanelReChoose = new CiacconaGalStepPlayerReChoosePanel();
					ciacconaGalView.CaptionItem = new PopupCaptionItem();
					ciacconaGalView.CiacconaTitleItem = new CiacconaTitleInspirationItem(CiacconaGalModel.Instance.ActivityData);
					UUIItem item = ciacconaGalView.GetItem(1);
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						ciacconaGalView.GalPanelNormal.CreateThenShowByResourceIdAsync("UiItem_PlotReasoningInfoA", item),
						ciacconaGalView.GalPanelReChoose.CreateByResourceIdAsync("UiItem_PlotReasoningInfoB", item),
						ciacconaGalView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalView.GetItem(0)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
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
				val2 = ciacconaGalView.CiacconaTitleItem.CreateThenShowByResourceIdAsync("PnlTimeInfo", ciacconaGalView.CaptionItem.GetToggleRootItem());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_017e;
				IL_017e:
				val.GetResult();
				ciacconaGalView.CaptionItem.SetCloseCallBack(ciacconaGalView.OnExit);
				ciacconaGalView.CaptionItem.SetHelpBtnActive(state: false);
				ciacconaGalView.CaptionItem.SetTitleByTextIdAndArgNew(CiacconaGalTextConfig.GetTextId(1003));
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
	private struct _003CUpdateImageAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalView _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalView ciacconaGalView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalView.CurImagePath = path;
					UniTask val = ciacconaGalView.SetTextureAsync(path, ciacconaGalView.GetTexture(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateImageAsync_003Ed__23>(ref val2, ref this);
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
				((UUIItem)ciacconaGalView.GetTexture(3)).SetUIActive(true);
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

	private CiacconaGalStepPlayerNormalPanel GalPanelNormal;

	private CiacconaGalStepPlayerReChoosePanel GalPanelReChoose;

	private PopupCaptionItem CaptionItem;

	private CiacconaTitleInspirationItem CiacconaTitleItem;

	private LevelSequencePlayer SeqPlayer;

	private int CurStepId;

	private int AudioHandle;

	private string CurImagePath;

	private int MusicHandle;

	private string NextImagePath;

	private bool IsViewHide;

	private bool IsReChoosing;

	private ECiacconaGalPlayerState CurState;

	public CiacconaGalView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickMask));
		num++;
		span2[num] = (6, new Action(HideAvg));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		WarmUpIcon();
		((UUIItem)GetTexture(3)).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CiacconaGalController.Instance.AddOnStepDataUpdate(OnDataUpdate);
		CiacconaGalController.Instance.GalPlayer.AddOnStateChange(OnGalPlayerStateChange);
		CiacconaGalController.Instance.SetGalViewReady(isReady: true);
		int curHandlingChapterId = CiacconaGalController.Instance.GalPlayer.CurHandlingChapterId;
		CiacconaGalChapterData chapterDataById = CiacconaGalModel.Instance.GetChapterDataById(curHandlingChapterId);
		if (!string.IsNullOrEmpty(chapterDataById.MusicEvent))
		{
			MusicHandle = AudioSystem.Instance.PostEvent(chapterDataById.MusicEvent);
		}
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		CiacconaGalController.Instance.SetGalViewReady(isReady: false);
		CiacconaGalController.Instance.GalPlayer.RemoveOnStateChange(OnGalPlayerStateChange);
		CiacconaGalController.Instance.RemoveOnStepDataUpdate(OnDataUpdate);
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 500
			});
		}
		if (MusicHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 500
			});
		}
		EventSystem.Instance.Emit(EEventName.OnCiacconaAvgInspirationChoiceShow, p1: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCiacconaAvgReChoose, (Delegate)new Action<CiacconaGalStepData, CiacconaGalChoiceData>(OnCiacconaAvgReChoose));
		EventSystem.Instance.Add(EEventName.OnCiacconaReChooseConfirm, (Delegate)new Action<CiacconaGalStepData, CiacconaGalChoiceData>(OnCiacconaAvgReChooseConfirm));
		EventSystem.Instance.Add(EEventName.OnCiacconaReChooseCancel, (Action)OnCiacconaAvgReChooseCancel);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaAvgReChoose, (Delegate)new Action<CiacconaGalStepData, CiacconaGalChoiceData>(OnCiacconaAvgReChoose));
		EventSystem.Instance.Remove(EEventName.OnCiacconaReChooseConfirm, (Delegate)new Action<CiacconaGalStepData, CiacconaGalChoiceData>(OnCiacconaAvgReChooseConfirm));
		EventSystem.Instance.Remove(EEventName.OnCiacconaReChooseCancel, (Action)OnCiacconaAvgReChooseCancel);
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void PlayImageChangeAnim(string imagePath)
	{
		NextImagePath = imagePath;
		SeqPlayer?.PlayLevelSequenceByName("Next");
	}

	[AsyncStateMachine(typeof(_003CUpdateImageAsync_003Ed__23))]
	private UniTask UpdateImageAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateImageAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateImageAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void WarmUpIcon()
	{
		ResourceSystem.Instance.Load<UTexture>(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon01"), MemoryTag);
		ResourceSystem.Instance.Load<UTexture>(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon02"), MemoryTag);
		ResourceSystem.Instance.Load<UTexture>(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon03"), MemoryTag);
		ResourceSystem.Instance.Load<UTexture>(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon04"), MemoryTag);
		ResourceSystem.Instance.Load<UTexture>(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon05"), MemoryTag);
	}

	private void ShowAvg()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		IsViewHide = false;
		SeqPlayer?.PlayLevelSequenceByName("Show");
		CaptionItem?.SetUiActive(visibility: true);
		GalPanelNormal?.SetActive(!IsReChoosing);
		if (!IsReChoosing)
		{
			GalPanelNormal?.PlayStart();
		}
		GalPanelReChoose?.SetActive(IsReChoosing);
		if (IsReChoosing)
		{
			GalPanelReChoose?.PlayStart();
		}
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
		OnGalPlayerStateChange(CurState);
	}

	private void OnDataUpdate(int stepId)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		GalPanelNormal.Refresh();
		if (CurStepId == stepId)
		{
			return;
		}
		CurStepId = stepId;
		CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(stepId);
		AudioSystem.Instance.PostEvent("play_ui_ia_com_click_small");
		if (!string.IsNullOrEmpty(stepDataById.ImagePath))
		{
			PlayImageChangeAnim(stepDataById.ImagePath);
		}
		if (string.IsNullOrEmpty(CurImagePath))
		{
			CiacconaGalStepData[] curStepDataList = CiacconaGalModel.Instance.GetCurStepDataList();
			for (int num = curStepDataList.Length - 1; num >= 0; num--)
			{
				CiacconaGalStepData ciacconaGalStepData = curStepDataList[num];
				if (!string.IsNullOrEmpty(ciacconaGalStepData.ImagePath))
				{
					UniTaskExtensions.Forget(UpdateImageAsync(ciacconaGalStepData.ImagePath));
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(stepDataById.AudioEvent))
		{
			if (AudioHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 500
				});
			}
			AudioHandle = AudioSystem.Instance.PostEvent(stepDataById.AudioEvent);
		}
		if (!string.IsNullOrEmpty(stepDataById.MusicState))
		{
			string musicState = stepDataById.MusicState;
			AudioSystem.Instance.SetState("caccona_gal_music", musicState, true);
		}
		if (stepDataById.SubEndingId != 0)
		{
			CiacconaGalSubEndingData subEndingDataById = CiacconaGalModel.Instance.GetSubEndingDataById(stepDataById.SubEndingId);
			if ((!subEndingDataById.IsFinished || subEndingDataById.IsFaked) && subEndingDataById.ShouldExitOnFirstFinish)
			{
				UiViewSequence.HideSequenceName = "Close02";
				UiViewSequence.CloseSequenceName = "Close02";
			}
		}
	}

	private void OnGalPlayerStateChange(ECiacconaGalPlayerState state)
	{
		CurState = state;
		GetItem(4).SetUIActive((state == ECiacconaGalPlayerState.Playing || state == ECiacconaGalPlayerState.Skipping) && !IsViewHide);
		GetItem(5).SetUIActive(state == ECiacconaGalPlayerState.Pausing && !IsViewHide);
	}

	private void OnClickMask()
	{
		if (IsViewHide)
		{
			ShowAvg();
		}
		else
		{
			CiacconaGalController.Instance.GalPlayer.OnClick();
		}
	}

	private void OnCiacconaAvgReChoose(CiacconaGalStepData stepData, CiacconaGalChoiceData choiceData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsViewHide)
		{
			UniTaskExtensions.Forget(GalPanelNormal.PlayCloseAsync());
			GalPanelReChoose.SetActive(visibility: true);
			GalPanelReChoose.PlayStart();
			GalPanelReChoose.Refresh(stepData, choiceData);
			IsReChoosing = true;
		}
	}

	private void OnCiacconaAvgReChooseConfirm(CiacconaGalStepData stepData, CiacconaGalChoiceData choiceData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!IsViewHide)
		{
			GalPanelNormal.SetActive(visibility: true);
			GalPanelNormal.PlayStart();
			UniTaskExtensions.Forget(GalPanelReChoose.PlayCloseAsync());
			stepData.ChosenId = choiceData.Id;
			int toStepId = ((choiceData.ToStepId == 0) ? stepData.NextStepId : choiceData.ToStepId);
			CiacconaGalController.Instance.GalPlayer.TryContinue(toStepId);
			IsReChoosing = false;
		}
	}

	private void OnCiacconaAvgReChooseCancel()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!IsViewHide)
		{
			GalPanelNormal.SetActive(visibility: true);
			GalPanelNormal.PlayStart();
			UniTaskExtensions.Forget(GalPanelReChoose.PlayCloseAsync());
			IsReChoosing = false;
		}
	}

	private void HideAvg()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		IsViewHide = true;
		SeqPlayer?.PlayLevelSequenceByName("Hide");
		CaptionItem?.SetUiActive(visibility: false);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		if (IsReChoosing)
		{
			CiacconaGalStepPlayerReChoosePanel galPanelReChoose = GalPanelReChoose;
			if (galPanelReChoose != null)
			{
				UniTaskExtensions.Forget(galPanelReChoose.PlayCloseAsync());
			}
		}
		else
		{
			CiacconaGalStepPlayerNormalPanel galPanelNormal = GalPanelNormal;
			if (galPanelNormal != null)
			{
				UniTaskExtensions.Forget(galPanelNormal.PlayCloseAsync());
			}
		}
	}

	private void OnExit()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CiacconaAvgExit);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if (CiacconaGalController.Instance.GalPlayer.GetCurState() == ECiacconaGalPlayerState.SubEnding)
			{
				UniTaskExtensions.Forget(CiacconaGalController.Instance.ExitAvg());
			}
			else
			{
				CloseMe();
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnActivitySequenceEmitEvent(string eventName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (eventName == "Change")
		{
			UniTaskExtensions.Forget(UpdateImageAsync(NextImagePath));
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "ChoicesSelect":
		case "FirstChoice":
			return GalPanelNormal.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "Inspiration":
		{
			UUIItem val = CiacconaTitleItem?.GetRootItem();
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
			break;
		}
		}
		return null;
	}
}
