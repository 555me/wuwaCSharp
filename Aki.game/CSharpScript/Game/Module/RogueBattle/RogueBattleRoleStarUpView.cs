using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleStarUpView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleRoleStarUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleRoleStarUpView rogueBattleRoleStarUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = rogueBattleRoleStarUpView.GetScrollViewWithScrollbar(2);
					Func<RogueBattleFetterUpItem> gridProxyCreateFunction = () => new RogueBattleFetterUpItem();
					AActor owner = ((UActorComponent)rogueBattleRoleStarUpView.GetItem(3)).GetOwner();
					rogueBattleRoleStarUpView.FetterScrollView = new GenericScrollViewNew<RogueBattleFetterUpItem, IRogueBattleRoleBondUpdateInfo>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					rogueBattleRoleStarUpView.StarLayout = new GenericLayout<RogueBattleRoleStarItem, ERogueRoleStarState>((UUILayoutBase)(object)rogueBattleRoleStarUpView.GetHorizontalLayout(6), () => new RogueBattleRoleStarItem());
					RoleBondInfoView roleBondInfoView = MapRogueModel.Instance.GetOpData((int)rogueBattleRoleStarUpView.OpenParam).Data.RollBuffBondLinkIdOp.RoleBondInfoView;
					RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleBondInfoView.RoleIdOrTrialRoleId);
					RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleBondInfoView.ParentId).Value;
					string formationRoleCard = value.FormationRoleCard;
					if (roleDataById != null)
					{
						int roleSkinId = roleDataById.GetRoleSkinId();
						if (roleSkinId != -1)
						{
							RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
							formationRoleCard = value2.FormationRoleCard;
						}
					}
					rogueBattleRoleStarUpView.SetTextureShowUntilLoaded(formationRoleCard, rogueBattleRoleStarUpView.GetTexture(1));
					List<IRogueBattleRoleBondUpdateInfo> data = rogueBattleRoleStarUpView.BuildFetterData();
					UniTask val = rogueBattleRoleStarUpView.FetterScrollView.RefreshByDataAsync(data);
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

	private GenericScrollViewNew<RogueBattleFetterUpItem, IRogueBattleRoleBondUpdateInfo>? FetterScrollView;

	private GenericLayout<RogueBattleRoleStarItem, ERogueRoleStarState>? StarLayout;

	public RogueBattleRoleStarUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnBtnConfirm)),
			(5, new Action(OnBtnRoleDetail))
		};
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
		FetterScrollView?.GetScrollItemList().ForEach((RogueBattleFetterUpItem item) =>
		{
			item.PlayExpAnimation();
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnBtnRoleDetail()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		int parentId = (MapRogueModel.Instance.GetOpData((int)OpenParam) as MapRogueOpRoleBuffBondLinkId).Data.RollBuffBondLinkIdOp.RoleBondInfoView.ParentId;
		Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(parentId);
		if (rogueResBondRole.HasValue)
		{
			RoleController instance = RoleController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			ref int reference = ref span[index];
			RogueResBondRole value = rogueResBondRole.Value;
			reference = value.TrialRoleId;
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list, EUiTabViewName.RoleSkillTabView);
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Enter")
		{
			FetterScrollView?.PlayTurnAnimation();
			RefreshStar();
		}
	}

	private void OnBtnConfirm()
	{
		MapRogueModel.Instance.ExecuteOpData((int)OpenParam);
	}

	protected List<IRogueBattleRoleBondUpdateInfo> BuildFetterData()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		List<IRogueBattleRoleBondUpdateInfo> list = new List<IRogueBattleRoleBondUpdateInfo>();
		RoleBondInfoView roleBondInfoView = MapRogueModel.Instance.GetOpData((int)OpenParam).Data.RollBuffBondLinkIdOp.RoleBondInfoView;
		Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(roleBondInfoView.ParentId);
		int num = roleBondInfoView.NewStar - roleBondInfoView.OldStar;
		RogueResBondRole value = rogueResBondRole.Value;
		foreach (int item2 in value.BondIdsIter())
		{
			RoleBondInfo val = null;
			foreach (RoleBondInfo oldRoleBondInfo in roleBondInfoView.OldRoleBondInfos)
			{
				if (oldRoleBondInfo.ConfigId == item2)
				{
					val = oldRoleBondInfo;
					break;
				}
			}
			if (val == null)
			{
				val = RogueBattleModel.Instance.GetRoleBondDataById(item2);
			}
			RoleBondInfo roleBondPreviewDataById = RogueBattleModel.Instance.GetRoleBondPreviewDataById(val.ConfigId, num, val.Level, val.CurStar);
			RogueBattleRoleBondUpdateInfo item = new RogueBattleRoleBondUpdateInfo
			{
				OldRoleBondInfo = val,
				NewRoleBondInfo = roleBondPreviewDataById,
				AddStar = num
			};
			list.Add(item);
		}
		list.Sort(RogueBattleDefine.SortRogueBattleRoleBondUpdateInfo);
		return list;
	}

	public void RefreshStar()
	{
		RoleBondInfoView roleBondInfoView = MapRogueModel.Instance.GetOpData((int)OpenParam).Data.RollBuffBondLinkIdOp.RoleBondInfoView;
		int maxRoleStar = RogueBattleModel.Instance.MaxRoleStar;
		int oldStar = roleBondInfoView.OldStar;
		int newStar = roleBondInfoView.NewStar;
		List<ERogueRoleStarState> list = new List<ERogueRoleStarState>();
		for (int i = 0; i < maxRoleStar; i++)
		{
			if (i < newStar)
			{
				if (i >= oldStar)
				{
					list.Add(ERogueRoleStarState.LightOn);
				}
				else
				{
					list.Add(ERogueRoleStarState.Active);
				}
			}
			else
			{
				list.Add(ERogueRoleStarState.InActive);
			}
		}
		StarLayout.RefreshByData(list, null, playGridAnim: true);
	}
}
