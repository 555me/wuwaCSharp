using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlotConfig? FbInstance;

	protected IPlotConfig_SetValue? PocoInterface;

	public virtual string EdPlotNode
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotNode;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotNode = value;
		}
	}

	public virtual bool EdPlotHandleJump
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotHandleJump;
			}
			return false;
		}
		set
		{
			GetOrCreatePoco().EdPlotHandleJump = value;
		}
	}

	public virtual string EdPlotFileId
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotFileId;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotFileId = value;
		}
	}

	public virtual EVisualNovelLayout? EdPlotLayout
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotLayout;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotLayout = value;
		}
	}

	private IPlotConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotConfig_SetValue());
	}

	public static IPlotConfig Create(Aki.TDConfigMgr.Action.Fb.IPlotConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotConfig
		{
			FbInstance = instance
		};
	}

	public static IPlotConfig CreateFromSetValue(IPlotConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotConfig
		{
			PocoInterface = value
		};
	}

	public IPlotConfig_SetValue ToSetValue()
	{
		return new IPlotConfig_SetValue
		{
			EdPlotNode = EdPlotNode,
			EdPlotHandleJump = EdPlotHandleJump,
			EdPlotFileId = EdPlotFileId,
			EdPlotLayout = EdPlotLayout
		};
	}
}
