using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuideTutorialTipsView : UiTickViewBase, IStaticVariableResetter
{
	private enum EGuideTutorialTipsView
	{
		TxtName,
		TutorialTypeTex,
		TutorialBtn,
		TimerSlider,
		TxtEvent
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TTimerAction _003C0_003E__ExecuteRealBeforeDestroy;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideTutorialTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideTutorialTipsView guideTutorialTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b7;
				}
				GuideTutorialTipsView guideTutorialTipsView2 = _003C_003E4__this;
				guideTutorialTipsView.TutorialInfo = guideTutorialTipsView.OpenParam as TutorialListInfo;
				if (guideTutorialTipsView.TutorialInfo.OwnerStep != null)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					guideTutorialTipsView.ViewConf = (GuideTutorial)guideTutorialTipsView.TutorialInfo.OwnerStep.ViewData.ViewConf;
					GuideStep config = guideTutorialTipsView.TutorialInfo.OwnerStep.Config;
					guideTutorialTipsView.TotalDuration = config.Duration;
					GuideTutorial value = guideTutorialTipsView.ViewConf.Value;
					int tutorialType = value.TutorialType;
					string tutorialTypeIconPath = TutorialUtils.GetTutorialTypeIconPath((ETutorialType)tutorialType);
					if (!string.IsNullOrEmpty(tutorialTypeIconPath))
					{
						ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(tutorialTypeIconPath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject sprite, string _) =>
						{
							if (((UnrealObject)sprite).IsValid())
							{
								guideTutorialTipsView2.TypeIconSprite = sprite;
							}
							promise.TrySetResult();
						}), 100, guideTutorialTipsView.MemoryTag);
					}
					else
					{
						promise.TrySetResult();
						Log.Instance.Error((ELogModule)50, (ELogAuthor)16, $"图文教程引导组{guideTutorialTipsView.TutorialInfo.OwnerStep.Id}的教程分类组id不合法，找不到对应图标", new ReadOnlySpan<(string, object)>(("不合法的分类组Id", (object)tutorialType)));
					}
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01b7;
				}
				guideTutorialTipsView.OnTutorialHaveFinished();
				goto end_IL_000e;
				IL_01b7:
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

	public TutorialListInfo? TutorialInfo;

	private Nullable ViewConf;

	private int TotalDuration;

	private ULGUISpriteData_BaseObject? TypeIconSprite;

	private static bool RealProcessLock;

	private const int BackupDuration = 5000;

	private static TimerHandle? BackupTimerHandle;

	static GuideTutorialTipsView()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RealProcessLock = false;
		BackupTimerHandle = null;
	}

	public static void ResetStaticDefaultValue()
	{
		RealProcessLock = false;
		BackupTimerHandle = null;
	}

	public GuideTutorialTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OpenGuideTutorialView));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__13))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenGuideTutorialView()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null && rootItem.bIsUIActive && !LoadingModel.Instance.IsLoadingView)
		{
			TutorialInfo.ClickToPopState();
			UiViewSequence.PlaySequence("CloseTips", blockClick: true);
		}
	}

	private void OnStartSequenceEnd(string _)
	{
		TutorialInfo.TipState = ETutorialListType.Timing;
		UiManager.Instance.CloseView(ViewInfo.Name, (bool flag) =>
		{
			GuideModel.Instance.TryShowTutorial();
		});
	}

	private void OnFinishSequenceEnd(string _)
	{
		if (TutorialInfo.TipState == ETutorialListType.Pop)
		{
			CloseMe((bool flag) =>
			{
				GuideModel.Instance.TryShowGuideTutorialView(isFromTips: true);
			});
		}
		else
		{
			OnTutorialHaveFinished();
		}
	}

	protected override void OnStart()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (!ViewConf.HasValue)
		{
			if (!WaitToDestroy)
			{
				OnTutorialHaveFinished();
			}
			return;
		}
		GuideTutorial value = ViewConf.Value;
		string groupName = value.GroupName;
		LguiUtil.Instance.SetLocalTextNew(text, groupName);
		if (TypeIconSprite != null)
		{
			((UUISpriteBase)GetSprite(1)).SetSprite(TypeIconSprite, true);
		}
		value = ViewConf.Value;
		string tutorialTypeTxt = TutorialUtils.GetTutorialTypeTxt((ETutorialType)value.TutorialType);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), tutorialTypeTxt);
		GetSprite(3).SetFillAmount(1f);
		UiViewSequence.AddSequenceFinishEvent("StartTips", OnStartSequenceEnd);
		UiViewSequence.AddSequenceFinishEvent("CloseTips", OnFinishSequenceEnd);
		if (!RealProcessLock)
		{
			RealProcessLock = true;
			TutorialController.Instance.OnTutorialTipExistChanged(isExist: true);
		}
		TimerHandle? backupTimerHandle = BackupTimerHandle;
		if (backupTimerHandle != null)
		{
			backupTimerHandle.Remove();
		}
		BackupTimerHandle = null;
	}

	protected override void OnAfterShow()
	{
		if (TutorialInfo.TipState == ETutorialListType.Tip)
		{
			UiViewSequence.PlaySequence("StartTips");
		}
		else
		{
			UiViewSequence.PlaySequence("StartAtOnce");
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (TutorialInfo.TipState == ETutorialListType.Tip)
		{
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = _003C_003EO._003C0_003E__ExecuteRealBeforeDestroy;
			if (val == null)
			{
				TTimerAction val2 = ExecuteRealBeforeDestroy;
				_003C_003EO._003C0_003E__ExecuteRealBeforeDestroy = val2;
				val = val2;
			}
			BackupTimerHandle = gameplayTimeInstance.Delay(val, 5000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ExecuteRealBeforeDestroy(0f);
		}
	}

	private static void ExecuteRealBeforeDestroy(float deltaTime)
	{
		if (RealProcessLock)
		{
			TutorialController.Instance.OnTutorialTipExistChanged(isExist: false);
			RealProcessLock = false;
		}
		TimerHandle? backupTimerHandle = BackupTimerHandle;
		if (backupTimerHandle != null)
		{
			backupTimerHandle.Remove();
		}
		BackupTimerHandle = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.HideHUD, (Action)OnBattleViewChange);
		EventSystem.Instance.Add(EEventName.ShowHUD, (Action)OnBattleViewChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.HideHUD, (Action)OnBattleViewChange);
		EventSystem.Instance.Remove(EEventName.ShowHUD, (Action)OnBattleViewChange);
	}

	private void OnBattleViewChange()
	{
		SetActive(UiManager.Instance.IsViewShow(EUiViewName.BattleView));
	}

	protected override void OnTick(float delta)
	{
		if (IsShow)
		{
			float fillAmount = TutorialInfo.Duration / (float)TotalDuration;
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				sprite.SetFillAmount(fillAmount);
			}
			if (TutorialInfo.Duration <= 0f && UiViewSequence.CurrentSequenceName != "CloseTips")
			{
				UiViewSequence.StopPrevSequence(needEvent: false);
				UiViewSequence.PlaySequence("CloseTips", blockClick: true);
			}
		}
	}

	private void OnTutorialHaveFinished()
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool _) =>
		{
			TutorialController.Instance.TryOpenAwardUiViewPending();
			GuideModel.Instance.TryShowTutorial();
		});
	}
}
