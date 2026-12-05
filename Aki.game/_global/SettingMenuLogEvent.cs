public class SettingMenuLogEvent : PlayerCommonLogData
{
	private const int SettingLogDefaultValue = 99999;

	public int i_image_quality;

	public int i_display_mode;

	public string s_resolution = "";

	public int i_brightness;

	public int i_highest_fps;

	public int i_shadow_quality;

	public int i_niagara_quality;

	public int i_fsr;

	public int i_image_detail;

	public int i_scene_ao;

	public int i_volume_Fog;

	public int i_volume_light;

	public int i_motion_blur;

	public int i_anti_aliasing;

	public int i_pcv_sync;

	public int i_horizontal_view_sensitivity;

	public int i_vertical_view_sensitivity;

	public int i_aim_horizontal_view_sensitivity;

	public int i_aim_vertical_view_sensitivity;

	public float f_camera_shake_strength;

	public int i_common_spring_arm_length;

	public int i_fight_spring_arm_length;

	public int i_reset_focus_enable;

	public int i_side_step_camera_enable;

	public int i_soft_lock_camera_enable;

	public int i_joystick_shake_strength;

	public int i_joystick_shake_type;

	public float f_walk_or_run_rate;

	public int i_advice_setting;

	public int i_enemy_id;

	public string i_filter_list = "";

	public int i_image_mode;

	public int eyeprotect_mode;

	public string eyeprotect_list = "";

	public int i_crowd_density;

	public int i_hit_material_effects;

	public int i_auto_adjust;

	public int i_damage_numbers;

	public int i_fluttering_animation;

	public int i_cinematic_quality;

	public int i_teammate_effects;

	public int i_injury_effects;

	public int i_environment_interaction;

	public int i_foliage_blur;

	public int i_auto_exposure;

	public int i_hdr;

	public int i_ui_Brightness;

	public int i_peak_Brightness;

	public int i_recommend_config;

	public int anisotropic_sampling = 99999;

	public int render_distance = 99999;

	public int dlss = 99999;

	public int fsr = 99999;

	public int xess = 99999;

	public int super_resolution = 99999;

	public int ray_tracing = 99999;

	public int rt_reflection = 99999;

	public int rt_global_illumination = 99999;

	public int rt_shadow = 99999;

	public int vulkan = 99999;

	public int pc_frame_interpolation = 99999;

	public int mob_frame_interpolation = 99999;

	public int self_dev_interpolation = 99999;

	public int game_language = 99999;

	public int game_voice = 99999;

	public int i_asset_grade;

	public float f_wp_loadingRangeScale = 99999f;

	public override string event_id { get; set; } = "1017";
}
