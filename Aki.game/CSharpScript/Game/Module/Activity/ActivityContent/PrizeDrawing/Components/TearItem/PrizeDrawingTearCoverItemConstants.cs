using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components.TearItem;

internal static class PrizeDrawingTearCoverItemConstants
{
	public static readonly float[] ShineDissolve;

	public static readonly float[] GlowMaskOffsetV;

	public static readonly float[] GlowAlpha;

	public static readonly FName GLOW_MASK_UV_NAME;

	public const float DEFAULT_GLOW_MASK_UV_OFFSET = -4f;

	public const string AUDIO_TEAR_FIRST = "play_ui_prizedrawing_ticket_tear_new_click";

	public const string AUDIO_TEAR_AGAIN = "play_ui_prizedrawing_ticket_tear_torn_click";

	public const string AUDIO_TEAR_BACK = "play_ui_prizedrawing_ticket_tear_back";

	public const string AUDIO_TEAR_LOOP = "play_ui_prizedrawing_ticket_bigprize_light_loop";

	public const string AUDIO_TEAR_LOOP_STOP = "stop_ui_prizedrawing_ticket_bigprize_light_loop";

	public const string AUDIO_TEAR_OPEN = "play_ui_prizedrawing_ticket_bigprize_light_finish";

	public const string AUDIO_TEAR_OPEN_MINOR = "play_ui_prizedrawing_ticket_normalprize_light_finish";

	public const string AUDIO_TEAR_START = "play_ui_prizedrawing_ticket_bigprize_light_start";

	public const string AUDIO_RTPC_TEAR = "sys_game_prizedrawing_ticket_torn";

	public const int AUDIO_FADE_OUT_TIME = 1000;

	public const float DRAG_START_DISTANCE = 0.1f;

	static PrizeDrawingTearCoverItemConstants()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ShineDissolve = new float[5] { 0.2f, 0.3f, 0.4f, 0.5f, 1f };
		GlowMaskOffsetV = new float[5] { -2.5f, -2f, -1.5f, -1.3f, -0.6f };
		GlowAlpha = new float[5] { 1f, 0.9f, 0.7f, 0.5f, 0.25f };
		GLOW_MASK_UV_NAME = new FName("MaskUV");
	}
}
