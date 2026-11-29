using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAssignLoadingBackground : IOperation
{
	protected new Aki.TDConfigMgr.Quest.Fb.IAssignLoadingBackground? FbInstance;

	protected new IAssignLoadingBackground_SetValue? PocoInterface;

	public override EOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOperation.DisableHLOD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ImagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ImagePath;
		}
		set
		{
			GetOrCreatePoco().ImagePath = value;
		}
	}

	private IAssignLoadingBackground_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssignLoadingBackground 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssignLoadingBackground_SetValue());
	}

	public static IAssignLoadingBackground Create(Aki.TDConfigMgr.Quest.Fb.IAssignLoadingBackground? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssignLoadingBackground
		{
			FbInstance = instance
		};
	}

	public static IAssignLoadingBackground CreateFromSetValue(IAssignLoadingBackground_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssignLoadingBackground
		{
			PocoInterface = value
		};
	}

	public new IAssignLoadingBackground_SetValue ToSetValue()
	{
		return new IAssignLoadingBackground_SetValue
		{
			Type = Type,
			ImagePath = ImagePath
		};
	}
}
