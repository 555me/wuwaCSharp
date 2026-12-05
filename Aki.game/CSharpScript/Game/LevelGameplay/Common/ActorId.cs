namespace CSharpScript.Game.LevelGamePlay.Common;

public class ActorId
{
	public int Id;

	public EIdType Type;

	public ActorId(int id, EIdType type)
	{
		Id = id;
		Type = type;
	}
}
