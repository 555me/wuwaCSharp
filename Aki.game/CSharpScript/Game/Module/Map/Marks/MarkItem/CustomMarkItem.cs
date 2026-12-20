using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class CustomMarkItem : ServerMarkItem
{
	public bool IsCreated;

	private bool IsNew;

	public override EMarkType MarkType => EMarkType.Custom;

	public bool IsNewCustomMarkItem => IsNew;

	public override bool PermanentUpdate
	{
		get
		{
			if (!base.PermanentUpdate)
			{
				return IsNewCustomMarkItem;
			}
			return true;
		}
	}

	public override bool EnableVerticalPointer => false;

	public override bool IsMultiMap()
	{
		return false;
	}

	public CustomMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override void OnInitialize()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		if (serverMarkInfo.TrackTarget is TTrackTarget_Vector tTrackTarget_Vector)
		{
			Vector val = Vector.Create(tTrackTarget_Vector.Value.X, 0.0 - tTrackTarget_Vector.Value.Y, tTrackTarget_Vector.Value.Z);
			Vector value = MapUtil.UiPosition2WorldPosition(val, val);
			SetTrackData(new TTrackTarget_Vector(value));
		}
		else if (serverMarkInfo.TrackTarget is TTrackTarget_Vector2D tTrackTarget_Vector2D)
		{
			Vector val2 = Vector.Create(tTrackTarget_Vector2D.Value.X, tTrackTarget_Vector2D.Value.Y, 0.0);
			Vector val3 = MapUtil.UiPosition2WorldPosition(val2, val2);
			SetTrackData(new TTrackTarget_Vector2D(new Vector2D(val3.X, val3.Y)));
		}
		else
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)50, "未定义的类型", default(ReadOnlySpan<(string, object)>));
		}
		SetConfigId(ConfigId);
		Nullable config = ConfigCustomMarkByMarkId.GetConfig(ConfigId, true);
		int showPriority;
		if (!config.HasValue)
		{
			showPriority = 0;
		}
		else
		{
			CustomMark valueOrDefault = config.GetValueOrDefault();
			showPriority = valueOrDefault.ShowPriority;
		}
		ShowPriority = showPriority;
		UpdateVisibleRelativeState();
	}

	protected override CustomMarkItemView CreateView()
	{
		return new CustomMarkItemView(this);
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.CustomMarkItemView;
	}

	public void SetConfigId(int configId)
	{
		ServerMarkInfo.MarkConfigId = configId;
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable customMarkConfig = MapConfig.Instance.GetCustomMarkConfig(configId);
		MarkItemData markItemData = new MarkItemData();
		CustomMark value = customMarkConfig.Value;
		markItemData.ShowRange = value.ShowRange();
		value = customMarkConfig.Value;
		markItemData.MarkPic = value.MarkPic;
		value = customMarkConfig.Value;
		markItemData.ShowPriority = value.ShowPriority;
		value = customMarkConfig.Value;
		markItemData.Scale = value.Scale;
		OnAfterSetConfigId(markItemData);
	}

	public void SetIsNew(bool isNew)
	{
		IsNew = isNew;
	}

	public override string? GetTitleText()
	{
		return TextConfig.Instance.GetTextById("CustomMarkName");
	}

	public override bool CheckCanShowView()
	{
		if (MapType == EMapType.MiniMap)
		{
			return WorldMapModel.Instance.CustomMarksIsShow;
		}
		if (WorldMapModel.Instance.CustomMarksIsShow)
		{
			return base.CheckCanShowView();
		}
		return false;
	}

	protected override bool CheckCanShowInBoxArea()
	{
		if (MapType != EMapType.WorldMap)
		{
			return true;
		}
		return !WorldMapModel.Instance.IsCustomMarkDisabled;
	}

	public override bool GetInteractiveFlag()
	{
		if (IsNewCustomMarkItem)
		{
			return false;
		}
		return base.GetInteractiveFlag();
	}

	public override ESecondaryPanel GetSecondaryUiType()
	{
		return ESecondaryPanel.CustomMarkPanel;
	}
}
