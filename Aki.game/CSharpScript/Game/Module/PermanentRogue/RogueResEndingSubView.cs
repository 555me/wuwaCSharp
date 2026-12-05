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

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResEndingSubView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResEndingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResEndingSubView rogueResEndingSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueResEndingSubView.CaptionItem = new PopupCaptionItem(rogueResEndingSubView.GetItem(0));
					rogueResEndingSubView.CaptionItem.SetHelpBtnActive(state: false);
					rogueResEndingSubView.CaptionItem.SetCloseCallBack(rogueResEndingSubView.OnClickBack);
					rogueResEndingSubView.EndingItem = new RogueEndingCollectionItem();
					UniTask val = rogueResEndingSubView.EndingItem.CreateThenShowByActorAsync(((UActorComponent)rogueResEndingSubView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private RogueEndingCollectionItem? EndingItem;

	private int CurEndingId;

	private int CurSeasonId;

	private readonly List<int> EndingIdList = new List<int>();

	private readonly Dictionary<int, int> UnReachEnding = new Dictionary<int, int>();

	private readonly Dictionary<int, IRogueEndingItemParam> EndingParamMap = new Dictionary<int, IRogueEndingItemParam>();

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickPrev)),
			(2, new Action(OnClickNext))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CurEndingId = (int)OpenParam;
		RogueResEnd value = ConfigRogueResEndById.GetConfig(CurEndingId, true).Value;
		CurSeasonId = value.SeasonId;
		foreach (int item in ActivityPermanentRogueModel.Instance.GetEndingListBySeasonId(value.SeasonId))
		{
			if (ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(item))
			{
				EndingIdList.Add(item);
			}
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		int num = EndingIdList.IndexOf(CurEndingId);
		for (int i = 0; i < EndingIdList.Count; i++)
		{
			int num2 = EndingIdList[i];
			if (ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(num2) && !ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(num2))
			{
				UnReachEnding[num2] = i;
			}
		}
		if (num == 0)
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
		}
		if (num == EndingIdList.Count - 1)
		{
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		RefreshEnding();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		EndingItem = null;
		SequencePlayer = null;
		EndingParamMap.Clear();
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickPrev()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int num = EndingIdList.IndexOf(CurEndingId);
		switch (num)
		{
		case 0:
			return;
		case 1:
		{
			UUIButtonComponent? button3 = GetButton(1);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button4 = GetButton(2);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			}
			break;
		}
		default:
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			break;
		}
		}
		CurEndingId = EndingIdList[num - 1];
		RefreshEnding();
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("SwitchRight"))
		{
			SequencePlayer?.StopCurrentSequence();
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("SwitchLeft"))
		{
			SequencePlayer?.ReplaySequenceByKey("SwitchLeft");
		}
		else
		{
			SequencePlayer?.PlayLevelSequenceByName("SwitchLeft");
		}
	}

	private void OnClickNext()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int num = EndingIdList.IndexOf(CurEndingId);
		if (num == EndingIdList.Count - 1)
		{
			return;
		}
		if (num == EndingIdList.Count - 2)
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button2 = GetButton(1);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
		}
		else
		{
			UUIButtonComponent? button3 = GetButton(1);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button4 = GetButton(2);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			}
		}
		CurEndingId = EndingIdList[num + 1];
		RefreshEnding();
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("SwitchLeft"))
		{
			SequencePlayer?.StopCurrentSequence();
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("SwitchRight"))
		{
			SequencePlayer?.ReplaySequenceByKey("SwitchRight");
		}
		else
		{
			SequencePlayer?.PlayLevelSequenceByName("SwitchRight");
		}
	}

	public void RefreshEnding()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		bool endingIsUnlock = ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(CurEndingId);
		List<int> endingListBySeasonId = ActivityPermanentRogueModel.Instance.GetEndingListBySeasonId(CurSeasonId);
		if (!EndingParamMap.ContainsKey(CurEndingId))
		{
			RogueEndingItemParam value = new RogueEndingItemParam
			{
				ConfigId = CurEndingId,
				Index = endingListBySeasonId.IndexOf(CurEndingId) + 1,
				IsSubView = true,
				IsUnlock = endingIsUnlock
			};
			EndingParamMap[CurEndingId] = value;
		}
		EndingItem?.Refresh(EndingParamMap[CurEndingId], isSelected: false, 0);
		Nullable config = ConfigRogueResEndById.GetConfig(CurEndingId, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		RogueResEnd value2 = config.Value;
		instance.SetLocalTextNew(text, value2.Desc);
		if (endingIsUnlock && !ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(CurEndingId))
		{
			ActivityPermanentRogueModel.Instance.SetCacheEndingOpen(CurEndingId);
		}
		EventSystem.Instance.Emit(EEventName.RogueResEndingSwitch, CurEndingId);
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		int curEndingId = CurEndingId;
		if (ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(curEndingId) && UnReachEnding.ContainsKey(curEndingId))
		{
			UnReachEnding.Remove(curEndingId);
		}
		bool uIActive = false;
		bool uIActive2 = false;
		int num = EndingIdList.IndexOf(curEndingId);
		foreach (KeyValuePair<int, int> item3 in UnReachEnding)
		{
			if (item3.Value < num)
			{
				uIActive = true;
			}
			else if (item3.Value > num)
			{
				uIActive2 = true;
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}
}
