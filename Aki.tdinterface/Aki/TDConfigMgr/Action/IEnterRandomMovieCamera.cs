using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterRandomMovieCamera : IEnterMovieCameraType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnterRandomMovieCamera? FbInstance;

	protected new IEnterRandomMovieCamera_SetValue? PocoInterface;

	public override EMovieCameraType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMovieCameraType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> RowNames
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RowNames;
			}
			return PocoInterface?.RowNames;
		}
		set
		{
			GetOrCreatePoco().RowNames = value;
		}
	}

	private IEnterRandomMovieCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterRandomMovieCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterRandomMovieCamera_SetValue());
	}

	public static IEnterRandomMovieCamera Create(Aki.TDConfigMgr.Action.Fb.IEnterRandomMovieCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterRandomMovieCamera
		{
			FbInstance = instance
		};
	}

	public static IEnterRandomMovieCamera CreateFromSetValue(IEnterRandomMovieCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterRandomMovieCamera
		{
			PocoInterface = value
		};
	}

	public new IEnterRandomMovieCamera_SetValue ToSetValue()
	{
		return new IEnterRandomMovieCamera_SetValue
		{
			Type = Type,
			RowNames = RowNames
		};
	}
}
