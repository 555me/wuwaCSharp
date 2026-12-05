using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSlidePerformStart : LevelEventBase
{
	public LevelEventSlidePerformStart(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventSlidePerformStart 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SlidePerformStart val = (SlidePerformStart)(object)((inParams is SlidePerformStart) ? inParams : null);
		Entity val2 = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val2 != null)
		{
			val2.GetComponent<CharacterRailSlideComponent>()?.StartRailSlide(val.SlideEntityId, val.SlidePerformConfig.SlopeSlidePerformDaPath);
		}
	}
}
