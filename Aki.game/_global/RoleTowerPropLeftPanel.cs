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

public class RoleTowerPropLeftPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TogTopTabItemA = 0;

		public const int TogTopTabItemB = 1;

		public const int PnlRoleAvatar = 2;

		public const int TogAvatar = 3;

		public const int PnlVisionProperty = 4;

		public const int PnlTeamProperty = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPropLeftPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPropLeftPanel roleTowerPropLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0141;
					}
					UUIItem? item = roleTowerPropLeftPanel.GetItem(4);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 == null)
					{
						goto IL_00b3;
					}
					roleTowerPropLeftPanel.VisionPanel = new RoleTowerPropVisionPanel();
					roleTowerPropLeftPanel.AddChild(roleTowerPropLeftPanel.VisionPanel);
					val3 = roleTowerPropLeftPanel.VisionPanel.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				goto IL_00b3;
				IL_00b3:
				UUIItem? item2 = roleTowerPropLeftPanel.GetItem(5);
				AActor val4 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				if (val4 != null)
				{
					roleTowerPropLeftPanel.TeamPanel = new RoleTowerPropTeamPanel();
					roleTowerPropLeftPanel.AddChild(roleTowerPropLeftPanel.TeamPanel);
					val3 = roleTowerPropLeftPanel.TeamPanel.CreateByActorAsync(val4);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0141;
				}
				goto end_IL_000e;
				IL_0141:
				val.GetResult();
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

	private GenericLayout<RoleTowerPropAvatarItem, RoleTowerPropAvatarData>? AvatarLayout;

	private RoleTowerPropVisionPanel? VisionPanel;

	private RoleTowerPropTeamPanel? TeamPanel;

	private Action<ERoleTowerStarEchoTab>? OnSwitchTab;

	private Action<int>? OnSwitchRole;

	private ERoleTowerStarEchoTab CurTab;

	private int CurRoleId;

	public void SetCallbacks(Action<ERoleTowerStarEchoTab> onSwitchTab, Action<int> onSwitchRole)
	{
		OnSwitchTab = onSwitchTab;
		OnSwitchRole = onSwitchRole;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnToggleTabStar)),
			(1, new Action<EToggleState>(OnToggleTabEcho))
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
		AvatarLayout = new GenericLayout<RoleTowerPropAvatarItem, RoleTowerPropAvatarData>((UUILayoutBase)(object)GetVerticalLayout(2), CreateAvatarItem);
	}

	public void Refresh(ERoleTowerStarEchoTab tab, int roleId)
	{
		CurTab = tab;
		CurRoleId = roleId;
		bool flag = tab == ERoleTowerStarEchoTab.Star;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(!flag), false, false, false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RefreshAvatarList();
		if (flag)
		{
			RefreshTeamProperty();
		}
		else
		{
			RefreshVisionProperty();
		}
	}

	private static (string Desc, string[] DescParams) PickDesc(string? brief, string? detail, string[] briefParams, string[] detailParams)
	{
		if (!RoleTowerModel.Instance.IsShowBriefDesc && !string.IsNullOrEmpty(detail))
		{
			return (Desc: detail, DescParams: detailParams);
		}
		return (Desc: brief ?? string.Empty, DescParams: briefParams);
	}

	private RoleTowerPropAvatarItem CreateAvatarItem()
	{
		RoleTowerPropAvatarItem roleTowerPropAvatarItem = new RoleTowerPropAvatarItem();
		roleTowerPropAvatarItem.SetClickCallback((int roleId) =>
		{
			OnSwitchRole?.Invoke(roleId);
		});
		return roleTowerPropAvatarItem;
	}

	private void RefreshAvatarList()
	{
		List<RoleTowerPropAvatarData> list = new List<RoleTowerPropAvatarData>();
		ERoleTowerSlotType[] array = new ERoleTowerSlotType[3]
		{
			ERoleTowerSlotType.Main,
			ERoleTowerSlotType.Assist1,
			ERoleTowerSlotType.Assist2
		};
		foreach (ERoleTowerSlotType slot in array)
		{
			int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
			if (slotRoleId > 0)
			{
				list.Add(new RoleTowerPropAvatarData
				{
					RoleId = slotRoleId,
					Slot = slot,
					IsTrial = RoleTowerModel.Instance.GetSlotIsTrial(slot),
					IsSelected = (slotRoleId == CurRoleId)
				});
			}
		}
		AvatarLayout?.RefreshByData(list);
	}

	private void RefreshTeamProperty()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int curTeamStar = RoleTowerModel.Instance.GetCurTeamStar();
		IReadOnlyList<RoleTowerStar> starCfgListByRole = RoleTowerModel.Instance.GetStarCfgListByRole(CurRoleId);
		List<RoleTowerPropBuffData> list = new List<RoleTowerPropBuffData>();
		foreach (RoleTowerStar item in starCfgListByRole)
		{
			RoleTowerStar current = item;
			if (current.StarIndex > 0)
			{
				var (desc, descParams) = PickDesc(current.Desc, current.DetailDesc, current.DescParam(), current.DetailDescParam());
				list.Add(new RoleTowerPropBuffData
				{
					Title = current.Name,
					Desc = desc,
					DescParams = descParams,
					IsActive = (current.StarIndex <= curTeamStar)
				});
			}
		}
		TeamPanel?.Refresh(curTeamStar, starCfgListByRole.Count, list);
	}

	private void RefreshVisionProperty()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int curEchoLevel = RoleTowerModel.Instance.GetCurEchoLevel();
		int curEchoExp = RoleTowerModel.Instance.GetCurEchoExp();
		IReadOnlyList<RoleTowerEchoLevel> echoLevelCfgList = RoleTowerModel.Instance.GetEchoLevelCfgList();
		List<RoleTowerPropBuffData> list = new List<RoleTowerPropBuffData>();
		int needExp = 0;
		foreach (RoleTowerEchoLevel item in echoLevelCfgList)
		{
			RoleTowerEchoLevel current = item;
			var (desc, descParams) = PickDesc(current.Desc, current.DetailDesc, current.DescParam(), Array.Empty<string>());
			list.Add(new RoleTowerPropBuffData
			{
				Title = current.Name,
				Desc = desc,
				DescParams = descParams,
				IsActive = (current.LevelIndex <= curEchoLevel)
			});
			if (current.LevelIndex == curEchoLevel)
			{
				needExp = current.Exp;
			}
		}
		VisionPanel?.Refresh(curEchoLevel, curEchoExp, needExp, list);
	}

	private void OnToggleTabStar(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSwitchTab?.Invoke(ERoleTowerStarEchoTab.Star);
		}
	}

	private void OnToggleTabEcho(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSwitchTab?.Invoke(ERoleTowerStarEchoTab.Echo);
		}
	}
}
