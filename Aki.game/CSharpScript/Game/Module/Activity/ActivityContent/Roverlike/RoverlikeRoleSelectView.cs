using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectView : UiViewBase
{
	private class EComponents
	{
		public const int UiItemCaption = 0;

		public const int TogSelectElementLight = 1;

		public const int TogSelectElementDark = 2;

		public const int PnlRoleMale = 3;

		public const int PnlRoleFemale = 4;

		public const int PnlEffectLight = 5;

		public const int PnlEffectDark = 6;

		public const int PnlTitle = 7;

		public const int SvInfo = 8;

		public const int PnlInfoItem = 9;

		public const int PnlRoleLayoutL = 10;

		public const int UiItemRoleL = 11;

		public const int PnlRoleLayoutR = 12;

		public const int UiItemRoleR = 13;

		public const int PnlAactivedB = 14;

		public const int BtnConfirm = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeRoleSelectView roverlikeRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeRoleSelectView.TitlePanel = new RoverlikeRoleSelectTitlePanel();
					roverlikeRoleSelectView.UnlockPanel = new RoverlikeRoleSelectUnlockPanel();
					roverlikeRoleSelectView.LightTogglePanel = new RoverlikeRoleSelectElementTogglePanel();
					roverlikeRoleSelectView.DarkTogglePanel = new RoverlikeRoleSelectElementTogglePanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeRoleSelectView.TitlePanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectView.GetItem(7)).GetOwner()),
						roverlikeRoleSelectView.UnlockPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectView.GetItem(14)).GetOwner()),
						roverlikeRoleSelectView.LightTogglePanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectView.GetExtendToggle(1)).GetOwner()),
						roverlikeRoleSelectView.DarkTogglePanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectView.GetExtendToggle(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	private const int ROLE_TYPE_INDEX_LIGHT = 0;

	private const int ROLE_TYPE_INDEX_DARK = 1;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ConfirmButton;

	private RoverlikeRoleSelectTitlePanel? TitlePanel;

	private RoverlikeRoleSelectUnlockPanel? UnlockPanel;

	private RoverlikeRoleSelectElementTogglePanel? LightTogglePanel;

	private RoverlikeRoleSelectElementTogglePanel? DarkTogglePanel;

	private GenericLayout<RoverlikeRoleSelectInfoItem, RoverlikeRoleSelectInfoItemData>? InfoLayout;

	private GenericLayout<RoverlikeRoleSelectAssistRoleItem, RoverlikeRoleSelectAssistRoleItemData>? AssistLayoutL;

	private GenericLayout<RoverlikeRoleSelectAssistRoleItem, RoverlikeRoleSelectAssistRoleItemData>? AssistLayoutR;

	private int CurRoleTypeId;

	private List<int> RoleTypeIdList = new List<int>();

	private int CurInstId;

	private readonly HashSet<int> SelectableRoleTypeIdSet = new HashSet<int>();

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance.GetCurrentActivityData();

	public RoverlikeRoleSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIGridLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIGridLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnLightToggleStateChange));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnDarkToggleStateChange));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		RoleTypeIdList.Clear();
		foreach (RoverRogueRoleType roleTypeConfig in RoverlikeConfig.Instance.GetRoleTypeConfigList())
		{
			RoverRogueRoleType current = roleTypeConfig;
			RoleTypeIdList.Add(current.Id);
		}
		CurInstId = (OpenParam as RoverlikeRoleSelectViewOpenParam)?.InstId ?? 0;
		BuildSelectableRoleTypeSet();
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickClose);
		ConfirmButton = new ButtonItem(((ULGUIBehaviour)GetButton(15)).RootUIComp.Get());
		ConfirmButton.SetFunction(OnClickConfirm);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CurRoleTypeId != GetRoleTypeIdByIndex(0)));
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
		if (extendToggle2 != null)
		{
			extendToggle2.CanExecuteChange.Bind((Func<bool>)(() => CurRoleTypeId != GetRoleTypeIdByIndex(1)));
		}
		BuildInfoLayout();
		BuildAssistRoleLayouts();
		RefreshRoleStand();
		SelectElement(GetDefaultRoleTypeId());
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		ConfirmButton = null;
		TitlePanel = null;
		UnlockPanel = null;
		LightTogglePanel = null;
		DarkTogglePanel = null;
		InfoLayout = null;
		AssistLayoutL = null;
		AssistLayoutR = null;
	}

	private void BuildInfoLayout()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(8)).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		UUILayoutBase layout = (UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		Func<RoverlikeRoleSelectInfoItem> gridProxyCreateFunction = () => new RoverlikeRoleSelectInfoItem();
		AActor owner = ((UActorComponent)GetItem(9)).GetOwner();
		InfoLayout = new GenericLayout<RoverlikeRoleSelectInfoItem, RoverlikeRoleSelectInfoItemData>(layout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void BuildAssistRoleLayouts()
	{
		UUIGridLayout? gridLayout = GetGridLayout(10);
		Func<RoverlikeRoleSelectAssistRoleItem> gridProxyCreateFunction = () => new RoverlikeRoleSelectAssistRoleItem();
		AActor owner = ((UActorComponent)GetItem(11)).GetOwner();
		AssistLayoutL = new GenericLayout<RoverlikeRoleSelectAssistRoleItem, RoverlikeRoleSelectAssistRoleItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIGridLayout? gridLayout2 = GetGridLayout(12);
		Func<RoverlikeRoleSelectAssistRoleItem> gridProxyCreateFunction2 = () => new RoverlikeRoleSelectAssistRoleItem();
		AActor owner2 = ((UActorComponent)GetItem(13)).GetOwner();
		AssistLayoutR = new GenericLayout<RoverlikeRoleSelectAssistRoleItem, RoverlikeRoleSelectAssistRoleItemData>((UUILayoutBase)(object)gridLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	private int GetDefaultRoleTypeId()
	{
		int num = (OpenParam as RoverlikeRoleSelectViewOpenParam)?.DefaultRoleTypeId ?? 0;
		if (num > 0 && RoleTypeIdList.Contains(num))
		{
			return num;
		}
		int lastPassRoleTypeId = RoverlikeModel.Instance.GetLastPassRoleTypeId();
		if (lastPassRoleTypeId > 0 && RoleTypeIdList.Contains(lastPassRoleTypeId))
		{
			return lastPassRoleTypeId;
		}
		return GetRoleTypeIdByIndex(0);
	}

	private int GetRoleTypeIdByIndex(int index)
	{
		if (index >= 0 && index < RoleTypeIdList.Count)
		{
			return RoleTypeIdList[index];
		}
		if (index != 0)
		{
			return 2;
		}
		return 1;
	}

	private void SelectElement(int roleTypeId)
	{
		CurRoleTypeId = roleTypeId;
		bool flag = roleTypeId == GetRoleTypeIdByIndex(0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(!flag), false, false, false);
		}
		Nullable roleTypeConfig = GetRoleTypeConfig(roleTypeId);
		RefreshEffect();
		TitlePanel?.RefreshElement(flag, roleTypeConfig);
		RefreshInfoList(roleTypeConfig);
		RefreshAssistRoles(roleTypeId);
		RefreshUnlockState(roleTypeId, roleTypeConfig);
	}

	private void RefreshEffect()
	{
		int roleTypeIdByIndex = GetRoleTypeIdByIndex(0);
		int roleTypeIdByIndex2 = GetRoleTypeIdByIndex(1);
		bool flag = CurRoleTypeId == roleTypeIdByIndex;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag && IsRoleTypeSelectable(roleTypeIdByIndex));
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag && IsRoleTypeSelectable(roleTypeIdByIndex2));
		}
	}

	private void RefreshRoleStand()
	{
		bool flag = RoverlikeModel.Instance.GetMainRoleId() == 5053002;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshInfoList(Nullable cfg)
	{
		InfoLayout?.RefreshByData(BuildInfoDataList(cfg));
	}

	private List<RoverlikeRoleSelectInfoItemData> BuildInfoDataList(Nullable cfg)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		List<RoverlikeRoleSelectInfoItemData> list = new List<RoverlikeRoleSelectInfoItemData>();
		if (!cfg.HasValue)
		{
			return list;
		}
		RoverRogueRoleType value = cfg.Value;
		int skillTitleListLength = value.SkillTitleListLength;
		value = cfg.Value;
		int num = Math.Min(skillTitleListLength, value.SkillDescListLength);
		for (int i = 0; i < num; i++)
		{
			RoverlikeRoleSelectInfoItemData roverlikeRoleSelectInfoItemData = new RoverlikeRoleSelectInfoItemData();
			value = cfg.Value;
			roverlikeRoleSelectInfoItemData.TitleTextId = value.SkillTitleList(i) ?? "";
			value = cfg.Value;
			roverlikeRoleSelectInfoItemData.DescTextId = value.SkillDescList(i) ?? "";
			list.Add(roverlikeRoleSelectInfoItemData);
		}
		return list;
	}

	private void RefreshAssistRoles(int roleTypeId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int num = ActivityData?.Id ?? 0;
		IReadOnlyList<RoverRogueBlessRole> blessRoleConfigList = RoverlikeConfig.Instance.GetBlessRoleConfigList();
		List<RoverlikeRoleSelectAssistRoleItemData> list = new List<RoverlikeRoleSelectAssistRoleItemData>();
		List<RoverlikeRoleSelectAssistRoleItemData> list2 = new List<RoverlikeRoleSelectAssistRoleItemData>();
		foreach (RoverRogueBlessRole item in blessRoleConfigList)
		{
			RoverRogueBlessRole current = item;
			if (current.Id == 13 || (num > 0 && current.ActivityId != num))
			{
				continue;
			}
			int enableRoleTypeLength = current.EnableRoleTypeLength;
			bool flag = false;
			for (int i = 0; i < enableRoleTypeLength; i++)
			{
				if (current.EnableRoleType(i) == roleTypeId)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				if (enableRoleTypeLength > 1)
				{
					list.Add(new RoverlikeRoleSelectAssistRoleItemData
					{
						BlessRoleId = current.Id
					});
				}
				else
				{
					list2.Add(new RoverlikeRoleSelectAssistRoleItemData
					{
						BlessRoleId = current.Id
					});
				}
			}
		}
		AssistLayoutL?.RefreshByData(list);
		AssistLayoutR?.RefreshByData(list2);
	}

	private void RefreshUnlockState(int roleTypeId, Nullable cfg)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsRoleTypeSelectable(roleTypeId);
		UnlockPanel?.SetActive(!flag);
		if (!flag)
		{
			bool flag2 = ActivityData?.IsRoleTypeUnlocked(roleTypeId) ?? false;
			RoverlikeRoleSelectUnlockPanel? unlockPanel = UnlockPanel;
			if (unlockPanel != null)
			{
				object obj;
				if (!flag2)
				{
					if (!cfg.HasValue)
					{
						obj = null;
					}
					else
					{
						RoverRogueRoleType valueOrDefault = cfg.GetValueOrDefault();
						obj = valueOrDefault.UnlockDesc;
					}
					if (obj == null)
					{
						obj = "";
					}
				}
				else
				{
					obj = "RoverRogue_ElementLocked";
				}
				unlockPanel.RefreshUnlockDesc((string)obj);
			}
		}
		LightTogglePanel?.SetLocked(!IsRoleTypeSelectable(GetRoleTypeIdByIndex(0)));
		DarkTogglePanel?.SetLocked(!IsRoleTypeSelectable(GetRoleTypeIdByIndex(1)));
		ConfirmButton?.SetActive(flag);
	}

	private Nullable GetRoleTypeConfig(int roleTypeId)
	{
		return RoverlikeConfig.Instance.GetRoleTypeConfig(roleTypeId);
	}

	private void BuildSelectableRoleTypeSet()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		SelectableRoleTypeIdSet.Clear();
		Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(CurInstId);
		if (!insConfig.HasValue)
		{
			return;
		}
		RoverRogueIns value = insConfig.Value;
		int roverListLength = value.RoverListLength;
		if (roverListLength > 0)
		{
			for (int i = 0; i < roverListLength; i++)
			{
				HashSet<int> selectableRoleTypeIdSet = SelectableRoleTypeIdSet;
				value = insConfig.Value;
				selectableRoleTypeIdSet.Add(value.RoverList(i));
			}
		}
	}

	private bool IsRoleTypeSelectable(int roleTypeId)
	{
		return SelectableRoleTypeIdSet.Contains(roleTypeId);
	}

	private void OnLightToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectElement(GetRoleTypeIdByIndex(0));
			PlayOrReplaySequence("Switch");
		}
	}

	private void OnDarkToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectElement(GetRoleTypeIdByIndex(1));
			PlayOrReplaySequence("Switch");
		}
	}

	private void OnClickConfirm(int data)
	{
		if (!IsRoleTypeSelectable(CurRoleTypeId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_RoleSelect_LockedTip");
			return;
		}
		(OpenParam as RoverlikeRoleSelectViewOpenParam)?.OnConfirm?.Invoke(CurRoleTypeId);
		CloseMe();
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
