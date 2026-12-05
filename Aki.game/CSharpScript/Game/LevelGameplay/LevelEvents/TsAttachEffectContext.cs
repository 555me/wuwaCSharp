using System;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class TsAttachEffectContext : IEffectContext
{
	public string AssetPath { get; set; }

	public Transform Transform { get; set; }

	public EntityHandle? EntityHandle { get; set; }

	public bool? ShouldAttachToEntity { get; set; }

	public Nullable AttachSocket { get; set; }

	public Vector? AttachOffset { get; set; }

	public TsAttachEffectContext(string assetPath, Transform transform, EntityHandle? entityHandle = null, bool? shouldAttachToEntity = null, Nullable attachSocket = null, Vector? attachOffset = null)
	{
		AssetPath = assetPath;
		Transform = transform;
		EntityHandle = entityHandle;
		ShouldAttachToEntity = shouldAttachToEntity;
		AttachSocket = attachSocket;
		AttachOffset = attachOffset;
	}
}
