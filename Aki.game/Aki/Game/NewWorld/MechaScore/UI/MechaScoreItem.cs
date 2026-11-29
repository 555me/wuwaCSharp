using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.NewWorld.MechaScore.UI;

public sealed class MechaScoreItem : UiPanelBase
{
	private static class EComponent
	{
		public const int Pivot = 0;

		public const int Background = 1;

		public const int Icon = 2;

		public const int DescriptionText = 3;

		public const int ScoreText = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScoreItem mechaScoreItem = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_006d;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0066;
				IL_0066:
				val.GetResult();
				goto IL_006d;
				IL_006d:
				if (mechaScoreItem.IsClosing && !mechaScoreItem.WaitToDestroy)
				{
					YieldAwaitable val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0066;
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

	private const string BLUE_BACKGROUND_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntItemBgBlue.SP_MechStuntItemBgBlue";

	private const string YELLOW_BACKGROUND_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntItemBgYellow.SP_MechStuntItemBgYellow";

	private const string FIRST_TIER_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon1.SP_MechStuntStuntIcon1";

	private const string SECOND_TIER_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon2.SP_MechStuntStuntIcon2";

	private const string THIRD_TIER_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon3.SP_MechStuntStuntIcon3";

	private const string REFRESH_Y_SEQUENCE = "RefreshY";

	private const string REFRESH_B_SEQUENCE = "RefreshB";

	private int AppliedStyleType = -1;

	private UUIText? DescriptionText;

	private int PlayGeneration;

	private Action<MechaScoreItem>? RecycleCallback;

	private int ScoreItemStyleType;

	private int SequenceGeneration;

	private LevelSequencePlayer? SequencePlayer;

	private int[] StyleUpgradeThreshold = Array.Empty<int>();

	private bool UseSequence;

	public int GroupId { get; private set; }

	public int ScoreId { get; private set; }

	public bool IsContinuous { get; private set; }

	public bool IsClosing { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DescriptionText = GetText(3);
		ResetSequencePlayer();
		UseSequence = HasSequence("Start") && HasSequence("Close");
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__34))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RecycleCallback = null;
	}

	public void ShowData(MechaScorePerformData data, int displayScore, Action<MechaScoreItem> recycleCallback)
	{
		GroupId = data.GroupId;
		ScoreId = data.ScoreId;
		IsContinuous = data.IsContinuous;
		RecycleCallback = recycleCallback;
		PlayGeneration++;
		SequenceGeneration = PlayGeneration;
		ResetSequencePlayer();
		IsClosing = false;
		ScoreItemStyleType = data.ScoreItemStyleType;
		StyleUpgradeThreshold = data.StyleUpgradeThreshold;
		AppliedStyleType = -1;
		RefreshStyleByScore(displayScore);
		GetText(4).SetText(displayScore.ToString(), true);
		if (!string.IsNullOrEmpty(data.Tid))
		{
			LguiUtil.Instance.SetLocalTextNew(DescriptionText, data.Tid);
		}
		else
		{
			UUIText? descriptionText = DescriptionText;
			if (descriptionText != null)
			{
				descriptionText.SetText(ScoreId.ToString(), true);
			}
		}
		GetRootItem().SetUIActive(true);
		if (UseSequence)
		{
			SequencePlayer.PlayLevelSequenceByName("Start");
		}
	}

	public void UpdateAccumulatedScore(int score)
	{
		GetText(4).SetText(score.ToString(), true);
		RefreshStyleByScore(score);
	}

	public void PlayRefreshSequence()
	{
		string text = ((AppliedStyleType == 2) ? "RefreshY" : "RefreshB");
		if (UseSequence && !IsClosing && HasSequence(text))
		{
			string sequenceName = ((text == "RefreshY") ? "RefreshB" : "RefreshY");
			if (SequencePlayer.IsPlayingSequence(sequenceName))
			{
				SequencePlayer.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
			}
			SequencePlayer.PlayOrReplaySequenceByName(text);
		}
	}

	private void RefreshStyleByScore(int score)
	{
		int num = ResolveStyleType(score);
		if (num != AppliedStyleType)
		{
			AppliedStyleType = num;
			ApplyScoreItemStyle(num);
		}
	}

	private int ResolveStyleType(int score)
	{
		int num = ScoreItemStyleType;
		for (int i = 0; i < StyleUpgradeThreshold.Length && i < 2 && score >= StyleUpgradeThreshold[i]; i++)
		{
			num = Math.Max(num, i + 1);
		}
		return Math.Clamp(num, 0, 2);
	}

	private void ApplyScoreItemStyle(int styleType)
	{
		UUISprite sprite = GetSprite(1);
		UUISprite sprite2 = GetSprite(2);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite2).SetUIActive(true);
		var (path, path2) = styleType switch
		{
			1 => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntItemBgBlue.SP_MechStuntItemBgBlue", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon2.SP_MechStuntStuntIcon2"), 
			2 => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntItemBgYellow.SP_MechStuntItemBgYellow", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon3.SP_MechStuntStuntIcon3"), 
			_ => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntItemBgBlue.SP_MechStuntItemBgBlue", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntStuntIcon1.SP_MechStuntStuntIcon1"), 
		};
		SetSpriteByPath(path, sprite, setSize: false);
		SetSpriteByPath(path2, sprite2, setSize: false);
	}

	public void PlayClose()
	{
		if (IsClosing)
		{
			return;
		}
		IsClosing = true;
		if (!UseSequence)
		{
			RecycleImmediately();
			return;
		}
		if (SequencePlayer.IsPlayingSequence("Start"))
		{
			SequencePlayer.StopSequenceByKey("Start");
		}
		SequencePlayer.PlayLevelSequenceByName("Close");
	}

	public void RecycleImmediately()
	{
		PlayGeneration++;
		SequencePlayer?.StopPlayingSequence();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		IsClosing = false;
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		Action<MechaScoreItem>? recycleCallback = RecycleCallback;
		RecycleCallback = null;
		recycleCallback?.Invoke(this);
	}

	private void OnSequenceFinished(string sequenceName)
	{
		if (SequenceGeneration == PlayGeneration && sequenceName == "Close")
		{
			RecycleImmediately();
		}
	}

	private void ResetSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinished, clear: true);
	}

	private bool HasSequence(string sequenceName)
	{
		UUIItem rootItem = GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			return rootItem.LevelSequences.Contains(sequenceName);
		}
		return false;
	}
}
