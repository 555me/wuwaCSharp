using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymChallengeFailView : UiViewBase
{
	private class EComponent
	{
		public const int Revive = 0;

		public const int Fail = 1;

		public const int ReturnToWorldButtonItem = 2;

		public const int ReChallengeButtonItem = 3;

		public const int WaitTime = 4;

		public const int ReviveTitle = 5;

		public const int ReviveContent = 6;

		public const int RoleTrainingLayout = 7;

		public const int ReviveAtLocationBtn = 8;

		public const int AutoReviveCountDownText = 9;

		public const int ItemTexture = 10;

		public const int ItemText = 11;

		public const int GiveUpBtnText = 12;

		public const int TogTabCName = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymChallengeFailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymChallengeFailView lordGymChallengeFailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ILordGymChallengeFailViewParam lordGymChallengeFailViewParam = lordGymChallengeFailView.OpenParam as ILordGymChallengeFailViewParam;
					lordGymChallengeFailView.LordId = lordGymChallengeFailViewParam.LordId;
					lordGymChallengeFailView.Version = lordGymChallengeFailViewParam.Version;
					lordGymChallengeFailView.IsFromGuide = lordGymChallengeFailViewParam.IsFromGuide;
					lordGymChallengeFailView.ReturnToWorldButtonItem = new ButtonItem();
					lordGymChallengeFailView.ReChallengeButtonItem = new ButtonItem();
					UUIButtonComponent? button = lordGymChallengeFailView.GetButton(8);
					if (button != null)
					{
						UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
						if (rootComponent != null)
						{
							rootComponent.SetUIActive(false);
						}
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						lordGymChallengeFailView.ReturnToWorldButtonItem.CreateThenShowByActorAsync(((UActorComponent)lordGymChallengeFailView.GetItem(2)).GetOwner()),
						lordGymChallengeFailView.ReChallengeButtonItem.CreateThenShowByActorAsync(((UActorComponent)lordGymChallengeFailView.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				lordGymChallengeFailView.ReturnToWorldButtonItem.SetFunction(lordGymChallengeFailView.OnReturnToWorldButtonClick);
				lordGymChallengeFailView.ReChallengeButtonItem.SetFunction(lordGymChallengeFailView.OnReChallengeButtonItemClick);
				if (lordGymChallengeFailView.Version == ELordGymVersion.Second)
				{
					lordGymChallengeFailView.ReturnToWorldButtonItem.SetLocalTextNew("Text_GymReturnToLordGym1.0_Text");
					lordGymChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				else if (lordGymChallengeFailView.Version == ELordGymVersion.Third)
				{
					lordGymChallengeFailView.ReturnToWorldButtonItem.SetLocalTextNew("ChanllengeBackToCockpit");
					lordGymChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				else if (lordGymChallengeFailView.Version == ELordGymVersion.Third5)
				{
					lordGymChallengeFailView.ReturnToWorldButtonItem.SetLocalTextNew("Text_GymReturnToLordGym3.5_Text");
					lordGymChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				else if (lordGymChallengeFailView.Version == ELordGymVersion.Fourth)
				{
					lordGymChallengeFailView.ReturnToWorldButtonItem.SetLocalTextNew("Text_GymReturnToLordGym4.0_Text");
					lordGymChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				else if (lordGymChallengeFailView.Version == ELordGymVersion.First)
				{
					lordGymChallengeFailView.ReturnToWorldButtonItem.SetLocalTextNew("Text_GymReturnToLordGym1.0_Text");
					lordGymChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				LguiUtil.Instance.SetLocalTextNew(lordGymChallengeFailView.GetText(5), "Text_GymFail_Text");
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

	private int LordId;

	private TrainingView? TrainingView;

	private ButtonItem? ReturnToWorldButtonItem;

	private ButtonItem? ReChallengeButtonItem;

	private ELordGymVersion? Version;

	private bool IsFromGuide;

	public LordGymChallengeFailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TrainingView = new TrainingView();
		TrainingView.Show((UUILayoutBase)(object)GetHorizontalLayout(7));
	}

	private void OnReturnToWorldButtonClick(int _)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (Version == ELordGymVersion.Third)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(3924));
		}
		else if (Version == ELordGymVersion.Third5)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(3925));
		}
		else if (Version == ELordGymVersion.Fourth)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(4100));
		}
		else if (Version == ELordGymVersion.First && IsFromGuide)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(3927));
		}
		else if (Version == ELordGymVersion.Second && IsFromGuide)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(3926));
		}
		CloseMe();
	}

	private void OnReChallengeButtonItemClick(int _)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (Version == ELordGymVersion.Second && !IsFromGuide)
		{
			UniTaskExtensions.Forget<bool>(LordGymController.Instance.LordGymBeginRequest(LordId));
		}
		else if (Version == ELordGymVersion.Third)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		}
		else if (Version == ELordGymVersion.Third5)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		}
		else if (Version == ELordGymVersion.Fourth)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		}
		else if ((Version == ELordGymVersion.First || Version == ELordGymVersion.Second) && IsFromGuide)
		{
			LordGymModel.Instance.EntryChallengeId = LordId;
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		}
		CloseMe();
	}
}
