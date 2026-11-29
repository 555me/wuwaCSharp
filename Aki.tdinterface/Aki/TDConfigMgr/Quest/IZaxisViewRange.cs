using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IZaxisViewRange
{
	protected Aki.TDConfigMgr.Quest.Fb.IZaxisViewRange? FbInstance;

	protected IZaxisViewRange_SetValue? PocoInterface;

	public virtual int? Up
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Up;
			}
			return PocoInterface?.Up;
		}
		set
		{
			GetOrCreatePoco().Up = value;
		}
	}

	public virtual int? Down
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Down;
			}
			return PocoInterface?.Down;
		}
		set
		{
			GetOrCreatePoco().Down = value;
		}
	}

	private IZaxisViewRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IZaxisViewRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IZaxisViewRange_SetValue());
	}

	public static IZaxisViewRange Create(Aki.TDConfigMgr.Quest.Fb.IZaxisViewRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IZaxisViewRange
		{
			FbInstance = instance
		};
	}

	public static IZaxisViewRange CreateFromSetValue(IZaxisViewRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IZaxisViewRange
		{
			PocoInterface = value
		};
	}

	public IZaxisViewRange_SetValue ToSetValue()
	{
		return new IZaxisViewRange_SetValue
		{
			Up = Up,
			Down = Down
		};
	}
}
