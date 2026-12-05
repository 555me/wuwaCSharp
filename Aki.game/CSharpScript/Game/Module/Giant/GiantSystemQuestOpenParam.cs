using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Giant;

public class GiantSystemQuestOpenParam : IGiantSystemQuestOpenParam
{
	public GiantEcoNetType EcoType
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

	public bool? GuideOnly { get; set; }
}
