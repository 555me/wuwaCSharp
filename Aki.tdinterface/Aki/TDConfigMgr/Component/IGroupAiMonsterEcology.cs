using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiMonsterEcology : IGroupAiMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterEcology? FbInstance;

	protected new IGroupAiMonsterEcology_SetValue? PocoInterface;

	private List<IGroupAiMonsterMember> _MembersCache;

	private bool _MembersInited;

	public override EGroupAiMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiMode.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Leader
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Leader;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Leader;
		}
		set
		{
			GetOrCreatePoco().Leader = value;
		}
	}

	public virtual List<IGroupAiMonsterMember> Members
	{
		get
		{
			if (_MembersInited)
			{
				return _MembersCache;
			}
			_MembersInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterMember> members = FbInstance.Members;
				if (members != null)
				{
					_MembersCache = new List<IGroupAiMonsterMember>(members.Count);
					for (int i = 0; i < members.Count; i++)
					{
						_MembersCache.Add(IGroupAiMonsterMember.Create(members[i]));
					}
				}
			}
			else
			{
				_MembersCache = PocoInterface?.Members;
			}
			return _MembersCache;
		}
		set
		{
			GetOrCreatePoco().Members = value;
			_MembersInited = false;
		}
	}

	private IGroupAiMonsterEcology_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiMonsterEcology 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiMonsterEcology_SetValue());
	}

	public static IGroupAiMonsterEcology Create(Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterEcology? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiMonsterEcology
		{
			FbInstance = instance
		};
	}

	public static IGroupAiMonsterEcology CreateFromSetValue(IGroupAiMonsterEcology_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiMonsterEcology
		{
			PocoInterface = value
		};
	}

	public new IGroupAiMonsterEcology_SetValue ToSetValue()
	{
		return new IGroupAiMonsterEcology_SetValue
		{
			Type = Type,
			Leader = Leader,
			Members = Members
		};
	}
}
