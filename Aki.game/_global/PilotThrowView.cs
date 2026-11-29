using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PilotThrowView(UiViewInfo info) : UiTickViewBase(info), IUiProhibitRefreshData
{
	private class EViewComponent
	{
		public const int BackBtn = 0;

		public const int FallPointCountText = 1;

		public const int BtnLaunch = 2;

		public const int MarkRoot = 3;

		public const int AimItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTargetItems_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PilotThrowView _003C_003E4__this;

		public IReadOnlyList<IPilotThrowTarget> targetConfigs;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Invalid comparison between Unknown and I4
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PilotThrowView pilotThrowView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pilotThrowView.TargetItem.Clear();
					List<UniTask> list = new List<UniTask>();
					IEnumerator<IPilotThrowTarget> enumerator = targetConfigs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IPilotThrowTarget current = enumerator.Current;
							PilotThrowTargetItem pilotThrowTargetItem = new PilotThrowTargetItem(current)
							{
								OnTargetInOutRange = pilotThrowView.OnTargetInOutRange
							};
							string resourceId = "UiItem_IronCrossbowPoint";
							if ((int)current.VisualType == 2)
							{
								resourceId = "UiItem_IronCrossbowMoralePoint";
							}
							list.Add(pilotThrowTargetItem.CreateThenShowByResourceIdAsync(resourceId, UiLayer.Instance.WorldSpaceUiRootItem));
							pilotThrowView.TargetItem.Add(pilotThrowTargetItem);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTargetItems_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PilotThrowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PilotThrowView pilotThrowView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IReadOnlyList<IPilotThrowTarget> pilotThrowTargets = PilotThrowModel.Instance.GetPilotThrowTargets();
					UUIArtText? artText = pilotThrowView.GetArtText(1);
					if (artText != null)
					{
						artText.SetText(pilotThrowTargets.Count.ToString());
					}
					pilotThrowView.InitSequencePlayer();
					UniTask val = pilotThrowView.InitTargetItems(pilotThrowTargets);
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
				UUIItem? item = pilotThrowView.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private readonly List<PilotThrowTargetItem> TargetItem = new List<PilotThrowTargetItem>();

	private LevelSequencePlayer? SequencePlayer;

	private const string NUMBERIN_ANIM = "Number_In";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBackBtnClick)),
			(2, new Action(OnLaunchBtnClick))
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

	protected override void OnStart()
	{
		SequencePlayer?.PlayLevelSequenceByName("Number_In");
		RegisterExtraUiProhibitRefresh();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		PilotThrowController.Instance.GenerateProjectilePoints();
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		PilotThrowController.Instance.ClearProjectilePoints();
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitSpecialGameplayCamera();
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
	}

	protected override void OnBeforeDestroy()
	{
		UnRegisterExtraUiProhibitRefresh();
	}

	private void InitSequencePlayer()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	[AsyncStateMachine(typeof(_003CInitTargetItems_003Ed__10))]
	private UniTask InitTargetItems(IReadOnlyList<IPilotThrowTarget> targetConfigs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTargetItems_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetConfigs = targetConfigs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTargetItems_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		foreach (PilotThrowTargetItem item in TargetItem)
		{
			item.OnTick(delta);
		}
	}

	private void OnBackBtnClick()
	{
		PilotThrowController.Instance.RequestChangePilotState(isLaunch: false);
		LevelPlayController.Instance.LogReportMotorcycleLevelPlay(PilotThrowModel.Instance.GetCurrentInteractHookPoint(), EMotorcycleLevelPlayType.PilotThrow, null, 1);
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Entity != null)
		{
			((Entity)getCurrentEntity.Entity).GetComponent<CharacterSkillComponent>()?.StopAllSkills("铁驭中断,停止技能");
		}
		foreach (PilotThrowTargetItem item in TargetItem)
		{
			item.Close();
		}
		TargetItem.Clear();
		CloseMe();
	}

	private void OnLaunchBtnClick()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		PilotThrowController.Instance.RequestChangePilotState(isLaunch: true);
		LevelPlayController.Instance.LogReportMotorcycleLevelPlay(PilotThrowModel.Instance.GetCurrentInteractHookPoint(), EMotorcycleLevelPlayType.PilotThrow, null);
		foreach (PilotThrowTargetItem item in TargetItem)
		{
			item.Close();
		}
		TargetItem.Clear();
		UniTaskExtensions.Forget<bool>(CloseMeAsync());
	}

	private void OnTeleportStart(bool loading)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		foreach (PilotThrowTargetItem item in TargetItem)
		{
			item.Close();
		}
		TargetItem.Clear();
		UniTaskExtensions.Forget<bool>(CloseMeAsync());
	}

	public bool CheckCondition()
	{
		return true;
	}

	public string[] GetDistributeTags()
	{
		return new string[2] { "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot" };
	}

	private void RegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
	}

	private void UnRegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
	}

	private void OnTargetInOutRange(bool inRange)
	{
		SequencePlayer?.StopSequenceByKey("Ready_In");
		SequencePlayer?.StopSequenceByKey("Ready_Out");
		SequencePlayer?.PlayLevelSequenceByName(inRange ? "Ready_In" : "Ready_Out");
	}
}
