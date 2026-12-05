using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class FormationViewBase<TProvider, TValidator, TPresenter>(UiViewInfo viewInfo) : UiTickViewBase(viewInfo) where TProvider : IFormationProvider where TValidator : IFormationValidator where TPresenter : ISlotPresenter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllFormationButtons_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationViewBase<TProvider, TValidator, TPresenter> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationViewBase<TProvider, TValidator, TPresenter> CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				}
				UUIItem item = CS_0024_003C_003E8__locals12.GetItem(CS_0024_003C_003E8__locals12.Keys.Tab);
				CommonTabComponentData<EditFormationTabItem> data = new CommonTabComponentData<EditFormationTabItem>(CS_0024_003C_003E8__locals12.ProxyCreate, CS_0024_003C_003E8__locals12.OnFormationButtonClicked, CS_0024_003C_003E8__locals12.GetCommonData);
				CS_0024_003C_003E8__locals12.TabComponent = CS_0024_003C_003E8__locals12.CreateFormationTabComponent(item, data);
				if (!GameModeModel.Instance.IsMulti)
				{
					CS_0024_003C_003E8__locals12.TabComponent.SetCanChange((int _) =>
					{
						if (FormationViewDragController.DraggingIndex > 0)
						{
							return false;
						}
						return !CS_0024_003C_003E8__locals12.IsCurrentTab(CS_0024_003C_003E8__locals12.EditFormationId) || CS_0024_003C_003E8__locals12.IsAllowClose();
					});
					UniTask val2 = CS_0024_003C_003E8__locals12.TabComponent.RefreshTabItemAsync(FormationConfig.Instance.GetMaxFormationId());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllFormationButtons_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00ee;
				}
				goto end_IL_000e;
				IL_00ee:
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

	protected int EditFormationId;

	protected int EditPosition;

	protected bool WaitingClose;

	protected bool CanUseSpecialTrailRole = true;

	protected bool CanShowSpecialTrialRole = true;

	protected IFormationTabComponent? TabComponent;

	protected abstract TProvider Provider { get; }

	protected abstract TValidator Validator { get; }

	protected abstract TPresenter Presenter { get; }

	protected abstract FormationViewKeys Keys { get; }

	protected void InitCommonStartContext()
	{
		bool flag = InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Default;
		CanShowSpecialTrialRole = RoleModel.Instance.CanUseSpecialTrialRole();
		CanUseSpecialTrailRole = CanShowSpecialTrialRole && !flag;
	}

	protected void FinalizeStartViewVisibility()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bool isMulti = GameModeModel.Instance.IsMulti;
		((ULGUIBehaviour)GetButton(Keys.Confirm)).RootUIComp.Get().SetUIActive(!isMulti);
		((ULGUIBehaviour)GetButton(Keys.QuickSelect)).RootUIComp.Get().SetUIActive(!isMulti);
		GetItem(Keys.Loading).SetUIActive(false);
		SetCloseButtonVisible(bVisible: true);
	}

	protected override void OnBeforeDestroy()
	{
		Presenter.DestroyAll();
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		WaitingClose = false;
	}

	protected override void OnTick(float delta)
	{
		Presenter.OnTick(delta);
	}

	protected override void OnHandleLoadScene()
	{
		Presenter.OnHandleLoadScene();
	}

	protected override void OnHandleReleaseScene()
	{
		Presenter.OnHandleReleaseScene();
	}

	protected abstract void OnRefreshRoleView(int[]? needRefreshPosition = null);

	protected abstract void RefreshAllRoleView(int formationId, int[]? needRefreshPosition = null);

	protected abstract void RefreshRoleView(int formationId, int position);

	protected abstract void RefreshConfirmButton();

	protected abstract void OnClickConfirm();

	protected abstract void OnClickClose();

	protected abstract void OnClickQuickSelect();

	protected abstract bool IsAllowClose();

	protected void SetCloseButtonVisible(bool bVisible)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(Keys.Close)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UUIItem val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		if (val != null)
		{
			val.SetUIActive(bVisible);
		}
	}

	protected abstract void OnAddRoleButtonClicked(int position);

	protected abstract TeamRoleSelectViewData GetRoleSelectViewData();

	protected abstract void OnEnsureFormation(int roleId);

	protected void OnSelectBack()
	{
		SetCloseButtonVisible(bVisible: true);
		OnExitRoleSelectScene();
	}

	protected virtual void OnEnterRoleSelectScene(int position)
	{
	}

	protected virtual void OnExitRoleSelectScene()
	{
	}

	protected bool OnQuickSelectCanConfirm(int[] roleIdList)
	{
		return Validator.CanQuickSelectConfirm(roleIdList, EditFormationId);
	}

	protected bool OnQuickSelectCanSelect(int roleId, int[] roleIdList)
	{
		return Validator.CanSelectRole(roleId, roleIdList);
	}

	protected abstract void OnQuickSelectConfirm(int[] roleIdList);

	protected void OnQuickSelectHideFinishCallBack()
	{
		OnRefreshRoleView();
		SetCloseButtonVisible(bVisible: true);
	}

	protected void PlayJoinTeamAudio(int roleId)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		string text = "[" + GetType().Name + "]";
		int? num = (RoleModel.Instance?.GetRoleDataById(roleId))?.GetRoleSkinId();
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)108, text + " PlayJoinTeamAudio 没有皮肤ID", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return;
		}
		AudioConfig instance = AudioConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable roleConfig = instance.GetRoleConfig(num.Value);
			if (!roleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleSkinAudio valueOrDefault = roleConfig.GetValueOrDefault();
				obj = valueOrDefault.JoinTeamEvent;
			}
		}
		string text2 = (string)obj;
		if (!string.IsNullOrEmpty(text2))
		{
			AudioSystem.Instance.PostEvent("play_ui_fx_spl_team_role_choose");
			AudioSystem.Instance.PostEvent(text2);
		}
	}

	[AsyncStateMachine(typeof(FormationViewBase<, , >._003CCreateAllFormationButtons_003Ed__41))]
	protected UniTask CreateAllFormationButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllFormationButtons_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllFormationButtons_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual IFormationTabComponent CreateFormationTabComponent(UUIItem uiItem, CommonTabComponentData<EditFormationTabItem> data)
	{
		return new DefaultFormationTabComponent(uiItem, data);
	}

	protected abstract bool IsCurrentTab(int formationId);

	protected EditFormationTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new EditFormationTabItem();
	}

	protected CommonTabData GetCommonData(int index)
	{
		string resourceId = FormationDefine.FormationIndexSprites[index];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		int num = index + 1;
		CommonTabTitleData commonTabTitleData = new CommonTabTitleData(TextConfig.Instance.GetTextContentIdById("TeamText"), num);
		commonTabTitleData.RawText = FormationModel.Instance.GetFormationData(num)?.Name;
		CommonTabData commonTabData = new CommonTabData(resourcePath, commonTabTitleData);
		commonTabData.SetSmallIcon(UiResourceConfig.Instance.GetResourcePath("SP_TeamTitle"));
		return commonTabData;
	}

	protected virtual void OnFormationButtonClicked(int index)
	{
		if (!WaitingClose)
		{
			int num = index + 1;
			if (num != EditFormationId)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[" + GetType().Name + "] 当点击编队按钮时", new ReadOnlySpan<(string, object)>(("formationId", (object)num)));
				RefreshAllRoleView(num);
				EditFormationId = num;
				RefreshConfirmButton();
			}
		}
	}
}
