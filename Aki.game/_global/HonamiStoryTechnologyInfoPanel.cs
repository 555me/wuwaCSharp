using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryTechnologyInfoPanel : UiPanelBase
{
	private enum EComponent
	{
		SprTechIconBg,
		TexTechIcon,
		TxtTechTitle,
		TxtMidSkillInfo,
		PnlCost,
		BtnConfirm,
		PnlLockTips,
		TxtTechDesc,
		PnlUnLockTips,
		TxtMidSkillTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryTechnologyInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryTechnologyInfoPanel honamiStoryTechnologyInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryTechnologyInfoPanel.CostItem = new CommonCostItem();
					honamiStoryTechnologyInfoPanel.ConfirmBtnItem = new ButtonItem();
					honamiStoryTechnologyInfoPanel.LockTipsItem = new FunctionalPanelConditionLock();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						honamiStoryTechnologyInfoPanel.CostItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyInfoPanel.GetItem(4)).GetOwner()),
						honamiStoryTechnologyInfoPanel.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyInfoPanel.GetItem(5)).GetOwner()),
						honamiStoryTechnologyInfoPanel.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyInfoPanel.GetItem(6)).GetOwner())
					});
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
				honamiStoryTechnologyInfoPanel.ConfirmBtnItem.SetFunction(honamiStoryTechnologyInfoPanel.OnClickConfirmBtn);
				honamiStoryTechnologyInfoPanel.GetText(2).SetText(string.Empty, true);
				honamiStoryTechnologyInfoPanel.GetText(3).SetText(string.Empty, true);
				honamiStoryTechnologyInfoPanel.GetText(7).SetText(string.Empty, true);
				honamiStoryTechnologyInfoPanel.GetText(9).SetText(string.Empty, true);
				honamiStoryTechnologyInfoPanel.GetItem(4).SetUIActive(false);
				honamiStoryTechnologyInfoPanel.GetItem(5).SetUIActive(false);
				honamiStoryTechnologyInfoPanel.GetItem(6).SetUIActive(false);
				honamiStoryTechnologyInfoPanel.GetItem(8).SetUIActive(false);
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

	private HonamiStoryTechNodeData CurSelectNode;

	private ButtonItem? ConfirmBtnItem;

	private CommonCostItem? CostItem;

	private FunctionalPanelConditionLock? LockTipsItem;

	private readonly string LockBgPath = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity28/HonamiStory/HonamiStorySkillTree/SP_SkillFrmLockNor.SP_SkillFrmLockNor";

	private readonly string UnLockBgPath = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity28/HonamiStory/HonamiStorySkillTree/SP_SkillFrmANor.SP_SkillFrmANor";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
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

	public void Refresh(HonamiStoryTechNodeData data)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		CurSelectNode = data;
		HonamiStoryTalent getConfig = CurSelectNode.GetConfig;
		bool flag = HonamiStoryModel.Instance.CheckNodeCanActiveAndIsEnough(data);
		string path = ((CurSelectNode.GetNodeStatus == ENodeStatus.IsActive) ? UnLockBgPath : LockBgPath);
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		SetTextureByPath(getConfig.Icon, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), getConfig.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), getConfig.Desc);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), getConfig.MidTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), getConfig.MidDexc);
		Dictionary<int, int> dictionary = getConfig.ConsumeItems();
		if (dictionary == null || dictionary.Count == 0)
		{
			CostItem.SetUiActive(visibility: false);
		}
		else
		{
			CostItem.SetUiActive(visibility: true);
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				int key = item.Key;
				int value = item.Value;
				CostItem.UpdateItem(key, value);
				CostItem.RefreshCountEnableState();
			}
		}
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		switch (CurSelectNode.GetNodeStatus)
		{
		case ENodeStatus.IsActive:
			CostItem.SetUiActive(visibility: false);
			GetItem(8).SetUIActive(true);
			break;
		case ENodeStatus.CanActive:
			if (flag)
			{
				GetItem(5).SetUIActive(true);
				break;
			}
			GetItem(6).SetUIActive(true);
			LockTipsItem.SetTextByTextId("HonamiStory_Tech_NotEnough");
			break;
		case ENodeStatus.Lock:
		{
			GetItem(6).SetUIActive(true);
			if (!data.PreNodeIsActive)
			{
				LockTipsItem.SetTextByTextId("HonamiStory_Tech_PreNodeLock");
				break;
			}
			HonamiStoryTalent getConfig2 = data.GetConfig;
			string lockPanelTip = getConfig2.LockPanelTip;
			LockTipsItem.SetTextByTextId(lockPanelTip);
			break;
		}
		}
	}

	private void OnClickConfirmBtn(int _)
	{
		HonamiStoryController.Instance.SendHonamiStoryActivateTalentRequest(CurSelectNode.Id, () =>
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryModel instance = HonamiStoryModel.Instance;
			instance.CurrentSelectNodeItem?.PlayActivateAnim();
			if (instance.CurrentSelectNode != null)
			{
				UiManager.Instance.OpenView(EUiViewName.HonamiStoryTechSuccessEffectView, instance.CurrentSelectNode.GetConfig);
			}
		});
	}
}
