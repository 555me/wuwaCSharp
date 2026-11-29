public interface ILordGymChallengeFailViewParam
{
	int LordId { get; set; }

	ELordGymVersion Version { get; set; }

	bool IsFromGuide { get; set; }
}
