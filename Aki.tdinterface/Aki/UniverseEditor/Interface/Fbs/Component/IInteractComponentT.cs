using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractComponentT
{
	public bool Disabled { get; set; }

	public List<int> QuestIds { get; set; }

	public float Range { get; set; }

	public float ExitRange { get; set; }

	public float ForbiddenRange { get; set; }

	public IInteractScreenDetectShapeCircleT ScreenDetectLimit { get; set; }

	public List<IRangeByTagT> RangesByTags { get; set; }

	public EDoInteract DoIntactType { get; set; }

	public IInteractSectorRangeT SectorRange { get; set; }

	public TInteractPlayerDiractionOptionUnion SectorRangeFromPlayerToEntity { get; set; }

	public List<IInteractOptionT> Options { get; set; }

	public IRandomInteractT RandomInteract { get; set; }

	public EInteractDefaultIcon InteractDefaultIcon { get; set; }

	public EInteractIcon InteractIcon { get; set; }

	public EInteractTurnAround TurnAroundType { get; set; }

	public bool IsWaitForTurnAroundComplete { get; set; }

	public bool IsWaitForInteractComplete { get; set; }

	public IPlayFlowT PreFlow { get; set; }

	public string TidContent { get; set; }

	public IVectorInfoT InteractPointOffset { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public IFishingPointAdditionalInfoT InteractAdditionalInfo { get; set; }

	public IInteractPointIconConfigT PointIconConfig { get; set; }

	public IInteractCameraOffsetConfigT InteractCameraOffsetConfig { get; set; }

	public TInteractStyleUnion InteractStyleType { get; set; }

	public EInterruptMontageType InterruptMontageType { get; set; }

	public bool NotInterruptPlotModeLevelD { get; set; }

	public ushort NullMask { get; set; }

	public IInteractComponentT()
	{
		Disabled = false;
		QuestIds = null;
		Range = 0f;
		ExitRange = 0f;
		ForbiddenRange = 0f;
		ScreenDetectLimit = null;
		RangesByTags = null;
		DoIntactType = EDoInteract.Direct;
		SectorRange = null;
		SectorRangeFromPlayerToEntity = null;
		Options = null;
		RandomInteract = null;
		InteractDefaultIcon = EInteractDefaultIcon.Collect;
		InteractIcon = EInteractIcon.Dialog;
		TurnAroundType = EInteractTurnAround.FaceEachOther;
		IsWaitForTurnAroundComplete = false;
		IsWaitForInteractComplete = false;
		PreFlow = null;
		TidContent = null;
		InteractPointOffset = null;
		MatchRoleOption = null;
		InteractAdditionalInfo = null;
		PointIconConfig = null;
		InteractCameraOffsetConfig = null;
		InteractStyleType = null;
		InterruptMontageType = EInterruptMontageType.InterruptAtEnd;
		NotInterruptPlotModeLevelD = false;
		NullMask = 0;
	}
}
