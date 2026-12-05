namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public enum TCommonBtDecorator : byte
{
	NONE,
	ICommonBtAlwaysFalseDecorator,
	ICommonBtAlwaysTrueDecorator,
	ICommonBtConditionDecorator,
	ICommonBtCoolDownDecorator,
	ICommonBtDoOnceDecorator
}
