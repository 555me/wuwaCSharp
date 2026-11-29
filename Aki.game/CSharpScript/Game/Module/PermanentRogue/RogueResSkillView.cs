using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResSkillView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResSkillView rogueResSkillView = _003C_003E4__this;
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
						goto IL_012b;
					}
					rogueResSkillView.SkillDetailPanel = new RogueResSkillDetail();
					val2 = rogueResSkillView.SkillDetailPanel.CreateThenShowByActorAsync(((UActorComponent)rogueResSkillView.GetItem(1)).GetOwner());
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
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = rogueResSkillView.GetScrollViewWithScrollbar(3);
				Func<RogueResSkillGridPanel> gridProxyCreateFunction = rogueResSkillView.CreateGridPanel;
				AActor owner = ((UActorComponent)rogueResSkillView.GetItem(5)).GetOwner();
				rogueResSkillView.ScrollView = new GenericScrollViewNew<RogueResSkillGridPanel, List<RogueResTalentTree>>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				rogueResSkillView.BuildSkillTreeConfig();
				val2 = rogueResSkillView.ScrollView.RefreshByDataAsync(rogueResSkillView.SkillTreeConfigList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_012b;
				IL_012b:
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

	private const int ANIM_ENDCOUNT = 15;

	public List<List<RogueResTalentTree>> SkillTreeConfigList = new List<List<RogueResTalentTree>>();

	public List<RogueResSkillGridPanel> SkillGridList = new List<RogueResSkillGridPanel>();

	public PopupCaptionItem? CaptionItem;

	public RogueResSkillNode? CurSelectNode;

	public RogueResSkillDetail? SkillDetailPanel;

	public GenericScrollViewNew<RogueResSkillGridPanel, List<RogueResTalentTree>>? ScrollView;

	public int SelectColumn;

	private int TotalColumn = -1;

	public int ExecuteCount = 1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnBtnSkillOverViewClick)),
			(6, new Action(OnBtnMaskClick))
		};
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

	protected override void OnStart()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		});
		int num = (int)OpenParam;
		Nullable config = ConfigRogueResThemeById.GetConfig(num, true);
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			int[] array = new int[1];
			RogueResTheme value = config.Value;
			array[0] = value.SkillItem;
			captionItem.SetCurrencyItemList(array);
		}
		ActivityPermanentRogueModel.Instance.SetCacheSkillTreeOpen(num);
		EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, num);
	}

	protected override void OnBeforeShow()
	{
		if (SelectColumn <= 0 || TotalColumn <= 0)
		{
			return;
		}
		ScrollView.BindLateUpdate((float delta) =>
		{
			if (ExecuteCount == 15)
			{
				((UUIScrollViewComponent)GetScrollViewWithScrollbar(3)).SetScrollProgress(1f - (float)(SelectColumn + 1) / (float)(TotalColumn + 1));
				SelectColumn = -1;
				TotalColumn = -1;
				ScrollView.UnBindLateUpdate();
			}
			ExecuteCount++;
		});
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView?.UnBindLateUpdate();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RogueResSkillNode>(EEventName.RogueResSelectSkill, OnSelectSkill);
		EventSystem.Instance.Add<int>(EEventName.RogueResTalentLevelUp, OnSkillLevelUp);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RogueResSelectSkill, (Delegate)new Action<RogueResSkillNode>(OnSelectSkill));
		EventSystem.Instance.Remove(EEventName.RogueResTalentLevelUp, (Delegate)new Action<int>(OnSkillLevelUp));
	}

	protected RogueResSkillGridPanel CreateGridPanel()
	{
		return new RogueResSkillGridPanel();
	}

	protected void OnSkillLevelUp(int skillId)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		int p = (int)OpenParam;
		EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, p);
		List<RogueResSkillGridPanel> list = ScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (RogueResSkillGridPanel item in list)
		{
			foreach (RogueResSkillNode item2 in item.NodeMap)
			{
				if (item2 != null)
				{
					item2.Refresh();
					Nullable config = ConfigRogueResThemeById.GetConfig((int)OpenParam, true);
					PopupCaptionItem? captionItem = CaptionItem;
					int[] array = new int[1];
					RogueResTheme value = config.Value;
					array[0] = value.SkillItem;
					captionItem.SetCurrencyItemList(array);
				}
			}
		}
	}

	protected void OnBtnMaskClick()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(false);
		SkillDetailPanel.SetActive(visibility: false);
		CurSelectNode.SetToggleState((EToggleState)0);
	}

	protected void OnBtnSkillOverViewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueResSkillOverView, OpenParam);
	}

	protected void OnSelectSkill(RogueResSkillNode skillNode)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectNode != null)
		{
			CurSelectNode.SetToggleState((EToggleState)0);
		}
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		RogueResTalentTree value = skillNode.Data.Value;
		instance.SelectSkillId = value.Id;
		CurSelectNode = skillNode;
		CurSelectNode.SetToggleState((EToggleState)1);
		if (SelectColumn == -1)
		{
			ScrollView?.ScrollTo(skillNode.GridPanelItem);
		}
		SkillDetailPanel.Refresh(skillNode.Data.Value);
		SkillDetailPanel.SetActive(visibility: true);
	}

	public void BuildSkillTreeConfig()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)OpenParam;
		IReadOnlyList<RogueResTalentTree> configList = ConfigRogueResTalentTreeAll.GetConfigList(true);
		List<RogueResTalentTree> list = new List<RogueResTalentTree>();
		foreach (RogueResTalentTree item in configList)
		{
			RogueResTalentTree current = item;
			if (current.SeasonId == num)
			{
				list.Add(current);
			}
		}
		Dictionary<int, RogueResSort> sortParamMap = new Dictionary<int, RogueResSort>();
		foreach (RogueResTalentTree item2 in list)
		{
			RogueResTalentTree current2 = item2;
			sortParamMap[current2.Id] = ConfigRogueResSortById.GetConfig(current2.Id, true).Value;
		}
		list.Sort((RogueResTalentTree a, RogueResTalentTree b) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			RogueResSort val2 = sortParamMap[a.Id];
			int column = val2.Column;
			val2 = sortParamMap[b.Id];
			return column - val2.Column;
		});
		foreach (RogueResTalentTree item3 in list)
		{
			RogueResTalentTree current3 = item3;
			RogueResSort val = sortParamMap[current3.Id];
			while (SkillTreeConfigList.Count <= val.Column)
			{
				SkillTreeConfigList.Add(new List<RogueResTalentTree>());
			}
			if (ActivityPermanentRogueModel.Instance.GetSkillLevelById(current3.Id) == 0 && val.Column > SelectColumn)
			{
				SelectColumn = val.Column;
			}
			if (val.Column > TotalColumn)
			{
				TotalColumn = val.Column;
			}
			SkillTreeConfigList[val.Column].Add(current3);
		}
		foreach (List<RogueResTalentTree> skillTreeConfig in SkillTreeConfigList)
		{
			skillTreeConfig?.Sort((RogueResTalentTree a, RogueResTalentTree b) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				RogueResSort val2 = sortParamMap[a.Id];
				int row = val2.Row;
				val2 = sortParamMap[b.Id];
				return row - val2.Row;
			});
		}
		ActivityPermanentRogueModel.Instance.SelectSkillId = ActivityPermanentRogueModel.Instance.GetNextCanUnlockSkillId(num);
	}
}
