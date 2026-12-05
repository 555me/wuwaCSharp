using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncirclePlayView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMapItemTemplate_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EncirclePlayMapItemView itemView;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = itemView.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapItemTemplate_003Ed__25>(ref val2, ref this);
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

	private const int MONSTER1_ITEM_ID = 2;

	private const int MONSTER2_ITEM_ID = 3;

	private const int HELP_ID = 504;

	private PopupCaptionItem? CaptionItem;

	private IEncircleArgs? Param;

	private readonly Dictionary<int, EncirclePlayMapItemView> ChildItems = new Dictionary<int, EncirclePlayMapItemView>();

	private ULGUIPlayTweenComponent? Monster1PlayTweenComp;

	private ULGUIPlayTweenComponent? Monster2PlayTweenComp;

	private FLGUIDelegateHandleWrapper? EncirclePlayTweenEndCbWrapper1;

	private FLGUIDelegateHandleWrapper? EncirclePlayTweenEndCbWrapper2;

	private LevelSequencePlayer? ViewSequencePlayer;

	private Action? OnTweenEnd;

	private int CurrentStep;

	private int DifficultyStep;

	private bool CanNotClick;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickedBtnReset));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<Dictionary<int, IHexData>>(EEventName.EncircleReset, OnEncircleReset);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EncircleReset, (Delegate)new Action<Dictionary<int, IHexData>>(OnEncircleReset));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(3));
		CaptionItem.SetCloseCallBack(OnClickedCloseButton);
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
		Param = OpenParam as IEncircleArgs;
		InitMap();
		InitTween();
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		CanNotClick = false;
	}

	protected override void OnBeforeDestroy()
	{
		ChildItems.Clear();
		if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper1 != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? monster1PlayTweenComp = Monster1PlayTweenComp;
			if (monster1PlayTweenComp != null)
			{
				ULGUIPlayTween playTween = monster1PlayTweenComp.GetPlayTween();
				if (playTween != null)
				{
					playTween.UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper1);
				}
			}
			EncirclePlayTweenEndCbWrapper1 = null;
		}
		if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper2 != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? monster1PlayTweenComp2 = Monster1PlayTweenComp;
			if (monster1PlayTweenComp2 != null)
			{
				ULGUIPlayTween playTween2 = monster1PlayTweenComp2.GetPlayTween();
				if (playTween2 != null)
				{
					playTween2.UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper2);
				}
			}
			EncirclePlayTweenEndCbWrapper2 = null;
		}
		if (OnTweenEnd != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)OnTweenEnd);
		}
		USpineSkeletonAnimationComponent? spine = GetSpine(2);
		if (spine != null)
		{
			spine.ClearTracks();
		}
		USpineSkeletonAnimationComponent? spine2 = GetSpine(2);
		if (spine2 != null)
		{
			((FMulticastScriptDelegate)spine2.AnimationComplete).Clear();
		}
		USpineSkeletonAnimationComponent? spine3 = GetSpine(9);
		if (spine3 != null)
		{
			spine3.ClearTracks();
		}
		USpineSkeletonAnimationComponent? spine4 = GetSpine(9);
		if (spine4 != null)
		{
			((FMulticastScriptDelegate)spine4.AnimationComplete).Clear();
		}
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
		CanNotClick = false;
	}

	private void InitTween()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		Monster1PlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetItem(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		Monster2PlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
	}

	private void InitMap()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		UUIItem item2 = GetItem(0);
		foreach (IHexData hexData in Param.Hexes.Values)
		{
			(int PosX, int PosY) planePos = EncircleUtils.Instance.HexPosToPlanePos(hexData.HexPos);
			UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
			((UActorComponent)val).SetActive(true, false);
			(float, float) tuple = CalcItemOffset(planePos);
			val.SetAnchorOffsetX(tuple.Item1);
			val.SetAnchorOffsetY(tuple.Item2);
			EncirclePlayMapItemView newMapItemClass = new EncirclePlayMapItemView();
			UniTaskExtensions.ContinueWith(CreateMapItemTemplate(val, newMapItemClass), (Action)(() =>
			{
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Invalid comparison between Unknown and I4
				newMapItemClass.SetPos(planePos.PosX, planePos.PosY);
				int num = EncircleUtils.Instance.PlanePosToKey(planePos.PosX, planePos.PosY);
				ChildItems[num] = newMapItemClass;
				newMapItemClass.ChangeNorMap(hexData.MapId, num);
				if ((int)hexData.Type == 2)
				{
					SetMonsterPos(hexData.MapId, newMapItemClass, init: true);
				}
			}));
		}
		SetCurrentStepText(0);
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		int currentChallengeId = EncirclePlayLevelController.Instance.GetCurrentChallengeId();
		SetBestRecordStepTxt(encircleData.GetChallengeRecord(currentChallengeId));
	}

	private (float OffsetX, float OffsetY) CalcItemOffset((int PosX, int PosY) planePos)
	{
		int num = (int)Math.Floor((double)Param.Height / 2.0);
		int num2 = (int)Math.Floor((double)Param.Width / 2.0);
		UUIItem? item = GetItem(7);
		float width = item.GetWidth();
		float height = item.GetHeight();
		float num3 = height * ((Param.Height % 2 == 0) ? 0.5f : 0f);
		return (OffsetX: width * ((Param.Width % 2 == 0) ? 0.5f : 0f) + (float)(planePos.PosX - num2) * width * 1.1f + (((planePos.PosY + 1) % 2 == 1) ? (width * 0.55f) : 0f), OffsetY: 0f - num3 + (float)(-planePos.PosY + num) * height * 0.84f);
	}

	private void ResetMap(Dictionary<int, IHexData> hexes)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		SetCurrentStepText(0);
		foreach (IHexData value2 in hexes.Values)
		{
			(int, int) tuple = EncircleUtils.Instance.HexPosToPlanePos(value2.HexPos);
			ChildItems.TryGetValue(EncircleUtils.Instance.PlanePosToKey(tuple.Item1, tuple.Item2), out EncirclePlayMapItemView value);
			if (value != null)
			{
				value.ChangeNorMap(value2.MapId, EncircleUtils.Instance.HexPosToKey(value2.HexPos));
				if ((int)value2.Type == 2)
				{
					SetMonsterPos(value2.MapId, value, init: true);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateMapItemTemplate_003Ed__25))]
	private UniTask CreateMapItemTemplate(UUIItem item, EncirclePlayMapItemView itemView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapItemTemplate_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.itemView = itemView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapItemTemplate_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetMonsterPos(int mapItemId, EncirclePlayMapItemView currentMapItemView, bool init = false, int towardDirection = 1, bool goSleep = false, bool goOutSide = false)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = null;
		ULGUIPlayTweenComponent val2 = null;
		USpineSkeletonAnimationComponent val3 = null;
		int num = 1;
		switch (mapItemId)
		{
		case 2:
			val = GetItem(1);
			val2 = Monster1PlayTweenComp;
			val3 = GetSpine(2);
			num = 1;
			break;
		case 3:
			val = GetItem(8);
			val2 = Monster2PlayTweenComp;
			val3 = GetSpine(9);
			num = 2;
			break;
		default:
			return;
		}
		val.SetUIActive(true);
		if (towardDirection != 0 && val != null)
		{
			val.SetUIItemScale(new FVector((float)towardDirection, 1f, 1f));
		}
		UUIItem? item = GetItem(0);
		float? num2 = ((item != null) ? new float?(item.GetAnchorOffsetX()) : ((float?)null)) + ((currentMapItemView != null) ? new float?(currentMapItemView.GetRootItem().GetAnchorOffsetX()) : ((float?)null));
		float? num3 = ((item != null) ? new float?(item.GetAnchorOffsetY()) : ((float?)null)) + ((currentMapItemView != null) ? new float?(currentMapItemView.GetRootItem().GetAnchorOffsetY()) : ((float?)null));
		if (init)
		{
			ResetSpineStatus(val3);
			StopTween(val);
			if (val != null)
			{
				val.SetAnchorOffsetX(num2.GetValueOrDefault());
			}
			if (val != null)
			{
				val.SetAnchorOffsetY(num3.GetValueOrDefault());
			}
			if (val3 != null)
			{
				val3.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
			}
		}
		else
		{
			PlayTween(val, val2, val3, num2.GetValueOrDefault(), num3.GetValueOrDefault(), goSleep, goOutSide, num);
		}
	}

	private void PlayTween(UUIItem monsterItem, ULGUIPlayTweenComponent monsterTween, USpineSkeletonAnimationComponent monsterSpine, float offsetX, float offsetY, bool goSleep, bool goOutSide, int monsterIndex)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		float anchorOffsetX = monsterItem.GetAnchorOffsetX();
		float anchorOffsetY = monsterItem.GetAnchorOffsetY();
		ULGUIPlayTween playTween = monsterTween.GetPlayTween();
		ULGUIPlayTween_Vector2 tween = (ULGUIPlayTween_Vector2)(object)((playTween is ULGUIPlayTween_Vector2) ? playTween : null);
		tween.from = Vector2D.Create((double)anchorOffsetX, (double)anchorOffsetY).ToUeVector2D(false);
		tween.to = Vector2D.Create((double)offsetX, (double)offsetY).ToUeVector2D(false);
		double x = ((USceneComponent)monsterItem).D_K2_GetComponentScale().X;
		string sleepAnimName = "";
		string sleepStartAnimName = "";
		string text = "";
		if (x > 0.0)
		{
			sleepAnimName = ESpineAnimation.Sleep.ToEnumString();
			sleepStartAnimName = ESpineAnimation.SleepStart.ToEnumString();
			text = ESpineAnimation.WakeUp.ToEnumString();
		}
		else if (x < 0.0)
		{
			sleepAnimName = ESpineAnimation.Sleep2.ToEnumString();
			sleepStartAnimName = ESpineAnimation.SleepStart2.ToEnumString();
			text = ESpineAnimation.WakeUp2.ToEnumString();
		}
		if (anchorOffsetX == offsetX && anchorOffsetY == offsetY)
		{
			UTrackEntry current = monsterSpine.GetCurrent(0);
			if (!(((current != null) ? current.getAnimationName() : null) == sleepAnimName))
			{
				UTrackEntry current2 = monsterSpine.GetCurrent(0);
				if (!(((current2 != null) ? current2.getAnimationName() : null) == sleepStartAnimName))
				{
					monsterSpine.SetAnimation(0, sleepAnimName, true);
					goto IL_01c6;
				}
			}
			monsterSpine.SetAnimation(0, text, false);
			monsterSpine.AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? entry) =>
			{
				monsterSpine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
			}));
			goto IL_01c6;
		}
		OnTweenEnd = () =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			if (goOutSide)
			{
				tween.from = Vector2D.Create((double)offsetX, (double)offsetY).ToUeVector2D(false);
				tween.to = Vector2D.Create((double)(offsetX * 1.3f), (double)(offsetY * 1.3f)).ToUeVector2D(false);
				ResetSpineStatus(monsterSpine);
				monsterSpine.SetAnimation(0, ESpineAnimation.WalkAway.ToEnumString(), false);
				if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper1 != (UnrealScriptStructProxy)null)
				{
					((ULGUIPlayTween)tween).UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper1);
				}
				if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper2 != (UnrealScriptStructProxy)null)
				{
					((ULGUIPlayTween)tween).UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper2);
				}
				monsterTween.Stop();
				monsterTween.Play();
				monsterSpine.AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? entry) =>
				{
					PushNextState();
					CanNotClick = false;
				}));
			}
			else
			{
				if (goSleep)
				{
					monsterSpine.SetAnimation(0, sleepStartAnimName, false);
					monsterSpine.AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? entry) =>
					{
						monsterSpine.SetAnimation(0, sleepAnimName, true);
					}));
				}
				else
				{
					monsterSpine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
				}
				PushNextState();
			}
		};
		if (monsterIndex == 1)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)OnTweenEnd);
			if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper1 != (UnrealScriptStructProxy)null)
			{
				((ULGUIPlayTween)tween).UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper1);
			}
			FLGUIPlayTweenCompleteDynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)OnTweenEnd);
			EncirclePlayTweenEndCbWrapper1 = ((ULGUIPlayTween)tween).RegisterOnComplete(ref val);
		}
		else
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)OnTweenEnd);
			if ((UnrealScriptStructProxy)(object)EncirclePlayTweenEndCbWrapper2 != (UnrealScriptStructProxy)null)
			{
				((ULGUIPlayTween)tween).UnregisterOnComplete(ref EncirclePlayTweenEndCbWrapper2);
			}
			FLGUIPlayTweenCompleteDynamicDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)OnTweenEnd);
			EncirclePlayTweenEndCbWrapper2 = ((ULGUIPlayTween)tween).RegisterOnComplete(ref val2);
		}
		if (goOutSide)
		{
			CanNotClick = true;
		}
		monsterTween.Stop();
		monsterTween.Play();
		monsterSpine.SetAnimation(0, ESpineAnimation.Walk.ToEnumString(), false);
		return;
		IL_01c6:
		EncirclePlayLevelController.Instance.TryPushMoveToNextState();
	}

	private void StopTween(UUIItem monsterItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((UActorComponent)monsterItem).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			((ULGUIPlayTweenComponent)((val2 is ULGUIPlayTweenComponent) ? val2 : null)).Stop();
		}
	}

	public void ShowSuccessNiagara()
	{
		foreach (EncirclePlayMapItemView value in ChildItems.Values)
		{
			value?.ShowSuccess();
		}
	}

	public void SetMonsterDead(int monsterId)
	{
		USpineSkeletonAnimationComponent val = null;
		switch (monsterId)
		{
		case 2:
			val = GetSpine(2);
			break;
		case 3:
			val = GetSpine(9);
			break;
		}
		ResetSpineStatus(val);
		if (val != null)
		{
			val.SetAnimation(0, ESpineAnimation.Die.ToEnumString(), false);
		}
	}

	private void PushNextState()
	{
		EncirclePlayLevelController.Instance.TryPushMoveToNextState();
	}

	private void OnEncircleReset(Dictionary<int, IHexData> hexes)
	{
		ViewSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		ViewSequencePlayer.PlayLevelSequenceByName("Refresh");
		ResetMap(hexes);
	}

	public void SetAllMonsterDead(List<int> monsterIds)
	{
		USpineSkeletonAnimationComponent monsterSpine = null;
		foreach (int monsterId in monsterIds)
		{
			switch (monsterId)
			{
			case 2:
				monsterSpine = GetSpine(2);
				break;
			case 3:
				monsterSpine = GetSpine(9);
				break;
			}
			ResetSpineStatus(monsterSpine);
			USpineSkeletonAnimationComponent val = monsterSpine;
			if (val != null)
			{
				val.SetAnimation(0, ESpineAnimation.Die.ToEnumString(), false);
			}
			ShowSuccessNiagara();
		}
		CanNotClick = true;
		Action<UTrackEntry?> executeWin = null;
		executeWin = (UTrackEntry? trackEntry) =>
		{
			USpineSkeletonAnimationComponent val3 = monsterSpine;
			if (val3 != null)
			{
				val3.AnimationComplete.Remove(executeWin);
			}
			EncirclePlayLevelController.Instance.ExecuteWin();
			CanNotClick = false;
		};
		USpineSkeletonAnimationComponent val2 = monsterSpine;
		if (val2 != null)
		{
			val2.AnimationComplete.Add(executeWin);
		}
	}

	public void ChangeEncircleMap(int mapItemId, IHexPos currentPos, IHexPos? oldPos)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapItemType = ActivityEncircleConfig.Instance.GetMapItemType(mapItemId);
		int num = EncircleUtils.Instance.HexPosToKey(currentPos);
		if (mapItemType == (Nullable)2)
		{
			if (oldPos != null)
			{
				ChildItems.TryGetValue(EncircleUtils.Instance.HexPosToKey(oldPos), out EncirclePlayMapItemView value);
				value?.ChangeNorMap(0);
			}
			ChildItems.TryGetValue(num, out EncirclePlayMapItemView value2);
			Nullable type = value2.GetType2();
			bool goSleep = false;
			if (type.HasValue && type == (Nullable)3)
			{
				goSleep = true;
			}
			bool goOutSide = false;
			if (EncirclePlayLevelController.Instance.CheckIsBoundary(currentPos))
			{
				goOutSide = true;
			}
			value2?.ChangeNorMap(mapItemId, num);
			SetMonsterPos(mapItemId, value2, init: false, GetTowardDirection(oldPos, currentPos), goSleep, goOutSide);
		}
		else
		{
			ChildItems.TryGetValue(num, out EncirclePlayMapItemView value3);
			value3?.ChangeNorMap(mapItemId, num);
		}
	}

	private int GetTowardDirection(IHexPos? oldPos, IHexPos currentPos)
	{
		if (oldPos == null)
		{
			return 1;
		}
		if (oldPos == currentPos)
		{
			return 0;
		}
		if (currentPos.PosX - oldPos.PosX < 0)
		{
			return -1;
		}
		return 1;
	}

	public void ShowItemMoveEffect(int posKey, bool value)
	{
		ChildItems.TryGetValue(posKey, out EncirclePlayMapItemView value2);
		value2?.ShowMonsterMoveEffect(value);
	}

	public void RefreshStepText()
	{
		if (DifficultyStep > 0)
		{
			GetText(5).SetText("<color=#fed966>" + DifficultyStep + "</color>+" + CurrentStep, true);
		}
		else
		{
			GetText(5).SetText(CurrentStep.ToString(), true);
		}
	}

	public void SetCurrentStepText(int count)
	{
		CurrentStep = count;
		RefreshStepText();
	}

	public void SetDifficultyStepTxt(int count)
	{
		DifficultyStep = count;
		RefreshStepText();
	}

	public void SetBestRecordStepTxt(int count)
	{
		string text = count.ToString();
		if (count == 0)
		{
			text = "--";
		}
		GetText(6).SetText(text, true);
	}

	public void ResetSpineStatus(USpineSkeletonAnimationComponent monsterSpine)
	{
		((USpineSkeletonComponent)monsterSpine).SetToSetupPose();
		monsterSpine.ClearTracks();
		((FMulticastScriptDelegate)monsterSpine.AnimationComplete).Clear();
	}

	private void OnClickedBtnReset()
	{
		if (!CanNotClick)
		{
			Action value = () =>
			{
			};
			Action value2 = () =>
			{
				EncirclePlayLevelController.Instance.ResetEncircle();
			};
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.EncircleResetConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.FunctionMap.Add(2, value2);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickedCloseButton()
	{
		if (!CanNotClick)
		{
			Action value = () =>
			{
			};
			Action value2 = () =>
			{
				EncirclePlayLevelController.Instance.CloseEncircle();
			};
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.EncircleExitConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.FunctionMap.Add(2, value2);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickHelpBtn()
	{
		if (!CanNotClick)
		{
			HelpController.Instance.OpenHelpById(504);
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityEncircleController.Instance.ActivityId))
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}
}
