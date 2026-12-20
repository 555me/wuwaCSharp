using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPermanentRogueUi : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IPermanentRogueUi? FbInstance;

	protected new IPermanentRogueUi_SetValue? PocoInterface;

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

	public virtual ERogueUiType UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			if (PocoInterface == null)
			{
				return (ERogueUiType)0;
			}
			return PocoInterface.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	public virtual int BindId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BindId;
		}
		set
		{
			GetOrCreatePoco().BindId = value;
		}
	}

	private IPermanentRogueUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPermanentRogueUi_SetValue());
	}

	public static IPermanentRogueUi Create(Aki.TDConfigMgr.Quest.Fb.IPermanentRogueUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPermanentRogueUi
		{
			FbInstance = instance
		};
	}

	public static IPermanentRogueUi CreateFromSetValue(IPermanentRogueUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPermanentRogueUi
		{
			PocoInterface = value
		};
	}

	public new IPermanentRogueUi_SetValue ToSetValue()
	{
		return new IPermanentRogueUi_SetValue
		{
			Type = Type,
			UiType = UiType,
			BindId = BindId
		};
	}
}
