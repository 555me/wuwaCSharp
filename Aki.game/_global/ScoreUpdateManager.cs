using System;
using System.Collections.Generic;

public class ScoreUpdateManager
{
	[StaticVariableRuleIgnore]
	private static readonly Stat StatObj = Stat.Create("ScoreUpdate AiPerception", "", "");

	private readonly List<HashSet<IScoreUpdateObject>> Objects = new List<HashSet<IScoreUpdateObject>>();

	private readonly Dictionary<IScoreUpdateObject, int> ObjectScores = new Dictionary<IScoreUpdateObject, int>();

	private int MaxScore;

	private readonly float MaxUpdateValue;

	private readonly int MaxUpdateCount;

	public ScoreUpdateManager(float maxUpdateValue = 0.5f, int maxUpdateCount = 5)
	{
		MaxUpdateValue = maxUpdateValue;
		MaxUpdateCount = maxUpdateCount;
	}

	public void AddScore(IScoreUpdateObject obj, int addScore = 1)
	{
		if (addScore < 1)
		{
			Log.Instance.Error((ELogModule)97, (ELogAuthor)6, "AddScore is less than 1", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (ObjectScores.TryGetValue(obj, out var value))
		{
			Objects[value].Remove(obj);
		}
		int num = ((value > 0) ? (value + addScore) : addScore);
		if (MaxScore < num)
		{
			MaxScore = num;
		}
		while (Objects.Count <= num)
		{
			Objects.Add(new HashSet<IScoreUpdateObject>());
		}
		Objects[num].Add(obj);
		ObjectScores[obj] = num;
	}

	public void RemoveObject(IScoreUpdateObject obj)
	{
		if (ObjectScores.TryGetValue(obj, out var value))
		{
			Objects[value].Remove(obj);
		}
		ObjectScores.Remove(obj);
	}

	public void Update()
	{
		if (MaxScore == 0)
		{
			return;
		}
		float num = 0f;
		int num2 = 0;
		for (int num3 = MaxScore; num3 > 0; num3--)
		{
			HashSet<IScoreUpdateObject> hashSet = Objects[num3];
			float num4 = 1f / (float)num3;
			foreach (IScoreUpdateObject item in new HashSet<IScoreUpdateObject>(hashSet))
			{
				try
				{
					item.ScoreUpdate();
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ScoreObject", item.GetType().Name);
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)97, (ELogAuthor)6, "ScoreUpdate执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
				ObjectScores[item] = 0;
				hashSet.Remove(item);
				num += num4;
				num2++;
				if (num >= MaxUpdateValue || num2 >= MaxUpdateCount)
				{
					return;
				}
			}
			MaxScore--;
		}
	}
}
