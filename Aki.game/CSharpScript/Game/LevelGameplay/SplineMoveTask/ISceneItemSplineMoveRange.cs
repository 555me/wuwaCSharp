using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

internal interface ISceneItemSplineMoveRange<T> where T : Enum
{
	T Type { get; set; }
}
public interface ISceneItemSplineMoveRange
{
	ESceneItemSplineMoveRangeType Type { get; set; }
}
