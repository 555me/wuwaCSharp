using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRoguePopupBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRoguePopupBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRoguePopupBase mapRoguePopupBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					mapRoguePopupBase.CaptionItem = new PopupCaptionItem();
					list.Add(mapRoguePopupBase.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mapRoguePopupBase.GetItem(0)).GetOwner()));
					mapRoguePopupBase.CaptionItem.SetCloseCallBack(mapRoguePopupBase.OnBackBtnClick);
					mapRoguePopupBase.CaptionItem.SetHelpCallBack(mapRoguePopupBase.OnBtnHelp);
					list.Add(mapRoguePopupBase.CaptionItem.SetCurrencyItemList(new int[1] { MapRogueModel.Instance.GetRogueCurrencyItemId() }));
					mapRoguePopupBase.MapTitleItem = new MapRogueTitleItem();
					list.Add(mapRoguePopupBase.MapTitleItem.CreateThenShowByActorAsync(((UActorComponent)mapRoguePopupBase.GetItem(4)).GetOwner()));
					mapRoguePopupBase.PanelLv = new MapRoguePanelLv();
					list.Add(mapRoguePopupBase.PanelLv.CreateThenShowByActorAsync(((UActorComponent)mapRoguePopupBase.GetItem(2)).GetOwner()));
					mapRoguePopupBase.MoodBar = new MapRogueMoodBar();
					list.Add(mapRoguePopupBase.MoodBar.CreateThenShowByResourceIdAsync("UiItem_MoodBar", mapRoguePopupBase.GetItem(1)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				mapRoguePopupBase.LevelSequencePlayerInstance = new LevelSequencePlayer(mapRoguePopupBase.RootItem);
				mapRoguePopupBase.SetMaskButtonVisible(bVisible: false);
				mapRoguePopupBase.CaptionItem.SetHelpBtnActive(state: true);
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

	protected LevelSequencePlayer? LevelSequencePlayerInstance;

	protected PopupCaptionItem? CaptionItem;

	protected MapRoguePanelLv? PanelLv;

	protected MapRogueTitleItem? MapTitleItem;

	public MapRogueMoodBar? MoodBar;

	public Action? OnMaskClick;

	private const int LV_CHANGE_DELAY = 500;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(2, typeof(UUIItem)),
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnMaskBtnClick)) };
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

	protected override void OnBeforeShow()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo == null)
		{
			return;
		}
		MoodBar.SetLimit(gameInfo.MoodMin, gameInfo.MoodMax);
		MoodBar.SetCurrentValue(gameInfo.Mood);
		int teamLvAnim = gameInfo.TeamLvAnim;
		PanelLv.SetLv(teamLvAnim);
		int lvCurrent = gameInfo.TeamLv;
		if (teamLvAnim != lvCurrent)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				PanelLv.SetLv(lvCurrent, needAnim: true);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnBackBtnClick()
	{
		MapRogueController.Instance.OpenExploreEnd();
	}

	private void OnMaskBtnClick()
	{
		OnMaskClick?.Invoke();
	}

	private void OnBtnHelp()
	{
		MapRogueController.Instance.OpenMapHelpView();
	}

	public void SetMaskButtonVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void SetHelpCallBack(Action call)
	{
		CaptionItem?.SetHelpCallBack(call);
	}
}
