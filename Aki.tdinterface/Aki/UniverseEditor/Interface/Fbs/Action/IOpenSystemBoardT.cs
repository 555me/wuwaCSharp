using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSystemBoardT
{
	public ESystemType SystemType { get; set; }

	public int BoardId { get; set; }

	public string ActionMontage { get; set; }

	public List<TVarRefUnion> InputVars { get; set; }

	public string UiCameraName { get; set; }

	public IPhotographConfigT PhotographConfig { get; set; }

	public IInformationViewConfigT InformationViewConfig { get; set; }

	public int GramophoneId { get; set; }

	public bool SetMapMusic { get; set; }

	public bool FadeInScreenWhenClose { get; set; }

	public ESyncOpenSystemBoardFinishTiming SyncOpenSystemBoardFinishTiming { get; set; }

	public List<int> Seats { get; set; }

	public int PlotReviewJumpTipsNodeId { get; set; }

	public bool WaitLoading { get; set; }

	public ITransitionPopupConfigT TransitionPopupConfig { get; set; }

	public int FightPreparationEntityId { get; set; }

	public string FightPreparationUiCamera { get; set; }

	public TInfrActivityBuildStageTypeUnion InfrActivityBuildStage { get; set; }

	public IMapConfigT MapConfig { get; set; }

	public int TargetPhantomExhibitEntity { get; set; }

	public List<int> TargetWeaponExhibitEntities { get; set; }

	public bool BlockAutoOpenUiAfterDungeon { get; set; }

	public int GuessJokerLevel { get; set; }

	public IPictureCaptionConfigT PictureCaptionConfig { get; set; }

	public int TetrisBoardGameEntity { get; set; }

	public TVillageInfrBuildTypeUnion VillageInfrBuildStage { get; set; }

	public string VillageInfrDeliveryUiCamera { get; set; }

	public IQuestBranchConfigT QuestBranchConfig { get; set; }

	public IWriteLetterConfigT WriteLetterConfig { get; set; }

	public int DollGrabShowcaseEntityId { get; set; }

	public List<string> MechascoutMindSpaceTextKeys { get; set; }

	public IDeliverItemProbeCollectiblesConfigT DeliverItemProbeCollectiblesConfig { get; set; }

	public ushort NullMask { get; set; }

	public IOpenSystemBoardT()
	{
		SystemType = ESystemType.Shop;
		BoardId = 0;
		ActionMontage = null;
		InputVars = null;
		UiCameraName = null;
		PhotographConfig = null;
		InformationViewConfig = null;
		GramophoneId = 0;
		SetMapMusic = false;
		FadeInScreenWhenClose = false;
		SyncOpenSystemBoardFinishTiming = ESyncOpenSystemBoardFinishTiming.OpenFinished;
		Seats = null;
		PlotReviewJumpTipsNodeId = 0;
		WaitLoading = false;
		TransitionPopupConfig = null;
		FightPreparationEntityId = 0;
		FightPreparationUiCamera = null;
		InfrActivityBuildStage = null;
		MapConfig = new IMapConfigT();
		TargetPhantomExhibitEntity = 0;
		TargetWeaponExhibitEntities = null;
		BlockAutoOpenUiAfterDungeon = false;
		GuessJokerLevel = 0;
		PictureCaptionConfig = null;
		TetrisBoardGameEntity = 0;
		VillageInfrBuildStage = null;
		VillageInfrDeliveryUiCamera = null;
		QuestBranchConfig = null;
		WriteLetterConfig = null;
		DollGrabShowcaseEntityId = 0;
		MechascoutMindSpaceTextKeys = null;
		DeliverItemProbeCollectiblesConfig = null;
		NullMask = 0;
	}
}
