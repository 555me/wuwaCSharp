using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterPortraitEffectParameters
{
	public int CharacterId { get; }

	public EVisualNovelPortraitEffectType Effect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public float Distance { get; }

	public VisualNovelCharacterPortraitEffectParameters(int characterId, EVisualNovelPortraitEffectType effect, float distance)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CharacterId = characterId;
		Effect = effect;
		Distance = distance;
	}
}
