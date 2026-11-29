using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View.Mission;

public class MissionItem : UiPanelBase
{
	private enum EViewComponent
	{
		Icon,
		ParentItem,
		ShortcutKeyText,
		BtnTrack,
		CompleteItem,
		ProcessItem,
		CompleteText,
		Niagara,
		TitleText,
		TitleItem,
		ShortcutSprite,
		ShortcutNode
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionItem missionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = missionItem.GetItem(4);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					missionItem.SetSpriteByPath(QuestNewConfig.Instance.GetQuestTypeMark(9), missionItem.GetSprite(0), setSize: false);
					missionItem.SetMainTitleText();
					UniTask val = missionItem.SetProgressText();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				missionItem.SetShortcutKey();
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
	private struct _003CSetProgressText_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionItem missionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					missionItem.MissionStep = new ParentStepItem();
					UniTask val = missionItem.MissionStep.CreateThenShowByActorAsync(((UActorComponent)missionItem.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetProgressText_003Ed__11>(ref val2, ref this);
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

	private ParentStepItem? MissionStep;

	private bool IsRequesting;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnTrackBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		if (!Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		}
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		if (EventSystem.Instance.Has<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange))
		{
			EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		SetShortcutKey();
	}

	protected override void OnBeforeDestroy()
	{
		InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
	}

	public void OnTick(float delta)
	{
		MissionStep?.OnTick(delta);
	}

	private void SetMainTitleText()
	{
		SlidingBlocksGameServerData serverData = SlidingBlocksModel.Instance.GameData.ServerData;
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.ShowTextNew(serverData.MainTitleTextKey ?? "");
		}
	}

	[AsyncStateMachine(typeof(_003CSetProgressText_003Ed__11))]
	private UniTask SetProgressText()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetProgressText_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetProgressText_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetShortcutKey()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Invalid comparison between Unknown and I4
		UUIItem item = GetItem(11);
		UUIText text = GetText(2);
		UUISprite sprite = GetSprite(10);
		if ((int)SlidingBlocksModel.Instance.GameData.PlayMode != 2)
		{
			((UUIItem)text).SetUIActive(false);
			item.SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		string textById = TextConfig.Instance.GetTextById("ChallengeAgain");
		if (Info.Instance.IsInKeyBoard())
		{
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("玩法放弃");
			if (actionBinding == null)
			{
				item.SetUIActive(false);
				return;
			}
			InputKey pcKey = actionBinding.GetPcKey();
			if (pcKey == null)
			{
				item.SetUIActive(false);
				Log.Instance.Error((ELogModule)329, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"玩法放弃")));
				return;
			}
			string text2 = "<texture=" + pcKey.GetKeyIconPath() + "/>" + textById;
			text.SetText(text2, true);
		}
		else if (Info.Instance.IsInGamepad())
		{
			string text3 = GetGamepadShortcutString("玩法放弃", textById) ?? textById;
			text.SetText(text3, true);
		}
		else
		{
			string text4 = TextConfig.Instance.GetTextById("ChallengeAgain_mobile") ?? textById;
			text.SetText(text4, true);
		}
		((UUIItem)text).SetAlpha(1f);
		((UUIItem)text).SetUIActive(true);
		item.SetUIActive(true);
		((UUIItem)sprite).SetUIActive((int)Info.Instance.InputControllerMainType == 3);
		InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
		InputDistributeController.Instance.BindAction("玩法放弃", OnInputAction);
	}

	private string? GetGamepadShortcutString(string actionName, string sourceString)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		combinationActionBindingByActionName.GetCurrentPlatformKeyNameMap(dictionary);
		if (dictionary.Count == 0)
		{
			return null;
		}
		string value = actionName;
		string value2 = actionName;
		using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				var (key, key2) = enumerator.Current;
				InputKey key3 = InputSettings.Instance.GetKey(key);
				InputKey key4 = InputSettings.Instance.GetKey(key2);
				if (key3 != null)
				{
					value = key3.GetKeyIconPath();
				}
				if (key4 != null)
				{
					value2 = key4.GetKeyIconPath();
				}
			}
		}
		return $"<texture={value}/>+<texture={value2}/>{sourceString}";
	}

	private void OnTrackBtnClick()
	{
		if (IsRequesting)
		{
			return;
		}
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo == null)
		{
			return;
		}
		BaseBehaviorTree tree = instanceDungeonInfo.Tree;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PlayEnd);
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			if (tree.ContainTag(EBehaviorTreeTag.RollbackWaiting))
			{
				EventSystem.Instance.EmitWithTarget(tree.GetBlackBoard(), EEventName.GeneralLogicTreeRollbackWaitingUpdate);
			}
		});
		confirmBoxDataNew.FunctionMap[1] = null;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (!tree.ContainTag(EBehaviorTreeTag.RollbackWaiting))
			{
				IsRequesting = true;
				GeneralLogicTreeController.Instance.RequestGiveUp(tree.TreeIncId, (bool _) =>
				{
					IsRequesting = false;
				});
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnTrackBtnClick();
		}
	}
}
