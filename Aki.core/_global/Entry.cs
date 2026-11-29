using System;
using System.Collections.Generic;
using UnrealEngine;

public class Entry : IStaticVariableResetter
{
	private static long Increment;

	private int Count;

	private double Cost;

	public double Score;

	public readonly Dictionary<AActor, int> Values = new Dictionary<AActor, int>();

	public readonly TWeakObjectPtr<UClass> Class;

	public int Budget;

	static Entry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public Entry(TWeakObjectPtr<UClass> kclass, int budget)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Class = kclass;
		Budget = budget;
	}

	public void Touch(double? cost = null)
	{
		Count++;
		if (cost.HasValue)
		{
			Cost = Cost * 0.5 + cost.Value * 0.5;
		}
		Increment++;
		Score = (double)(Count + Increment) + Cost * 10.0 - (double)(Values.Count * 5);
	}

	public static int Compare(Entry a, Entry b)
	{
		int count = a.Values.Count;
		int count2 = b.Values.Count;
		bool flag = a.Budget == 0 || count <= a.Budget;
		bool flag2 = b.Budget == 0 || count2 <= b.Budget;
		if (flag == flag2)
		{
			return a.Score.CompareTo(b.Score);
		}
		if (!flag)
		{
			return -1;
		}
		return 1;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Increment = 0L;
	}
}
