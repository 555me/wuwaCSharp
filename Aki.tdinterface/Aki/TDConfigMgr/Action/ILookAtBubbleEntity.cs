using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILookAtBubbleEntity : IDefaultLookAtType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILookAtBubbleEntity? FbInstance;

	protected new ILookAtBubbleEntity_SetValue? PocoInterface;

	private List<ILookAtBubbleEntityConfig> _BubbleEntityConfigCache;

	private bool _BubbleEntityConfigInited;

	public override EDefaultLookAtType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDefaultLookAtType.LookAtBubbleEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILookAtBubbleEntityConfig> BubbleEntityConfig
	{
		get
		{
			if (_BubbleEntityConfigInited)
			{
				return _BubbleEntityConfigCache;
			}
			_BubbleEntityConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILookAtBubbleEntityConfig> bubbleEntityConfig = FbInstance.BubbleEntityConfig;
				if (bubbleEntityConfig != null)
				{
					_BubbleEntityConfigCache = new List<ILookAtBubbleEntityConfig>(bubbleEntityConfig.Count);
					for (int i = 0; i < bubbleEntityConfig.Count; i++)
					{
						_BubbleEntityConfigCache.Add(ILookAtBubbleEntityConfig.Create(bubbleEntityConfig[i]));
					}
				}
			}
			else
			{
				_BubbleEntityConfigCache = PocoInterface?.BubbleEntityConfig;
			}
			return _BubbleEntityConfigCache;
		}
		set
		{
			GetOrCreatePoco().BubbleEntityConfig = value;
			_BubbleEntityConfigInited = false;
		}
	}

	private ILookAtBubbleEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtBubbleEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtBubbleEntity_SetValue());
	}

	public static ILookAtBubbleEntity Create(Aki.TDConfigMgr.Action.Fb.ILookAtBubbleEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtBubbleEntity
		{
			FbInstance = instance
		};
	}

	public static ILookAtBubbleEntity CreateFromSetValue(ILookAtBubbleEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtBubbleEntity
		{
			PocoInterface = value
		};
	}

	public new ILookAtBubbleEntity_SetValue ToSetValue()
	{
		return new ILookAtBubbleEntity_SetValue
		{
			Type = Type,
			BubbleEntityConfig = BubbleEntityConfig
		};
	}
}
