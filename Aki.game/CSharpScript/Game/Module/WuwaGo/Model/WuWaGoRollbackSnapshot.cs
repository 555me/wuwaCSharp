using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public class WuWaGoRollbackSnapshot
{
	public readonly int Round;

	private readonly Dictionary<int, IRollbackCapture> Captures;

	public int Size => Captures.Count;

	private WuWaGoRollbackSnapshot(int round, Dictionary<int, IRollbackCapture> captures)
	{
		Round = round;
		Captures = captures;
	}

	public static WuWaGoRollbackSnapshot CreateFromCaptures(int round, Dictionary<int, IRollbackCapture> captures)
	{
		return new WuWaGoRollbackSnapshot(round, captures);
	}

	public IReadOnlyList<IRollbackCapture> GetCaptures()
	{
		return new List<IRollbackCapture>(Captures.Values);
	}

	public void RestoreToGameData(WuWaGoGameData gameData)
	{
		gameData.Round = Round;
		foreach (KeyValuePair<int, IRollbackCapture> capture in Captures)
		{
			capture.Deconstruct(out var _, out var value);
			value.Restore();
		}
	}
}
