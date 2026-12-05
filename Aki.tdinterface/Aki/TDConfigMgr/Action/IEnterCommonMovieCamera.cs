using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterCommonMovieCamera : IEnterMovieCameraType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnterCommonMovieCamera? FbInstance;

	protected new IEnterCommonMovieCamera_SetValue? PocoInterface;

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

	public virtual int? SpecElementIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpecElementIndex;
			}
			return PocoInterface?.SpecElementIndex;
		}
		set
		{
			GetOrCreatePoco().SpecElementIndex = value;
		}
	}

	private IEnterCommonMovieCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterCommonMovieCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterCommonMovieCamera_SetValue());
	}

	public static IEnterCommonMovieCamera Create(Aki.TDConfigMgr.Action.Fb.IEnterCommonMovieCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterCommonMovieCamera
		{
			FbInstance = instance
		};
	}

	public static IEnterCommonMovieCamera CreateFromSetValue(IEnterCommonMovieCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterCommonMovieCamera
		{
			PocoInterface = value
		};
	}

	public new IEnterCommonMovieCamera_SetValue ToSetValue()
	{
		return new IEnterCommonMovieCamera_SetValue
		{
			Type = Type,
			RowName = RowName,
			SpecElementIndex = SpecElementIndex
		};
	}
}
