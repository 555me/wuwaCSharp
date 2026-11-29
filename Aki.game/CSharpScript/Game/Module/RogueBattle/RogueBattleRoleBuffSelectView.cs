using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleBuffSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleRoleBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleRoleBuffSelectView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f4;
				}
				CS_0024_003C_003E8__locals22.BuffLayout = new GenericLayout<RogueBattleRoleBuffItem, RogueResGainData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals22.GetVerticalLayout(2), CS_0024_003C_003E8__locals22.CreateItem);
				CS_0024_003C_003E8__locals22.TopPanel = new RogueBattleTopPanel();
				CS_0024_003C_003E8__locals22.StarLayout = new GenericLayout<RogueBattleRoleStarItem, ERogueRoleStarState>((UUILayoutBase)(object)CS_0024_003C_003E8__locals22.GetHorizontalLayout(7), () => new RogueBattleRoleStarItem());
				MapRogueOpRoleBuffBondLinkId mapRogueOpRoleBuffBondLinkId = (MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)CS_0024_003C_003E8__locals22.OpenParam);
				if (mapRogueOpRoleBuffBondLinkId != null)
				{
					mapRogueOpRoleBuffBondLinkId.UpdateViewFunc = () =>
					{
						//IL_004d: Unknown result type (might be due to invalid IL or missing references)
						MapRogueOpRoleBuffBondLinkId mapRogueOpRoleBuffBondLinkId2 = (MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)CS_0024_003C_003E8__locals22.OpenParam);
						CS_0024_003C_003E8__locals22.BuffLayout?.DeselectCurrentGridProxy();
						GenericLayout<RogueBattleRoleBuffItem, RogueResGainData>? buffLayout = CS_0024_003C_003E8__locals22.BuffLayout;
						if (buffLayout != null)
						{
							UniTaskExtensions.Forget(buffLayout.RefreshByDataAsync(new List<RogueResGainData>(mapRogueOpRoleBuffBondLinkId2.GetGainDataList()), playGridAnim: true));
						}
						((UUISelectableComponent)CS_0024_003C_003E8__locals22.GetButton(4)).SetSelfInteractive(false);
					};
					int parentId = mapRogueOpRoleBuffBondLinkId.Data.RollBuffBondLinkIdOp.RoleBondInfoView.ParentId;
					RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(parentId);
					RoleInfo value = RoleConfig.Instance.GetRoleConfig(parentId).Value;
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
					CS_0024_003C_003E8__locals22.SetTextureByPath(formationRoleCard, CS_0024_003C_003E8__locals22.GetTexture(1));
					((UUISelectableComponent)CS_0024_003C_003E8__locals22.GetButton(4)).SetSelfInteractive(true);
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals22.BuffLayout.RefreshByDataAsync((IReadOnlyList<RogueResGainData>)mapRogueOpRoleBuffBondLinkId.Data.RollBuffBondLinkIdOp.RogueResOption.RogueResGainDatas),
						CS_0024_003C_003E8__locals22.TopPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(0)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01f4;
				}
				goto end_IL_000e;
				IL_01f4:
				val.GetResult();
				CS_0024_003C_003E8__locals22.AddChild(CS_0024_003C_003E8__locals22.TopPanel);
				CS_0024_003C_003E8__locals22.TopPanel.SetCloseBtnActive(isActive: false);
				CS_0024_003C_003E8__locals22.InitExtendToggle();
				CS_0024_003C_003E8__locals22.BuffLayout.SelectGridProxy(0, fireEvent: true);
				end_IL_000e:;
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

	private GenericLayout<RogueBattleRoleBuffItem, RogueResGainData>? BuffLayout;

	private GenericLayout<RogueBattleRoleStarItem, ERogueRoleStarState>? StarLayout;

	private RogueBattleTopPanel? TopPanel;

	public RogueBattleRoleBuffSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnBtnConfirm)),
			(5, new Action(OnBtnDetail))
		};
	}

	private void OnBtnConfirm()
	{
		int incId = (int)OpenParam;
		((MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData(incId)).Select(BuffLayout.GetSelectedGridIndex());
		MapRogueModel.Instance.ExecuteOpData(incId);
	}

	private void OnBtnDetail()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		int parentId = ((MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)OpenParam)).Data.RollBuffBondLinkIdOp.RoleBondInfoView.ParentId;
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

	private void OnSelectBuff(int index)
	{
		if (index == BuffLayout.GetSelectedGridIndex())
		{
			BuffLayout?.DeselectCurrentGridProxy();
			((UUISelectableComponent)GetButton(4)).SetSelfInteractive(false);
		}
		else
		{
			BuffLayout?.SelectGridProxy(index);
			((UUISelectableComponent)GetButton(4)).SetSelfInteractive(true);
		}
	}

	private void OnClickDetail(int index)
	{
		MapRogueOpRoleBuffBondLinkId mapRogueOpRoleBuffBondLinkId = (MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)OpenParam);
		IList<RogueResGainData> gainDataList = mapRogueOpRoleBuffBondLinkId.GetGainDataList();
		List<int> list = new List<int>();
		for (int i = 0; i < gainDataList.Count; i++)
		{
			RogueResGainData val = gainDataList[i];
			if (val.RogueResRoleBuff != null)
			{
				list.Add(val.RogueResRoleBuff.ConfigId);
			}
		}
		IRogueBattleRoleAffixDetailOpenParam param = new RogueBattleRoleAffixDetailOpenParam
		{
			Index = index,
			AffixIds = list,
			RoleId = mapRogueOpRoleBuffBondLinkId.Data.RollBuffBondLinkIdOp.RogueResOption.RoleId
		};
		UiManager.Instance.OpenView(EUiViewName.RogueBattleRoleAffixDetailView, param);
	}

	private RogueBattleRoleBuffItem CreateItem()
	{
		return new RogueBattleRoleBuffItem
		{
			OnSelectCallback = OnSelectBuff,
			OnClickBtnDetailCallback = OnClickDetail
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Enter")
		{
			RefreshStar();
		}
	}

	private void InitExtendToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		EToggleState val = (EToggleState)(RogueBattleModel.Instance.DescMode != EDescModel.DETAIL);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnExtendToggleStateChange);
		}
	}

	private void OnExtendToggleStateChange(EToggleState _)
	{
		RogueBattleModel.Instance.ChangeDescMode();
	}

	private void RefreshStar()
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

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		return (BuffLayout?.GetLayoutItemByIndex(0))?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
