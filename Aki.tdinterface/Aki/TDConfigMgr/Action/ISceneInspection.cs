using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneInspection : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneInspection? FbInstance;

	protected new ISceneInspection_SetValue? PocoInterface;

	private List<ISceneInspectionPoint> _InteractPointsCache;

	private bool _InteractPointsInited;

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

	public virtual string SaveVarName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SaveVarName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SaveVarName;
		}
		set
		{
			GetOrCreatePoco().SaveVarName = value;
		}
	}

	public virtual List<ISceneInspectionPoint> InteractPoints
	{
		get
		{
			if (_InteractPointsInited)
			{
				return _InteractPointsCache;
			}
			_InteractPointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISceneInspectionPoint> interactPoints = FbInstance.InteractPoints;
				if (interactPoints != null)
				{
					_InteractPointsCache = new List<ISceneInspectionPoint>(interactPoints.Count);
					for (int i = 0; i < interactPoints.Count; i++)
					{
						_InteractPointsCache.Add(ISceneInspectionPoint.Create(interactPoints[i]));
					}
				}
			}
			else
			{
				_InteractPointsCache = PocoInterface?.InteractPoints;
			}
			return _InteractPointsCache;
		}
		set
		{
			GetOrCreatePoco().InteractPoints = value;
			_InteractPointsInited = false;
		}
	}

	private ISceneInspection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneInspection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneInspection_SetValue());
	}

	public static ISceneInspection Create(Aki.TDConfigMgr.Action.Fb.ISceneInspection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneInspection
		{
			FbInstance = instance
		};
	}

	public static ISceneInspection CreateFromSetValue(ISceneInspection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneInspection
		{
			PocoInterface = value
		};
	}

	public new ISceneInspection_SetValue ToSetValue()
	{
		return new ISceneInspection_SetValue
		{
			Type = Type,
			SaveVarName = SaveVarName,
			InteractPoints = InteractPoints
		};
	}
}
