using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueInfoView : UiViewBase
{
	private enum EWeeklyRogueInfoViewDefine
	{
		BtnClose,
		ToggleRoleInfo,
		ToggleTokenInfo,
		TeamInfoPanel,
		TokenInfoPanel,
		ToggleDesc,
		ToggleText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueInfoView weeklyRogueInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weeklyRogueInfoView.TeamInfoPanel = new WeeklyRogueTeamInfoPanel();
					weeklyRogueInfoView.TokenInfoPanel = new WeeklyRogueTokenInfoPanel();
					weeklyRogueInfoView.TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						weeklyRogueInfoView.TeamInfoPanel.CreateThenShowByActorAsync(((UActorComponent)weeklyRogueInfoView.GetItem(3)).GetOwner()),
						weeklyRogueInfoView.TokenInfoPanel.CreateThenShowByActorAsync(((UActorComponent)weeklyRogueInfoView.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				weeklyRogueInfoView.GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
				weeklyRogueInfoView.GetExtendToggle(2).SetToggleState((EToggleState)0, false, false, false);
				weeklyRogueInfoView.TeamInfoPanel.SetActive(visibility: true);
				weeklyRogueInfoView.TokenInfoPanel.SetActive(visibility: false);
				UUIItem rootComponent = ((ULGUIBehaviour)weeklyRogueInfoView.GetExtendToggle(5)).GetRootComponent();
				if (rootComponent != null)
				{
					rootComponent.SetUIActive(false);
				}
				((UUIItem)weeklyRogueInfoView.GetText(6)).SetUIActive(false);
				EToggleState val3 = (EToggleState)(WeeklyRogueModel.Instance.DescMode == EDescModel.SIMPLE);
				weeklyRogueInfoView.GetExtendToggle(5).SetToggleState(val3, false, false, false);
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

	private WeeklyRogueTeamInfoPanel? TeamInfoPanel;

	private WeeklyRogueTokenInfoPanel? TokenInfoPanel;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	public WeeklyRogueInfoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBtnClose)),
			(1, new Action<EToggleState>(OnToggleRoleInfo)),
			(2, new Action<EToggleState>(OnToggleTokenInfo)),
			(5, new Action<EToggleState>(OnToggleDesc))
		};
	}

	private void OnBtnClose()
	{
		CloseMe();
	}

	private void OnToggleDesc(EToggleState toggleState)
	{
		WeeklyRogueModel.Instance.ChangeDescMode();
	}

	private void OnToggleRoleInfo(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState((EToggleState)0, false, false, false);
		TeamInfoPanel.SetActive(visibility: true);
		TokenInfoPanel.SetActive(visibility: false);
		UUIItem rootComponent = ((ULGUIBehaviour)GetExtendToggle(5)).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(false);
		}
		((UUIItem)GetText(6)).SetUIActive(false);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: true);
	}

	private void OnToggleTokenInfo(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
		TeamInfoPanel.SetActive(visibility: false);
		TokenInfoPanel.SetActive(visibility: true);
		UUIItem rootComponent = ((ULGUIBehaviour)GetExtendToggle(5)).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(true);
		}
		((UUIItem)GetText(6)).SetUIActive(true);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: false);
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

	protected override void OnHandleLoadScene()
	{
		if (TsUiSceneRoleActor == null)
		{
			TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		}
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
		TsUiSceneRoleActor = null;
	}
}
