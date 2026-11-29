using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterSpecMovieCamera : IEnterMovieCameraType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnterSpecMovieCamera? FbInstance;

	protected new IEnterSpecMovieCamera_SetValue? PocoInterface;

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

	public virtual string RowName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RowName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RowName;
		}
		set
		{
			GetOrCreatePoco().RowName = value;
		}
	}

	private IEnterSpecMovieCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterSpecMovieCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterSpecMovieCamera_SetValue());
	}

	public static IEnterSpecMovieCamera Create(Aki.TDConfigMgr.Action.Fb.IEnterSpecMovieCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterSpecMovieCamera
		{
			FbInstance = instance
		};
	}

	public static IEnterSpecMovieCamera CreateFromSetValue(IEnterSpecMovieCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterSpecMovieCamera
		{
			PocoInterface = value
		};
	}

	public new IEnterSpecMovieCamera_SetValue ToSetValue()
	{
		return new IEnterSpecMovieCamera_SetValue
		{
			Type = Type,
			RowName = RowName
		};
	}
}
