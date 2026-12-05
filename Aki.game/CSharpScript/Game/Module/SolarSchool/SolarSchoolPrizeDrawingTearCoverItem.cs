using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingTearCoverItem : SolarSchoolPrizeDrawingTearCoverItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTearItem_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingTearCoverItem _003C_003E4__this;

		public ESolarSchoolTearType tearType;

		public List<ISolarSchoolPrizeAwardData> rewards;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingTearCoverItem solarSchoolPrizeDrawingTearCoverItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourceId = null;
					solarSchoolPrizeDrawingTearCoverItem.TearItem = null;
					switch (tearType)
					{
					case ESolarSchoolTearType.Single:
						solarSchoolPrizeDrawingTearCoverItem.TearItem = new SolarSchoolPrizeDrawingTearItemSingle();
						resourceId = "UiItem_PrizeTearItemA";
						break;
					case ESolarSchoolTearType.Double:
						solarSchoolPrizeDrawingTearCoverItem.TearItem = new SolarSchoolPrizeDrawingTearItemDouble();
						resourceId = "UiItem_PrizeTearItemB";
						break;
					case ESolarSchoolTearType.Super:
						solarSchoolPrizeDrawingTearCoverItem.TearItem = new SolarSchoolPrizeDrawingTearItemSingle();
						resourceId = "UiItem_PrizeTearItemC";
						break;
					case ESolarSchoolTearType.SingleMultiple:
						solarSchoolPrizeDrawingTearCoverItem.TearItem = new SolarSchoolPrizeDrawingTearItemSingle();
						resourceId = "UiItem_PrizeTearItemB02";
						break;
					}
					solarSchoolPrizeDrawingTearCoverItem.TearItem.SetRewardList(rewards);
					UniTask val = solarSchoolPrizeDrawingTearCoverItem.TearItem.CreateThenShowByResourceIdAsync(resourceId, solarSchoolPrizeDrawingTearCoverItem.GetItem(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTearItem_003Ed__40>(ref val2, ref this);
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

	private readonly List<UUIItem> TearItemList = new List<UUIItem>();

	private readonly List<UUIItem> TearShadowItemList = new List<UUIItem>();

	private int CachedSelectedIndex;

	private bool IsOpened;

	public Action? OpenedCallback;

	private FLinearColor GlowOffsetVector = new FLinearColor(1f, 5f, 0f, 0f);

	private readonly List<UUIItem> EmojiItemList = new List<UUIItem>();

	private readonly List<LevelSequencePlayer> EmojiSeqPlayerList = new List<LevelSequencePlayer>();

	private int CachedEmojiIndex = -1;

	private int CachedTearAudioIndex;

	private ESolarSchoolFxLevel FxLevel;

	private bool IsDragStarted;

	private int? LoopAudioHandle;

	private UUIItem? TearRoot;

	private UUIItem? TearShadowRoot;

	private UUINiagara? ShineItem;

	private UUITexture? GlowItem;

	private UUINiagara? BurstItem;

	private UUINiagara? ShineItemMinor;

	private UUINiagara? BurstItemMinor;

	private UUITexture? GlowItemMinor;

	private UUIItem? FxControl;

	private UUIItem? FxControlMinor;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TearRoot = GetItem(1);
		TearShadowRoot = GetItem(5);
		TArray<UUIItem> attachUIChildren = TearRoot.GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			TearItemList.Add(attachUIChildren.Get(i));
		}
		TArray<UUIItem> attachUIChildren2 = TearShadowRoot.GetAttachUIChildren();
		for (int j = 0; j < attachUIChildren2.Num(); j++)
		{
			TearShadowItemList.Add(attachUIChildren2.Get(j));
		}
		EmojiItemList.AddRange(new UUIItem[4]
		{
			GetItem(6),
			GetItem(7),
			GetItem(8),
			GetItem(9)
		});
		foreach (UUIItem emojiItem in EmojiItemList)
		{
			EmojiSeqPlayerList.Add(new LevelSequencePlayer(emojiItem));
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		InitializeFx();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		foreach (LevelSequencePlayer emojiSeqPlayer in EmojiSeqPlayerList)
		{
			emojiSeqPlayer.Clear();
		}
		if (LoopAudioHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(LoopAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
		}
	}

	public void OnTick(float progress)
	{
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		if (IsOpened)
		{
			return;
		}
		if (progress > 0.1f && !IsDragStarted)
		{
			IsDragStarted = true;
			OnFirstStartDrag();
		}
		float num = 1f / (float)TearItemList.Count;
		float num2 = Math.Abs(progress % num) / num;
		int num3 = (int)Math.Floor(progress / num);
		if (num3 < 0)
		{
			num3 = 0;
		}
		if (num3 >= TearItemList.Count)
		{
			PlayRevelAnimation();
			Open(playAudio: true);
			return;
		}
		if (CachedSelectedIndex != num3)
		{
			if (num3 > CachedTearAudioIndex)
			{
				CachedTearAudioIndex = num3;
				AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_tear_new_click");
			}
			else if (num3 < CachedSelectedIndex)
			{
				AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_tear_back");
			}
			else
			{
				AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_tear_torn_click");
			}
			SetTearActive(num3);
		}
		int num4 = num3 - 1;
		if (num4 > CachedEmojiIndex)
		{
			SetEmojiActive(num4);
			EmojiSeqPlayerList[num4].PlaySequencePurely("Emoji");
		}
		if (num4 == -1)
		{
			SetEmojiActive(-1);
		}
		float num5 = ((num3 - 1 >= 0 && num3 - 1 < SolarSchoolPrizeDrawingTearCoverItemConstants.ShineDissolve.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.ShineDissolve[num3 - 1] : 0f);
		float num6 = ((num3 < SolarSchoolPrizeDrawingTearCoverItemConstants.ShineDissolve.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.ShineDissolve[num3] : 0f);
		float num7 = MathUtils.Instance.Lerp(num5, num6, num2);
		UUINiagara? shineItem = ShineItem;
		if (shineItem != null)
		{
			shineItem.SetNiagaraVarFloat("Dissolve", num7);
		}
		UUINiagara? shineItemMinor = ShineItemMinor;
		if (shineItemMinor != null)
		{
			shineItemMinor.SetNiagaraVarFloat("Dissolve", num7);
		}
		float num8 = ((num3 - 1 >= 0 && num3 - 1 < SolarSchoolPrizeDrawingTearCoverItemConstants.GlowMaskOffsetV.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.GlowMaskOffsetV[num3 - 1] : (-4f));
		float num9 = ((num3 < SolarSchoolPrizeDrawingTearCoverItemConstants.GlowMaskOffsetV.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.GlowMaskOffsetV[num3] : (-4f));
		GlowOffsetVector.A = MathUtils.Instance.Lerp(num8, num9, num2);
		UUITexture? glowItem = GlowItem;
		if (glowItem != null)
		{
			((UUIBatchGeometryRenderable)glowItem).SetCustomMaterialVectorParameter(SolarSchoolPrizeDrawingTearCoverItemConstants.GLOW_MASK_UV_NAME, GlowOffsetVector);
		}
		UUITexture? glowItemMinor = GlowItemMinor;
		if (glowItemMinor != null)
		{
			((UUIBatchGeometryRenderable)glowItemMinor).SetCustomMaterialVectorParameter(SolarSchoolPrizeDrawingTearCoverItemConstants.GLOW_MASK_UV_NAME, GlowOffsetVector);
		}
		float num10 = ((num3 - 1 >= 0 && num3 - 1 < SolarSchoolPrizeDrawingTearCoverItemConstants.GlowAlpha.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.GlowAlpha[num3 - 1] : 0f);
		float num11 = ((num3 < SolarSchoolPrizeDrawingTearCoverItemConstants.GlowAlpha.Length) ? SolarSchoolPrizeDrawingTearCoverItemConstants.GlowAlpha[num3] : 0f);
		float alpha = MathUtils.Instance.Lerp(num10, num11, num2);
		UUITexture? glowItem2 = GlowItem;
		if (glowItem2 != null)
		{
			((UUIItem)glowItem2).SetAlpha(alpha);
		}
		UUITexture? glowItemMinor2 = GlowItemMinor;
		if (glowItemMinor2 != null)
		{
			((UUIItem)glowItemMinor2).SetAlpha(alpha);
		}
		AudioSystem.Instance.SetRtpcValue("sys_game_prizedrawing_ticket_torn", progress * 100f, (Nullable)null);
	}

	public bool IsUnOpened()
	{
		return !IsOpened;
	}

	private void SetTearActive(int index)
	{
		if (CachedSelectedIndex >= 0 && CachedSelectedIndex < TearItemList.Count)
		{
			UUIItem val = TearItemList[CachedSelectedIndex];
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		if (index >= 0 && index < TearItemList.Count)
		{
			UUIItem val2 = TearItemList[index];
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
		}
		if (CachedSelectedIndex >= 0 && CachedSelectedIndex < TearShadowItemList.Count)
		{
			UUIItem val3 = TearShadowItemList[CachedSelectedIndex];
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		if (index >= 0 && index < TearShadowItemList.Count)
		{
			UUIItem val4 = TearShadowItemList[index];
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
		CachedSelectedIndex = index;
	}

	private void SetEmojiActive(int index)
	{
		if (CachedEmojiIndex >= 0 && CachedEmojiIndex < EmojiItemList.Count)
		{
			UUIItem val = EmojiItemList[CachedEmojiIndex];
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		if (index >= 0 && index < EmojiItemList.Count)
		{
			UUIItem val2 = EmojiItemList[index];
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
		}
		CachedEmojiIndex = index;
	}

	public void SetTearShadowActive(bool active)
	{
		UUIItem? tearShadowRoot = TearShadowRoot;
		if (tearShadowRoot != null)
		{
			tearShadowRoot.SetUIActive(active);
		}
	}

	public void Open(bool playAudio)
	{
		IsOpened = true;
		UUIItem? tearRoot = TearRoot;
		if (tearRoot != null)
		{
			tearRoot.SetUIActive(false);
		}
		UUIItem? tearShadowRoot = TearShadowRoot;
		if (tearShadowRoot != null)
		{
			tearShadowRoot.SetUIActive(false);
		}
		SetEmojiActive(-1);
		OnOpened();
		if (!playAudio)
		{
			return;
		}
		if (FxLevel != ESolarSchoolFxLevel.None)
		{
			if (LoopAudioHandle.HasValue)
			{
				AudioSystem.Instance.ExecuteAction(LoopAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
				LoopAudioHandle = null;
			}
			AudioSystem.Instance.SetRtpcValue("sys_game_prizedrawing_ticket_torn", 0f, (Nullable)null);
			AudioSystem.Instance.PostEvent("stop_ui_prizedrawing_ticket_bigprize_light_loop");
		}
		switch (FxLevel)
		{
		case ESolarSchoolFxLevel.Super:
			AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_bigprize_light_finish");
			break;
		case ESolarSchoolFxLevel.Minor:
			AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_normalprize_light_finish");
			break;
		case ESolarSchoolFxLevel.None:
			AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_tear_new_click");
			break;
		}
	}

	public void PlayRevelAnimation()
	{
		TearItem?.PlayRevelAnimation();
	}

	private void OnFirstStartDrag()
	{
		if (FxLevel == ESolarSchoolFxLevel.Super)
		{
			UUINiagara? burstItem = BurstItem;
			if (burstItem != null)
			{
				((UUIItem)burstItem).SetUIActive(true);
			}
		}
		else if (FxLevel == ESolarSchoolFxLevel.Minor)
		{
			UUINiagara? burstItemMinor = BurstItemMinor;
			if (burstItemMinor != null)
			{
				((UUIItem)burstItemMinor).SetUIActive(true);
			}
		}
		if (FxLevel != ESolarSchoolFxLevel.None)
		{
			AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_bigprize_light_start");
		}
	}

	public void OnStartDragging()
	{
		if (FxLevel != ESolarSchoolFxLevel.None)
		{
			LoopAudioHandle = AudioSystem.Instance.PostEvent("play_ui_prizedrawing_ticket_bigprize_light_loop");
		}
	}

	public void OnStopDragging()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (FxLevel != ESolarSchoolFxLevel.None)
		{
			if (LoopAudioHandle.HasValue)
			{
				AudioSystem.Instance.ExecuteAction(LoopAudioHandle.Value, (EAudioActionType)0, (Nullable)new ExecuteActionArgs((int?)1000, (Nullable)null, (AActor)null));
				LoopAudioHandle = null;
			}
			AudioSystem.Instance.PostEvent("stop_ui_prizedrawing_ticket_bigprize_light_loop");
		}
	}

	protected void OnOpened()
	{
		OpenedCallback?.Invoke();
	}

	public void Reset()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		IsOpened = false;
		TearRoot.SetUIActive(true);
		SetTearActive(0);
		UUINiagara? shineItem = ShineItem;
		if (shineItem != null)
		{
			shineItem.SetNiagaraVarFloat("Dissolve", 0f);
		}
		UUINiagara? shineItemMinor = ShineItemMinor;
		if (shineItemMinor != null)
		{
			shineItemMinor.SetNiagaraVarFloat("Dissolve", 0f);
		}
		GlowOffsetVector.A = -4f;
		UUITexture? glowItem = GlowItem;
		if (glowItem != null)
		{
			((UUIBatchGeometryRenderable)glowItem).SetCustomMaterialVectorParameter(SolarSchoolPrizeDrawingTearCoverItemConstants.GLOW_MASK_UV_NAME, GlowOffsetVector);
		}
		UUITexture? glowItemMinor = GlowItemMinor;
		if (glowItemMinor != null)
		{
			((UUIBatchGeometryRenderable)glowItemMinor).SetCustomMaterialVectorParameter(SolarSchoolPrizeDrawingTearCoverItemConstants.GLOW_MASK_UV_NAME, GlowOffsetVector);
		}
		UUITexture? glowItem2 = GlowItem;
		if (glowItem2 != null)
		{
			((UUIItem)glowItem2).SetAlpha(0f);
		}
		UUITexture? glowItemMinor2 = GlowItemMinor;
		if (glowItemMinor2 != null)
		{
			((UUIItem)glowItemMinor2).SetAlpha(0f);
		}
		UUINiagara? burstItem = BurstItem;
		if (burstItem != null)
		{
			((UUIItem)burstItem).SetUIActive(false);
		}
		UUINiagara? burstItemMinor = BurstItemMinor;
		if (burstItemMinor != null)
		{
			((UUIItem)burstItemMinor).SetUIActive(false);
		}
		CachedTearAudioIndex = 0;
		IsDragStarted = false;
	}

	public void RefreshEffectVisible(ESolarSchoolFxLevel fxLevel)
	{
		FxLevel = fxLevel;
		TearShadowRoot.SetUIActive(fxLevel == ESolarSchoolFxLevel.None);
		UUIItem? fxControl = FxControl;
		if (fxControl != null)
		{
			fxControl.SetUIActive(fxLevel == ESolarSchoolFxLevel.Super);
		}
		UUIItem? fxControl2 = FxControl;
		if (fxControl2 != null)
		{
			fxControl2.SetAlpha((float)((fxLevel == ESolarSchoolFxLevel.Super) ? 1 : 0));
		}
		UUIItem? fxControlMinor = FxControlMinor;
		if (fxControlMinor != null)
		{
			fxControlMinor.SetUIActive(fxLevel == ESolarSchoolFxLevel.Minor);
		}
		UUIItem? fxControlMinor2 = FxControlMinor;
		if (fxControlMinor2 != null)
		{
			fxControlMinor2.SetAlpha((float)((fxLevel == ESolarSchoolFxLevel.Minor) ? 1 : 0));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTearItem_003Ed__40))]
	public UniTask CreateTearItem(List<ISolarSchoolPrizeAwardData> rewards, ESolarSchoolTearType tearType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTearItem_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rewards = rewards;
		obj.tearType = tearType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTearItem_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem GetFxControl()
	{
		return FxControl;
	}

	public UUIItem GetFxControlMinor()
	{
		return FxControlMinor;
	}

	private void InitializeFx()
	{
		ShineItem = GetUiNiagara(3);
		GlowItem = GetTexture(4);
		BurstItem = GetUiNiagara(2);
		ShineItemMinor = GetUiNiagara(13);
		BurstItemMinor = GetUiNiagara(12);
		GlowItemMinor = GetTexture(11);
		FxControl = GetItem(14);
		FxControlMinor = GetItem(15);
		UUINiagara? shineItem = ShineItem;
		if (shineItem != null)
		{
			((UUIItem)shineItem).SetUIActive(true);
		}
		UUITexture? glowItem = GlowItem;
		if (glowItem != null)
		{
			((UUIItem)glowItem).SetUIActive(true);
		}
		UUINiagara? burstItem = BurstItem;
		if (burstItem != null)
		{
			((UUIItem)burstItem).SetUIActive(false);
		}
		UUINiagara? shineItemMinor = ShineItemMinor;
		if (shineItemMinor != null)
		{
			((UUIItem)shineItemMinor).SetUIActive(true);
		}
		UUINiagara? burstItemMinor = BurstItemMinor;
		if (burstItemMinor != null)
		{
			((UUIItem)burstItemMinor).SetUIActive(false);
		}
		UUITexture? glowItemMinor = GlowItemMinor;
		if (glowItemMinor != null)
		{
			((UUIItem)glowItemMinor).SetUIActive(true);
		}
		UUIItem? fxControl = FxControl;
		if (fxControl != null)
		{
			fxControl.SetUIActive(false);
		}
		UUIItem? fxControlMinor = FxControlMinor;
		if (fxControlMinor != null)
		{
			fxControlMinor.SetUIActive(false);
		}
	}

	public SolarSchoolPrizeDrawingTearCoverItem()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
	}
}
