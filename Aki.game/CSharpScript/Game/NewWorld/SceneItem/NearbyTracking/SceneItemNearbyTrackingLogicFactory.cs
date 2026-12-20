using System;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.NearbyTracking;

public static class SceneItemNearbyTrackingLogicFactory
{
	public static ISceneItemNearbyTrackingLogic? Create(Entity entity, NearbyTrackingComponent config, Action<bool> setEnableTracking)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		INearbyTracking trackingType = config.TrackingType;
		ENearbyTrackingType type = trackingType.Type;
		return (int)type switch
		{
			0 => (ISceneItemNearbyTrackingLogic?)new SceneItemIconNearbyTrackingLogic(entity, (IIconNearbyTracking)trackingType, config.IsEnbaleWhileHoming == true, setEnableTracking), 
			1 => new SceneItemAudioPointNearbyTrackingLogic((IAudioPointNearbyTracking)trackingType), 
			2 => new SceneItemCompassNearbyTrackingLogic(entity, (ICompassTracking)trackingType), 
			3 => new SceneItemStealthNearbyTrackingLogic((IStealthNearbyTracking)trackingType), 
			_ => null, 
		};
	}
}
