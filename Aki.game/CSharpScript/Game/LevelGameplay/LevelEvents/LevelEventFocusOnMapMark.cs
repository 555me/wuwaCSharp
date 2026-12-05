using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventFocusOnMapMark : LevelEventBase
{
	public LevelEventFocusOnMapMark(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		FocusOnMapMarkAction val = (FocusOnMapMarkAction)(object)((inParams is FocusOnMapMarkAction) ? inParams : null);
		if (val == null)
		{
			Finish();
			return;
		}
		EMapMarkType type = val.MapMarkType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IFocusOnMapMark mapMarkType = val.MapMarkType;
				HandleQuestMapFocus((IFocusOnQuestMapMark)(object)((mapMarkType is IFocusOnQuestMapMark) ? mapMarkType : null));
			}
			else
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)64, "[LevelEventFocusOnMapMark]未定义类型", new ReadOnlySpan<(string, object)>(("MapMarkType", (object)val.MapMarkType.Type)));
				Finish();
			}
		}
		else
		{
			IFocusOnMapMark mapMarkType2 = val.MapMarkType;
			HandleCustomMapFocus((IFocusOnCustomMapMark)(object)((mapMarkType2 is IFocusOnCustomMapMark) ? mapMarkType2 : null));
		}
	}

	private void HandleCustomMapFocus(IFocusOnCustomMapMark param)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		int markId = param.MarkId;
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)64, "[LevelEventFocusOnMapMark]HandleCustomMapFocus->找不到对应的标记配置", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
		}
		else
		{
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = markId,
				MarkType = (EMarkType)val.Value.Match<int>((Func<MapMark, int>)((MapMark mark) => mark.ObjectType), (Func<DynamicMapMark, int>)((DynamicMapMark mark) => mark.ObjectType))
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
		Finish();
	}

	private void HandleQuestMapFocus(IFocusOnQuestMapMark param)
	{
		int questId = param.QuestId;
		QuestMarkCreateInfo markByQuestId = MapModel.Instance.GetMarkByQuestId(questId);
		if (markByQuestId == null)
		{
			WorldMapController.Instance.StartListenChildQuestNodeStatusChangedAndOpenWorldMap(questId);
			Finish();
			return;
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = markByQuestId.MarkId,
			MarkType = markByQuestId.MarkType
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data, (bool _, int _) =>
		{
			EventSystem.Instance.Emit(EEventName.WorldMapOpenedForQuestMapFocus, questId);
		});
		Finish();
	}
}
