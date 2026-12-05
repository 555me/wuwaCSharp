using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IModelComponentT
{
	public bool Disabled { get; set; }

	public TModelTypeUnion ModelType { get; set; }

	public int HalfHeight { get; set; }

	public int TrackHeight { get; set; }

	public List<int> PerformanceTags { get; set; }

	public bool AoiFadeOut { get; set; }

	public string PerformanceFaceSkeletalMeshPath { get; set; }

	public bool IsUseSeqFace { get; set; }

	public EAbpAnimScheme AbpAnimScheme { get; set; }

	public ICollisionChannelConfigT CollisionChannelConfig { get; set; }

	public List<string> DefaultDecorationIds { get; set; }

	public byte NullMask { get; set; }

	public IModelComponentT()
	{
		Disabled = false;
		ModelType = null;
		HalfHeight = 0;
		TrackHeight = 0;
		PerformanceTags = null;
		AoiFadeOut = false;
		PerformanceFaceSkeletalMeshPath = null;
		IsUseSeqFace = false;
		AbpAnimScheme = EAbpAnimScheme.Default;
		CollisionChannelConfig = null;
		DefaultDecorationIds = null;
		NullMask = 0;
	}
}
