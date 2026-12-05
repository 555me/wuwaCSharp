namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBaseRoleNpcPerformT
{
	public ESpecialNpcType Type { get; set; }

	public IBaseRoleNpcPerformT()
	{
		Type = ESpecialNpcType.BaseRoleNpc;
	}
}
