using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleCellItem : GridProxyAbstract<SolarSchoolScheduleCellData>
{
	private class EComponents
	{
		public const int PnlNotScheduled = 0;

		public const int SprBgNot = 1;

		public const int TxtNull = 2;

		public const int PnlDefaultCourse = 3;

		public const int SprBgDefaultCourse = 4;

		public const int TxtDefaultCourse = 5;

		public const int PnlCourse = 6;

		public const int SprBgCourse = 7;

		public const int TxtCourse = 8;

		public const int SprCancel = 9;

		public const int PnlContent = 10;

		public const int PnlEmptyIconCovered = 11;

		public const int PnlDefaultIconNormal = 12;

		public const int PnlDefaultIconCovered = 13;

		public const int PnlCourseIconNormal = 14;

		public const int PnlCourseIconCovered = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTransitionAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScheduleCellItem _003C_003E4__this;

		private SolarSchoolScheduleCellData _003Cdata_003E5__2;

		private int _003CanimationVersion_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScheduleCellItem solarSchoolScheduleCellItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				_003Cdata_003E5__2 = solarSchoolScheduleCellItem.Data;
				if (_003Cdata_003E5__2 != null && !_003Cdata_003E5__2.IsSpecialDay && _003Cdata_003E5__2.PlayCancelAnimation && solarSchoolScheduleCellItem.SequencePlayer != null)
				{
					_003CanimationVersion_003E5__3 = solarSchoolScheduleCellItem.AnimationVersion;
					UniTask val2 = solarSchoolScheduleCellItem.SequencePlayer.PlaySequenceAsync("Cancel", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
				val.GetResult();
				if (_003CanimationVersion_003E5__3 == solarSchoolScheduleCellItem.AnimationVersion && solarSchoolScheduleCellItem.Data == _003Cdata_003E5__2)
				{
					List<(UUIItem, float, FVector2D, FVector)>.Enumerator enumerator = solarSchoolScheduleCellItem.InitialItemStates.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(UUIItem, float, FVector2D, FVector) current = enumerator.Current;
							if (current.Item1 == solarSchoolScheduleCellItem.GetItem(0))
							{
								current.Item1.SetAlpha(current.Item2);
								current.Item1.SetUIRelativeScale3D(ref current.Item4);
								current.Item1.SetAnchorOffset(current.Item3);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					solarSchoolScheduleCellItem.IsTransitioning = false;
					solarSchoolScheduleCellItem.PreviewCovered = _003Cdata_003E5__2.IsPreviewCovered;
					solarSchoolScheduleCellItem.RefreshContent();
					solarSchoolScheduleCellItem.RefreshIconState();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	private const string CancelSequence = "Cancel";

	private const string IconChangeSequence = "IconChange";

	private const string IconChangeBackSequence = "IconChangeBack";

	private SolarSchoolScheduleCellData? Data;

	private LevelSequencePlayer? SequencePlayer;

	private bool PreviewCovered;

	private bool IsTransitioning;

	private int AnimationVersion;

	private readonly List<(UUIItem Item, float Alpha, FVector2D Offset, FVector Scale)> InitialItemStates = new List<(UUIItem, float, FVector2D, FVector)>();

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
		if (RootItem != null)
		{
			SaveInitialItemStates(RootItem);
		}
	}

	private void SaveInitialItemStates(UUIItem item)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		InitialItemStates.Add((item, item.GetAlpha(), item.GetAnchorOffset(), ((USceneComponent)item).RelativeScale3D));
		TArray<UUIItem> attachUIChildren = item.GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			SaveInitialItemStates(attachUIChildren[i]);
		}
	}

	public override void Refresh(SolarSchoolScheduleCellData data, bool isSelected, int gridIndex)
	{
		bool num = Data != null && !IsTransitioning && !data.PlayRefreshAnimation && !data.PlayCancelAnimation && Data.Slot == data.Slot && Data.Weekday == data.Weekday && Data.BehaviorId == data.BehaviorId && Data.State == data.State && Data.IsSpecialDay == data.IsSpecialDay;
		Data = data;
		if (!num)
		{
			ResetAnimations();
			IsTransitioning = data.PlayCancelAnimation && !data.IsSpecialDay && SequencePlayer != null;
			PreviewCovered = !data.IsSpecialDay && ((IsTransitioning || !data.PlayRefreshAnimation) ? data.WasPreviewCovered : data.IsPreviewCovered);
			RefreshIconState();
		}
		RefreshContent();
	}

	private void RefreshContent()
	{
		if (Data != null)
		{
			bool flag = !Data.IsSpecialDay && (IsTransitioning || Data.State == ESolarSchoolCellState.Empty);
			bool flag2 = !Data.IsSpecialDay && !IsTransitioning && Data.State != ESolarSchoolCellState.Empty;
			bool flag3 = IsDefaultCourse();
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(!Data.IsSpecialDay);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(flag2 & flag3);
			}
			UUIItem? item4 = GetItem(6);
			if (item4 != null)
			{
				item4.SetUIActive(flag2 && !flag3);
			}
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(Data.Text, true);
			}
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(Data.Text, true);
			}
			string bgPath = ((IsTransitioning && Data.State != ESolarSchoolCellState.Empty) ? Data.PreviousBgPath : Data.BgPath);
			RefreshBg(flag ? 1 : (flag3 ? 4 : 7), bgPath);
			UUIItem? item5 = GetItem(9);
			if (item5 != null)
			{
				item5.SetUIActive(flag2 && Data.CanDelete);
			}
		}
	}

	private bool IsDefaultCourse()
	{
		ESolarSchoolBehaviorType? eSolarSchoolBehaviorType = Data?.BehaviorType;
		if (eSolarSchoolBehaviorType.HasValue)
		{
			ESolarSchoolBehaviorType valueOrDefault = eSolarSchoolBehaviorType.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshBg(int componentId, string bgPath)
	{
		UUISprite sprite = GetSprite(componentId);
		if (sprite != null && !string.IsNullOrEmpty(bgPath))
		{
			SetSpriteByPath(bgPath, sprite, setSize: false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionAsync_003Ed__17))]
	public UniTask PlayTransitionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPreviewCovered(bool covered)
	{
		if (Data == null)
		{
			return;
		}
		covered &= !Data.IsSpecialDay;
		Data.IsPreviewCovered = covered;
		if (!IsTransitioning && PreviewCovered != covered)
		{
			StopSequence("IconChange");
			StopSequence("IconChangeBack");
			PreviewCovered = covered;
			UUIItem normalIcon = GetNormalIcon();
			UUIItem coveredIcon = GetCoveredIcon();
			if (normalIcon != null)
			{
				normalIcon.SetUIActive(true);
			}
			if (coveredIcon != null)
			{
				coveredIcon.SetUIActive(true);
			}
			if (normalIcon != null)
			{
				normalIcon.SetAlpha(covered ? 1f : 0f);
			}
			if (coveredIcon != null)
			{
				coveredIcon.SetAlpha(covered ? 0f : 1f);
			}
			string sequenceName = (covered ? "IconChange" : "IconChangeBack");
			SequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
			SetIconSequenceBindings(sequenceName, normalIcon, coveredIcon);
			SequencePlayer?.SequenceJumpToStartWhenPlaying(sequenceName);
		}
	}

	private UUIItem? GetNormalIcon()
	{
		return GetItem(IsDefaultCourse() ? 12 : 14);
	}

	private UUIItem? GetCoveredIcon()
	{
		int name;
		if (!IsTransitioning)
		{
			SolarSchoolScheduleCellData? data = Data;
			if (data == null || data.State != ESolarSchoolCellState.Empty)
			{
				name = (IsDefaultCourse() ? 13 : 15);
				goto IL_0032;
			}
		}
		name = 11;
		goto IL_0032;
		IL_0032:
		return GetItem(name);
	}

	private void SetIconSequenceBindings(string sequenceName, UUIItem? normal, UUIItem? fillIn)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		AActor? rootActor = GetRootActor();
		AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
		ALevelSequenceActor val = ((obj != null) ? ((AUIBaseActor)obj).GetSequencePlayerByKey(sequenceName) : null);
		object obj2;
		if (val == null)
		{
			obj2 = null;
		}
		else
		{
			ULevelSequence sequence = val.GetSequence();
			obj2 = ((sequence != null) ? sequence.GetMovieScene() : null);
		}
		UMovieScene val2 = (UMovieScene)obj2;
		if (val == null || val2 == null)
		{
			return;
		}
		val.ResetBindings();
		TArray<FMovieScenePossessable> possessables = val2.Possessables;
		for (int i = 0; i < possessables.Num(); i++)
		{
			FMovieScenePossessable val3 = possessables[i];
			UUIItem val4 = val3.Name switch
			{
				"PnlCourse_Nml" => normal, 
				"PnlCourse_FillIn" => fillIn, 
				"SprTypeIcon" => FindIcon(normal, "SprTypeIcon") ?? FindIcon(normal, "SprIcon"), 
				"SprIconBg" => FindIcon(normal, "SprIconBg"), 
				"SprIcon" => FindIcon(fillIn, "SprIcon") ?? ((fillIn != null) ? fillIn.GetAttachUIChild(0) : null), 
				_ => (UUIItem)null, 
			};
			AActor val5 = ((val4 != null) ? ((UActorComponent)val4).GetOwner() : null);
			if (val5 != null)
			{
				TArray<AActor> val6 = new TArray<AActor>();
				val6.Add(val5);
				val.SetBinding(new FMovieSceneObjectBindingID
				{
					SequenceID = 0,
					Guid = val3.Guid
				}, ref val6, false);
			}
		}
	}

	private UUIItem? FindIcon(UUIItem? item, string displayName)
	{
		if (item == null)
		{
			return null;
		}
		if (item.GetDisplayName() == displayName)
		{
			return item;
		}
		TArray<UUIItem> attachUIChildren = item.GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			UUIItem val = FindIcon(attachUIChildren[i], displayName);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	private void RefreshIconState()
	{
		SetIconState(11, PreviewCovered);
		SetIconState(12, !PreviewCovered);
		SetIconState(13, PreviewCovered);
		SetIconState(14, !PreviewCovered);
		SetIconState(15, PreviewCovered);
	}

	private void SetIconState(int componentId, bool active)
	{
		UUIItem? item = GetItem(componentId);
		if (item != null)
		{
			item.SetUIActive(active);
		}
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (Data != null && (sequenceName == "IconChange" || sequenceName == "IconChangeBack"))
		{
			RefreshIconState();
		}
	}

	public int GetWeekday()
	{
		return Data?.Weekday ?? 0;
	}

	public bool ShouldPlayRefreshAnimation()
	{
		SolarSchoolScheduleCellData data = Data;
		if (data != null && data.PlayRefreshAnimation)
		{
			return !data.IsSpecialDay;
		}
		return false;
	}

	public void PlayStartAnimation()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Start");
	}

	public void RefreshPreviewAnimation()
	{
		if (Data != null)
		{
			SetPreviewCovered(Data.IsPreviewCovered);
		}
	}

	private void StopSequence(string sequenceName)
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence(sequenceName))
		{
			SequencePlayer.StopSequenceByKey(sequenceName);
			return;
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.CheckSeqActorIsUnStopped(sequenceName))
		{
			AActor? rootActor = GetRootActor();
			AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
			if (obj != null)
			{
				((AUIBaseActor)obj).StopSequenceByKey(sequenceName);
			}
		}
	}

	public void ResetAnimations()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		AnimationVersion++;
		IsTransitioning = false;
		StopSequence("Start");
		StopSequence("Cancel");
		StopSequence("IconChange");
		StopSequence("IconChangeBack");
		foreach (var initialItemState in InitialItemStates)
		{
			(UUIItem, float, FVector2D, FVector) current = initialItemState;
			current.Item1.SetAlpha(current.Item2);
			current.Item1.SetUIRelativeScale3D(ref current.Item4);
			if (current.Item1 != RootItem)
			{
				current.Item1.SetAnchorOffset(current.Item3);
			}
		}
	}

	public override void Clear()
	{
		Data = null;
		ResetAnimations();
		PreviewCovered = false;
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		InitialItemStates.Clear();
	}
}
