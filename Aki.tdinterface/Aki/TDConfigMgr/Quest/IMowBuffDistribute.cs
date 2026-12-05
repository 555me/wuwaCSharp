using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMowBuffDistribute : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IMowBuffDistribute? FbInstance;

	protected new IMowBuffDistribute_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int BoardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BoardId;
		}
		set
		{
			GetOrCreatePoco().BoardId = value;
		}
	}

	private IMowBuffDistribute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMowBuffDistribute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMowBuffDistribute_SetValue());
	}

	public static IMowBuffDistribute Create(Aki.TDConfigMgr.Quest.Fb.IMowBuffDistribute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMowBuffDistribute
		{
			FbInstance = instance
		};
	}

	public static IMowBuffDistribute CreateFromSetValue(IMowBuffDistribute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMowBuffDistribute
		{
			PocoInterface = value
		};
	}

	public new IMowBuffDistribute_SetValue ToSetValue()
	{
		return new IMowBuffDistribute_SetValue
		{
			Type = Type,
			BoardId = BoardId
		};
	}
}
