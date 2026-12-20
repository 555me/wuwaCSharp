using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.World.RemoveWait;

internal sealed class EntityRemoveWaitContext : IEntityRemoveWaitContext
{
	public required EntityHandle EntityHandle { get; init; }

	public required ERemoveEntityType RemoveType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public required string Source { get; init; }
}
