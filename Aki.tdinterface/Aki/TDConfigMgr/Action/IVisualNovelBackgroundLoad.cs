using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelBackgroundLoad : IVisualNovelBackgroundBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundLoad? FbInstance;

	protected new IVisualNovelBackgroundLoad_SetValue? PocoInterface;

	public override EVisualNovelBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelBackgroundType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int BackgroundId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BackgroundId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BackgroundId;
		}
		set
		{
			GetOrCreatePoco().BackgroundId = value;
		}
	}

	private IVisualNovelBackgroundLoad_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelBackgroundLoad 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelBackgroundLoad_SetValue());
	}

	public static IVisualNovelBackgroundLoad Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundLoad? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundLoad
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelBackgroundLoad CreateFromSetValue(IVisualNovelBackgroundLoad_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundLoad
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelBackgroundLoad_SetValue ToSetValue()
	{
		return new IVisualNovelBackgroundLoad_SetValue
		{
			Type = Type,
			BackgroundId = BackgroundId
		};
	}
}
