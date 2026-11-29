namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpecialNpcPerformTypeT
{
	public ESpecialNpcType Type { get; set; }

	public ISpecialNpcPerformTypeT()
	{
		Type = ESpecialNpcType.BaseRoleNpc;
	}
}
