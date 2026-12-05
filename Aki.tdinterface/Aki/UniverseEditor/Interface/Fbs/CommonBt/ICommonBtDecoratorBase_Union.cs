namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public enum ICommonBtDecoratorBase_Union : byte
{
	NONE,
	ICommonBtDecoratorBase,
	ICommonBtConditionDecorator,
	ICommonBtAlwaysFalseDecorator,
	ICommonBtAlwaysTrueDecorator,
	ICommonBtDoOnceDecorator,
	ICommonBtCoolDownDecorator
}
