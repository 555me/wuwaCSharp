using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterOrbitalCameraControlBySpline : IEnterOrbitalCameraType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraControlBySpline? FbInstance;

	protected new IEnterOrbitalCameraControlBySpline_SetValue? PocoInterface;

	public override EEnterOrbitalCameraType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int StartSpline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartSpline;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StartSpline;
		}
		set
		{
			GetOrCreatePoco().StartSpline = value;
		}
	}

	private IEnterOrbitalCameraControlBySpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IEnterOrbitalCameraControlBySpline_SetValue());
	}

	public static IEnterOrbitalCameraControlBySpline Create(Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraControlBySpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlBySpline
		{
			FbInstance = instance
		};
	}

	public static IEnterOrbitalCameraControlBySpline CreateFromSetValue(IEnterOrbitalCameraControlBySpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlBySpline
		{
			PocoInterface = value
		};
	}

	public new IEnterOrbitalCameraControlBySpline_SetValue ToSetValue()
	{
		return new IEnterOrbitalCameraControlBySpline_SetValue
		{
			Type = Type,
			StartSpline = StartSpline
		};
	}
}
