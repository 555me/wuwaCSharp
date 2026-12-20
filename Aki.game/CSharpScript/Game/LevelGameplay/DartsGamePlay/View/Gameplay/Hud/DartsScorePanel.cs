using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Hud;

public class DartsScorePanel : UiPanelBase
{
	private enum EComponent
	{
		ActingToggle,
		RoleIcon,
		Remain,
		TurnFx
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTurnSequence_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsScorePanel _003C_003E4__this;

		private int _003Cgeneration_003E5__2;

		private UUIItem _003CturnFx_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsScorePanel dartsScorePanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003Cgeneration_003E5__2 = ++dartsScorePanel.TurnPlaybackGeneration;
					_003CturnFx_003E5__3 = dartsScorePanel.GetItem(3);
					UUIItem val = _003CturnFx_003E5__3;
					if (val != null)
					{
						val.SetUIActive(true);
					}
					if (dartsScorePanel.TurnSequencePlayer == null)
					{
						goto IL_00ca;
					}
					UniTask val2 = dartsScorePanel.TurnSequencePlayer.PlaySequenceAsync("Turn", new CustomPromise<bool>());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTurnSequence_003Ed__25>(ref val3, ref this);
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
				goto IL_00ca;
				IL_00ca:
				if (_003Cgeneration_003E5__2 == dartsScorePanel.TurnPlaybackGeneration)
				{
					UUIItem val4 = _003CturnFx_003E5__3;
					if (val4 != null)
					{
						val4.SetUIActive(false);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CturnFx_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CturnFx_003E5__3 = null;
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

	private const string WHITE_COLOR_HEX = "#908E8E";

	private const string YELLOW_COLOR_HEX = "#FFFC67";

	private const string RED_COLOR_HEX = "#FE5858";

	private const string TURN_SEQUENCE = "Turn";

	private const float REMAIN_TWEEN_DURATION_SECONDS = 1f;

	private readonly EDartsSide Side;

	private LevelSequencePlayer? TurnSequencePlayer;

	private LguiIntTween? RemainTween;

	private int DisplayedRemain;

	private bool HasDisplayedRemain;

	private bool HasActingState;

	private bool WasActing;

	private bool RoleIconInitialized;

	private int TurnPlaybackGeneration;

	public DartsScorePanel(EDartsSide side)
	{
		Side = side;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TurnSequencePlayer = new LevelSequencePlayer(GetRootItem());
		RemainTween = new LguiIntTween();
		RemainTween.BindUpdateTween(UpdateRemainText);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshRoleIcon();
	}

	private void RefreshRoleIcon()
	{
		if (RoleIconInitialized)
		{
			return;
		}
		UUITexture texture = GetTexture(1);
		if (texture == null)
		{
			return;
		}
		DartsModel instance = DartsModel.Instance;
		DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
		if (dartsRuntimeConfig == null)
		{
			return;
		}
		if (Side == EDartsSide.Player)
		{
			string path = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? dartsRuntimeConfig.FemalePlayerIconPath : dartsRuntimeConfig.MalePlayerIconPath);
			SetTextureByPath(path, texture);
			RoleIconInitialized = true;
			return;
		}
		DartsMatchState dartsMatchState = instance?.MatchState;
		if (dartsRuntimeConfig != null && dartsMatchState != null && dartsRuntimeConfig.CompetitorsById.TryGetValue(dartsMatchState.SelectedCompetitorId, out DartsOpponentRuntimeConfig value))
		{
			SetTextureByPath(value.FormalConfig.HeadIconAsset, texture);
			RoleIconInitialized = true;
		}
	}

	protected override void OnBeforeDestroy()
	{
		TurnPlaybackGeneration++;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RemainTween?.Destroy();
		RemainTween = null;
		TurnSequencePlayer?.Clear();
		TurnSequencePlayer = null;
	}

	public void Refresh(int remain, EDartsSide actingSide, bool isWinner)
	{
		RefreshRoleIcon();
		SetRemain(remain, animate: false);
		SetActingSide(actingSide);
		SetWinner(isWinner ? new EDartsSide?(Side) : ((EDartsSide?)null));
	}

	public void SetRemain(int remain, bool animate)
	{
		if (animate && HasDisplayedRemain && DisplayedRemain != remain)
		{
			RemainTween?.PlayTween(DisplayedRemain, remain, 1f);
		}
		else
		{
			RemainTween?.KillTween();
			UpdateRemainText(remain);
		}
		HasDisplayedRemain = true;
	}

	public void SetActingSide(EDartsSide actingSide)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = actingSide == Side;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(flag ? "#FFFC67" : "#908E8E"));
		}
		if ((HasActingState & flag) && !WasActing)
		{
			UniTaskExtensions.Forget(PlayTurnSequence());
		}
		HasActingState = true;
		WasActing = flag;
	}

	public void SetWinner(EDartsSide? winner)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (winner.HasValue)
		{
			UUIText text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetColor(FColor.FromHex((winner == Side) ? "#FFFC67" : "#FE5858"));
			}
		}
	}

	private void UpdateRemainText(int remain)
	{
		DisplayedRemain = remain;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(remain.ToString(), true);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTurnSequence_003Ed__25))]
	private UniTask PlayTurnSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnSequence_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnSequence_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
