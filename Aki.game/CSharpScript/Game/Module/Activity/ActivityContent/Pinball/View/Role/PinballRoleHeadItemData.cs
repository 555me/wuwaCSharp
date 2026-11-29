using System.Runtime.CompilerServices;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleHeadItemData : IPinballRoleHeadItemData
{
	public PinballRoleConfig RoleConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsSelected { get; set; }

	public bool IsLocked { get; set; }

	public bool IsTrail { get; set; }

	public bool NeedRedDot { get; set; }
}
