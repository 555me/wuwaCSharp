using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffCriminalInfo
{
	public int ZoneId;

	public int CriminalId;

	public int Identity;

	public ESheriffCriminalState State;

	public int AnomalyId;

	public void UpdateByProto(SheriffCriminalInfo proto, int? zoneId = null)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (zoneId.HasValue)
		{
			ZoneId = zoneId.Value;
		}
		CriminalId = proto.CriminalId;
		Identity = proto.IdentityId;
		State = (ESheriffCriminalState)proto.State;
		Identity = proto.IdentityId;
		Nullable criminalConfigById = SheriffConfig.Instance.GetCriminalConfigById(CriminalId);
		if (criminalConfigById.HasValue)
		{
			SheriffCriminal value = criminalConfigById.Value;
			AnomalyId = value.SheriffAnomalyId;
		}
	}
}
