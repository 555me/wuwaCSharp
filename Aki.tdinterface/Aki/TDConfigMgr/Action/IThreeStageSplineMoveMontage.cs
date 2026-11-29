using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IThreeStageSplineMoveMontage : ISplineMoveMontageType
{
	protected new Aki.TDConfigMgr.Action.Fb.IThreeStageSplineMoveMontage? FbInstance;

	protected new IThreeStageSplineMoveMontage_SetValue? PocoInterface;

	public override ESplineMoveMontageType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveMontageType.ThreeStageMontage;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string MontagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontagePath;
		}
		set
		{
			GetOrCreatePoco().MontagePath = value;
		}
	}

	private IThreeStageSplineMoveMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IThreeStageSplineMoveMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IThreeStageSplineMoveMontage_SetValue());
	}

	public static IThreeStageSplineMoveMontage Create(Aki.TDConfigMgr.Action.Fb.IThreeStageSplineMoveMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThreeStageSplineMoveMontage
		{
			FbInstance = instance
		};
	}

	public static IThreeStageSplineMoveMontage CreateFromSetValue(IThreeStageSplineMoveMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThreeStageSplineMoveMontage
		{
			PocoInterface = value
		};
	}

	public new IThreeStageSplineMoveMontage_SetValue ToSetValue()
	{
		return new IThreeStageSplineMoveMontage_SetValue
		{
			Type = Type,
			MontagePath = MontagePath
		};
	}
}
