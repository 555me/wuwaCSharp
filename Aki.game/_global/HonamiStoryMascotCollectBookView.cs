using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryMascotCollectBookView : UiViewBase
{
	public enum EMascotCollectBookType
	{
		Mascot,
		Stage
	}

	private enum EMascotCollectBookComponent
	{
		ItemCaption,
		MascotToggle,
		StageToggle,
		ContentPanelRoot,
		TalkPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMascotCollectBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMascotCollectBookView honamiStoryMascotCollectBookView = _003C_003E4__this;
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
						goto IL_0282;
					}
					val2 = ((UiPanelBase)honamiStoryMascotCollectBookView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				honamiStoryMascotCollectBookView.ActivityData = HonamiStoryModel.Instance.GetActivityData();
				honamiStoryMascotCollectBookView.PopupCaption = new PopupCaptionItem(honamiStoryMascotCollectBookView.GetItem(0));
				honamiStoryMascotCollectBookView.PopupCaption.SetCloseCallBack(honamiStoryMascotCollectBookView.OnBtnClose);
				honamiStoryMascotCollectBookView.PopupCaption.SetHelpBtnActive(state: true);
				honamiStoryMascotCollectBookView.PopupCaption.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(440);
				});
				List<UniTask> list = new List<UniTask>();
				honamiStoryMascotCollectBookView.MascotToggle = new MascotCollectBookToggleItem();
				list.Add(honamiStoryMascotCollectBookView.MascotToggle.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMascotCollectBookView.GetItem(1)).GetOwner()));
				honamiStoryMascotCollectBookView.MascotToggle.SetSelectType(EMascotCollectBookType.Mascot);
				honamiStoryMascotCollectBookView.MascotToggle.BindToggleCallBack(honamiStoryMascotCollectBookView.OnSelectType);
				honamiStoryMascotCollectBookView.StageToggle = new MascotCollectBookToggleItem();
				list.Add(honamiStoryMascotCollectBookView.StageToggle.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMascotCollectBookView.GetItem(2)).GetOwner()));
				honamiStoryMascotCollectBookView.StageToggle.SetSelectType(EMascotCollectBookType.Stage);
				honamiStoryMascotCollectBookView.StageToggle.BindToggleCallBack(honamiStoryMascotCollectBookView.OnSelectType);
				honamiStoryMascotCollectBookView.MascotPanel = new MascotCollectBookMascotPanel();
				honamiStoryMascotCollectBookView.MascotPanel.BindSwitchCallback(honamiStoryMascotCollectBookView.SwitchCallback);
				list.Add(honamiStoryMascotCollectBookView.MascotPanel.CreateByResourceIdAsync("UiItem_CollectBookVermisstInfo", honamiStoryMascotCollectBookView.GetItem(3)));
				honamiStoryMascotCollectBookView.StagePanel = new MascotCollectBookStagePanel();
				honamiStoryMascotCollectBookView.StagePanel.BindSwitchCallback(honamiStoryMascotCollectBookView.SwitchCallback);
				list.Add(honamiStoryMascotCollectBookView.StagePanel.CreateByResourceIdAsync("UiItem_CollectBookStadtage", honamiStoryMascotCollectBookView.GetItem(3)));
				honamiStoryMascotCollectBookView.TalkPanel = new HonamiStoryBozaiTalkPanel();
				list.Add(honamiStoryMascotCollectBookView.TalkPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMascotCollectBookView.GetItem(4)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0282;
				IL_0282:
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

	public PopupCaptionItem PopupCaption;

	private HonamiStoryActivityData ActivityData;

	private EMascotCollectBookType SelectType;

	private MascotCollectBookToggleItem MascotToggle;

	private MascotCollectBookToggleItem StageToggle;

	private MascotCollectBookMascotPanel MascotPanel;

	private MascotCollectBookStagePanel StagePanel;

	private HonamiStoryBozaiTalkPanel TalkPanel;

	public HonamiStoryMascotCollectBookView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SelectType = EMascotCollectBookType.Mascot;
		RefreshToggleItem();
		RefreshView();
		MascotToggle.SetRedDotVisible(ActivityData.CanMascotCollectGetReward());
		StageToggle.SetRedDotVisible(ActivityData.CanAreaCollectGetReward());
		EHonamiStoryOutDialogType dialogType = EHonamiStoryOutDialogType.OpenMascotView;
		if (ActivityData.CheckMascotCollectFinished())
		{
			dialogType = EHonamiStoryOutDialogType.CollectMascotAll;
		}
		Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData((int)dialogType);
		TalkPanel.SetTalkInfoTextAndPlayAudio(randomDialogData);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnHonamiStoryMascotRewardReceive, EventMascotRewardReceive);
		EventSystem.Instance.Add(EEventName.OnHonamiStoryAreaSecretRewardReceive, (Delegate)new Action<int>(EventAreaSecretRewardReceive));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryMascotRewardReceive, (Delegate)new Action<int>(EventMascotRewardReceive));
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryAreaSecretRewardReceive, (Delegate)new Action<int>(EventAreaSecretRewardReceive));
	}

	private void OnSelectType(EMascotCollectBookType type)
	{
		if (SelectType != type)
		{
			SelectType = type;
			RefreshToggleItem();
			RefreshView();
			UiViewSequence?.PlaySequence("Desc_Switch");
		}
	}

	private void RefreshView()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (SelectType == EMascotCollectBookType.Mascot)
		{
			MascotPanel.InitPanel();
		}
		if (SelectType == EMascotCollectBookType.Stage)
		{
			StagePanel.InitPanel();
		}
		MascotPanel.SetActive(SelectType == EMascotCollectBookType.Mascot);
		StagePanel.SetActive(SelectType == EMascotCollectBookType.Stage);
	}

	private void RefreshToggleItem()
	{
		MascotToggle.RefreshToggleItem(SelectType);
		StageToggle.RefreshToggleItem(SelectType);
	}

	private void EventMascotRewardReceive(int _)
	{
		MascotToggle.SetRedDotVisible(ActivityData.CanMascotCollectGetReward());
		StageToggle.SetRedDotVisible(ActivityData.CanAreaCollectGetReward());
		EHonamiStoryOutDialogType dialogType = EHonamiStoryOutDialogType.GiveMascot;
		Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData((int)dialogType);
		TalkPanel.SetTalkInfoTextAndPlayAudio(randomDialogData);
	}

	private void EventAreaSecretRewardReceive(int id)
	{
		StageToggle.SetRedDotVisible(ActivityData.CanAreaCollectGetReward());
	}

	private void SwitchCallback()
	{
		UiViewSequence?.PlaySequence("Paper_Fall");
	}

	private void ClosePanelWithSequence()
	{
		if (SelectType == EMascotCollectBookType.Mascot)
		{
			MascotPanel.CloseWithSequence();
		}
		if (SelectType == EMascotCollectBookType.Stage)
		{
			StagePanel.CloseWithSequence();
		}
	}

	private void OnBtnClose()
	{
		ClosePanelWithSequence();
		CloseMe();
	}
}
