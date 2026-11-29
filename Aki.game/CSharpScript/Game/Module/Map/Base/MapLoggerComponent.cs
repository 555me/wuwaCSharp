using System;
using CSharpScript.Game.Module.Map.Misc;

namespace CSharpScript.Game.Module.Map.Base;

public class MapLoggerComponent : MapComponent
{
	private const string EnableLogKey = "EnableLog";

	public override EMapComponent ComponentType => EMapComponent.MapLogger;

	public bool EnableLog
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit("EnableLog"), OneOf<Vector2D, bool, int, string, float>.op_Implicit(true)).AsT2;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit("EnableLog"), OneOf<Vector2D, bool, int, string, float>.op_Implicit(value));
		}
	}

	public MapLoggerComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
		: base(parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public new void LogInfo(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (EnableLog)
		{
			MapLogger.Info(author, message, pairs);
		}
	}

	public new void LogWarn(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (EnableLog)
		{
			MapLogger.Warn(author, message, pairs);
		}
	}

	public new void LogError(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (EnableLog)
		{
			MapLogger.Error(author, message, pairs);
		}
	}
}
