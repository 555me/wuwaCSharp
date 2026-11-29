using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DiceGameNpcMarkItem : ConfigMarkItem
{
	private Vector2D? EntityUiPosition;

	private bool EntityResolved;

	public override string IconPath
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (!IsDiceGameMap)
			{
				return base.IconPath;
			}
			Nullable npcConfig = GetNpcConfig();
			object obj;
			if (!npcConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameNpc valueOrDefault = npcConfig.GetValueOrDefault();
				obj = valueOrDefault.MapIcon;
			}
			string text = (string)obj;
			if (DiceGamePresentationConfig.IsValidAssetPath(text) && text.Contains("/SP_", StringComparison.Ordinal))
			{
				return text;
			}
			if (!DiceGamePresentationConfig.IsValidAssetPath(base.IconPath))
			{
				return UiResourceConfig.Instance.GetResourcePath("SP_DiceMapNpcHeadBg");
			}
			return base.IconPath;
		}
		set
		{
			base.IconPath = value;
		}
	}

	public bool IsDiceGameMap => MapModel.Instance.IsExtraUiMarkType(MapType, MarkType);

	public DiceGameNpcMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override string GetTitleText()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable npcConfig = GetNpcConfig();
		if (npcConfig.HasValue)
		{
			DiceGameNpc value = npcConfig.Value;
			return DiceGameEntryController.GetNpcName(value.Id);
		}
		return string.Empty;
	}

	private Nullable GetNpcConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameNpc allNpc in DiceGameConfig.Instance.GetAllNpcs())
		{
			DiceGameNpc current = allNpc;
			if (current.MarkId == MarkId)
			{
				return current;
			}
		}
		return null;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.DiceGameNpcMarkItemView;
	}

	protected override DiceGameNpcMarkItemView CreateView()
	{
		return new DiceGameNpcMarkItemView(this);
	}

	public override bool CheckCanShowView()
	{
		if (IsDiceGameMap)
		{
			return true;
		}
		int num = DiceGameMapData.ResolveActivityIdByMarkId(MarkId);
		if (num > 0 && DiceGameController.Instance.GetActivityData(num) != null)
		{
			return base.CheckCanShowView();
		}
		return false;
	}

	public override Vector2D GetDisplayUiPosition(float mapScale)
	{
		if (!IsDiceGameMap)
		{
			return base.GetDisplayUiPosition(mapScale);
		}
		return GetEntityUiPosition() ?? base.GetDisplayUiPosition(mapScale);
	}

	private Vector2D? GetEntityUiPosition()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (EntityResolved)
		{
			return EntityUiPosition;
		}
		EntityResolved = true;
		int num = DiceGameMapData.ResolveActivityIdByMarkId(MarkId);
		DiceGameMapNpcData? obj = ((num > 0) ? DiceGameModel.Instance.GetMapNpcByMarkId(num, MarkId) : null);
		int num2;
		if (obj == null)
		{
			num2 = 0;
		}
		else
		{
			DiceGameNpc config = obj.Config;
			num2 = config.OffsetDeEntityId;
		}
		int num3 = num2;
		if (num3 <= 0)
		{
			return null;
		}
		Vector entityConfigPosition = GeneralLogicTreeUtil.Instance.GetEntityConfigPosition(num3, (MapId > 0) ? new int?(MapId) : ((int?)null));
		if (entityConfigPosition == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MarkId", MarkId);
			buffer[1] = ("OffsetDeEntityId", num3);
			instance.Error((ELogModule)202, (ELogAuthor)59, "骰子地图NPC显示点位实体不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		Vector val = MapUtil.WorldPosition2UiPosition(entityConfigPosition);
		EntityUiPosition = Vector2D.Create(val.X, val.Y);
		return EntityUiPosition;
	}
}
