using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationUnitNodeHandle
{
	public delegate bool CheckFuncDelegate();

	public delegate void InitFuncDelegate();

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationUnitNodeHandle _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationUnitNodeHandle formationUnitNodeHandle = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = formationUnitNodeHandle.NewFormationUnitNode(parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__4>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewFormationUnitNode_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parentItem;

		public FormationUnitNodeHandle _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationUnitNodeHandle formationUnitNodeHandle = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_BattleViewUnitNode_Prefab", parentItem, GlobalData.World, (EResourceLoadPriority)100, "BattleUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CNewFormationUnitNode_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				if (result != null)
				{
					USceneComponent rootComponent = result.RootComponent;
					formationUnitNodeHandle.FormationUnitNode = (UUIItem?)(object)((rootComponent is UUIItem) ? rootComponent : null);
					formationUnitNodeHandle.FormationUnitNode.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
					formationUnitNodeHandle.FormationUnitNode.SetWidth(340f);
					formationUnitNodeHandle.FormationUnitNode.SetHeight(170f);
					formationUnitNodeHandle.FormationUnitNode.SetUIActive(false);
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

	private UUIItem? FormationUnitNode;

	private FormationExtraButton? CurFormationExtraButton;

	private BattleLinkEnergyButton? LinkEnergyButton;

	private BattleWeeklyRogueButton? WeeklyRogueButton;

	private BattleTimeDilationButton? BattleTimeDilationButton;

	private BattleMechaLinkEnergyButton? MechaLinkEnergyButton;

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__4))]
	public UniTask InitializeAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Init(FormationPanel? formationPanel, FormationPanel? gamepadFormationPanel)
	{
		RefreshFormationUnitNodeParent(formationPanel, gamepadFormationPanel);
		InitializeLinkEnergyButton();
		InitializeWeeklyRogueButton();
		InitializeBattleTimeDilationButton();
	}

	public void Destroy()
	{
		if (CurFormationExtraButton != null)
		{
			CurFormationExtraButton.Destroy();
			CurFormationExtraButton = null;
			LinkEnergyButton = null;
			WeeklyRogueButton = null;
		}
	}

	public void Tick(float delta)
	{
		CurFormationExtraButton?.Tick(delta);
	}

	public void OnInputControllerChange(FormationPanel? formationPanel, FormationPanel? gamepadFormationPanel)
	{
		RefreshFormationUnitNodeParent(formationPanel, gamepadFormationPanel);
	}

	[AsyncStateMachine(typeof(_003CNewFormationUnitNode_003Ed__9))]
	private UniTask NewFormationUnitNode(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFormationUnitNode_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFormationUnitNode_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetRootItem()
	{
		return FormationUnitNode;
	}

	public void SetNodeVisible(bool visible)
	{
		UUIItem? formationUnitNode = FormationUnitNode;
		if (formationUnitNode != null)
		{
			formationUnitNode.SetUIActive(visible);
		}
	}

	private void RefreshFormationUnitNodeParent(FormationPanel? formationPanel, FormationPanel? gamepadFormationPanel)
	{
		if (FormationUnitNode != null)
		{
			if (Info.Instance.IsInGamepad())
			{
				gamepadFormationPanel?.AddChildToRoleHeadPanel(FormationUnitNode);
			}
			else
			{
				formationPanel?.AddChildToRoleHeadPanel(FormationUnitNode);
			}
		}
	}

	public BattleLinkEnergyButton? GetLinkEnergyButton()
	{
		return LinkEnergyButton;
	}

	private void InitializeLinkEnergyButton()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (LinkEnergyButton != null || (!BattleLinkModel.Instance.CheckInNewBattleLink() && !BattleLinkModel.Instance.CheckInSpecialBattleLink()))
		{
			return;
		}
		(CheckFuncDelegate, InitFuncDelegate)[] array = new (CheckFuncDelegate, InitFuncDelegate)[1] { (IsInMechaSyncLink, InitializeMechaLinkEnergyButton) };
		for (int i = 0; i < array.Length; i++)
		{
			(CheckFuncDelegate, InitFuncDelegate) tuple = array[i];
			if (tuple.Item1())
			{
				tuple.Item2();
				return;
			}
		}
		BattleLinkEnergyButton battleLinkEnergyButton = new BattleLinkEnergyButton();
		string resourceId = battleLinkEnergyButton.GetResourceId();
		if (!string.IsNullOrEmpty(resourceId))
		{
			LinkEnergyButton = battleLinkEnergyButton;
			LinkEnergyButton.InitHandle(this);
			UniTaskExtensions.Forget(LinkEnergyButton.CreateByResourceIdAsync(resourceId, FormationUnitNode));
			CurFormationExtraButton = LinkEnergyButton;
		}
	}

	public void ShowLinkButton(bool isShow)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (isShow)
		{
			if (LinkEnergyButton == null)
			{
				BattleLinkEnergyButton battleLinkEnergyButton = new BattleLinkEnergyButton();
				string resourceId = battleLinkEnergyButton.GetResourceId();
				if (!string.IsNullOrEmpty(resourceId))
				{
					LinkEnergyButton = battleLinkEnergyButton;
					LinkEnergyButton.InitHandle(this);
					UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LinkEnergyButton.CreateByResourceIdAsync(resourceId, FormationUnitNode), (Action)(() =>
					{
						LinkEnergyButton?.SetVisible(visibility: true);
					})));
					CurFormationExtraButton = LinkEnergyButton;
				}
			}
			else
			{
				LinkEnergyButton?.SetVisible(visibility: true);
			}
		}
		else
		{
			LinkEnergyButton?.SetVisible(visibility: false);
		}
	}

	public BattleWeeklyRogueButton? GetWeeklyRogueButton()
	{
		return WeeklyRogueButton;
	}

	private void InitializeWeeklyRogueButton()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (WeeklyRogueButton == null && WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			WeeklyRogueButton = new BattleWeeklyRogueButton();
			WeeklyRogueButton.InitHandle(this);
			UniTaskExtensions.Forget(WeeklyRogueButton.CreateByResourceIdAsync("UiItem_WeeklyRogueButton", FormationUnitNode));
			CurFormationExtraButton = WeeklyRogueButton;
			WeeklyRogueButton.SetVisible(visibility: true);
		}
	}

	public BattleTimeDilationButton? GetBattleTimeDilationButton()
	{
		return BattleTimeDilationButton;
	}

	private void InitializeBattleTimeDilationButton()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (BattleTimeDilationButton == null && BattleUiModel.Instance.IsTimeDilationSkillButtonEnable())
		{
			BattleTimeDilationButton = new BattleTimeDilationButton();
			BattleTimeDilationButton.InitHandle(this);
			UniTaskExtensions.Forget(BattleTimeDilationButton.CreateByResourceIdAsync("UiItem_BattlePhotoHourglass", FormationUnitNode));
			CurFormationExtraButton = BattleTimeDilationButton;
			BattleTimeDilationButton.SetVisible(visibility: true);
		}
	}

	public void UpdateTimeDilationButton()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (BattleUiModel.Instance.IsTimeDilationSkillButtonEnable())
		{
			if (BattleTimeDilationButton == null)
			{
				BattleTimeDilationButton = new BattleTimeDilationButton();
				BattleTimeDilationButton.InitHandle(this);
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(BattleTimeDilationButton.CreateByResourceIdAsync("UiItem_BattlePhotoHourglass", FormationUnitNode), (Action)(() =>
				{
					BattleTimeDilationButton?.SetVisible(BattleUiModel.Instance.IsTimeDilationSkillButtonEnable());
				})));
				CurFormationExtraButton = BattleTimeDilationButton;
			}
			else
			{
				BattleTimeDilationButton?.SetVisible(visibility: true);
			}
		}
		else
		{
			BattleTimeDilationButton?.SetVisible(visibility: false);
		}
	}

	public BattleMechaLinkEnergyButton? GetMechaLinkEnergyButton()
	{
		return MechaLinkEnergyButton;
	}

	private void InitializeMechaLinkEnergyButton()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (MechaLinkEnergyButton == null && BattleLinkModel.Instance.CheckInMechaSyncLink())
		{
			BattleMechaLinkEnergyButton mechaLinkEnergyButton = new BattleMechaLinkEnergyButton();
			MechaLinkEnergyButton = mechaLinkEnergyButton;
			MechaLinkEnergyButton.InitHandle(this);
			UniTaskExtensions.Forget(MechaLinkEnergyButton.CreateByResourceIdAsync("UiItem_MechaSyncLink", FormationUnitNode));
			CurFormationExtraButton = MechaLinkEnergyButton;
		}
	}

	private bool IsInMechaSyncLink()
	{
		return BattleLinkModel.Instance.CheckInMechaSyncLink();
	}
}
