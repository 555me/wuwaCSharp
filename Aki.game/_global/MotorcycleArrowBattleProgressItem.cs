using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleArrowBattleProgressItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int DistancePressBar = 0;

		public const int HeadList = 1;

		public const int HeadItem = 2;

		public const int PlayerHead = 3;

		public const int PlayerTextureHead = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBossItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowBattleProgressItem _003C_003E4__this;

		public float curOffsetY;

		private MotorcycleBossHeadItem _003CbossHeadItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowBattleProgressItem motorcycleArrowBattleProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CbossHeadItem_003E5__2 = new MotorcycleBossHeadItem();
					UUIItem val = LguiUtil.Instance.CopyItem(motorcycleArrowBattleProgressItem.HeadItem, (USceneComponent?)(object)motorcycleArrowBattleProgressItem.HeadList);
					val.SetAnchorOffsetY(curOffsetY);
					motorcycleArrowBattleProgressItem.HeadItemList.Add(_003CbossHeadItem_003E5__2);
					UniTask val2 = _003CbossHeadItem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBossItem_003Ed__27>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003CbossHeadItem_003E5__2.SetBossState(EBossState.WaitStart);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbossHeadItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbossHeadItem_003E5__2 = null;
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
	private struct _003CInitBossHeadItem_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowBattleProgressItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowBattleProgressItem motorcycleArrowBattleProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleArrowBattleProgressItem.DistancePressBar = motorcycleArrowBattleProgressItem.GetSprite(0);
					motorcycleArrowBattleProgressItem.HeadList = motorcycleArrowBattleProgressItem.GetItem(1);
					motorcycleArrowBattleProgressItem.HeadItem = motorcycleArrowBattleProgressItem.GetItem(2);
					motorcycleArrowBattleProgressItem.PlayerHead = motorcycleArrowBattleProgressItem.GetItem(3);
					motorcycleArrowBattleProgressItem.PlayerTextureHead = motorcycleArrowBattleProgressItem.GetTexture(4);
					motorcycleArrowBattleProgressItem.BarLength = (int)motorcycleArrowBattleProgressItem.HeadList.GetHeight();
					motorcycleArrowBattleProgressItem.HeadItem.SetUIActive(false);
					motorcycleArrowBattleProgressItem.LevelSequencePlayer = new LevelSequencePlayer(motorcycleArrowBattleProgressItem.RootItem);
					motorcycleArrowBattleProgressItem.OnAddEventListener();
					motorcycleArrowBattleProgressItem.InitPlayerHead();
					motorcycleArrowBattleProgressItem.PlayerHeadPosOffset = ConfigCommonParamById.GetFloatConfig("MotorArrowBattleProgressOffsetY").GetValueOrDefault();
					UniTask val = motorcycleArrowBattleProgressItem.InitBossHeadItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				motorcycleArrowBattleProgressItem.UpdatePlayerHeadPos();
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

	private const int PROGRESS_DURATION = 500;

	private const int FOREVER_LEVEL_PERCOUNT = 5;

	protected UUISprite? DistancePressBar;

	protected UUIItem? HeadList;

	protected UUIItem? HeadItem;

	protected UUIItem? PlayerHead;

	protected UUITexture? PlayerTextureHead;

	protected int BarLength;

	protected int SubBarLength;

	protected List<MotorcycleBossHeadItem> HeadItemList = new List<MotorcycleBossHeadItem>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private int ShowHeadItemIndex = -1;

	private float NextShowHeadTime;

	private float ShowHeadItemInterval;

	private bool IsForeverLevel;

	private int CurStartSubLevelIndex;

	private int SubBarCount;

	private float PlayerHeadPosOffset;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		OnRemoveEventListener();
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer.PlaySequencePurely("Start");
		RefreshBossIcon();
		StartShowHeadItem();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorArrowSubLevelNotify, (Delegate)new Action<int, bool>(Refresh));
		EventSystem.Instance.Add(EEventName.MotorArrowBossStateChange, (Delegate)new Action<int, EBossState>(RefreshBattleState));
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorArrowSubLevelNotify, (Delegate)new Action<int, bool>(Refresh));
		EventSystem.Instance.Remove(EEventName.MotorArrowBossStateChange, (Delegate)new Action<int, EBossState>(RefreshBattleState));
	}

	public void InitPlayerHead()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int playerId = CreatureModel.Instance.GetPlayerId();
		int? num = SceneTeamModel.Instance.GetTeamPlayerData(playerId)?.GetCurrentGroup()?.GetCurrentRole()?.RoleId;
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)279, (ELogAuthor)86, "[摩托战斗]获取不到当前角色id", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num.Value);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			string roleHeadIconCircle = value.RoleHeadIconCircle;
			SetTextureShowUntilLoaded(roleHeadIconCircle, GetTexture(4));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = roleConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
	}

	[AsyncStateMachine(typeof(_003CInitBossHeadItem_003Ed__26))]
	public UniTask InitBossHeadItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBossHeadItem_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBossHeadItem_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBossItem_003Ed__27))]
	private UniTask CreateBossItem(float curOffsetY)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBossItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curOffsetY = curOffsetY;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBossItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int subLevelIndex, bool isInBossBattle)
	{
		int num = subLevelIndex / 5 * 5;
		if (IsForeverLevel && CurStartSubLevelIndex != num)
		{
			CurStartSubLevelIndex = num;
			LevelSequencePlayer.PlaySequencePurely("Start");
			RefreshBossIcon();
		}
		int num2 = subLevelIndex - CurStartSubLevelIndex;
		for (int i = 0; i < HeadItemList.Count; i++)
		{
			MotorcycleBossHeadItem motorcycleBossHeadItem = HeadItemList[i];
			if (i < num2)
			{
				motorcycleBossHeadItem.SetBossState(EBossState.Finish);
			}
			else if (i == num2)
			{
				motorcycleBossHeadItem.SetBossState((!isInBossBattle) ? EBossState.WaitStart : EBossState.Battle);
			}
			else
			{
				motorcycleBossHeadItem.SetBossState(EBossState.WaitStart);
			}
		}
	}

	public void RefreshBattleState(int subLevelIndex, EBossState bossState)
	{
		HeadItemList[subLevelIndex]?.SetBossState(bossState);
	}

	public void OnTick(float delta)
	{
		UpdatePlayerHeadPos();
		if (NextShowHeadTime > 0f && NextShowHeadTime <= (float)Time.Instance.Now)
		{
			ShowNextHeadItem();
		}
	}

	public void UpdatePlayerHeadPos()
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		if (motorcycleArrowSubModel == null)
		{
			return;
		}
		int num = motorcycleArrowSubModel.SubLevelIndex - CurStartSubLevelIndex;
		float num2 = 0f;
		if (motorcycleArrowSubModel.EndDistance > 0)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			float? num3;
			if (kscWorld == null)
			{
				num3 = null;
			}
			else
			{
				UKSC_SceneMovement sceneMovement = kscWorld.SceneMovement;
				num3 = ((sceneMovement != null) ? new float?(sceneMovement.MoveDistance) : ((float?)null));
			}
			float? num4 = num3;
			float valueOrDefault = num4.GetValueOrDefault();
			num2 = MathUtils.Instance.Clamp(valueOrDefault / (float)motorcycleArrowSubModel.EndDistance, 0f, 1f);
		}
		float anchorOffsetY = (float)(-BarLength) / 2f + ((float)num + num2) * (float)SubBarLength + PlayerHeadPosOffset;
		UUIItem? playerHead = PlayerHead;
		if (playerHead != null)
		{
			playerHead.SetAnchorOffsetY(anchorOffsetY);
		}
		if (SubBarCount > 0)
		{
			float fillAmount = ((float)num + num2) / (float)SubBarCount;
			UUISprite? distancePressBar = DistancePressBar;
			if (distancePressBar != null)
			{
				distancePressBar.SetFillAmount(fillAmount);
			}
		}
	}

	private void StartShowHeadItem()
	{
		if (HeadItemList.Count > 1)
		{
			ShowHeadItemInterval = 500f / (float)(HeadItemList.Count - 1);
			NextShowHeadTime = (float)Time.Instance.Now + ShowHeadItemInterval;
		}
		else
		{
			ShowHeadItemInterval = 0f;
			NextShowHeadTime = 0f;
		}
		ShowHeadItemIndex = HeadItemList.Count;
		ShowNextHeadItem();
	}

	private void ShowNextHeadItem()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ShowHeadItemIndex--;
		if (ShowHeadItemIndex >= HeadItemList.Count || ShowHeadItemIndex < 0)
		{
			NextShowHeadTime = -1f;
			return;
		}
		NextShowHeadTime = (float)Time.Instance.Now + ShowHeadItemInterval;
		UniTaskExtensions.Forget<bool>(HeadItemList[ShowHeadItemIndex].ShowAsync());
	}

	private void RefreshBossIcon()
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		if (motorcycleArrowSubModel != null)
		{
			List<string> bossIconPathList = motorcycleArrowSubModel.BossIconPathList;
			for (int i = 0; i < HeadItemList.Count; i++)
			{
				MotorcycleBossHeadItem motorcycleBossHeadItem = HeadItemList[i];
				int index = i + CurStartSubLevelIndex;
				motorcycleBossHeadItem.SetBossIconPath(bossIconPathList[index]);
			}
		}
	}
}
