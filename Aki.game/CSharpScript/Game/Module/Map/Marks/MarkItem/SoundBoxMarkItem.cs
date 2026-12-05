using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class SoundBoxMarkItem : ServerMarkItem
{
	public int DetectorId;

	private bool IsNew;

	public override EMarkType MarkType => ServerMarkInfo?.MarkType ?? EMarkType.SoundBox;

	public bool IsNewCustomMarkItem => IsNew;

	public SoundBoxMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		SetTrackData(serverMarkInfo.TrackTarget);
		SetConfigId(ConfigId);
		UpdateVisibleRelativeState();
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.SoundBoxMarkItemView;
	}

	protected override SoundBoxMarkItemView CreateView()
	{
		return new SoundBoxMarkItemView(this);
	}

	public void SetConfigId(int configId)
	{
		ServerMarkInfo.MarkConfigId = configId;
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Nullable soundBoxMarkConfig = MapConfig.Instance.GetSoundBoxMarkConfig(configId);
		MarkItemData markItemData = new MarkItemData();
		object markPic;
		SoundBoxMark valueOrDefault;
		if (!soundBoxMarkConfig.HasValue)
		{
			markPic = null;
		}
		else
		{
			valueOrDefault = soundBoxMarkConfig.GetValueOrDefault();
			markPic = valueOrDefault.MarkPic;
		}
		markItemData.MarkPic = (string?)markPic;
		float? scale;
		if (!soundBoxMarkConfig.HasValue)
		{
			scale = null;
		}
		else
		{
			valueOrDefault = soundBoxMarkConfig.GetValueOrDefault();
			scale = valueOrDefault.Scale;
		}
		markItemData.Scale = scale;
		int? showPriority;
		if (!soundBoxMarkConfig.HasValue)
		{
			showPriority = null;
		}
		else
		{
			valueOrDefault = soundBoxMarkConfig.GetValueOrDefault();
			showPriority = valueOrDefault.ShowPriority;
		}
		markItemData.ShowPriority = showPriority;
		object showRange;
		if (!soundBoxMarkConfig.HasValue)
		{
			showRange = null;
		}
		else
		{
			valueOrDefault = soundBoxMarkConfig.GetValueOrDefault();
			showRange = valueOrDefault.ShowRange();
		}
		markItemData.ShowRange = (int[]?)showRange;
		OnAfterSetConfigId(markItemData);
	}

	public void SetIsNew(bool isNew)
	{
		IsNew = isNew;
	}

	public override string? GetTitleText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SoundBoxMark value = MapConfig.Instance.GetSoundBoxMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkTitle, (string)null);
	}

	public string? GetDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SoundBoxMark value = MapConfig.Instance.GetSoundBoxMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkDesc, (string)null);
	}

	public int? GetSoundBoxEntityId()
	{
		return ServerMarkInfo?.EntityConfigId;
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
