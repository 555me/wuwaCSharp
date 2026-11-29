using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineDefine
{
	public const int SHOW_TIMELINE_FPS = 60;

	public const int MILLISECONDS_PER_SECOND = 1000;

	public const int REPLAY_BLOCK_TIMEOUT_MS = 15000;

	public const int PREPARE_TIMEOUT_MS = 30000;

	public const float FAST_FORWARD_PLAYBACK_RATE = 2f;

	public const double MS_PER_FRAME = 16.666666666666668;

	public const int RECORDER_INPUT_PRIORITY = 100000;

	public const int SWITCH_CHECKPOINT_INTERVAL_FRAMES = 15;

	[StaticVariableRuleIgnore]
	public static readonly string CHECKPOINT_HOTKEY = EKey.Four;

	[StaticVariableRuleIgnore]
	public static readonly string[] playbackActionNames = new string[4] { "开启和停止倍速", "演示播放和暂停", "重新播放", "演示跳过" };

	[StaticVariableRuleIgnore]
	public static readonly EInputAction[] recordedInputActions = new EInputAction[11]
	{
		EInputAction.攻击,
		EInputAction.闪避,
		EInputAction.技能1,
		EInputAction.幻象1,
		EInputAction.大招,
		EInputAction.幻象2,
		EInputAction.切换角色1,
		EInputAction.切换角色2,
		EInputAction.切换角色3,
		EInputAction.跳跃,
		EInputAction.下降
	};
}
