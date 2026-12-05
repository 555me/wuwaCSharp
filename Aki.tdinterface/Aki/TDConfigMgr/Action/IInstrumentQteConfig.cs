using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentQteConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IInstrumentQteConfig? FbInstance;

	protected IInstrumentQteConfig_SetValue? PocoInterface;

	private List<List<int>> _QteSequenceCache;

	private bool _QteSequenceInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual EInstrumentType InstrumentType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InstrumentType;
			}
			if (PocoInterface == null)
			{
				return EInstrumentType.ChineseZither;
			}
			return PocoInterface.InstrumentType;
		}
		set
		{
			GetOrCreatePoco().InstrumentType = value;
		}
	}

	public virtual string Description
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Description;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Description;
		}
		set
		{
			GetOrCreatePoco().Description = value;
		}
	}

	public virtual List<List<int>> QteSequence
	{
		get
		{
			if (_QteSequenceInited)
			{
				return _QteSequenceCache;
			}
			_QteSequenceInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IInstrumentQteConfig_QteSequenceRow> qteSequence = FbInstance.QteSequence;
				if (qteSequence != null)
				{
					_QteSequenceCache = new List<List<int>>(qteSequence.Count);
					for (int i = 0; i < qteSequence.Count; i++)
					{
						List<int> items = qteSequence[i].Items;
						List<int> list = new List<int>(items.Count);
						foreach (int item in items)
						{
							list.Add(item);
						}
						_QteSequenceCache.Add(list);
					}
				}
			}
			else
			{
				_QteSequenceCache = PocoInterface?.QteSequence;
			}
			return _QteSequenceCache;
		}
		set
		{
			GetOrCreatePoco().QteSequence = value;
			_QteSequenceInited = false;
		}
	}

	public virtual string PreludeAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreludeAsset;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PreludeAsset;
		}
		set
		{
			GetOrCreatePoco().PreludeAsset = value;
		}
	}

	private IInstrumentQteConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentQteConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentQteConfig_SetValue());
	}

	public static IInstrumentQteConfig Create(Aki.TDConfigMgr.Action.Fb.IInstrumentQteConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentQteConfig
		{
			FbInstance = instance
		};
	}

	public static IInstrumentQteConfig CreateFromSetValue(IInstrumentQteConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentQteConfig
		{
			PocoInterface = value
		};
	}

	public IInstrumentQteConfig_SetValue ToSetValue()
	{
		return new IInstrumentQteConfig_SetValue
		{
			Id = Id,
			InstrumentType = InstrumentType,
			Description = Description,
			QteSequence = QteSequence,
			PreludeAsset = PreludeAsset
		};
	}
}
