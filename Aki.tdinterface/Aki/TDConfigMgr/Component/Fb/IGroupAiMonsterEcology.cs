using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiMonsterEcology : IGroupAiMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterEcology Instance;

	private List<IGroupAiMonsterMember> _MembersCache;

	private bool _MembersInited;

	public override EGroupAiMode Type => (EGroupAiMode)Instance.Type;

	public virtual int Leader => Instance.Leader;

	public virtual List<IGroupAiMonsterMember> Members
	{
		get
		{
			if (_MembersInited)
			{
				return _MembersCache;
			}
			_MembersInited = true;
			int membersLength = Instance.MembersLength;
			_MembersCache = new List<IGroupAiMonsterMember>(membersLength);
			for (int i = 0; i < membersLength; i++)
			{
				_MembersCache.Add(IGroupAiMonsterMember.Create(Instance.Members(i)));
			}
			return _MembersCache;
		}
	}

	public static IGroupAiMonsterEcology Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterEcology? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiMonsterEcology
		{
			Instance = instance.Value
		};
	}
}
