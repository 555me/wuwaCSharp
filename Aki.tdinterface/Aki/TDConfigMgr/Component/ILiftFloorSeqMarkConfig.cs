using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILiftFloorSeqMarkConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ILiftFloorSeqMarkConfig? FbInstance;

	protected ILiftFloorSeqMarkConfig_SetValue? PocoInterface;

	private List<ILiftFloorSeqMark> _FloorMarksCache;

	private bool _FloorMarksInited;

	public virtual string SequencePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SequencePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SequencePath;
		}
		set
		{
			GetOrCreatePoco().SequencePath = value;
		}
	}

	public virtual List<ILiftFloorSeqMark> FloorMarks
	{
		get
		{
			if (_FloorMarksInited)
			{
				return _FloorMarksCache;
			}
			_FloorMarksInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ILiftFloorSeqMark> floorMarks = FbInstance.FloorMarks;
				if (floorMarks != null)
				{
					_FloorMarksCache = new List<ILiftFloorSeqMark>(floorMarks.Count);
					for (int i = 0; i < floorMarks.Count; i++)
					{
						_FloorMarksCache.Add(ILiftFloorSeqMark.Create(floorMarks[i]));
					}
				}
			}
			else
			{
				_FloorMarksCache = PocoInterface?.FloorMarks;
			}
			return _FloorMarksCache;
		}
		set
		{
			GetOrCreatePoco().FloorMarks = value;
			_FloorMarksInited = false;
		}
	}

	private ILiftFloorSeqMarkConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftFloorSeqMarkConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftFloorSeqMarkConfig_SetValue());
	}

	public static ILiftFloorSeqMarkConfig Create(Aki.TDConfigMgr.Component.Fb.ILiftFloorSeqMarkConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftFloorSeqMarkConfig
		{
			FbInstance = instance
		};
	}

	public static ILiftFloorSeqMarkConfig CreateFromSetValue(ILiftFloorSeqMarkConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftFloorSeqMarkConfig
		{
			PocoInterface = value
		};
	}

	public ILiftFloorSeqMarkConfig_SetValue ToSetValue()
	{
		return new ILiftFloorSeqMarkConfig_SetValue
		{
			SequencePath = SequencePath,
			FloorMarks = FloorMarks
		};
	}
}
