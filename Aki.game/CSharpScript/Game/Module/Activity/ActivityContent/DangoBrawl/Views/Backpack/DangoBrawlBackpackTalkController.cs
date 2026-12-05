using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;

public class DangoBrawlBackpackTalkController
{
	private enum EBubblePriority
	{
		None = 0,
		Tips = 1,
		Trash = 2,
		Weapon = Trash,
		CostUp = 3
	}

	private ActivityDangoBrawlData ActData;

	private UUIItem PnlChat;

	private UUIText TxtChat;

	private Nullable RoleConfig;

	private Nullable ActivityConfig;

	private UiSequencePlayer? SequencePlayer;

	private int IdleTickId = -1;

	private bool PendingIdleTalk;

	private long LastActiveWallMs;

	private long BubbleHideAtWallMs;

	private EBubblePriority CurrentPriority;

	private USpineSkeletonAnimationComponent? RoleSpine;

	private UTrackEntry? TalkEntry;

	private static long NowWallMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

	public void Init(ActivityDangoBrawlData actData, UUIItem pnlChat, UUIText txtChat, int roleId, UiSequencePlayer? sequencePlayer, USpineSkeletonAnimationComponent? roleSpine)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (roleId > 0)
		{
			ActData = actData;
			PnlChat = pnlChat;
			TxtChat = txtChat;
			SequencePlayer = sequencePlayer;
			RoleSpine = roleSpine;
			RoleConfig = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
			ActivityConfig = DangoBrawlConfig.Instance.GetActivityConfigById(ActData.Id);
			ref Nullable roleConfig = ref RoleConfig;
			object obj;
			if (!roleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlRole valueOrDefault = roleConfig.GetValueOrDefault();
				obj = valueOrDefault.ShopIdleSpineAnim;
			}
			string text = (string)obj;
			if (RoleSpine != null && ((UnrealObject)RoleSpine).IsValid() && !string.IsNullOrEmpty(text))
			{
				RoleSpine.SetAnimation(0, text, true);
			}
			LastActiveWallMs = NowWallMs;
			IdleTickId = TickSystem.Instance.Add((Action<float>)OnIdleTick, "DangoBrawlShopIdleTalk", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
			EventSystem.Instance.Add(EEventName.OnDangoBrawlFightStateModify, (Delegate)new Action<EDangoBrawlFightState, EDangoBrawlFightState>(OnStartFightStateModify));
			EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnRoundStartEffectsReady);
			EventSystem.Instance.Add(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
			EventSystem.Instance.Add(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopComposed));
			InputDistributeController.Instance.BindActionIgnoreLimit("UI左键点击", OnAnyInput);
		}
	}

	public void Destroy()
	{
		TickSystem.Instance.Remove(IdleTickId);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFightStateModify, (Delegate)new Action<EDangoBrawlFightState, EDangoBrawlFightState>(OnStartFightStateModify));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnRoundStartEffectsReady);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopComposed));
		InputDistributeController.Instance.UnBindActionIgnoreLimit("UI左键点击", OnAnyInput);
		BubbleHideAtWallMs = 0L;
		SequencePlayer = null;
		CurrentPriority = EBubblePriority.None;
		PendingIdleTalk = false;
		RoleSpine = null;
		TalkEntry = null;
	}

	private void OnIdleTick(float deltaMs)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		long nowWallMs = NowWallMs;
		if (BubbleHideAtWallMs > 0 && nowWallMs >= BubbleHideAtWallMs)
		{
			BubbleHideAtWallMs = 0L;
			HideBubble();
		}
		if (!ActivityConfig.HasValue)
		{
			return;
		}
		long num = nowWallMs - LastActiveWallMs;
		DangoBrawlActivity value = ActivityConfig.Value;
		if (num >= value.ShopTipsTalkGapTime)
		{
			LastActiveWallMs = nowWallMs;
			ref Nullable roleConfig = ref RoleConfig;
			object talkIdListStr;
			DangoBrawlRole valueOrDefault;
			if (!roleConfig.HasValue)
			{
				talkIdListStr = null;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				talkIdListStr = valueOrDefault.GetShopTipsTalkIdListArray();
			}
			ref Nullable roleConfig2 = ref RoleConfig;
			object obj;
			if (!roleConfig2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfig2.GetValueOrDefault();
				obj = valueOrDefault.ShopTipsTalkSpineAnim;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			ref Nullable roleConfig3 = ref RoleConfig;
			object obj2;
			if (!roleConfig3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfig3.GetValueOrDefault();
				obj2 = valueOrDefault.ShopIdleSpineAnim;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			TryShowTalk((int[]?)talkIdListStr, EBubblePriority.Tips, (string)obj, (string)obj2);
		}
	}

	private void OnAnyInput(string _, InputDistributeDefine.EActionType type, InputIdentification __)
	{
		if (type == InputDistributeDefine.EActionType.Press)
		{
			LastActiveWallMs = NowWallMs;
		}
	}

	private void OnStartFightStateModify(EDangoBrawlFightState state, EDangoBrawlFightState preState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (state == EDangoBrawlFightState.Matching)
		{
			ref Nullable roleConfig = ref RoleConfig;
			object talkIdListStr;
			DangoBrawlRole valueOrDefault;
			if (!roleConfig.HasValue)
			{
				talkIdListStr = null;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				talkIdListStr = valueOrDefault.GetShopTrashTalkIdListArray();
			}
			ref Nullable roleConfig2 = ref RoleConfig;
			object obj;
			if (!roleConfig2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfig2.GetValueOrDefault();
				obj = valueOrDefault.ShopTrashTalkSpineAnim;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			ref Nullable roleConfig3 = ref RoleConfig;
			object obj2;
			if (!roleConfig3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfig3.GetValueOrDefault();
				obj2 = valueOrDefault.ShopIdleSpineAnim;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			TryShowTalk((int[]?)talkIdListStr, EBubblePriority.Trash, (string)obj, (string)obj2);
		}
	}

	private void OnRoundStartEffectsReady()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (ActData.FightersServerData.GetCostDelta() > 0)
		{
			ref Nullable roleConfig = ref RoleConfig;
			object talkIdListStr;
			DangoBrawlRole valueOrDefault;
			if (!roleConfig.HasValue)
			{
				talkIdListStr = null;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				talkIdListStr = valueOrDefault.GetShopCostUpTalkIdListArray();
			}
			ref Nullable roleConfig2 = ref RoleConfig;
			object obj;
			if (!roleConfig2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfig2.GetValueOrDefault();
				obj = valueOrDefault.ShopCostUpTalkSpineAnim;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			ref Nullable roleConfig3 = ref RoleConfig;
			object obj2;
			if (!roleConfig3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfig3.GetValueOrDefault();
				obj2 = valueOrDefault.ShopIdleSpineAnim;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			TryShowTalk((int[]?)talkIdListStr, EBubblePriority.CostUp, (string)obj, (string)obj2);
		}
	}

	private void OnItemAcquired(int configId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDangoBrawlItemById.GetConfig(configId, true);
		if (!config.HasValue || !ActivityConfig.HasValue)
		{
			return;
		}
		DangoBrawlItem value = config.Value;
		int quality = value.Quality;
		DangoBrawlActivity value2 = ActivityConfig.Value;
		if (quality >= value2.ShopWeaponTalkQuality)
		{
			ref Nullable roleConfig = ref RoleConfig;
			object talkIdListStr;
			DangoBrawlRole valueOrDefault;
			if (!roleConfig.HasValue)
			{
				talkIdListStr = null;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				talkIdListStr = valueOrDefault.GetShopWeaponTalkIdListArray();
			}
			ref Nullable roleConfig2 = ref RoleConfig;
			object obj;
			if (!roleConfig2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfig2.GetValueOrDefault();
				obj = valueOrDefault.ShopWeaponTalkSpineAnim;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			ref Nullable roleConfig3 = ref RoleConfig;
			object obj2;
			if (!roleConfig3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfig3.GetValueOrDefault();
				obj2 = valueOrDefault.ShopIdleSpineAnim;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			TryShowTalk((int[]?)talkIdListStr, EBubblePriority.Trash, (string)obj, (string)obj2);
		}
	}

	private void TryShowTalk(int[]? talkIdListStr, EBubblePriority priority, string animName = "", string nextLoopAnimName = "")
	{
		if (priority >= CurrentPriority)
		{
			if (priority > EBubblePriority.Tips)
			{
				PendingIdleTalk = false;
			}
			ShowRandomTalk(talkIdListStr, priority, animName, nextLoopAnimName);
		}
		else if (priority == EBubblePriority.Tips)
		{
			PendingIdleTalk = true;
		}
	}

	private void OnBubbleHidden()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		CurrentPriority = EBubblePriority.None;
		if (PendingIdleTalk)
		{
			PendingIdleTalk = false;
			ref Nullable roleConfig = ref RoleConfig;
			object talkIdListStr;
			DangoBrawlRole valueOrDefault;
			if (!roleConfig.HasValue)
			{
				talkIdListStr = null;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				talkIdListStr = valueOrDefault.GetShopTipsTalkIdListArray();
			}
			ref Nullable roleConfig2 = ref RoleConfig;
			object obj;
			if (!roleConfig2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfig2.GetValueOrDefault();
				obj = valueOrDefault.ShopTipsTalkSpineAnim;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			ref Nullable roleConfig3 = ref RoleConfig;
			object obj2;
			if (!roleConfig3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfig3.GetValueOrDefault();
				obj2 = valueOrDefault.ShopIdleSpineAnim;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			ShowRandomTalk((int[]?)talkIdListStr, EBubblePriority.Tips, (string)obj, (string)obj2);
		}
	}

	private void ShowRandomTalk(int[]? talkIdListStr, EBubblePriority priority, string animName = "", string nextLoopAnimName = "")
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (talkIdListStr == null || talkIdListStr.Length == 0)
		{
			return;
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)talkIdListStr);
		Nullable config = ConfigDangoTrashTalkById.GetConfig(randomItem, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("talkId", randomItem);
			buffer[1] = ("priority", priority);
			instance.Error((ELogModule)345, (ELogAuthor)107, "[ShopTalk] ConfigDangoTrashTalk 不存在", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		DangoTrashTalk value = config.Value;
		if (!string.IsNullOrEmpty(value.AudioEvent))
		{
			AudioSystem instance2 = AudioSystem.Instance;
			value = config.Value;
			instance2.PostEvent(value.AudioEvent);
		}
		value = config.Value;
		ShowBubble(value.Textkey, priority);
		PlayTalkSpineAnim(animName, nextLoopAnimName);
	}

	private void ShowBubble(string textkey, EBubblePriority priority)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		CurrentPriority = priority;
		LguiUtil.Instance.SetLocalTextNew(TxtChat, textkey);
		PnlChat.SetUIActive(true);
		BubbleHideAtWallMs = 0L;
		UiSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null)
		{
			UniTaskExtensions.ContinueWith(sequencePlayer.PlaySequenceAsync("BubbleIn", new CustomPromise<bool>()), (Action)(() =>
			{
				BubbleHideAtWallMs = NowWallMs + 5000;
			}));
		}
	}

	private void PlayTalkSpineAnim(string animName, string nextLoopName)
	{
		if (RoleSpine == null || !((UnrealObject)RoleSpine).IsValid() || string.IsNullOrEmpty(animName))
		{
			return;
		}
		TalkEntry = RoleSpine.SetAnimation(0, animName, false);
		UTrackEntry? talkEntry = TalkEntry;
		if (talkEntry != null)
		{
			talkEntry.SetMixDuration(0.3f);
		}
		UTrackEntry? talkEntry2 = TalkEntry;
		if (talkEntry2 == null)
		{
			return;
		}
		talkEntry2.AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? e) =>
		{
			if (e == TalkEntry)
			{
				if (!string.IsNullOrEmpty(nextLoopName))
				{
					USpineSkeletonAnimationComponent? roleSpine = RoleSpine;
					UTrackEntry obj = ((roleSpine != null) ? roleSpine.SetAnimation(0, nextLoopName, true) : null);
					if (obj != null)
					{
						obj.SetMixDuration(0.3f);
					}
				}
				TalkEntry = null;
			}
		}));
	}

	private void HideBubble()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UiSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null)
		{
			UniTaskExtensions.ContinueWith(sequencePlayer.PlaySequenceAsync("BubbleOut", new CustomPromise<bool>()), (Action)(() =>
			{
				PnlChat.SetUIActive(false);
				OnBubbleHidden();
			}));
		}
	}

	private void OnShopBought(int slotIndex, int uid, int configId, bool toBench)
	{
		OnItemAcquired(configId);
	}

	private void OnShopComposed(int mainUid, int uid, int configId, bool toBench, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		OnItemAcquired(configId);
	}
}
