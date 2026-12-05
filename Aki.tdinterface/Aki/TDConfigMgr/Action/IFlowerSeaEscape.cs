using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowerSeaEscape : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowerSeaEscape? FbInstance;

	protected new IFlowerSeaEscape_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EndAreaEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndAreaEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EndAreaEntityId;
		}
		set
		{
			GetOrCreatePoco().EndAreaEntityId = value;
		}
	}

	public virtual string ConfigDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConfigDa;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ConfigDa;
		}
		set
		{
			GetOrCreatePoco().ConfigDa = value;
		}
	}

	public virtual string SpreadingState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpreadingState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SpreadingState;
		}
		set
		{
			GetOrCreatePoco().SpreadingState = value;
		}
	}

	public virtual string PausedState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PausedState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PausedState;
		}
		set
		{
			GetOrCreatePoco().PausedState = value;
		}
	}

	public virtual string ResetState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ResetState;
		}
		set
		{
			GetOrCreatePoco().ResetState = value;
		}
	}

	private IFlowerSeaEscape_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowerSeaEscape 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowerSeaEscape_SetValue());
	}

	public static IFlowerSeaEscape Create(Aki.TDConfigMgr.Action.Fb.IFlowerSeaEscape? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowerSeaEscape
		{
			FbInstance = instance
		};
	}

	public static IFlowerSeaEscape CreateFromSetValue(IFlowerSeaEscape_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowerSeaEscape
		{
			PocoInterface = value
		};
	}

	public new IFlowerSeaEscape_SetValue ToSetValue()
	{
		return new IFlowerSeaEscape_SetValue
		{
			Type = Type,
			EndAreaEntityId = EndAreaEntityId,
			ConfigDa = ConfigDa,
			SpreadingState = SpreadingState,
			PausedState = PausedState,
			ResetState = ResetState
		};
	}
}
