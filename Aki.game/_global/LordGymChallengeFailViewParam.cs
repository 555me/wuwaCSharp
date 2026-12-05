public class LordGymChallengeFailViewParam : ILordGymChallengeFailViewParam
{
	public int LordId { get; set; }

	public ELordGymVersion Version { get; set; }

	public bool IsFromGuide { get; set; }
}
