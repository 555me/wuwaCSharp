using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbySit_SetValue
{
	public ENpcStandbyShowMode Type;

	public List<INpcLookAtConfig>? LookAtConfigs;

	public string? Montage;

	public IMontageId? RegisteredMontageId;

	public int? FaceExpressionId;

	public int PosEntityId;
}
