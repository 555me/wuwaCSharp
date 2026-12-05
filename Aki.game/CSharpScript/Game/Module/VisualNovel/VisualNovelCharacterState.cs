using System;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelCharacterState
{
	public int CharacterId { get; }

	public int AvgTalkerId { get; }

	public VisualNovelTransform Transform { get; set; } = new VisualNovelTransform(0f, 0f, 1f);

	public EAvgVisualEffect VisualEffect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int AnimationId { get; set; }

	public bool IsSpeaking { get; set; }

	public bool IsPortraitHidden { get; set; }

	public VisualNovelCharacterState(int characterId, int avgTalkerId)
	{
		CharacterId = characterId;
		AvgTalkerId = avgTalkerId;
	}

	public VisualNovelCharacterState Clone()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new VisualNovelCharacterState(CharacterId, AvgTalkerId)
		{
			Transform = Transform,
			VisualEffect = VisualEffect,
			AnimationId = AnimationId,
			IsSpeaking = IsSpeaking,
			IsPortraitHidden = IsPortraitHidden
		};
	}

	public void Apply(float? x, float? y, float? scale, int? animationId, Nullable visualEffect, bool? hidePortrait)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Transform = VisualNovelTransform.Merge(Transform, x, y, scale);
		if (animationId.HasValue)
		{
			AnimationId = animationId.Value;
		}
		if (visualEffect.HasValue)
		{
			VisualEffect = visualEffect.Value;
		}
		if (hidePortrait.HasValue)
		{
			IsPortraitHidden = hidePortrait.Value;
		}
	}
}
