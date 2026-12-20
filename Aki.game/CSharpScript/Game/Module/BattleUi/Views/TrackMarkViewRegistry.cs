using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TrackMarkViewRegistry : Singleton
{
	private readonly List<ITrackMarkViewResolver> Resolvers;

	private static TrackMarkViewRegistry? _instance;

	public static TrackMarkViewRegistry Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TrackMarkViewRegistry();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public TrackedMark Create(ITrackData trackData)
	{
		foreach (ITrackMarkViewResolver resolver in Resolvers)
		{
			TrackedMark trackedMark = resolver.TryCreate(trackData);
			if (trackedMark != null)
			{
				return trackedMark;
			}
		}
		return new TrackedMark(trackData);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TrackMarkViewRegistry? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TrackMarkViewRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public TrackMarkViewRegistry()
	{
		int num = 2;
		List<ITrackMarkViewResolver> list = new List<ITrackMarkViewResolver>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ITrackMarkViewResolver> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = new TowerTrackMarkViewResolver();
		num2++;
		span[num2] = new CustomPrefabTrackMarkViewResolver();
		Resolvers = list;
		((Singleton)this)._002Ector();
	}
}
