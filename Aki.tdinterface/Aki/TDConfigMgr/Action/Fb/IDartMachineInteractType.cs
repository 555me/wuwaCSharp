using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDartMachineInteractType : IDartInteractTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDartMachineInteractType Instance;

	private List<int> _CanInviteCompetitorIdsCache;

	private bool _CanInviteCompetitorIdsInited;

	public override EDartInteractType Type => (EDartInteractType)Instance.Type;

	public virtual List<int> CanInviteCompetitorIds
	{
		get
		{
			if (_CanInviteCompetitorIdsInited)
			{
				return _CanInviteCompetitorIdsCache;
			}
			_CanInviteCompetitorIdsInited = true;
			int canInviteCompetitorIdsLength = Instance.CanInviteCompetitorIdsLength;
			_CanInviteCompetitorIdsCache = new List<int>(canInviteCompetitorIdsLength);
			for (int i = 0; i < canInviteCompetitorIdsLength; i++)
			{
				_CanInviteCompetitorIdsCache.Add(Instance.CanInviteCompetitorIds(i));
			}
			return _CanInviteCompetitorIdsCache;
		}
	}

	public virtual int? ChampionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ChampionId;
		}
	}

	public static IDartMachineInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDartMachineInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDartMachineInteractType
		{
			Instance = instance.Value
		};
	}
}
