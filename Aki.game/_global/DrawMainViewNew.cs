using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrawMainViewNew(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EDrawMainViewNewDefine
	{
		DragArea,
		SkipBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> list = new List<int>();
					GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
					foreach (GachaResult gachaResult in curGachaResult)
					{
						list.Add(gachaResult.Proto_GachaReward.ItemId);
					}
					UniTask val = GachaModel.Instance.PreloadGachaSequence(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private const int SHOW_TIPS_DELAY = 2000;

	protected float Delay;

	protected bool IsHold;

	protected bool IsShowTips;

	protected bool IsEnd;

	protected int MaxQuality;

	protected bool HasNewItems;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected BP_GachaInteract_C? GachaBP;

	protected bool IsFirstShow = true;

	protected bool IsFireEndGacha;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickSkip));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (IsFirstShow)
		{
			int times = GachaModel.Instance.CurGachaResult.Length;
			int num = 0;
			GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
			foreach (GachaResult gachaResult in curGachaResult)
			{
				int itemId = gachaResult.Proto_GachaReward.ItemId;
				int num2 = InventoryConfig.Instance.GetItemConfigData(itemId)?.QualityId ?? 0;
				HasNewItems = HasNewItems || (num2 >= 4 && gachaResult.IsNew);
				num = Math.Max(num, num2);
			}
			InitGachaBp(times, num);
			InitAudioState(times, num);
			IsFirstShow = false;
		}
		if (Info.Instance.IsMacPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 0", (APlayerController)null);
		}
		MenuController.Instance.CloseAllFilter();
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnTick(float delta)
	{
		if (!IsHold && !IsShowTips && !IsEnd)
		{
			Delay += delta;
			if (Delay > 2000f)
			{
				IsShowTips = true;
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.EndGachaScene, (Action)OnEndGacha);
		EventSystem.Instance.Add<bool>(EEventName.GachaClick, OnGachaClick);
		EventSystem.Instance.Add(EEventName.GachaInteractFinish, (Action)OnGachaInteractFinish);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EndGachaScene, (Action)OnEndGacha);
		EventSystem.Instance.Remove(EEventName.GachaClick, (Delegate)new Action<bool>(OnGachaClick));
		EventSystem.Instance.Remove(EEventName.GachaInteractFinish, (Action)OnGachaInteractFinish);
	}

	protected void InitGachaBp(int times, int maxQuality)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		E_GachaResultNew gachaResult = E_GachaResultNew.OneShotNormal;
		if (times == 1)
		{
			switch (maxQuality)
			{
			case 3:
				gachaResult = E_GachaResultNew.OneShotNormal;
				break;
			case 4:
				gachaResult = E_GachaResultNew.OneShotPurple;
				break;
			case 5:
				gachaResult = E_GachaResultNew.OneShotGolden;
				break;
			}
		}
		else
		{
			switch (maxQuality)
			{
			case 4:
				gachaResult = E_GachaResultNew.TenShotsPurple;
				break;
			case 5:
				gachaResult = E_GachaResultNew.TenShotsGolden;
				break;
			}
		}
		MaxQuality = maxQuality;
		GachaBP = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("GachaBP").Value, (ECollectActorType)0) as BP_GachaInteract_C;
		GachaBP.TSInitParameters(gachaResult);
		((AActor)GachaBP).SetTickableWhenPaused(true);
		UTimelineComponent? timeline_ = GachaBP.Timeline_0;
		if (timeline_ != null)
		{
			((UActorComponent)timeline_).SetTickableWhenPaused(true);
		}
	}

	protected void InitAudioState(int times, int maxQuality)
	{
		AudioSystem.Instance.SetState("ui_gacha_times", (times == 1) ? "one" : "ten", true);
		switch (maxQuality)
		{
		case 3:
			AudioSystem.Instance.SetState("ui_gacha_quality_max", "normal", true);
			break;
		case 4:
			AudioSystem.Instance.SetState("ui_gacha_quality_max", "purple", true);
			break;
		case 5:
			AudioSystem.Instance.SetState("ui_gacha_quality_max", "golden", true);
			break;
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		BP_GachaInteract_C? gachaBP = GachaBP;
		if (gachaBP == null || !((UnrealObject)gachaBP).IsValid())
		{
			return;
		}
		GachaBP?.EndGachaSequence();
		BP_GachaInteract_C? gachaBP2 = GachaBP;
		if (gachaBP2 == null)
		{
			return;
		}
		ALevelSequenceActor? levelSequenceShow = gachaBP2.LevelSequenceShow;
		if (levelSequenceShow != null)
		{
			ULevelSequencePlayer sequencePlayer = levelSequenceShow.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
		}
	}

	protected void OnClickSkip()
	{
		GachaBP.IsSkip = true;
		if (GachaBP.WhiteScreen)
		{
			UTimelineComponent? timeline_ = GachaBP.Timeline_0;
			if (timeline_ != null)
			{
				timeline_.Stop();
			}
			GachaBP.WhiteScreenOff();
		}
		OnEndGacha();
	}

	protected void OnEndGacha()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IsShowTips = true;
		if (IsFireEndGacha)
		{
			return;
		}
		if (GachaBP.IsSkip)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(BlackScreenController.Instance.AddBlackScreenAsync("Start", "GachaSkip"), (Action)(() =>
			{
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				if (MaxQuality == 5 || HasNewItems)
				{
					object obj = OpenParam;
					if (obj != null)
					{
						(obj as IGachaViewOpenData).IsOnlyShowGold = true;
					}
					else
					{
						obj = new GachaViewOpenData
						{
							SkipOnLoadResourceFinish = false,
							ResultViewHideExtraReward = false,
							IsOnlyShowGold = true
						};
					}
					UiManager.Instance.OpenView(EUiViewName.GachaScanView, obj, (bool _, int _) =>
					{
						UiManager.Instance.CloseView(ViewInfo.Name);
					});
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.GachaResultView, OpenParam, (bool _, int _) =>
					{
						UiManager.Instance.CloseView(ViewInfo.Name);
					});
					BP_UpdateInteract_C obj2 = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("UpdateInteractBP").Value, (ECollectActorType)0) as BP_UpdateInteract_C;
					obj2?.EndGachaScene();
					if (obj2 != null)
					{
						((AActor)obj2).SetTickableWhenPaused(true);
					}
				}
			})));
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.GachaScanView, OpenParam, (bool _, int _) =>
			{
				UiManager.Instance.CloseView(ViewInfo.Name);
			});
		}
		IsFireEndGacha = true;
	}

	protected void OnGachaInteractFinish()
	{
		IsEnd = true;
		_ = IsShowTips;
	}

	protected void OnGachaClick(bool isPress)
	{
		if (isPress)
		{
			IsHold = true;
			Delay = 0f;
			IsShowTips = false;
		}
		else
		{
			IsHold = false;
		}
	}
}
