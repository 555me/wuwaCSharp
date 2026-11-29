using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueDungeonEntryView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueDungeonEntryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueDungeonEntryView rogueDungeonEntryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = rogueDungeonEntryView.GetItem(0);
					rogueDungeonEntryView.CaptionItem = new PopupCaptionItem();
					list.Add(rogueDungeonEntryView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					rogueDungeonEntryView.CaptionItem.SetHelpBtnActive(state: false);
					rogueDungeonEntryView.CaptionItem.SetCloseCallBack(rogueDungeonEntryView.OnClickBack);
					UUIItem item2 = rogueDungeonEntryView.GetItem(1);
					rogueDungeonEntryView.InfoComponent = new RogueDungeonInfoItem();
					list.Add(rogueDungeonEntryView.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = rogueDungeonEntryView.GetItem(5);
					rogueDungeonEntryView.BtnSkillItem = new RogueButtonItemA();
					rogueDungeonEntryView.BtnSkillItem.SetOnClickCall(rogueDungeonEntryView.OnSkillTreeClick);
					list.Add(rogueDungeonEntryView.BtnSkillItem.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private RogueDungeonParam? DungeonConfig;

	private PopupCaptionItem? CaptionItem;

	private RogueDungeonInfoItem? InfoComponent;

	private RogueButtonItemA? BtnSkillItem;

	private NoCircleAttachView<int, RogueDungeonDataItem>? NoCircleAttachViewInstance;

	private LevelSequencePlayer? SequencePlayer;

	private int SelectedId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		DungeonConfig = (RogueDungeonParam)OpenParam;
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(8);
		AActor owner = ((UActorComponent)item).GetOwner();
		NoCircleAttachViewInstance = new NoCircleAttachView<int, RogueDungeonDataItem>((owner is AUIBaseActor) ? owner : null);
		NoCircleAttachViewInstance?.SetIfNeedFakeItem(state: true);
		NoCircleAttachViewInstance.CreateItems(((UActorComponent)GetItem(4)).GetOwner(), 0f, CreateNoCircleAttachItem, EAttachDirection.Vertical);
		NoCircleAttachViewInstance?.SetControllerItem(item2);
		GetItem(4).SetUIActive(false);
		int currentSelectedInst = ActivityPermanentRogueModel.Instance.GetCurrentSelectedInst(DungeonConfig.SeasonId);
		int attachTo = ((Array.IndexOf(DungeonConfig.DungeonList, currentSelectedInst) >= 0) ? ListExtensions.IndexOf<int>((IReadOnlyList<int>)DungeonConfig.DungeonList, currentSelectedInst) : 0);
		int[] dungeonList = DungeonConfig.DungeonList;
		NoCircleAttachViewInstance.ReloadView(dungeonList.Length, dungeonList, attachTo);
	}

	protected override void OnBeforeShow()
	{
		RefreshSkillConfig();
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		DungeonConfig = null;
		NoCircleAttachViewInstance = null;
		InfoComponent = null;
		SequencePlayer = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RogueResTalentLevelUp, OnSkillUpdate);
		EventSystem.Instance.Add(EEventName.RogueResEnterInstClicked, (Action)OnClickedEnter);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RogueResTalentLevelUp, OnSkillUpdate);
		EventSystem.Instance.Remove(EEventName.RogueResEnterInstClicked, (Action)OnClickedEnter);
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnItemClick(RogueDungeonDataItem item)
	{
		if (!NoCircleAttachViewInstance.IsVelocityMoveState() && item.GetData().HasValue)
		{
			NoCircleAttachViewInstance.AttachToIndex(item.GetCurrentShowItemIndex());
			if (!InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(item.GetData().Value))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RogueRes_DungeonLock");
			}
		}
	}

	private void OnSkillTreeClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueResSkillView, DungeonConfig.SeasonId);
	}

	private void OnSkillUpdate(int skillId)
	{
		RefreshSkillConfig();
	}

	private void OnClickedEnter()
	{
		foreach (RogueDungeonDataItem item in NoCircleAttachViewInstance.GetItems())
		{
			item.UnSelectWhenEnter();
		}
	}

	private RogueDungeonDataItem CreateNoCircleAttachItem(AActor actor, int index, int showNum)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		RogueDungeonDataItem rogueDungeonDataItem = new RogueDungeonDataItem(actor);
		rogueDungeonDataItem.CreateByActorAsync(actor);
		rogueDungeonDataItem.OnToggleClick = OnItemClick;
		rogueDungeonDataItem.OnSelectCall = OnDungeonSelectedRefresh;
		rogueDungeonDataItem.CheckToggleCanClick = CheckToggleCanClick;
		return rogueDungeonDataItem;
	}

	private bool CheckToggleCanClick(int id)
	{
		if (NoCircleAttachViewInstance.MovingState())
		{
			return false;
		}
		return id != SelectedId;
	}

	private void BindRedDot()
	{
		BtnSkillItem?.BindRedDot(ERedDotName.RogueResSkillTree, DungeonConfig.SeasonId);
	}

	private void UnbindRedDot()
	{
		BtnSkillItem?.UnBindRedDot();
	}

	private void RefreshSkillConfig()
	{
		int skillTreeLevel = ActivityPermanentRogueModel.Instance.GetSkillTreeLevel(DungeonConfig.SeasonId);
		BtnSkillItem?.SetNum($"Lv.{skillTreeLevel}");
	}

	private void OnDungeonSelectedRefresh(int id)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		InfoComponent.RefreshDungeonConfig(id);
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(id, true);
		if (config.HasValue)
		{
			SelectedId = id;
			if (SequencePlayer?.GetCurrentSequence() == "Switch")
			{
				SequencePlayer?.ReplaySequenceByKey("Switch");
			}
			else if (SequencePlayer?.GetCurrentSequence() == null)
			{
				SequencePlayer?.PlayLevelSequenceByName("Switch");
			}
			RogueResDungeonConfig value;
			string text;
			if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female)
			{
				value = config.Value;
				text = value.CoverM;
			}
			else
			{
				value = config.Value;
				text = value.CoverF;
			}
			string path = text;
			SetTextureByPath(path, GetTexture(2));
			bool flag = InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(id);
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		UUIItem val = NoCircleAttachViewInstance?.GetItemByShowIndex(0)?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
