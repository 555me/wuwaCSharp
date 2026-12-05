using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.PhantomArena;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class PhantomArenaNpcMarkItem : ConfigMarkItem
{
	private bool? CachedIsWorldMapShowMark;

	public PhantomArenaNpcMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool IsMarkDisabled()
	{
		if (!PhantomArenaConfig.Instance.GetPhantomBattleChallengeByMarkId(MarkId).HasValue)
		{
			return base.IsMarkDisabled();
		}
		return false;
	}

	protected override bool IsGamePlayFinishRaw()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomBattleChallengeByMarkId = PhantomArenaConfig.Instance.GetPhantomBattleChallengeByMarkId(MarkId);
		if (phantomBattleChallengeByMarkId.HasValue)
		{
			PhantomArenaModel instance = PhantomArenaModel.Instance;
			PhantomBattleChallenge value = phantomBattleChallengeByMarkId.Value;
			return instance.GetPermanentChallengeStateById(value.Id) == EChallengeState.Finish;
		}
		return false;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.PhantomArenaNpcMarkItemView;
	}

	protected override PhantomArenaNpcMarkItemView CreateView()
	{
		return new PhantomArenaNpcMarkItemView(this);
	}

	public override string GetTitleText()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomBattleChallengeByMarkId = PhantomArenaConfig.Instance.GetPhantomBattleChallengeByMarkId(MarkId);
		if (!phantomBattleChallengeByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "获取挑战信息失败", new ReadOnlySpan<(string, object)>(("MarkId", (object)MarkId)));
			return "";
		}
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		PhantomBattleChallenge value = phantomBattleChallengeByMarkId.Value;
		PhantomBattleChallengeInfo? permanentChallengeData = instance.GetPermanentChallengeData(value.Id);
		bool flag = permanentChallengeData == null || permanentChallengeData.IsUncover;
		MapConfig instance2 = MapConfig.Instance;
		string textKey;
		if (!flag)
		{
			textKey = EPhantomArenaTextId.TextMysteryNpcName.ToString();
		}
		else
		{
			MapMark value2 = MarkConfig.Value;
			textKey = value2.MarkTitle;
		}
		return instance2.GetLocalText(textKey);
	}

	public override bool CheckCanShowView()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!CachedIsWorldMapShowMark.HasValue)
		{
			Nullable phantomBattleChallengeByMarkId = PhantomArenaConfig.Instance.GetPhantomBattleChallengeByMarkId(MarkId);
			if (!phantomBattleChallengeByMarkId.HasValue)
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "PhantomArenaNpcMarkItem找不到对应的挑战数据", new ReadOnlySpan<(string, object)>(("markId", (object)MarkId)));
				return false;
			}
			PhantomBattleChallenge value = phantomBattleChallengeByMarkId.Value;
			CachedIsWorldMapShowMark = value.IsWorldMapShowMark;
		}
		if (MapModel.Instance.IsExtraUiMarkType(MapType, MarkType))
		{
			return true;
		}
		if (CachedIsWorldMapShowMark.Value)
		{
			return base.CheckCanShowView();
		}
		return false;
	}
}
