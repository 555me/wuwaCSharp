namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum TTeleControlDestroyCondition : byte
{
	NONE,
	ICreateBulletDestroyCondition,
	ILetGoDestroyCondition,
	IThrowDestroyCondition,
	IThrowNotMatchedDestroyCondition
}
