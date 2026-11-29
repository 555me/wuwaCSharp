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
		//IL_0028: Expected I4, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		INearbyTracking trackingType = config.TrackingType;
		ENearbyTrackingType type = trackingType.Type;
		return (int)type switch
		{
			0 => (ISceneItemNearbyTrackingLogic?)new SceneItemIconNearbyTrackingLogic(entity, (IIconNearbyTracking)trackingType, config.IsEnbaleWhileHoming == true, setEnableTracking), 
			1 => new SceneItemAudioPointNearbyTrackingLogic((IAudioPointNearbyTracking)trackingType), 
			2 => new SceneItemCompassNearbyTrackingLogic(entity, (ICompassTracking)trackingType), 
			4 => new SceneItemStealthNearbyTrackingLogic((IStealthNearbyTracking)trackingType), 
			_ => null, 
		};
	}
}
