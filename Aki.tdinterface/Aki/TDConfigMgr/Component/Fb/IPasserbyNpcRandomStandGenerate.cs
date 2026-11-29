using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcRandomStandGenerate : IPasserbyNpcGenerateTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRandomStandGenerate Instance;

	private IPasserbyNpcSelfSpawnCenterPos? _SpawnCenterPosCache;

	private bool _SpawnCenterPosInited;

	private List<IPasserbyNpcRandomGroup> _GroupsCache;

	private bool _GroupsInited;

	public override EPasserbyNpcGenerateType Type => (EPasserbyNpcGenerateType)Instance.Type;

	public virtual IPasserbyNpcSelfSpawnCenterPos SpawnCenterPos
	{
		get
		{
			if (_SpawnCenterPosInited)
			{
				return _SpawnCenterPosCache;
			}
			_SpawnCenterPosInited = true;
			_SpawnCenterPosCache = IPasserbyNpcSelfSpawnCenterPos.Create(Instance.SpawnCenterPos);
			return _SpawnCenterPosCache;
		}
	}

	public virtual List<IPasserbyNpcRandomGroup> Groups
	{
		get
		{
			if (_GroupsInited)
			{
				return _GroupsCache;
			}
			_GroupsInited = true;
			int groupsLength = Instance.GroupsLength;
			_GroupsCache = new List<IPasserbyNpcRandomGroup>(groupsLength);
			for (int i = 0; i < groupsLength; i++)
			{
				_GroupsCache.Add(IPasserbyNpcRandomGroup.Create(Instance.Groups(i)));
			}
			return _GroupsCache;
		}
	}

	public static IPasserbyNpcRandomStandGenerate Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRandomStandGenerate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcRandomStandGenerate
		{
			Instance = instance.Value
		};
	}
}
