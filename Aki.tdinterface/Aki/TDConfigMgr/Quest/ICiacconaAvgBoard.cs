using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICiacconaAvgBoard : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICiacconaAvgBoard? FbInstance;

	protected new ICiacconaAvgBoard_SetValue? PocoInterface;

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

	public virtual int? EndingId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndingId;
			}
			return PocoInterface?.EndingId;
		}
		set
		{
			GetOrCreatePoco().EndingId = value;
		}
	}

	private ICiacconaAvgBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICiacconaAvgBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICiacconaAvgBoard_SetValue());
	}

	public static ICiacconaAvgBoard Create(Aki.TDConfigMgr.Quest.Fb.ICiacconaAvgBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICiacconaAvgBoard
		{
			FbInstance = instance
		};
	}

	public static ICiacconaAvgBoard CreateFromSetValue(ICiacconaAvgBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICiacconaAvgBoard
		{
			PocoInterface = value
		};
	}

	public new ICiacconaAvgBoard_SetValue ToSetValue()
	{
		return new ICiacconaAvgBoard_SetValue
		{
			Type = Type,
			EndingId = EndingId
		};
	}
}
