public class AnimNotifyStateSkillRotateStyle
{
	public bool IsUseAnsRotateOffset;

	public float AnsRotateOffset;

	public float PauseRotateThreshold;

	public float ResumeRotateThreshold;

	public bool IsPaused;

	public void Reset()
	{
		IsUseAnsRotateOffset = false;
		AnsRotateOffset = 0f;
		PauseRotateThreshold = 0f;
		ResumeRotateThreshold = 0f;
		IsPaused = false;
	}
}
