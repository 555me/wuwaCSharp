namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public enum ENodeStatusType : byte
{
	NotActive,
	BeforeActivate,
	Activated,
	Completing,
	CompletedSuccess,
	CompletedFailed,
	Suspend,
	Destroy
}
