using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBaseInfoComponentT
{
	public bool Disabled { get; set; }

	public string TidName { get; set; }

	public bool IsShowNameOnHead { get; set; }

	public IEntityCategoryT Category { get; set; }

	public IEntityScanFunctionT ScanFunction { get; set; }

	public int HeadInfo { get; set; }

	public ECamp Camp { get; set; }

	public EAoiLayer AoiLayer { get; set; }

	public EAoizRadius AoiZRadius { get; set; }

	public string AoiGroupKey { get; set; }

	public bool IsAoiFitterPlatform { get; set; }

	public ICustomAoizRadiusT CustomAoiZRadius { get; set; }

	public int MapIcon { get; set; }

	public int PackId { get; set; }

	public string Occupation { get; set; }

	public IHeadStateViewConfigT HeadStateViewConfig { get; set; }

	public int EntityPropertyId { get; set; }

	public int FocusPriority { get; set; }

	public EOnlineInteractType OnlineInteractType { get; set; }

	public bool NotAllowHidedByTargetRange { get; set; }

	public ENpcDensity LowerNpcDensity { get; set; }

	public List<int> DataLayers { get; set; }

	public List<int> ChildEntityIds { get; set; }

	public bool IsOnlineStandalone { get; set; }

	public List<string> SpecifiedOnlineStandaloneParentUids { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public EEntityUpdateStrategy EntityUpdateStrategy { get; set; }

	public EMaterialUpdateStrategy MaterialUpdateStrategy { get; set; }

	public ETimeScaleModifyStrategy TimeScaleModifyStrategy { get; set; }

	public IEntityGravityConfigT GravityConfig { get; set; }

	public List<IHeadInfoChangeDataT> HeadInfoChangeConfig { get; set; }

	public bool IsForceDestroy { get; set; }

	public ITimeScaleConfigT TimeScaleConfig { get; set; }

	public List<IEntityAttachPointT> EntityAttachPointList { get; set; }

	public int DelayDestroyDistance { get; set; }

	public EClientEntityMark IsClientEntityFlag { get; set; }

	public bool KeepAnimationRateWithShadow { get; set; }

	public uint NullMask { get; set; }

	public IBaseInfoComponentT()
	{
		Disabled = false;
		TidName = null;
		IsShowNameOnHead = false;
		Category = null;
		ScanFunction = null;
		HeadInfo = 0;
		Camp = ECamp.Player;
		AoiLayer = EAoiLayer.Default;
		AoiZRadius = EAoizRadius.Default;
		AoiGroupKey = null;
		IsAoiFitterPlatform = false;
		CustomAoiZRadius = null;
		MapIcon = 0;
		PackId = 0;
		Occupation = null;
		HeadStateViewConfig = null;
		EntityPropertyId = 0;
		FocusPriority = 0;
		OnlineInteractType = EOnlineInteractType.HostOnly;
		NotAllowHidedByTargetRange = false;
		LowerNpcDensity = ENpcDensity.Middle;
		DataLayers = null;
		ChildEntityIds = null;
		IsOnlineStandalone = false;
		SpecifiedOnlineStandaloneParentUids = null;
		FixProcessor = null;
		EntityUpdateStrategy = EEntityUpdateStrategy.Custom;
		MaterialUpdateStrategy = EMaterialUpdateStrategy.Custom;
		TimeScaleModifyStrategy = ETimeScaleModifyStrategy.Default;
		GravityConfig = null;
		HeadInfoChangeConfig = null;
		IsForceDestroy = false;
		TimeScaleConfig = new ITimeScaleConfigT();
		EntityAttachPointList = null;
		DelayDestroyDistance = 0;
		IsClientEntityFlag = EClientEntityMark.ServerEntity;
		KeepAnimationRateWithShadow = false;
		NullMask = 0u;
	}
}
