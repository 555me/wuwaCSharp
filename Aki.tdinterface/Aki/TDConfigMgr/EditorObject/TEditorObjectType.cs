using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.EditorObject;

[EnumExtensions]
public enum TEditorObjectType
{
	BehaviorTreeFragment,
	CommonBt,
	Entity,
	EntityTemplate,
	Flow,
	FlowState,
	LevelPlay,
	Prefab,
	PrefabElement,
	Quest
}
