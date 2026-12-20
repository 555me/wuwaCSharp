namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum ITeleControlDestroyCondition_Union : byte
{
	NONE,
	ITeleControlDestroyCondition,
	ILetGoDestroyCondition,
	ICreateBulletDestroyCondition,
	IThrowDestroyCondition,
	IThrowNotMatchedDestroyCondition
}
