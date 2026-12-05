using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant;

public class MapSoundBoxSfxMgr
{
	public const float SOUND_MARK_INRANGE_DISTANCE_SQUARE = 434850980f;

	public void OnMarkItemBecomeVisible(MarkItem markItem, Vector playerLocation)
	{
		if (markItem.MarkType != EMarkType.SoundBox && markItem.MarkType != EMarkType.CalmingWindBell)
		{
			return;
		}
		int markId = markItem.MarkId;
		if (TeleportModel.Instance.IsTeleport)
		{
			WorldMapModel.Instance.SetPlaySoundMarkSfxForbidden(markId, forbid: false);
			return;
		}
		double num = Vector.DistSquared(playerLocation, markItem.WorldPosition);
		if (!(num >= 434850976.0))
		{
			bool flag = WorldMapModel.Instance.IsSoundMarkSfxForbidden(markId);
			bool flag2 = WorldMapModel.Instance.IsSoundMarkSfxCoolingDown(markId);
			WorldMapModel.Instance.SetPlaySoundMarkSfxForbidden(markId, forbid: true);
			if (!flag && !flag2)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MarkId", markId);
				buffer[1] = ("distSquare", num);
				MapLogger.Debug((ELogAuthor)87, "[地图系统] 地图声匣子音效 播放 ->OnMarkItemBecomeVisible And PlaySfx", buffer);
				WorldMapModel.Instance.RecordPlaySoundMarkSfx(markId);
				AudioSystem.Instance.PostEvent("play_ui_find_shengxia");
			}
		}
	}

	public void OnMarkItemBecomeInvisible(MarkItem markItem)
	{
		int markId = markItem.MarkId;
		if (markItem.MarkType == EMarkType.SoundBox || markItem.MarkType == EMarkType.CalmingWindBell)
		{
			MapLogger.Debug((ELogAuthor)87, "[地图系统] 地图声匣子音效 ->OnMarkItemBecomeInvisible", ("MarkId", (object)markId));
			WorldMapModel.Instance.SetPlaySoundMarkSfxForbidden(markId, forbid: false);
		}
	}
}
