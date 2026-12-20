using System;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Map;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPlayerInOpenArea : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null)
		{
			return MapModel.Instance.IsInMapPolygon(characterActorComponent.ActorLocationProxy);
		}
		Log.Instance.Warn((ELogModule)123, (ELogAuthor)80, "[CheckPlayerInOpenArea]无法获取玩家角色", default(ReadOnlySpan<(string, object)>));
		return false;
	}
}
