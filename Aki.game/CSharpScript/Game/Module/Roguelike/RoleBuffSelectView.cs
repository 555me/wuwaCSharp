using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleBuffSelectView : RogueSelectBaseView
{
	public static class ERoleBuffSelectViewCom
	{
		public const int TopPanelItem = 0;

		public const int RoleTexture = 1;

		public const int RoleBuffListLayout = 2;

		public const int RoleBuffItem = 3;

		public const int ConfirmBtn = 4;

		public const int RoleShadowTexture = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBuffSelectView roleBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleBuffSelectView.TopPanel = new TopPanel();
					roleBuffSelectView.AddChild(roleBuffSelectView.TopPanel);
					UniTask val = roleBuffSelectView.TopPanel.CreateByActorAsync(((UActorComponent)roleBuffSelectView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				RogueGainEntry roleEntry = RoguelikeModel.Instance.RogueInfo.RoleEntry;
				if (roleEntry != null)
				{
					RoleDataBase? roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(roleEntry.ConfigId);
					RoleInfo roleConfig = roguelikeRoleData.GetRoleConfig();
					string formationRoleCard = roleConfig.FormationRoleCard;
					int roleSkinId = roguelikeRoleData.GetRoleSkinId();
					if (roleSkinId != -1)
					{
						RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
						formationRoleCard = value.FormationRoleCard;
					}
					roleBuffSelectView.SetTextureByPath(formationRoleCard, roleBuffSelectView.GetTexture(1));
					roleBuffSelectView.SetTextureByPath(formationRoleCard, roleBuffSelectView.GetTexture(5));
				}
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

	private RoguelikeChooseData? RoguelikeChooseData;

	private TopPanel? TopPanel;

	protected ButtonItem? ButtonItem;

	protected GenericLayout<RoleBuffSelectItem, RogueGainEntry>? RoleBuffSelectLayout;

	public RoleBuffSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	private void ConfirmBtn(int _)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if (RoguelikeChooseData.RogueGainEntryList.Count <= 0)
		{
			RoguelikeChooseDataResultRequest val = new RoguelikeChooseDataResultRequest();
			val.BindId = RoguelikeChooseData?.Index ?? 0;
			val.Layer = RoguelikeModel.Instance.CurRoomCount;
			Net.Instance.Call((ERequestMessageId)18731, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? val2, CallbackStatus? val3) =>
			{
				UiManager.Instance.CloseView(ViewInfo.Name, (bool flag) =>
				{
					RoguelikeChooseData?.CallBack?.Invoke();
				});
			}), 0);
		}
		else
		{
			RoleBuffSelectItem roleBuffSelectItem = GetRoleBuffSelectItem();
			if (roleBuffSelectItem == null)
			{
				Log.Instance.Error((ELogModule)217, (ELogAuthor)8, "当前没有选中的角色Buff", default(ReadOnlySpan<(string, object)>));
				return;
			}
			RoguelikeModel.Instance.CurrentRogueGainEntry = roleBuffSelectItem.RogueGainEntry;
			RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Role);
		}
	}

	private void OnToggleStateChange(int index, bool state)
	{
		RoleBuffSelectLayout.DeselectCurrentGridProxy();
		if (state)
		{
			RoleBuffSelectLayout.SelectGridProxy(index);
		}
		RefreshBtnEnableClick();
	}

	protected void RefreshBtnEnableClick()
	{
		List<RogueGainEntry> rogueGainEntryList = RoguelikeChooseData.RogueGainEntryList;
		if (rogueGainEntryList != null && rogueGainEntryList.Count <= 0)
		{
			ButtonItem.SetEnableClick(state: true);
			return;
		}
		RoleBuffSelectItem roleBuffSelectItem = GetRoleBuffSelectItem();
		ButtonItem.SetEnableClick(roleBuffSelectItem != null);
	}

	protected RoleBuffSelectItem? GetRoleBuffSelectItem()
	{
		foreach (RoleBuffSelectItem layoutItem in RoleBuffSelectLayout.GetLayoutItemList())
		{
			if (layoutItem.IsSelect())
			{
				return layoutItem;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		RoguelikeChooseData = (RoguelikeChooseData)OpenParam;
		TopPanel.CloseCallback = CloseMySelf;
		ButtonItem = new ButtonItem(((ULGUIBehaviour)GetButton(4)).GetRootComponent());
		ButtonItem.SetFunction(ConfirmBtn);
		RoleBuffSelectLayout = new GenericLayout<RoleBuffSelectItem, RogueGainEntry>((UUILayoutBase)(object)GetVerticalLayout(2), CreateRoleBuffItem);
		RefreshPanel();
	}

	private RoleBuffSelectItem CreateRoleBuffItem()
	{
		RoleBuffSelectItem roleBuffSelectItem = new RoleBuffSelectItem();
		roleBuffSelectItem.SetToggleStateChangeCallback(OnToggleStateChange);
		roleBuffSelectItem.OnClickBtnDetailCallback = OnClickBtnDetail;
		return roleBuffSelectItem;
	}

	protected override void OnBeforeDestroy()
	{
		TopPanel.Destroy();
	}

	protected override void OnDescModelChange()
	{
		foreach (RoleBuffSelectItem layoutItem in RoleBuffSelectLayout.GetLayoutItemList())
		{
			layoutItem.RefreshPanel();
		}
	}

	private void RefreshPanel()
	{
		RefreshTopPanel();
		RefreshRoleBuffList();
		RefreshBtnText();
		RefreshBtnEnableClick();
	}

	private void RefreshTopPanel()
	{
		TopPanel.RefreshTitle("RoguelikeView_7_Text");
		TopPanel.RefreshSelectTipsText("RoguelikeView_8_Text", true);
	}

	private void RefreshRoleBuffList()
	{
		RoleBuffSelectLayout.RefreshByData(RoguelikeChooseData.RogueGainEntryList ?? new List<RogueGainEntry>());
	}

	protected void RefreshBtnText()
	{
		ButtonItem.SetShowText("RoguelikeView_15_Text");
	}

	protected override void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		if (isSuccess && bindId == RoguelikeChooseData?.Index)
		{
			RogueSelectResult rogueSelectResult = new RogueSelectResult(newRogueGainEntry, oldRogueGainEntry, GetRoleBuffSelectItem()?.RogueGainEntry);
			rogueSelectResult.CallBack = RoguelikeChooseData.CallBack;
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.RogueRoleSelectResultView, rogueSelectResult);
		}
	}

	private void OnClickBtnDetail(int index)
	{
		List<RogueGainEntry> rogueGainEntryList = RoguelikeChooseData.RogueGainEntryList;
		List<int> list = new List<int>();
		foreach (RogueGainEntry item in rogueGainEntryList)
		{
			list.Add(item.ConfigId);
		}
		RoguelikeRoleAffixDetailViewParam param = new RoguelikeRoleAffixDetailViewParam
		{
			Index = index,
			AffixIds = list
		};
		UiManager.Instance.OpenView(EUiViewName.RoguelikeRoleAffixDetailView, param);
	}
}
