using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamCastComponentT
{
	public bool Disabled { get; set; }

	public string EffectPath { get; set; }

	public bool DelayDestroyEffect { get; set; }

	public string StartEffectPath { get; set; }

	public string HitEffectPath { get; set; }

	public ICylinderTriggerShapeT Range { get; set; }

	public IBeamReflectionConfigT Reflection { get; set; }

	public string TargetState { get; set; }

	public bool IgnoreMonsterCollision { get; set; }

	public IBeamLayoutConfigWallT BeamLayout { get; set; }

	public List<IActionInfoT> TriggerActions { get; set; }

	public bool DisableDynamicRange { get; set; }

	public byte NullMask { get; set; }

	public IBeamCastComponentT()
	{
		Disabled = false;
		EffectPath = null;
		DelayDestroyEffect = false;
		StartEffectPath = null;
		HitEffectPath = null;
		Range = null;
		Reflection = null;
		TargetState = null;
		IgnoreMonsterCollision = false;
		BeamLayout = null;
		TriggerActions = null;
		DisableDynamicRange = false;
		NullMask = 0;
	}
}
