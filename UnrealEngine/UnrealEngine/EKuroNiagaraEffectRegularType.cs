using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Niagara.EKuroNiagaraEffectRegularType")]
public enum EKuroNiagaraEffectRegularType : byte
{
	None,
	Fight_L1,
	Fight_L2,
	Fight_L3,
	Fight_L4,
	Scene_L1,
	Scene_L2,
	Scene_L3,
	SceneInteraction_L1,
	SceneInteraction_L2,
	SceneInteraction_L3,
	LGUI_L1,
	LGUI_L2,
	LGUI_L3,
	Scene_LGUI_L1,
	Scene_LGUI_L2,
	Scene_LGUI_L3,
	Movie_L1,
	Movie_L2,
	Movie_L3,
	EKuroNiagaraEffectRegularType_MAX
}
