using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class HonamiScanMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.Instance) : ConfigMarkItem(markId, markConfig, parent, mapType, markScale, trackSource)
{
	public bool IsDirty;

	private string IconPathInner = "";

	public override bool IsLocked
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			return (int)MapModel.Instance.GetHonamiScanMarkInfo(MarkId) == 1;
		}
	}

	public override string IconPath
	{
		get
		{
			return IconPathInner;
		}
		set
		{
			IconPathInner = value;
		}
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		RefreshSubMapState();
	}

	protected override void OnUpdate(Vector playerLocation)
	{
		base.OnUpdate(playerLocation);
		if (MapType == EMapType.MiniMap)
		{
			RefreshSubMapState();
		}
	}

	protected override void InitIcon()
	{
		UpdateIcon();
	}

	public void UpdateIcon()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		MapMark value;
		string iconPathInner;
		if (!IsLocked)
		{
			value = MarkConfig.Value;
			iconPathInner = value.UnlockMarkPic;
		}
		else
		{
			value = MarkConfig.Value;
			iconPathInner = value.LockMarkPic;
		}
		IconPathInner = iconPathInner;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.HonamiScanMarkItemView;
	}

	protected override HonamiScanMarkItemView CreateView()
	{
		return new HonamiScanMarkItemView(this);
	}

	protected override bool IsGamePlayFinishRaw()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		return (int)MapModel.Instance.GetHonamiScanMarkInfo(MarkId) == 2;
	}

	private void RefreshSubMapState()
	{
		IsSelectThisFloor = GetIsSelectThisFloor();
	}
}
