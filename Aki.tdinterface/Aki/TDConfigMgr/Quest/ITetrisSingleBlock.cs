using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisSingleBlock
{
	protected Aki.TDConfigMgr.Quest.Fb.ITetrisSingleBlock? FbInstance;

	protected ITetrisSingleBlock_SetValue? PocoInterface;

	public virtual string StyleName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StyleName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StyleName;
		}
		set
		{
			GetOrCreatePoco().StyleName = value;
		}
	}

	private ITetrisSingleBlock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisSingleBlock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisSingleBlock_SetValue());
	}

	public static ITetrisSingleBlock Create(Aki.TDConfigMgr.Quest.Fb.ITetrisSingleBlock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisSingleBlock
		{
			FbInstance = instance
		};
	}

	public static ITetrisSingleBlock CreateFromSetValue(ITetrisSingleBlock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisSingleBlock
		{
			PocoInterface = value
		};
	}

	public ITetrisSingleBlock_SetValue ToSetValue()
	{
		return new ITetrisSingleBlock_SetValue
		{
			StyleName = StyleName
		};
	}
}
