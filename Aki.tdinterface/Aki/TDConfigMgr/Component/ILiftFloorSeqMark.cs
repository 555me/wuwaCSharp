using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILiftFloorSeqMark
{
	protected Aki.TDConfigMgr.Component.Fb.ILiftFloorSeqMark? FbInstance;

	protected ILiftFloorSeqMark_SetValue? PocoInterface;

	public virtual int Floor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Floor;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Floor;
		}
		set
		{
			GetOrCreatePoco().Floor = value;
		}
	}

	public virtual string Mark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mark;
		}
		set
		{
			GetOrCreatePoco().Mark = value;
		}
	}

	private ILiftFloorSeqMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftFloorSeqMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftFloorSeqMark_SetValue());
	}

	public static ILiftFloorSeqMark Create(Aki.TDConfigMgr.Component.Fb.ILiftFloorSeqMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftFloorSeqMark
		{
			FbInstance = instance
		};
	}

	public static ILiftFloorSeqMark CreateFromSetValue(ILiftFloorSeqMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftFloorSeqMark
		{
			PocoInterface = value
		};
	}

	public ILiftFloorSeqMark_SetValue ToSetValue()
	{
		return new ILiftFloorSeqMark_SetValue
		{
			Floor = Floor,
			Mark = Mark
		};
	}
}
