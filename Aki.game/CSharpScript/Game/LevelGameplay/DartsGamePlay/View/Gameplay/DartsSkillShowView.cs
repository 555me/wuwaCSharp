using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;

public class DartsSkillShowView : UiViewBase
{
	private enum EComponent
	{
		Caption,
		SkillList,
		SkillTemplate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsSkillShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSkillShowView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals10.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals10.CloseMe();
					});
					UniTask val = CS_0024_003C_003E8__locals10.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(0)).GetOwner());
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
				CS_0024_003C_003E8__locals10.CaptionItem.SetCloseBtnActive(state: true);
				CS_0024_003C_003E8__locals10.CaptionItem.SetHelpBtnActive(state: false);
				UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals10.GetVerticalLayout(1);
				Func<DartsSkillShowItem> gridProxyCreateFunction = () => new DartsSkillShowItem();
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals10.SkillLayout = new GenericLayout<DartsSkillShowItem, DartsSkillShowData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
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

	private const string PLAYER_TITLE = "Dart_Skill_Self";

	private const string OPPONENT_TITLE = "Dart_Skill_Enymy";

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DartsSkillShowItem, DartsSkillShowData>? SkillLayout;

	private readonly List<DartsSkillShowData> SkillDataList = new List<DartsSkillShowData>(2);

	private readonly DartsSkillShowData PlayerSkillData = new DartsSkillShowData(EDartsSide.Player);

	private readonly DartsSkillShowData OpponentSkillData = new DartsSkillShowData(EDartsSide.Opponent);

	private bool PlayerInputPauseAcquired;

	public DartsSkillShowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		SkillDataList.Add(PlayerSkillData);
		SkillDataList.Add(OpponentSkillData);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EDartsSide, EDartsSide, int>(EEventName.DartsTurnChanged, OnTurnChanged);
	}

	protected override void OnBeforeShow()
	{
		AcquirePlayerInputPauseIfNeeded();
		DartsSkillConfig playerSkillConfig = GetPlayerSkillConfig();
		DartsSkillConfig opponentSkillConfig = GetOpponentSkillConfig();
		PlayerSkillData.SetContent(GetPlayerIconPath(), "Dart_Skill_Self", playerSkillConfig?.NameTextId, playerSkillConfig?.DescriptionTextId);
		OpponentSkillData.SetContent(GetOpponentIconPath(), "Dart_Skill_Enymy", opponentSkillConfig?.NameTextId, opponentSkillConfig?.DescriptionTextId);
		SkillLayout?.RefreshByData(SkillDataList);
	}

	protected override void OnAfterHide()
	{
		ReleasePlayerInputPause();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EDartsSide, EDartsSide, int>(EEventName.DartsTurnChanged, OnTurnChanged);
	}

	protected override void OnBeforeDestroy()
	{
		ReleasePlayerInputPause();
		SkillLayout = null;
		CaptionItem = null;
	}

	private void AcquirePlayerInputPauseIfNeeded()
	{
		if (!PlayerInputPauseAcquired)
		{
			DartsModel instance = DartsModel.Instance;
			if (instance != null && instance.MatchState.ActingSide == EDartsSide.Player)
			{
				PlayerInputPauseAcquired = true;
				DartsController.Instance.PauseGameplayInput(EDartsPlayerInputPauseReason.SkillView);
			}
		}
	}

	private void ReleasePlayerInputPause()
	{
		if (PlayerInputPauseAcquired)
		{
			PlayerInputPauseAcquired = false;
			DartsController.Instance.ResumeGameplayInput(EDartsPlayerInputPauseReason.SkillView);
		}
	}

	private void OnTurnChanged(EDartsSide previousSide, EDartsSide currentSide, int round)
	{
		if (currentSide == EDartsSide.Player)
		{
			AcquirePlayerInputPauseIfNeeded();
			CloseMe();
		}
	}

	private static string GetPlayerIconPath()
	{
		DartsRuntimeConfig dartsRuntimeConfig = DartsModel.Instance?.RuntimeConfig;
		if (dartsRuntimeConfig == null)
		{
			return string.Empty;
		}
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (instance == null || instance.GetPlayerGender() != EPlayerGender.Female)
		{
			return dartsRuntimeConfig.MalePlayerIconPath;
		}
		return dartsRuntimeConfig.FemalePlayerIconPath;
	}

	private static string GetOpponentIconPath()
	{
		DartsModel instance = DartsModel.Instance;
		DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
		DartsMatchState dartsMatchState = instance?.MatchState;
		if (dartsRuntimeConfig == null || dartsMatchState == null)
		{
			return string.Empty;
		}
		if (!dartsRuntimeConfig.CompetitorsById.TryGetValue(dartsMatchState.SelectedCompetitorId, out DartsOpponentRuntimeConfig value))
		{
			return string.Empty;
		}
		return value.FormalConfig.HeadIconAsset;
	}

	private static DartsSkillConfig? GetPlayerSkillConfig()
	{
		DartsRuntimeConfig dartsRuntimeConfig = DartsModel.Instance?.RuntimeConfig;
		int? num = dartsRuntimeConfig?.HoldBreathSkill?.SkillConfigId;
		if (dartsRuntimeConfig == null || !num.HasValue)
		{
			return null;
		}
		if (!dartsRuntimeConfig.SkillsById.TryGetValue(num.Value, out DartsSkillConfig value))
		{
			return null;
		}
		return value;
	}

	private static DartsSkillConfig? GetOpponentSkillConfig()
	{
		DartsModel instance = DartsModel.Instance;
		DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
		DartsMatchState dartsMatchState = instance?.MatchState;
		if (dartsRuntimeConfig == null || dartsMatchState == null || !dartsRuntimeConfig.CompetitorsById.TryGetValue(dartsMatchState.SelectedCompetitorId, out DartsOpponentRuntimeConfig value))
		{
			return null;
		}
		if (!value.SkillsByMode.TryGetValue(dartsMatchState.Mode, out DartsSkillConfig value2))
		{
			return null;
		}
		return value2;
	}
}
