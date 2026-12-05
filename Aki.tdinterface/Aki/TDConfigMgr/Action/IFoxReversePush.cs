using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFoxReversePush : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFoxReversePush? FbInstance;

	protected new IFoxReversePush_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual int SeqEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SeqEntityId;
		}
		set
		{
			GetOrCreatePoco().SeqEntityId = value;
		}
	}

	public virtual string SliderTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SliderTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SliderTag;
		}
		set
		{
			GetOrCreatePoco().SliderTag = value;
		}
	}

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	private IFoxReversePush_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoxReversePush 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoxReversePush_SetValue());
	}

	public static IFoxReversePush Create(Aki.TDConfigMgr.Action.Fb.IFoxReversePush? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoxReversePush
		{
			FbInstance = instance
		};
	}

	public static IFoxReversePush CreateFromSetValue(IFoxReversePush_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoxReversePush
		{
			PocoInterface = value
		};
	}

	public new IFoxReversePush_SetValue ToSetValue()
	{
		return new IFoxReversePush_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId,
			SeqEntityId = SeqEntityId,
			SliderTag = SliderTag,
			Radius = Radius
		};
	}
}
