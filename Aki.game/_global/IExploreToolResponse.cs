using Aki.Protocol;

public interface IExploreToolResponse
{
	ERouletteExploreId PhantomSkillId { get; set; }

	OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse> Content { get; set; }
}
