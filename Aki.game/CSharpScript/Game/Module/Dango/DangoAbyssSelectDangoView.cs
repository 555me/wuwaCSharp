using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

public class DangoAbyssSelectDangoView : UiViewBase
{
	private enum EComponent
	{
		CloseBtn,
		LoopScrollView,
		ScrollItem,
		LeftDownText,
		RolePanel,
		BuffPanel,
		SkillPanel,
		PassiveSkillPanel,
		RightDownRedTips,
		LevelUpBtn,
		ConfirmBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssSelectDangoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssSelectDangoView CS_0024_003C_003E8__locals31 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals31.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals31.LoopScrollView = new LoopScrollView<AbyssDangoItem, AbyssDangoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals31.InitItem);
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals31.RolePanel = new RoleInfoPanel();
					list.Add(CS_0024_003C_003E8__locals31.RolePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals31.BuffPanel = new BuffPanel();
					list.Add(CS_0024_003C_003E8__locals31.BuffPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals31.SkillPanel = new SkillPanel();
					list.Add(CS_0024_003C_003E8__locals31.SkillPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(6)).GetOwner()));
					CS_0024_003C_003E8__locals31.PassiveSkillPanel = new SkillPanel();
					list.Add(CS_0024_003C_003E8__locals31.PassiveSkillPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(7)).GetOwner()));
					CS_0024_003C_003E8__locals31.PassiveSkillPanel.SkillType = ESkillShowType.PassiveSkill;
					CS_0024_003C_003E8__locals31.LevelUpBtnItem = new ButtonItem();
					ButtonItem? levelUpBtnItem = CS_0024_003C_003E8__locals31.LevelUpBtnItem;
					AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(9)).GetOwner();
					list.Add(levelUpBtnItem.CreateThenShowByActorAsync((owner2 is AUIBaseActor) ? owner2 : null));
					CS_0024_003C_003E8__locals31.LevelUpBtnItem.SetFunction((int _) =>
					{
						DangoAbyssActivityData currentOpenAbyssActivityData = DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData();
						if (currentOpenAbyssActivityData != null)
						{
							DangoRootViewData param = new DangoRootViewData
							{
								ActivityId = currentOpenAbyssActivityData.Id,
								DangoId = CS_0024_003C_003E8__locals31.CurrentSelectDangoId
							};
							UiManager.Instance.OpenView(EUiViewName.DangoAbyssRootView, param);
						}
					});
					CS_0024_003C_003E8__locals31.ConfirmBtnItem = new ButtonItem();
					ButtonItem? confirmBtnItem = CS_0024_003C_003E8__locals31.ConfirmBtnItem;
					AActor owner3 = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(10)).GetOwner();
					list.Add(confirmBtnItem.CreateThenShowByActorAsync((owner3 is AUIBaseActor) ? owner3 : null));
					CS_0024_003C_003E8__locals31.ConfirmBtnItem.SetFunction((int _) =>
					{
						if (CS_0024_003C_003E8__locals31.CurrentSelectDangoId > 0)
						{
							AbyssDangoRoleData? dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(CS_0024_003C_003E8__locals31.CurrentSelectDangoId);
							if (dangoAbyssRoleData != null && dangoAbyssRoleData.GetIfLock())
							{
								return;
							}
							Dictionary<int, int[]> p = DangoAbyssModel.Instance.CacheDangoSelect(PlayerInfoModel.Instance.GetId().Value, CS_0024_003C_003E8__locals31.CurrentRoleConfigId, CS_0024_003C_003E8__locals31.CurrentSelectDangoId);
							EventSystem.Instance.Emit(EEventName.OnAbyssDangoSelect, (IReadOnlyDictionary<int, int[]>)p);
						}
						CS_0024_003C_003E8__locals31.CloseMe();
					});
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private int CurrentRoleConfigId;

	private int CurrentSelectDangoId;

	private LoopScrollView<AbyssDangoItem, AbyssDangoItemData>? LoopScrollView;

	private RoleInfoPanel? RolePanel;

	private BuffPanel? BuffPanel;

	private SkillPanel? SkillPanel;

	private SkillPanel? PassiveSkillPanel;

	private ButtonItem? LevelUpBtnItem;

	private ButtonItem? ConfirmBtnItem;

	public DangoAbyssSelectDangoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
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
		DangoSelectViewData dangoSelectViewData = OpenParam as DangoSelectViewData;
		CurrentRoleConfigId = dangoSelectViewData.RoleConfigId;
		CurrentSelectDangoId = dangoSelectViewData.CurrentSelectDangoId;
		if (CurrentSelectDangoId > 0)
		{
			DangoAbyssModel.Instance.SetDangoFormationIfNew(CurrentSelectDangoId, ifNew: false);
			EventSystem.Instance.Emit(EEventName.RefreshAbyssDangoRedDot, CurrentSelectDangoId);
		}
	}

	private AbyssDangoItem InitItem()
	{
		return new AbyssDangoItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		RefreshDangoList();
		RefreshInfo();
	}

	private void RefreshLevelUpBtn(AbyssDangoRoleData? data)
	{
		bool dangoUpAvailable = DangoAbyssModel.Instance.GetDangoUpAvailable();
		LevelUpBtnItem?.SetActive(((data != null) & dangoUpAvailable) && !GameModeModel.Instance.IsMulti);
	}

	private void RefreshConfirmBtn(AbyssDangoRoleData? data)
	{
		ConfirmBtnItem?.SetActive(data != null);
	}

	private void RefreshRightDownText(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		bool ifLock = data.GetIfLock();
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(ifLock);
		}
	}

	private void RefreshDangoList()
	{
		AbyssDangoRoleData[] allDangoList = DangoAbyssModel.Instance.GetAllDangoList();
		List<AbyssDangoItemData> list = new List<AbyssDangoItemData>();
		AbyssDangoRoleData[] array = allDangoList;
		foreach (AbyssDangoRoleData abyssDangoRoleData in array)
		{
			AbyssDangoItemData abyssDangoItemData = new AbyssDangoItemData();
			abyssDangoItemData.DangoId = abyssDangoRoleData.GetId();
			abyssDangoItemData.PlayerId = PlayerInfoModel.Instance.GetId().Value;
			abyssDangoItemData.RoleId = DangoAbyssModel.Instance.GetDangoBelongRoleId(PlayerInfoModel.Instance.GetId().Value, abyssDangoRoleData.GetId());
			abyssDangoItemData.SelectState = abyssDangoRoleData.GetId() == CurrentSelectDangoId;
			abyssDangoItemData.OnSelectCallBack = OnSelectDango;
			list.Add(abyssDangoItemData);
		}
		LoopScrollView.RefreshByData(list);
	}

	private void OnSelectDango(AbyssDangoItemData data)
	{
		CurrentSelectDangoId = data.DangoId;
		if (CurrentSelectDangoId > 0)
		{
			DangoAbyssModel.Instance.SetDangoFormationIfNew(CurrentSelectDangoId, ifNew: false);
			EventSystem.Instance.Emit(EEventName.RefreshAbyssDangoRedDot, CurrentSelectDangoId);
		}
		RefreshDangoList();
		RefreshInfo();
	}

	private void RefreshInfo()
	{
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(CurrentSelectDangoId);
		RefreshRoleInfo(dangoAbyssRoleData);
		RefreshBuff(dangoAbyssRoleData);
		RefreshSkill(dangoAbyssRoleData);
		RefreshPassiveSkill(dangoAbyssRoleData);
		RefreshRightDownText(dangoAbyssRoleData);
		RefreshLevelUpBtn(dangoAbyssRoleData);
		RefreshConfirmBtn(dangoAbyssRoleData);
	}

	private void RefreshRoleInfo(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			RolePanel?.SetActive(visibility: false);
			return;
		}
		RolePanel?.SetActive(visibility: true);
		RolePanel?.Refresh(data);
	}

	private void RefreshBuff(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			BuffPanel?.SetActive(visibility: false);
			return;
		}
		int id = data.GetId();
		DangoAbyssDefine.DangoAbyssTagData[] dangoTagData = DangoAbyssModel.Instance.GetDangoTagData(id, DangoAbyssDefine.ETagDataGetType.Valid);
		BuffPanel?.SetActive(dangoTagData.Length != 0);
		BuffPanel?.Refresh(data);
	}

	private void RefreshSkill(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			SkillPanel?.SetActive(visibility: false);
			return;
		}
		SkillPanel?.SetActive(visibility: true);
		SkillPanel?.Refresh(data);
	}

	private void RefreshPassiveSkill(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			PassiveSkillPanel?.SetActive(visibility: false);
		}
		else
		{
			PassiveSkillPanel?.Refresh(data);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 2)
		{
			return null;
		}
		if (!int.TryParse(configParams[1], out var result))
		{
			return null;
		}
		UUIItem val = LoopScrollView?.GetGridByDisplayIndex(result);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
