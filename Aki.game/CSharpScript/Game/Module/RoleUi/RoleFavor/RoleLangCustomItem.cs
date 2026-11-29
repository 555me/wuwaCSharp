using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleFavor;

public class RoleLangCustomItem : UiPanelBase
{
	private enum EDefine
	{
		TogSort,
		TxtSort,
		BtnInfo,
		BtnSetting,
		ScrollView,
		ToggleItem,
		RedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLangCustomItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLangCustomItem roleLangCustomItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (roleLangCustomItem.MaskButton != null)
					{
						goto IL_009f;
					}
					roleLangCustomItem.MaskButton = new DynamicMaskButton();
					roleLangCustomItem.MaskButton.SetButtonFunction(roleLangCustomItem.OnClickedMask);
					UniTask val = roleLangCustomItem.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__14>(ref val2, ref this);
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
				goto IL_009f;
				IL_009f:
				roleLangCustomItem.MaskButton.SetAttachChildItem(roleLangCustomItem.RootItem);
				roleLangCustomItem.MaskButton.SetActive(visibility: true);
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

	private const int HELP_ID = 584;

	protected GenericScrollViewNew<RoleLangCustomTabItem, IRoleLangCustomInfo> ScrollView;

	protected int RoleId;

	private DynamicMaskButton MaskButton;

	private TimerHandle? TickTimer;

	public Action? OnSetPlayerVoice;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickedBtnInfo));
		num++;
		span2[num] = (3, new Action(OnClickedBtnSetting));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		ResourceManagerController.Instance.ChangeHttpTickFrequency();
		ScrollView = new GenericScrollViewNew<RoleLangCustomTabItem, IRoleLangCustomInfo>(GetScrollViewWithScrollbar(4), CreateItem);
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)ToggleCanChangeState);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		TickTimer = TimerSystem.Instance.Forever((TTimerAction)OnTick, 500f, 1f, (Stat)null, (string)null, true);
		EventSystem.Instance.Add<int>(EEventName.RoleLangCustomRefresh, OnRefreshByNet);
	}

	protected override void OnBeforeDestroy()
	{
		ResourceManagerController.Instance.RestoreHttpTickFrequency();
		MaskButton?.Destroy();
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		GetExtendToggle(0).OnStateChange.Remove((Action<EToggleState>)OnToggleStateChanged);
		if (TickTimer != null)
		{
			TimerSystem.Instance.Remove(TickTimer);
			TickTimer = null;
		}
		EventSystem.Instance.Remove(EEventName.RoleLangCustomRefresh, (Delegate)new Action<int>(OnRefreshByNet));
	}

	public void Refresh(int roleId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		bool flag = StringUtils.IsBlank(RoleConfig.Instance.GetRoleLangStateGroup(roleId));
		SetUiActive(!flag);
		if (!flag)
		{
			List<IRoleLangCustomInfo> roleLangCustomInfo = GetRoleLangCustomInfo();
			ScrollView.RefreshByData(roleLangCustomInfo);
			int roleLangType = CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetRoleLangType(roleId);
			Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(roleLangType);
			PublicUtil instance = PublicUtil.Instance;
			RoleVoiceLanguage value = roleLangCustomConfigById.Value;
			string configTextByKey = instance.GetConfigTextByKey(value.Text);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "VoiceDIY_Dubbing", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
			bool valueOrDefault = ((ServerStorageBoolean)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)58)).Get() == true;
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(!valueOrDefault);
			}
		}
	}

	public void OnTabViewHide()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GetExtendToggle(0).GetToggleState() == 1)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
		}
	}

	protected List<IRoleLangCustomInfo> GetRoleLangCustomInfo()
	{
		List<IRoleLangCustomInfo> list = new List<IRoleLangCustomInfo>();
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		foreach (int item2 in allLanguageTypeForAudio)
		{
			LanguageDefine languageDefineByType = LanguageSystem.Instance.GetLanguageDefineByType(item2);
			RoleLangCustomInfo item = new RoleLangCustomInfo
			{
				RoleId = RoleId,
				LangIndex = item2,
				LangCode = languageDefineByType.AudioCode
			};
			list.Add(item);
		}
		return list;
	}

	protected bool IsInBattle()
	{
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance.IsPhantomTeam)
		{
			return false;
		}
		EntityHandle getCurrentEntity = instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid)
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CShowMaskButton_003Ed__14))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private void OnClickedBtnInfo()
	{
		HelpController.Instance.OpenHelpById(584);
	}

	private void OnClickedBtnSetting()
	{
		OnClickedMask();
		CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.RoleViewRoleId = RoleId;
		UiManager.Instance.OpenView(EUiViewName.RoleLangCustomView, RoleId);
	}

	private RoleLangCustomTabItem CreateItem()
	{
		return new RoleLangCustomTabItem
		{
			OnClickedCallback = OnClickedToggleItem,
			CheckScrollActiveCallback = CheckScrollActiveCallback
		};
	}

	private bool CheckScrollActiveCallback()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetScrollViewWithScrollbar(4)).RootUIComp.Get().IsUIActiveSelf();
	}

	private bool ToggleCanChangeState()
	{
		ServerStorageBoolean serverStorageBoolean = (ServerStorageBoolean)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)58);
		if (serverStorageBoolean.Get() != true)
		{
			serverStorageBoolean.Set(true);
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			EventSystem.Instance.Emit(EEventName.RoleLangCustomFuncClicked, RoleId);
		}
		return CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.CheckServerVoiceDataSame();
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ScrollView.SetActive((int)state == 1);
		if ((int)state == 1)
		{
			ShowMaskButton();
		}
		else
		{
			HideMaskButton();
		}
	}

	private void OnClickedToggleItem(IRoleLangCustomInfo data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
		if (CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetRoleLangType(RoleId) == data.LangIndex)
		{
			Refresh(RoleId);
			return;
		}
		RoleLangSetVoiceParam playerVoice = new RoleLangSetVoiceParam
		{
			RoleId = RoleId,
			Lang = data.LangIndex,
			NeedRequest = true,
			IsCustom = true,
			IsCover = false
		};
		CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.SetPlayerVoice(playerVoice);
		Refresh(RoleId);
		OnSetPlayerVoice?.Invoke();
		ScrollingTipsController.Instance.ShowTipsByTextId("Notice_VoiceDIY_Setting_Success");
	}

	private void OnClickedMask()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
	}

	private void OnRefreshByNet(int roleId)
	{
		Refresh(RoleId);
	}

	private void OnTick(float delta)
	{
		foreach (RoleLangCustomTabItem scrollItem in ScrollView.GetScrollItemList())
		{
			scrollItem.OnTick();
		}
	}
}
