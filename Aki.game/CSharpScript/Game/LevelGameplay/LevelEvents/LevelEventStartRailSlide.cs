using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Common.Controller;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStartRailSlide : LevelEventBase
{
	public LevelEventStartRailSlide(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		int valueOrDefault = ((val == null) ? ((int?)null) : val.GetComponent<CreatureDataComponent>()?.GetPbDataId()).GetValueOrDefault();
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStartRailSlide 参数配置错误", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
			return;
		}
		SlideRailStart val2 = (SlideRailStart)(object)((inParams is SlideRailStart) ? inParams : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStartRailSlide 参数类型错误", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
			return;
		}
		ISlideRailFollowConfig slideRailFollowConfig = val2.SlideRailFollowConfig;
		if (((slideRailFollowConfig != null) ? slideRailFollowConfig.FollowDaPath : null) != null)
		{
			int entityId = val2.SlideRailFollowConfig.EntityId;
			string slidePerformDaPath = val2.SlidePerformDaPath;
			string followDaPath = val2.SlideRailFollowConfig.FollowDaPath;
			CharacterRailSlideController.Instance.AddRailFollower(entityId, val2.RailEntityId, followDaPath, slidePerformDaPath);
			return;
		}
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", valueOrDefault);
			buffer[1] = ("RailEntityId", val2.RailEntityId);
			buffer[2] = ("DaPath", val2.SlidePerformDaPath);
			instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStartRailSlide 执行失败，玩家实体不存在", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CharacterRailSlideComponent component = val.GetComponent<CharacterRailSlideComponent>();
		if (component == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", valueOrDefault);
			buffer2[1] = ("RailEntityId", val2.RailEntityId);
			buffer2[2] = ("DaPath", val2.SlidePerformDaPath);
			instance2.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStartRailSlide 执行失败，玩家缺少滑轨组件", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			int railEntityId = val2.RailEntityId;
			string slidePerformDaPath2 = val2.SlidePerformDaPath;
			ISlideRailRTPCParams rTPCParams = val2.RTPCParams;
			component.StartRailSlide(railEntityId, slidePerformDaPath2, null, (rTPCParams != null) ? rTPCParams.RTPCName : null);
		}
	}
}
