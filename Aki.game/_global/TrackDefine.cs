using System;

public static class TrackDefine
{
	public const int INVALID_TRACKDISTANCE = 0;

	public const float MAX_A = 1176f;

	public const float MARGIN_A = 1008f;

	public const float MAX_B = 712.5f;

	public const float MARGIN_B = 495f;

	public const float CENTER_Y = 62.5f;

	[StaticVariableRuleIgnore]
	public static readonly Vector2D center = Vector2D.Create(0.0, 62.5);

	public const float RAD_2_DEG = 180f / (float)Math.PI;
}
